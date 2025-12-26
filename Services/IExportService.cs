using System.Threading.Tasks;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Сервис для экспорта проектов в различные форматы
/// </summary>
public interface IExportService
{
    /// <summary>
    /// Экспортировать в PNG
    /// </summary>
    Task<bool> ExportToPngAsync(string outputPath, int width, int height, double dpi = 96);

    /// <summary>
    /// Экспортировать в JPEG
    /// </summary>
    Task<bool> ExportToJpegAsync(string outputPath, int width, int height, int quality = 90);

    /// <summary>
    /// Экспортировать в PDF
    /// </summary>
    Task<bool> ExportToPdfAsync(string outputPath);

    /// <summary>
    /// Экспортировать в SVG
    /// </summary>
    Task<bool> ExportToSvgAsync(string outputPath);

    /// <summary>
    /// Получить список поддерживаемых форматов экспорта
    /// </summary>
    string[] GetSupportedFormats();
}










