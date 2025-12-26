using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using TacticalSketcherApp.Services;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.Constants;
using TacticalSketcherApp.ViewModels;

namespace TacticalSketcherApp.Handlers;

public class CanvasInteractionHandler
{
    private readonly ICanvasService _canvasService;
    private readonly IToolService _toolService;

    // Состояние взаимодействия
    private Point _lastPointerPosition;
    private bool _isPanning;

    // Панорамирование и масштабирование через трансформацию
    private TransformGroup _transformGroup = new TransformGroup();
    private TranslateTransform _panTransform = new TranslateTransform();
    private ScaleTransform _scaleTransform = new ScaleTransform { ScaleX = 1.0, ScaleY = 1.0 };

    public CanvasInteractionHandler(ICanvasService canvasService, IToolService toolService)
    {
        _canvasService = canvasService ?? throw new ArgumentNullException(nameof(canvasService));
        _toolService = toolService ?? throw new ArgumentNullException(nameof(toolService));
    }

    /// <summary>
    /// Инициализирует обработчик для конкретного канваса
    /// </summary>
    public void InitializeForCanvas(Canvas canvas)
    {
        // Создаем группу трансформаций
        _transformGroup.Children.Clear();
        _transformGroup.Children.Add(_scaleTransform);
        _transformGroup.Children.Add(_panTransform);

        // Применяем группу трансформаций непосредственно к Canvas
        canvas.RenderTransform = _transformGroup;
        Console.WriteLine("🎯 CanvasInteractionHandler инициализирован для панорамирования и масштабирования");
    }

    public bool HandlePointerPressedTransformed(PointerPressedEventArgs e, Canvas canvas, Point position)
    {
        _lastPointerPosition = position;

        var pointer = e.GetCurrentPoint(canvas);
        bool isLeftButton = pointer.Properties.IsLeftButtonPressed;
        bool isMiddleButton = pointer.Properties.IsMiddleButtonPressed;
        bool isControlPressed = (e.KeyModifiers & KeyModifiers.Control) != 0;

        Console.WriteLine($"🖱️ HandlePointerPressed: pos={position}, Left={isLeftButton}, Middle={isMiddleButton}, Ctrl={isControlPressed}");

        // Проверка на перемещение карты (пан) - средняя кнопка или Ctrl+левая
        if (isMiddleButton || (isLeftButton && isControlPressed))
        {
            _isPanning = true;
            canvas.Cursor = new Cursor(StandardCursorType.Hand);
            Console.WriteLine("🎯 Начинаем панорамирование карты");
            return true; // e.Handled = true
        }

        // Для других инструментов просто логируем
        Console.WriteLine($"🎨 Инструмент: {_toolService.CurrentTool} at {position}");
        return false;
    }

    public void HandlePointerPressed(PointerPressedEventArgs e, Canvas canvas)
    {
        var position = e.GetPosition(canvas);
        var handled = HandlePointerPressedTransformed(e, canvas, position);
        e.Handled = handled;
    }

    public void HandlePointerMovedTransformed(PointerEventArgs e, Canvas canvas, Point position)
    {
        var delta = position - _lastPointerPosition;

        if (_isPanning)
        {
            // Перемещение карты через трансформацию
            _panTransform.X += delta.X / _scaleTransform.ScaleX;
            _panTransform.Y += delta.Y / _scaleTransform.ScaleY;

            // Применяем ограничения панорамирования
            ApplyPanConstraints(canvas);

            Console.WriteLine($"🎯 Панорамирование: delta={delta}, pan=({_panTransform.X:F1}, {_panTransform.Y:F1}), scale={_scaleTransform.ScaleX:F2}");
        }

        _lastPointerPosition = position;
    }

    public void HandlePointerMoved(PointerEventArgs e, Canvas canvas)
    {
        var position = e.GetPosition(canvas);
        HandlePointerMovedTransformed(e, canvas, position);
    }

    private void ApplyPanConstraints(Canvas canvas)
    {
        // Получаем размеры содержимого (размеры Canvas)
        var contentWidth = canvas.Width;
        var contentHeight = canvas.Height;

        // Размеры видимой области (родительского контейнера)
        var container = canvas.Parent as Panel;
        var viewportWidth = container?.Bounds.Width ?? canvas.Bounds.Width;
        var viewportHeight = container?.Bounds.Height ?? canvas.Bounds.Height;

        // Ограничение по X - предотвращаем уход карты за пределы видимости
        // При масштабировании карта может быть больше viewport, поэтому ограничиваем перемещение
        var scaledContentWidth = contentWidth * _scaleTransform.ScaleX;
        var scaledContentHeight = contentHeight * _scaleTransform.ScaleY;

        if (_panTransform.X > 0) _panTransform.X = 0;
        var minX = viewportWidth - scaledContentWidth;
        if (scaledContentWidth > viewportWidth && _panTransform.X < minX) _panTransform.X = minX;

        // Ограничение по Y
        if (_panTransform.Y > 0) _panTransform.Y = 0;
        var minY = viewportHeight - scaledContentHeight;
        if (scaledContentHeight > viewportHeight && _panTransform.Y < minY) _panTransform.Y = minY;
    }

    public void HandlePointerReleased(PointerReleasedEventArgs e, Canvas canvas)
    {
        if (_isPanning)
        {
            _isPanning = false;
            canvas.Cursor = new Cursor(StandardCursorType.Arrow);
            Console.WriteLine("🎯 Завершено панорамирование карты");
        }
    }

    public void HandlePointerWheel(PointerWheelEventArgs e, Canvas canvas)
    {
        // Обработка масштабирования через колесо мыши
        var zoomFactor = e.Delta.Y > 0 ? 1.1 : 0.9;
        var currentScale = _scaleTransform.ScaleX;
        var newScale = Math.Max(0.1, Math.Min(5.0, currentScale * zoomFactor));

        _scaleTransform.ScaleX = newScale;
        _scaleTransform.ScaleY = newScale;

        Console.WriteLine($"🔍 Zoom: {currentScale:F2} -> {newScale:F2}");
        e.Handled = true;
    }
}
