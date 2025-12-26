using System;
using System.Threading.Tasks;
using TacticalSketcherApp.Services;

namespace TacticalSketcherApp.Handlers;

public class MenuHandler
{
    private readonly IFileService _fileService;
    private readonly IRosterService _rosterService;

    public MenuHandler(IFileService fileService, IRosterService rosterService)
    {
        _fileService = fileService ?? throw new ArgumentNullException(nameof(fileService));
        _rosterService = rosterService ?? throw new ArgumentNullException(nameof(rosterService));
    }

    public Task OnSaveProjectAsync(string? filePath)
    {
        // TODO: Получить текущий проект из ViewModel
        // await _fileService.SaveProjectAsync(currentProject, filePath);
        return Task.CompletedTask;
    }

    public Task OnLoadProjectAsync(string? filePath)
    {
        // TODO: Загрузить проект и обновить ViewModel
        // var project = await _fileService.LoadProjectAsync(filePath);
        return Task.CompletedTask;
    }

    public async Task OnSaveRosterAsync(string filePath)
    {
        try
        {
            var roster = _rosterService.GetCurrentRoster();
            await _fileService.SaveRosterAsync(roster, filePath);
        }
        catch (Exception ex)
        {
            // TODO: Показать пользователю сообщение об ошибке
            Console.WriteLine($"Error saving roster: {ex.Message}");
        }
    }

    public async Task OnLoadRosterAsync(string filePath)
    {
        try
        {
            var roster = await _fileService.LoadRosterAsync(filePath);
            if (roster != null)
            {
                // TODO: Обновить ViewModel данными ростера
            }
        }
        catch (Exception ex)
        {
            // TODO: Показать пользователю сообщение об ошибке
            Console.WriteLine($"Error loading roster: {ex.Message}");
        }
    }

    public async Task OnExportPngAsync(string outputPath, int width = 1920, int height = 1080)
    {
        try
        {
            await _fileService.ExportToPngAsync(outputPath, width, height);
        }
        catch (Exception ex)
        {
            // TODO: Показать пользователю сообщение об ошибке
            Console.WriteLine($"Error exporting PNG: {ex.Message}");
        }
    }

    public void OnOpenImage()
    {
        try
        {
            // TODO: Открыть диалог выбора файла и загрузить изображение
            Console.WriteLine("Opening image dialog...");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error opening image: {ex.Message}");
        }
    }

    public void OnExit()
    {
        // TODO: Сохранить изменения и закрыть приложение
        Environment.Exit(0);
    }

    public void OnAddRectangle()
    {
        // TODO: Установить текущий инструмент на Rectangle
        Console.WriteLine("Rectangle tool selected");
    }
}
