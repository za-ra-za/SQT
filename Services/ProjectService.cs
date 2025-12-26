using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Реализация сервиса работы с проектами с поддержкой версионирования и автосохранения
/// </summary>
public class ProjectService : IProjectService
{
    private const string AutoSaveFileName = "autosave.json";
    private const int CurrentProjectVersion = 2; // Текущая версия формата
    private readonly string _autoSavePath;

    public ProjectService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TacticalSketcherApp");
        
        if (!Directory.Exists(appDataPath))
            Directory.CreateDirectory(appDataPath);

        _autoSavePath = Path.Combine(appDataPath, AutoSaveFileName);
    }

    public async Task SaveProjectAsync(SlideProjectState project, string filePath)
    {
        if (project == null)
            throw new ArgumentNullException(nameof(project));

        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

        var wrapper = new ProjectFileWrapper
        {
            Version = CurrentProjectVersion,
            Project = project,
            SavedAt = DateTime.UtcNow
        };

        await using var stream = File.Create(filePath);
        await JsonSerializer.SerializeAsync(stream, wrapper, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }

    public async Task<SlideProjectState?> LoadProjectAsync(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        await using var stream = File.OpenRead(filePath);
        var wrapper = await JsonSerializer.DeserializeAsync<ProjectFileWrapper>(stream);

        if (wrapper == null)
            return null;

        // Поддержка миграции между версиями
        return MigrateProject(wrapper);
    }

    public async Task SaveLegacyProjectAsync(ProjectState project, string filePath)
    {
        await using var stream = File.Create(filePath);
        await JsonSerializer.SerializeAsync(stream, project, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }

    public async Task<ProjectState?> LoadLegacyProjectAsync(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        await using var stream = File.OpenRead(filePath);
        return await JsonSerializer.DeserializeAsync<ProjectState>(stream);
    }

    public int GetProjectVersion(string filePath)
    {
        try
        {
            var content = File.ReadAllText(filePath);
            var wrapper = JsonSerializer.Deserialize<ProjectFileWrapper>(content);
            return wrapper?.Version ?? 1; // Старая версия без обертки
        }
        catch
        {
            return 1;
        }
    }

    public async Task AutoSaveAsync(SlideProjectState project)
    {
        try
        {
            var wrapper = new ProjectFileWrapper
            {
                Version = CurrentProjectVersion,
                Project = project,
                SavedAt = DateTime.UtcNow,
                IsAutoSave = true
            };

            await using var stream = File.Create(_autoSavePath);
            await JsonSerializer.SerializeAsync(stream, wrapper, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }
        catch (Exception ex)
        {
            // Логируем ошибку, но не падаем
            Console.WriteLine($"Auto-save failed: {ex.Message}");
        }
    }

    public async Task<SlideProjectState?> RestoreFromAutoSaveAsync()
    {
        if (!HasAutoSave())
            return null;

        try
        {
            return await LoadProjectAsync(_autoSavePath);
        }
        catch
        {
            return null;
        }
    }

    public bool HasAutoSave()
    {
        return File.Exists(_autoSavePath);
    }

    private SlideProjectState MigrateProject(ProjectFileWrapper wrapper)
    {
        // Миграция между версиями формата
        return wrapper.Version switch
        {
            1 => MigrateFromV1(wrapper),
            2 => wrapper.Project ?? new SlideProjectState(),
            _ => wrapper.Project ?? new SlideProjectState()
        };
    }

    private SlideProjectState MigrateFromV1(ProjectFileWrapper wrapper)
    {
        // Если это старая версия, пытаемся загрузить как ProjectState
        // и конвертировать в SlideProjectState
        // В V1 обертка может содержать ProjectState напрямую
        if (wrapper.Project != null)
        {
            return wrapper.Project;
        }

        // Если это файл без обертки (старый формат), нужно загрузить как ProjectState
        // и конвертировать в SlideProjectState
        return new SlideProjectState
        {
            ProjectName = "Импортированный проект",
            Slides = new List<SlideData>
            {
                new SlideData
                {
                    Name = "Основной слайд",
                    Elements = new List<SerializableElement>()
                }
            },
            CurrentSlideIndex = 0
        };
    }

    /// <summary>
    /// Конвертировать старый формат ProjectState в новый SlideProjectState
    /// </summary>
    public SlideProjectState ConvertLegacyToNewFormat(ProjectState legacyProject)
    {
        return new SlideProjectState
        {
            ProjectName = "Конвертированный проект",
            SharedBackgroundPath = legacyProject.BackgroundPath,
            Slides = new List<SlideData>
            {
                new SlideData
                {
                    Name = "Основной слайд",
                    BackgroundImagePath = legacyProject.BackgroundPath,
                    Scale = legacyProject.Scale,
                    TranslateX = legacyProject.TranslateX,
                    TranslateY = legacyProject.TranslateY,
                    ShowGrid = false,
                    Elements = legacyProject.Elements
                }
            },
            CurrentSlideIndex = 0
        };
    }
}

/// <summary>
/// Обертка для файла проекта с метаданными
/// </summary>
internal class ProjectFileWrapper
{
    public int Version { get; set; } = 2;
    public SlideProjectState? Project { get; set; }
    public DateTime SavedAt { get; set; }
    public bool IsAutoSave { get; set; }
}

