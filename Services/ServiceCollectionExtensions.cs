using Microsoft.Extensions.DependencyInjection;
using TacticalSketcherApp.Plugins;
using TacticalSketcherApp.Handlers;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Расширения для регистрации сервисов
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Добавить все сервисы приложения
    /// </summary>
    public static IServiceCollection AddTacticalSketcherServices(this IServiceCollection services)
    {
        // Регистрируем сервисы как синглтоны (один экземпляр на приложение)
        services.AddSingleton<IProjectService, ProjectService>();
        services.AddSingleton<IExportService, ExportService>();
        services.AddSingleton<INetworkService, NetworkService>();
        services.AddSingleton<PluginManager>();

        // Новые сервисы для рефакторинга
        services.AddSingleton<ICanvasService, CanvasService>();
        services.AddSingleton<IToolService, ToolService>();
        services.AddSingleton<IFileService, FileService>();
        services.AddSingleton<IRosterService, RosterService>();
        services.AddSingleton<ICanvasElementService, CanvasElementService>();
        services.AddSingleton<HistoryService>();
        services.AddSingleton<IUndoService, UndoService>();
        services.AddSingleton<VirtualizationService>();

        // LocalizationService
        services.AddSingleton<LocalizationService>();

        // Handlers создаются вручную в коде, так как зависят от UI элементов
        // НЕ РЕГИСТРИРУЕМ handlers в DI, так как они зависят от UI элементов

        return services;
    }
}


