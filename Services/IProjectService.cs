using System.Threading.Tasks;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Сервис для работы с проектами (сохранение, загрузка, версионирование)
/// </summary>
public interface IProjectService
{
    /// <summary>
    /// Сохранить проект в файл
    /// </summary>
    Task SaveProjectAsync(SlideProjectState project, string filePath);

    /// <summary>
    /// Загрузить проект из файла
    /// </summary>
    Task<SlideProjectState?> LoadProjectAsync(string filePath);

    /// <summary>
    /// Сохранить проект в формате старой версии (для совместимости)
    /// </summary>
    Task SaveLegacyProjectAsync(ProjectState project, string filePath);

    /// <summary>
    /// Загрузить проект старого формата
    /// </summary>
    Task<ProjectState?> LoadLegacyProjectAsync(string filePath);

    /// <summary>
    /// Получить версию формата проекта
    /// </summary>
    int GetProjectVersion(string filePath);

    /// <summary>
    /// Автоматическое сохранение в временный файл
    /// </summary>
    Task AutoSaveAsync(SlideProjectState project);

    /// <summary>
    /// Восстановить из автоматического сохранения
    /// </summary>
    Task<SlideProjectState?> RestoreFromAutoSaveAsync();

    /// <summary>
    /// Проверить наличие автоматического сохранения
    /// </summary>
    bool HasAutoSave();
}










