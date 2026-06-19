using Autodesk.Revit.UI;
using System;
using System.Reflection;

namespace SlopeGostPlugin
{
    /// <summary>
    /// Точка входа плагина: регистрирует вкладку и кнопку на Ribbon.
    /// </summary>
    public class SlopeGostApp : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                // ── Создаём вкладку ──────────────────────────────────────────
                const string tabName = "АР-Инструменты";
                const string panelName = "Уклоны";

                application.CreateRibbonTab(tabName);
                RibbonPanel panel = application.CreateRibbonPanel(tabName, panelName);

                // ── Путь к текущей DLL ───────────────────────────────────────
                string assemblyPath = Assembly.GetExecutingAssembly().Location;

                // ── Создаём кнопку ───────────────────────────────────────────
                var btnData = new PushButtonData(
                    name: "SlopeGostBtn",
                    text: "∠ Уклон\nпо ГОСТ",
                    assemblyName: assemblyPath,
                    className: "SlopeGostPlugin.SlopeGostCommand")
                {
                    ToolTip = "Вставляет символ уклона \"∠\" в параметр \"Префикс\" " +
                              "всех элементов типа \"ADSK_Отношение к 1_Разрез\" " +
                              "на активном виде.",
                    LongDescription =
                        "Находит все аннотации уклона в точке " +
                        "(SpotDimension) нужного типа на активном разрезе " +
                        "и автоматически проставляет символ уклона по ГОСТ 21.1101.",
                };

                // Опционально: иконка (32×32 px BMP/PNG, встроенный ресурс)
                // btnData.LargeImage = LoadIcon("SlopeGostPlugin.Resources.icon32.png");

                panel.AddItem(btnData);

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("SlopeGostPlugin — ошибка загрузки", ex.Message);
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        // ── Вспомогательный метод для загрузки иконки из ресурсов ────────────
        // private static System.Windows.Media.ImageSource LoadIcon(string resourcePath)
        // {
        //     var stream = Assembly.GetExecutingAssembly()
        //                          .GetManifestResourceStream(resourcePath);
        //     if (stream == null) return null!;
        //     var img = new System.Windows.Media.Imaging.BitmapImage();
        //     img.BeginInit();
        //     img.StreamSource = stream;
        //     img.EndInit();
        //     return img;
        // }
    }
}
