using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Services;

public class FileService : IFileService
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task SaveProjectAsync(SlideProjectState project, string filePath)
    {
        try
        {
            var json = JsonSerializer.Serialize(project, _jsonOptions);
            await File.WriteAllTextAsync(filePath, json);
        }
        catch (Exception ex)
        {
            throw new IOException($"Ошибка сохранения проекта: {ex.Message}", ex);
        }
    }

    public async Task<SlideProjectState?> LoadProjectAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                return null;

            var json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<SlideProjectState>(json);
        }
        catch (Exception ex)
        {
            throw new IOException($"Ошибка загрузки проекта: {ex.Message}", ex);
        }
    }

    public async Task SaveRosterAsync(RosterData roster, string filePath)
    {
        try
        {
            var json = JsonSerializer.Serialize(roster, _jsonOptions);
            await File.WriteAllTextAsync(filePath, json);
        }
        catch (Exception ex)
        {
            throw new IOException($"Ошибка сохранения ростера: {ex.Message}", ex);
        }
    }

    public async Task<RosterData?> LoadRosterAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                return null;

            var json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<RosterData>(json);
        }
        catch (Exception ex)
        {
            throw new IOException($"Ошибка загрузки ростера: {ex.Message}", ex);
        }
    }

    public async Task ExportToPngAsync(string outputPath, int width, int height)
    {
        // TODO: Реализовать экспорт в PNG
        // Это требует доступа к Canvas и его визуальному содержимому
        // Пока оставим как заглушку
        await Task.CompletedTask;
        throw new NotImplementedException("Экспорт в PNG пока не реализован в новом сервисе");
    }
}
