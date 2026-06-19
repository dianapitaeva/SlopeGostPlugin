using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace SlopeGostPlugin
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class SlopeGostCommand : IExternalCommand
    {
        private const string SymbolRight = "";
        private const string SymbolLeft = "";

        public Result Execute(ExternalCommandData commandData,
                              ref string message,
                              ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;

            // ── Выбор элементов ──────────────────────────────────────────────
            IList<Reference> refs;
            try
            {
                refs = uiDoc.Selection.PickObjects(
                    ObjectType.Element,
                    new SpotDimensionSelectionFilter(),
                    "Выберите аннотации уклона. Finish (✓) — применить.");
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }

            if (refs == null || refs.Count == 0)
                return Result.Cancelled;

            // ── Собираем данные ДО транзакции ────────────────────────────────
            var tasks = new List<(SpotDimension sd, string symbol)>();
            int skippedCount = 0;

            foreach (Reference r in refs)
            {
                if (doc.GetElement(r) is not SpotDimension sd)
                    continue;

                // Проверяем доступность свойства Prefix
                // SpotSlope может бросить исключение — обрабатываем
                try
                {
                    _ = sd.Prefix; // проверка доступности
                }
                catch
                {
                    skippedCount++;
                    continue;
                }

                string symbol = DetermineSymbol(sd, doc);
                tasks.Add((sd, symbol));
            }

            if (tasks.Count == 0)
            {
                if (skippedCount > 0)
                    TaskDialog.Show("Уклон по ГОСТ",
                        $"⚠️ Пропущено: {skippedCount} " +
                        "(свойство Prefix недоступно).");
                return Result.Cancelled;
            }

            // ── Одна транзакция: пишем через свойство Prefix ─────────────────
            // Dimension.Prefix — это прямое свойство, Revit обновляет
            // отображение аннотации сразу после коммита транзакции.
            using (var tx = new Transaction(doc, "ГОСТ: символ уклона"))
            {
                tx.Start();

                foreach (var (sd, symbol) in tasks)
                {
                    // Очищаем старые символы из текущего Prefix
                    string current = StripSymbols(sd.Prefix ?? "");

                    // Устанавливаем через свойство — НЕ через LookupParameter
                    sd.Prefix = symbol + current;
                }

                tx.Commit();
            }

            // Обновление экрана
            uiDoc.RefreshActiveView();

            if (skippedCount > 0)
                TaskDialog.Show("Уклон по ГОСТ",
                    $"✅ Обработано: {tasks.Count} элемент(ов).\n" +
                    $"⚠️ Пропущено: {skippedCount}.");

            return Result.Succeeded;
        }

        // ════════════════════════════════════════════════════════════════════
        // Очистка наших символов из строки
        // ════════════════════════════════════════════════════════════════════

        private static string StripSymbols(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            value = value.Replace(SymbolRight, "");
            value = value.Replace(SymbolLeft, "");
            value = value.TrimStart();

            // Защита от суррогатных пар Unicode
            if (value.Length > 0)
            {
                int rightCP = char.ConvertToUtf32(SymbolRight, 0);
                int leftCP = char.ConvertToUtf32(SymbolLeft, 0);

                if (value.Length >= 1)
                {
                    int firstCP = char.ConvertToUtf32(value, 0);
                    if (firstCP == rightCP || firstCP == leftCP)
                    {
                        int charLen = char.IsSurrogatePair(value, 0) ? 2 : 1;
                        value = value.Substring(charLen).TrimStart();
                    }
                }
            }

            return value;
        }

        // ════════════════════════════════════════════════════════════════════
        // ОПРЕДЕЛЕНИЕ НАПРАВЛЕНИЯ
        // ════════════════════════════════════════════════════════════════════

        private static string DetermineSymbol(SpotDimension sd, Document doc)
        {
            View? view = doc.GetElement(sd.OwnerViewId) as View;
            if (view == null) return SymbolRight;

            XYZ viewRight = view.RightDirection;
            XYZ origin = sd.Origin;

            // ── 1. LeaderShoulderPosition ────────────────────────────────────
            try
            {
                if (sd.LeaderHasShoulder)
                {
                    XYZ shoulder = sd.LeaderShoulderPosition;
                    XYZ vec = shoulder - origin;
                    double dot = vec.DotProduct(viewRight);
                    if (Math.Abs(dot) > 1e-4)
                        return dot > 0 ? SymbolRight : SymbolLeft;
                }
            }
            catch { }

            // ── 2. BoundingBox аннотации ─────────────────────────────────────
            try
            {
                BoundingBoxXYZ? bb = sd.get_BoundingBox(view);
                if (bb != null)
                {
                    XYZ bbCenter = (bb.Min + bb.Max) / 2.0;
                    double offset = (origin - bbCenter).DotProduct(viewRight);
                    if (Math.Abs(offset) > 1e-4)
                        return offset < 0 ? SymbolRight : SymbolLeft;
                }
            }
            catch { }

            // ── 3. Запасной ──────────────────────────────────────────────────
            double worldDot = origin.DotProduct(viewRight);
            return worldDot >= 0 ? SymbolRight : SymbolLeft;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // ФИЛЬТР ВЫБОРА
    // ════════════════════════════════════════════════════════════════════════

    public class SpotDimensionSelectionFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem) => elem is SpotDimension;
        public bool AllowReference(Reference reference, XYZ position) => true;
    }
}
