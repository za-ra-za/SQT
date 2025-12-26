// Views/RosterView.axaml.cs
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using TacticalSketcherApp.ViewModels;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Views;

public partial class RosterView : UserControl
{
    private bool _isDragging = false;
    private Canvas? _squadsCanvas;

    public RosterView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
        _squadsCanvas = this.FindControl<Canvas>("SquadsCanvas");

        if (_squadsCanvas != null)
        {
            _squadsCanvas.PointerPressed += OnCanvasPointerPressed;
            _squadsCanvas.PointerMoved += OnCanvasPointerMoved;
            _squadsCanvas.PointerReleased += OnCanvasPointerReleased;
        }
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        Console.WriteLine($"📋 RosterView DataContext: {DataContext?.GetType().Name}");

        // DataContext остается MainViewModel, получаем RosterViewModel через свойство
        var viewModel = (DataContext as MainViewModel)?.RosterViewModel;

        if (viewModel == null)
        {
            Console.WriteLine("❌ RosterView: RosterViewModel не найден!");
        }
        else
        {
            Console.WriteLine("✅ RosterView получил RosterViewModel");
        }
    }

    private void SetupDirectEventHandlers()
    {
        // Находим кнопку добавления игрока
        var addPlayerButton = this.FindControl<Button>("AddPlayerButton");
        if (addPlayerButton != null)
        {
            addPlayerButton.Click += (s, e) => {
                Console.WriteLine("👤 AddPlayerButton нажата напрямую");
                var viewModel = (DataContext as MainViewModel)?.RosterViewModel;
                if (viewModel?.AddPlayerCommand.CanExecute(null) == true)
                {
                    viewModel.AddPlayerCommand.Execute(null);
                }
                else
                {
                    Console.WriteLine("⚠️ AddPlayerCommand недоступна для выполнения");
                }
            };
            Console.WriteLine("✅ AddPlayerButton обработчик добавлен");
        }

        // Находим кнопку добавления отряда
        var addSquadButton = this.FindControl<Button>("AddSquadButton");
        if (addSquadButton != null)
        {
            addSquadButton.Click += (s, e) => {
                Console.WriteLine("🏁 AddSquadButton нажата напрямую");
                var viewModel = (DataContext as MainViewModel)?.RosterViewModel;
                if (viewModel?.AddSquadCommand.CanExecute(null) == true)
                {
                    viewModel.AddSquadCommand.Execute(null);
                }
                else
                {
                    Console.WriteLine("⚠️ AddSquadCommand недоступна для выполнения");
                }
            };
            Console.WriteLine("✅ AddSquadButton обработчик добавлен");
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Console.WriteLine("📋 RosterView attached to visual tree");

        // Безопасная инициализация обработчиков после полной загрузки визуального дерева
        var viewModel = (DataContext as MainViewModel)?.RosterViewModel;
        if (viewModel != null)
        {
            SetupDirectEventHandlers();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        Console.WriteLine("📋 RosterView detached from visual tree");

        // Отписка от событий мыши для предотвращения утечки памяти
        if (_squadsCanvas != null)
        {
            _squadsCanvas.PointerPressed -= OnCanvasPointerPressed;
            _squadsCanvas.PointerMoved -= OnCanvasPointerMoved;
            _squadsCanvas.PointerReleased -= OnCanvasPointerReleased;
        }
    }

    private void OnCanvasPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var viewModel = (DataContext as MainViewModel)?.RosterViewModel;
        if (viewModel == null || _squadsCanvas == null) return;

        // Блокировка операций во время асинхронных процессов
        // if (viewModel.IsOperationInProgress) return; // TODO: Реализовать IsOperationInProgress

        var point = e.GetCurrentPoint(_squadsCanvas);
        if (point.Properties.IsLeftButtonPressed)
        {
            // Найти отряд под курсором с учетом масштабирования DPI
            var mousePos = point.Position;
            var scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1.0;
            var squadWidth = 180 * scaling;
            var squadHeight = 120 * scaling;

            foreach (var squad in viewModel.Squads)
            {
                var bounds = new Rect(squad.X, squad.Y, squadWidth, squadHeight);
                if (bounds.Contains(mousePos))
                {
                    viewModel.StartDrag(squad, mousePos.X / scaling, mousePos.Y / scaling);
                    _isDragging = true;
                    e.Pointer.Capture(_squadsCanvas);
                    break;
                }
            }
        }
    }

    private void OnCanvasPointerMoved(object? sender, PointerEventArgs e)
    {
        var viewModel = (DataContext as MainViewModel)?.RosterViewModel;
        if (viewModel == null || !_isDragging || _squadsCanvas == null) return;

        // Блокировка операций во время асинхронных процессов
        // if (viewModel.IsOperationInProgress) return; // TODO: Реализовать IsOperationInProgress

        var point = e.GetCurrentPoint(_squadsCanvas);
        var mousePos = point.Position;
        var scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1.0;

        // Корректировка позиции с учетом масштабирования
        viewModel.UpdateDragPosition(mousePos.X / scaling, mousePos.Y / scaling);
    }

    private void OnCanvasPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_isDragging)
        {
            var viewModel = (DataContext as MainViewModel)?.RosterViewModel;
            viewModel?.EndDrag();
            _isDragging = false;
            e.Pointer.Capture(null);
        }
    }
}
