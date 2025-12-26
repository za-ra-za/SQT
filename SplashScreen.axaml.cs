using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using System;
using System.Threading.Tasks;

namespace TacticalSketcherApp;

public partial class SplashScreen : Window
{
    private ProgressBar? _progressBar;
    private TextBlock? _statusTextBlock;
    private TextBlock? _progressTextBlock;

    public SplashScreen()
    {
        InitializeComponent();
        InitializeControls();
        StartLoadingAsync();
    }

    private void InitializeControls()
    {
        _progressBar = this.FindControl<ProgressBar>("ProgressBar");
        _statusTextBlock = this.FindControl<TextBlock>("StatusTextBlock");
        _progressTextBlock = this.FindControl<TextBlock>("ProgressTextBlock");
    }

    private async void StartLoadingAsync()
    {
        await SimulateLoadingProcess();
        Close();
    }

    private async Task SimulateLoadingProcess()
    {
        var loadingSteps = new[]
        {
            ("Инициализация системы...", 10),
            ("Загрузка ресурсов...", 25),
            ("Подготовка интерфейса...", 50),
            ("Настройка компонентов...", 75),
            ("Завершение загрузки...", 100)
        };

        foreach (var (status, progress) in loadingSteps)
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                _statusTextBlock!.Text = status;
                _progressBar!.Value = progress;
                _progressTextBlock!.Text = $"{progress}%";
            });

            // Simulate loading time
            await Task.Delay(500);
        }

        // Additional delay for smooth transition
        await Task.Delay(300);
    }

    public static async Task ShowSplashAsync()
    {
        var splash = new SplashScreen();
        var tcs = new TaskCompletionSource<bool>();

        splash.Closed += (s, e) => tcs.SetResult(true);
        splash.Show();

        // Wait for splash to complete
        await tcs.Task;
    }
}
