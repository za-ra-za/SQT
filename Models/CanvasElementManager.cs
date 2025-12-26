// Models/CanvasElementManager.cs
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Interactivity;
using System;
using System.IO;
using System.Text.Json;
using System.Collections.ObjectModel; // Для ObservableCollection, которая уведомляет об изменениях
using System.Collections.Generic;
using System.Linq;

namespace TacticalSketcherApp.Models;

public class CanvasElementManager
{
    private const string DebugLogPath = @"c:\Users\Zarazen\squad-tactics\TacticalSketcherApp\.cursor\debug.log";
    private static void Dbg(string hypothesisId, string location, string message, object data, string runId = "run1")
    {
        // #region agent log
        try
        {
            var line = JsonSerializer.Serialize(new
            {
                id = $"log_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Guid.NewGuid():N}",
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                sessionId = "debug-session",
                runId,
                hypothesisId,
                location,
                message,
                data
            });
            File.AppendAllText(DebugLogPath, line + Environment.NewLine);
        }
        catch { }
        // #endregion
    }
    public ObservableCollection<CanvasElement> Elements { get; private set; } = new ObservableCollection<CanvasElement>();
    private Canvas _targetCanvas;
    private CanvasElement? _dragCandidate;
    private Control? _dragCandidateControl;
    private Point _dragStartPointer;
    private Point _dragStartElementPos;
    private bool _isDragging;
    private readonly Dictionary<string, bool> _layerVisibility = new();
    private const double DragThreshold = 4.0;

    public CanvasElementManager(Canvas targetCanvas)
    {
        _targetCanvas = targetCanvas;
    }

    public void AddElement(CanvasElement element)
    {
        Elements.Add(element);
        // Добавляем визуальный элемент на Canvas
        _targetCanvas.Children.Add(element.Visual);
        // Устанавливаем Z-Index. Последний добавленный элемент будет "сверху"
        element.Visual.SetValue(Panel.ZIndexProperty, Elements.Count - 1);
        // Обновляем визуальное состояние (например, обводка при выделении)
        element.UpdateVisualState();
        EnsureLayerExists(element.Layer);
        ApplyLayerVisibility(element);
        AttachElementHandlers(element);
    }

    public void RemoveElement(CanvasElement element)
    {
        if (Elements.Remove(element))
        {
            _targetCanvas.Children.Remove(element.Visual);
        }
    }

    // Метод для поднятия элемента вверх по Z-Order
    public void BringToFront(CanvasElement element)
    {
        if (Elements.Contains(element))
        {
            int currentIndex = Elements.IndexOf(element);
            if (currentIndex < Elements.Count - 1) // Если не на вершине
            {
                Elements.Move(currentIndex, Elements.Count - 1); // Перемещаем в конец коллекции
                // Обновляем Z-Index для всех элементов
                for (int i = 0; i < Elements.Count; i++)
                {
                    Elements[i].Visual.SetValue(Panel.ZIndexProperty, i);
                }
            }
        }
    }

    // Метод для опускания элемента вниз по Z-Order
    public void SendToBack(CanvasElement element)
    {
        if (Elements.Contains(element))
        {
            int currentIndex = Elements.IndexOf(element);
            if (currentIndex > 0) // Если не на самом низу
            {
                Elements.Move(currentIndex, 0); // Перемещаем в начало коллекции
                // Обновляем Z-Index для всех элементов
                for (int i = 0; i < Elements.Count; i++)
                {
                    Elements[i].Visual.SetValue(Panel.ZIndexProperty, i);
                }
            }
        }
    }

    // Метод для выделения элемента (снятие выделения с других)
    public void SelectElement(CanvasElement element)
    {
        foreach (var el in Elements)
        {
            el.IsSelected = (el == element);
            el.UpdateVisualState();
        }
    }

    // Метод для добавления/снятия выделения с элемента (для множественного выделения)
    public void ToggleElementSelection(CanvasElement element)
    {
        element.IsSelected = !element.IsSelected;
        element.UpdateVisualState();
    }

    // Метод для выделения нескольких элементов
    public void SelectElements(IEnumerable<CanvasElement> elements)
    {
        foreach (var el in Elements)
        {
            el.IsSelected = elements.Contains(el);
            el.UpdateVisualState();
        }
    }

    // Метод для снятия выделения со всех
    public void DeselectAll()
    {
        foreach (var el in Elements)
        {
            el.IsSelected = false;
            el.UpdateVisualState();
        }
    }

    public IReadOnlyDictionary<string, bool> GetLayers() => _layerVisibility;

    public void SetLayerVisibility(string layer, bool isVisible)
    {
        if (!_layerVisibility.ContainsKey(layer))
            _layerVisibility[layer] = true;

        _layerVisibility[layer] = isVisible;
        foreach (var el in Elements.Where(e => e.Layer == layer))
        {
            el.SetVisible(isVisible);
        }
    }

    private void EnsureLayerExists(string layer)
    {
        if (!_layerVisibility.ContainsKey(layer))
        {
            _layerVisibility[layer] = true;
        }
    }

