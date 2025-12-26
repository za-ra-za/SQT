using System.Threading.Tasks;

namespace TacticalSketcherApp.Plugins;

/// <summary>
/// Интерфейс для плагина формата экспорта
/// </summary>
public interface IExportFormatPlugin
{
    /// <summary>
    /// Уникальный идентификатор формата
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Название формата (например, "PNG", "PDF")
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Расширение файла (например, ".png", ".pdf")
    /// </summary>
    string Extension { get; }

    /// <summary>
    /// Описание формата
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Экспортировать в формат
    /// </summary>
    Task<bool> ExportAsync(string outputPath, ExportParameters parameters);

    /// <summary>
    /// Получить фильтр для диалога сохранения
    /// </summary>
    string GetFileFilter();
}

/// <summary>
/// Параметры экспорта
/// </summary>
public class ExportParameters
{
    public int Width { get; set; }
    public int Height { get; set; }
    public double Dpi { get; set; } = 96;
    public int Quality { get; set; } = 90;
    public object? AdditionalOptions { get; set; }
}










