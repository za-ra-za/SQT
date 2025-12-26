using System;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace TacticalSketcherApp.Resources;

/// <summary>
/// Класс для доступа к локализованным строкам
/// </summary>
public static class Strings
{
    private static readonly ResourceManager _resourceManager =
        new ResourceManager("TacticalSketcherApp.Resources.Strings",
                          Assembly.GetExecutingAssembly());

    // UI строки
    public static string AppTitle => GetString("AppTitle");
    public static string FileMenu => GetString("FileMenu");
    public static string EditMenu => GetString("EditMenu");
    public static string ViewMenu => GetString("ViewMenu");
    public static string HelpMenu => GetString("HelpMenu");
    public static string NewProject => GetString("NewProject");
    public static string OpenProject => GetString("OpenProject");
    public static string SaveProject => GetString("SaveProject");
    public static string ExportImage => GetString("ExportImage");
    public static string Exit => GetString("Exit");

    // Инструменты
    public static string SelectionTool => GetString("SelectionTool");
    public static string LineTool => GetString("LineTool");
    public static string RectangleTool => GetString("RectangleTool");
    public static string CircleTool => GetString("CircleTool");
    public static string TextTool => GetString("TextTool");

    // Сообщения об ошибках
    public static string ErrorFileNotFound => GetString("ErrorFileNotFound");
    public static string ErrorFileSaveFailed => GetString("ErrorFileSaveFailed");
    public static string ErrorFileLoadFailed => GetString("ErrorFileLoadFailed");
    public static string ErrorValidationFailed => GetString("ErrorValidationFailed");
    public static string ErrorNetworkFailed => GetString("ErrorNetworkFailed");

    // Статус
    public static string StatusReady => GetString("StatusReady");
    public static string StatusLoading => GetString("StatusLoading");
    public static string StatusSaving => GetString("StatusSaving");

    private static string GetString(string key)
    {
        try
        {
            var value = _resourceManager.GetString(key, CultureInfo.CurrentCulture);
            return value ?? $"[{key}]"; // Возвращаем ключ в скобках, если строка не найдена
        }
        catch
        {
            return $"[{key}]"; // Возвращаем ключ в скобках при ошибке
        }
    }
}