    private void ApplyLayerVisibility(CanvasElement element)
    {
        if (_layerVisibility.TryGetValue(element.Layer, out var visible))
        {
            element.SetVisible(visible);
        }
        else
        {
            element.SetVisible(true);
        }
    }

    private void AttachElementHandlers(CanvasElement element)
    {
        // handledEventsToo=true, чтобы получать события даже если Control (например TextBox) их обработал
        element.Visual.AddHandler(InputElement.PointerPressedEvent, OnElementPointerPressed, RoutingStrategies.Bubble, true);
        element.Visual.AddHandler(InputElement.PointerMovedEvent, OnElementPointerMoved, RoutingStrategies.Bubble, true);
        element.Visual.AddHandler(InputElement.PointerReleasedEvent, OnElementPointerReleased, RoutingStrategies.Bubble, true);

        if (element.Visual is TextBox textBox)
        {
            textBox.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    EndTextEdit(textBox);
                    textBox.SelectionStart = textBox.SelectionEnd = textBox.Text?.Length ?? 0;
                    e.Handled = true;
                }
                else if (e.Key == Key.Escape)
                {
                    EndTextEdit(textBox);
                    e.Handled = true;
                }
            };
            textBox.LostFocus += (_, _) => EndTextEdit(textBox);
            textBox.TextChanged += (_, _) =>
            {
                element.TextContent = textBox.Text;
            };
        }
    }

    private CanvasElement? FindElementByVisual(Control control) =>
        Elements.FirstOrDefault(e => e.Visual == control);

    private void OnElementPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control control) return;
        var element = FindElementByVisual(control);
        if (element == null) return;

        // Если текст сейчас редактируется — не перехватываем мышь (пусть работает выделение/каретка)
        if (control is TextBox editingTb && !editingTb.IsReadOnly)
            return;

        // Двойной клик по тексту — включаем режим редактирования
        if (e.ClickCount == 2 && control is TextBox tb)
        {
            BeginTextEdit(tb);
            // #region agent log
            Dbg("C", "CanvasElementManager.cs:OnElementPointerPressed", "text_edit_begin", new { clickCount = e.ClickCount, text = tb.Text });
            // #endregion
            e.Handled = true;
            return;
        }

        var props = e.GetCurrentPoint(control).Properties;
        if (props.IsLeftButtonPressed)
        {
            SelectElement(element);
            _dragCandidate = element;
            _dragCandidateControl = control;
            _dragStartPointer = e.GetPosition(_targetCanvas);
            var left = Canvas.GetLeft(control);
            var top = Canvas.GetTop(control);
            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;
            _dragStartElementPos = new Point(left, top);
            // #region agent log
            Dbg("C", "CanvasElementManager.cs:OnElementPointerPressed", "drag_candidate_set", new { type = element.Type.ToString(), p = new { x = _dragStartPointer.X, y = _dragStartPointer.Y } });
            // #endregion
            e.Handled = true;
        }
    }

    private void OnElementPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_isDragging && _dragCandidate != null)
        {
            var control = _dragCandidate.Visual;
            var current = e.GetPosition(_targetCanvas);
            var delta = current - _dragStartPointer;
            var newPos = _dragStartElementPos + delta;
            Canvas.SetLeft(control, newPos.X);
            Canvas.SetTop(control, newPos.Y);
            e.Handled = true;
            return;
        }

        if (_dragCandidate == null || _dragCandidateControl == null) return;

        // если пользователь реально потянул — начинаем drag
        var cur = e.GetPosition(_targetCanvas);
        var dx = cur.X - _dragStartPointer.X;
        var dy = cur.Y - _dragStartPointer.Y;
        if (Math.Abs(dx) >= DragThreshold || Math.Abs(dy) >= DragThreshold)
        {
            _isDragging = true;
            e.Pointer.Capture(_dragCandidateControl);
            // #region agent log
            Dbg("B", "CanvasElementManager.cs:OnElementPointerMoved", "drag_started", new { dx, dy, threshold = DragThreshold, element = _dragCandidate?.Type.ToString() });
            // #endregion
            e.Handled = true;
        }
    }

    private void OnElementPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_isDragging)
        {
            e.Pointer.Capture(null);
            _isDragging = false;
            e.Handled = true;
        }

        _dragCandidate = null;
        _dragCandidateControl = null;
    }

    private void BeginTextEdit(TextBox tb)
    {
        tb.IsReadOnly = false;
        tb.Background = new SolidColorBrush(Color.FromArgb(100, 0, 0, 0));
        tb.BorderBrush = Brushes.Yellow;
        tb.BorderThickness = new Thickness(1);
        tb.Focus();
        tb.CaretIndex = tb.Text?.Length ?? 0;
    }

    private void EndTextEdit(TextBox tb)
    {
        tb.IsReadOnly = true;
        tb.Background = Brushes.Transparent;
        tb.BorderBrush = Brushes.Transparent;
        tb.BorderThickness = new Thickness(0);
    }
}