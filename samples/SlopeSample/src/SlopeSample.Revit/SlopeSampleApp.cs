using Autodesk.Revit.UI;
using System.Reflection;

namespace SlopeSample.Revit;

/// <summary>
/// Точка входа: регистрирует вкладку и кнопку. Создание ленты сделано идемпотентным —
/// плагин не падает, если вкладка уже создана другим аддином.
/// </summary>
public class SlopeSampleApp : IExternalApplication
{
    private const string TabName = "АР-Инструменты";
    private const string PanelName = "Уклоны";

    public Result OnStartup(UIControlledApplication application)
    {
        try
        {
            RibbonPanel panel = GetOrCreatePanel(application);

            string assemblyPath = Assembly.GetExecutingAssembly().Location;
            var button = new PushButtonData(
                name: "SlopeSampleBtn",
                text: "Уклон\nпример",
                assemblyName: assemblyPath,
                className: typeof(SlopeSampleCommand).FullName)
            {
                ToolTip = "Демонстрационный плагин: ставит символ направления уклона " +
                          "на выбранные аннотации уклона.",
            };
            panel.AddItem(button);

            return Result.Succeeded;
        }
        catch (Exception ex)
        {
            TaskDialog.Show("SlopeSample — ошибка загрузки", ex.Message);
            return Result.Failed;
        }
    }

    public Result OnShutdown(UIControlledApplication application) => Result.Succeeded;

    /// <summary>
    /// Возвращает панель на нашей вкладке, создавая вкладку только если её ещё нет.
    /// Повторное создание вкладки бросает исключение — поэтому делаем идемпотентно.
    /// </summary>
    private static RibbonPanel GetOrCreatePanel(UIControlledApplication application)
    {
        // Вкладку создаём «мягко»: если уже есть — игнорируем исключение.
        try
        {
            application.CreateRibbonTab(TabName);
        }
        catch (Autodesk.Revit.Exceptions.ArgumentException)
        {
            // Вкладка уже создана (нами ранее или другим плагином) — это нормально.
        }

        // Переиспользуем существующую панель с тем же именем, если она есть.
        foreach (RibbonPanel existing in application.GetRibbonPanels(TabName))
        {
            if (existing.Name == PanelName)
                return existing;
        }

        return application.CreateRibbonPanel(TabName, PanelName);
    }
}
