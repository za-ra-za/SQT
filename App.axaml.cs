using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using System;
using System.Linq;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using TacticalSketcherApp.Plugins;

namespace TacticalSketcherApp;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        try
        {
            Console.WriteLine("🚀 Начинаем инициализацию Tactical Sketcher...");

            // Глобальная обработка необработанных исключений
            SetupGlobalExceptionHandling();
            Console.WriteLine("✅ Глобальная обработка ошибок настроена");

            // Инициализируем DI контейнер с сервисами
            Console.WriteLine("🔧 Инициализация DI контейнера...");
            AppServices.Initialize();
            Console.WriteLine("✅ DI контейнер инициализирован");

            // Инициализируем плагины
            Console.WriteLine("🔌 Инициализация плагинов...");
            InitializePlugins();
            Console.WriteLine("✅ Плагины инициализированы");

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                Console.WriteLine("🖼️ Создание главного окна...");
                // Создаем главное окно напрямую без авторизации
                desktop.MainWindow = new MainWindow(false, null);
                Console.WriteLine("✅ Главное окно создано");

                // ПОКАЗЫВАЕМ ОКНО! Это критически важно для Avalonia
                desktop.MainWindow.Show();
                Console.WriteLine("✅ Главное окно показано");

                // Подписываемся на событие закрытия для логирования
                desktop.MainWindow.Closed += (sender, e) =>
                {
                    Console.WriteLine("👋 Приложение закрыто пользователем");
                };
            }
            else
            {
                Console.WriteLine("❌ Ошибка: ApplicationLifetime не является IClassicDesktopStyleApplicationLifetime");
            }

            Console.WriteLine("🎉 Инициализация завершена успешно!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"💥 КРИТИЧЕСКАЯ ОШИБКА ПРИ ЗАПУСКЕ: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            throw; // Перебрасываем исключение для завершения приложения
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void SetupGlobalExceptionHandling()
    {
        // Обработка исключений UI потока
        Dispatcher.UIThread.UnhandledException += (sender, e) =>
        {
            HandleGlobalException(e.Exception, "UI Thread Exception");
            e.Handled = true; // Предотвращаем падение приложения
        };

        // Обработка исключений других потоков
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
        {
            HandleGlobalException(e.ExceptionObject as Exception, "AppDomain Exception");
        };

        // Обработка исключений задач
        TaskScheduler.UnobservedTaskException += (sender, e) =>
        {
            HandleGlobalException(e.Exception, "Task Exception");
            e.SetObserved(); // Предотвращаем падение приложения
        };
    }

    private void HandleGlobalException(Exception? exception, string source)
    {
        if (exception == null) return;

        // Логирование ошибки
        var errorMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {source}: {exception.Message}\n" +
                          $"StackTrace: {exception.StackTrace}";

        try
        {
            // Попытка записать в лог файл
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error.log");
            File.AppendAllText(logPath, errorMessage + "\n\n");
        }
        catch
        {
            // Если не удалось записать в файл, выводим в консоль
            Console.WriteLine(errorMessage);
        }

        // Показываем пользователю понятное сообщение
        ShowErrorDialog(exception, source);
    }

    private void ShowErrorDialog(Exception exception, string source)
    {
        try
        {
            // Пытаемся показать диалог с ошибкой
            var message = $"Произошла неожиданная ошибка в {source.ToLower()}:\n\n" +
                         $"{exception.Message}\n\n" +
                         "Приложение продолжит работу, но некоторые функции могут быть недоступны.\n" +
                         "Рекомендуется сохранить работу и перезапустить приложение.";

            // TODO: Заменить на Avalonia MessageBox когда будет доступен
            Console.WriteLine($"ОШИБКА: {message}");
        }
        catch
        {
            // Если даже диалог не удалось показать, просто логируем
            Console.WriteLine($"Critical error in error handling: {exception.Message}");
        }
    }

    private void InitializePlugins()
    {
        try
        {
            var pluginManager = AppServices.GetRequiredService<PluginManager>();

            // Загружаем встроенные плагины
            LoadBuiltInPlugins(pluginManager);

            // Загружаем плагины из директории
            var pluginDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins");
            pluginManager.LoadPluginsFromDirectory(pluginDirectory);

            Console.WriteLine($"Загружено {pluginManager.Plugins.Count} плагинов");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка инициализации плагинов: {ex.Message}");
        }
    }

    private void LoadBuiltInPlugins(PluginManager pluginManager)
    {
        try
        {
            // Регистрируем демо-плагин ростера
            var rosterPlugin = new RosterPlugin();
            rosterPlugin.Initialize(pluginManager);

            // TODO: В будущем можно добавить другие встроенные плагины
            // var exportPlugin = new ExportPlugin();
            // exportPlugin.Initialize(pluginManager);

            Console.WriteLine("Встроенные плагины загружены");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки встроенных плагинов: {ex.Message}");
        }
    }
}