using System;
using Microsoft.Extensions.DependencyInjection;
using TacticalSketcherApp.Services;
using TacticalSketcherApp.ViewModels;

namespace TacticalSketcherApp;

/// <summary>
/// Глобальный контейнер сервисов приложения
/// </summary>
public static class AppServices
{
    private static IServiceProvider? _serviceProvider;

    /// <summary>
    /// Инициализация сервисов
    /// </summary>
    public static void Initialize()
    {
        var services = new ServiceCollection();
        services.AddTacticalSketcherServices();

        // Регистрируем ViewModels как transient (новый экземпляр при каждом запросе)
        services.AddTransient<MainViewModel>();

        _serviceProvider = services.BuildServiceProvider();
    }

    /// <summary>
    /// Получить сервис
    /// </summary>
    public static T? GetService<T>() where T : class
    {
        return _serviceProvider?.GetService<T>();
    }

    /// <summary>
    /// Получить обязательный сервис (выбросит исключение, если не найден)
    /// </summary>
    public static T GetRequiredService<T>() where T : class
    {
        if (_serviceProvider == null)
            throw new InvalidOperationException("ServiceProvider not initialized. Call Initialize() first.");

        return _serviceProvider.GetRequiredService<T>();
    }
}

