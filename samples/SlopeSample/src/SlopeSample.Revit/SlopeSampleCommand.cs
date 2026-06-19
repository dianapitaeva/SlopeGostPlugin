using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using SlopeSample.Core;

namespace SlopeSample.Revit;

/// <summary>
/// Тонкая обёртка: достаёт данные из Revit → отдаёт в чистое ядро (<see cref="SlopeDirection"/>,
/// <see cref="SlopeText"/>) → записывает результат в одной транзакции.
/// Никаких бизнес-правил здесь нет — только перевод между Revit и ядром.
/// </summary>
[Transaction(TransactionMode.Manual)]
public class SlopeSampleCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        UIDocument? uiDoc = commandData.Application.ActiveUIDocument;
        if (uiDoc is null)
        {
            message = "Нет активного документа.";
            return Result.Cancelled;
        }
        Document doc = uiDoc.Document;

        // ── Выбор (узкий фильтр: только аннотации уклона) ──
        IList<Reference> refs;
        try
        {
            refs = uiDoc.Selection.PickObjects(
                ObjectType.Element,
                new SpotSlopeSelectionFilter(),
                "Выберите аннотации уклона. Finish (✓) — применить.");
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException)
        {
            return Result.Cancelled;
        }

        if (refs.Count == 0)
            return Result.Cancelled;

        // ── Собираем данные и считаем сторону ДО транзакции ──
        var work = new List<(SpotDimension Sd, SlopeSide Side)>();
        foreach (Reference r in refs)
        {
            if (doc.GetElement(r) is not SpotDimension sd)
                continue;

            work.Add((sd, ResolveSide(sd, doc)));
        }

        if (work.Count == 0)
            return Result.Cancelled;

        // ── Одна транзакция на всю пачку ──
        using (var tx = new Transaction(doc, "Символ уклона (пример)"))
        {
            tx.Start();
            foreach (var (sd, side) in work)
                sd.Prefix = SlopeText.BuildPrefix(sd.Prefix, side);
            tx.Commit();
        }

        TaskDialog.Show("Уклон (пример)", $"Обработано: {work.Count} элемент(ов).");
        return Result.Succeeded;
    }

    /// <summary>
    /// Revit-специфичная часть: вычисляет скалярные проекции и делегирует решение ядру.
    /// </summary>
    private static SlopeSide ResolveSide(SpotDimension sd, Document doc)
    {
        if (doc.GetElement(sd.OwnerViewId) is not View view)
            return SlopeSide.Right;

        XYZ viewRight = view.RightDirection;
        XYZ origin = sd.Origin;

        bool hasShoulder = false;
        double shoulderOffset = 0.0;
        try
        {
            if (sd.LeaderHasShoulder)
            {
                hasShoulder = true;
                shoulderOffset = (sd.LeaderShoulderPosition - origin).DotProduct(viewRight);
            }
        }
        catch (Autodesk.Revit.Exceptions.InvalidOperationException)
        {
            // У выноски нет плеча — останемся на запасной проекции.
        }

        double fallbackOffset = 0.0;
        BoundingBoxXYZ? bb = sd.get_BoundingBox(view);
        if (bb != null)
        {
            XYZ center = (bb.Min + bb.Max) / 2.0;
            fallbackOffset = (origin - center).DotProduct(viewRight);
        }

        return SlopeDirection.DetermineSide(hasShoulder, shoulderOffset, fallbackOffset, 1e-4);
    }
}

/// <summary>
/// Фильтр выбора: только аннотации уклона (категория «Уклоны в точке»),
/// а не любые отметки/координаты типа <see cref="SpotDimension"/>.
/// </summary>
public class SpotSlopeSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem) =>
        elem is SpotDimension &&
        elem.Category?.Id.Value == (long)BuiltInCategory.OST_SpotSlopes;

    public bool AllowReference(Reference reference, XYZ position) => true;
}
