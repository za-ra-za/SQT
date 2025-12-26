using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using TacticalSketcherApp.Constants;

namespace TacticalSketcherApp.Handlers;

public class ZoomHandler
{
    private readonly Canvas _canvas;
    private double _currentZoom = CanvasConstants.DefaultZoomLevel;
    private Point _viewOffset = new(0, 0);

    public event Action<double>? ZoomChanged;
    public event Action<Point>? ViewOffsetChanged;

    public TransformGroup CurrentTransform => _canvas.RenderTransform as TransformGroup ?? new TransformGroup();

    public ZoomHandler(Canvas canvas)
    {
        _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
    }

    public double CurrentZoom => _currentZoom;
    public Point ViewOffset => _viewOffset;

    public void HandlePointerWheel(PointerWheelEventArgs e, Point mousePosition)
    {
        var zoomFactor = e.Delta.Y > 0 ? 1.1 : 0.9;
        ApplyZoom(zoomFactor, mousePosition);
        e.Handled = true;
    }

    public void ApplyZoom(double zoomFactor, Point centerPoint)
    {
        var oldZoom = _currentZoom;
        _currentZoom *= zoomFactor;

        // Ограничение масштаба
        _currentZoom = Math.Clamp(_currentZoom, CanvasConstants.MinZoomLevel, CanvasConstants.MaxZoomLevel);

        if (Math.Abs(_currentZoom - oldZoom) > 0.001)
        {
            // Корректировка смещения для зума относительно точки
            var scaleChange = _currentZoom / oldZoom;
            _viewOffset = centerPoint + (_viewOffset - centerPoint) * scaleChange;

            UpdateCanvasTransform();
            ZoomChanged?.Invoke(_currentZoom);
            ViewOffsetChanged?.Invoke(_viewOffset);
        }
    }

    public void ResetView()
    {
        _currentZoom = CanvasConstants.DefaultZoomLevel;
        _viewOffset = new Point(0, 0);
        UpdateCanvasTransform();
        ZoomChanged?.Invoke(_currentZoom);
        ViewOffsetChanged?.Invoke(_viewOffset);
    }

    public void SetZoom(double zoomLevel)
    {
        _currentZoom = Math.Clamp(zoomLevel, CanvasConstants.MinZoomLevel, CanvasConstants.MaxZoomLevel);
        UpdateCanvasTransform();
        ZoomChanged?.Invoke(_currentZoom);
    }

    public void SetViewOffset(Point offset)
    {
        _viewOffset = offset;
        UpdateCanvasTransform();
        ViewOffsetChanged?.Invoke(_viewOffset);
    }

    public void ZoomIn()
    {
        ApplyZoom(1.2, new Point(_canvas.Bounds.Width / 2, _canvas.Bounds.Height / 2));
    }

    public void ZoomOut()
    {
        ApplyZoom(0.8, new Point(_canvas.Bounds.Width / 2, _canvas.Bounds.Height / 2));
    }

    public void HandleScrollChanged(ScrollChangedEventArgs e)
    {
        // Обработка изменений прокрутки для зума
        // TODO: Реализовать логику зума через ScrollViewer
    }

    private void UpdateCanvasTransform()
    {
        var transformGroup = new TransformGroup();
        transformGroup.Children.Add(new ScaleTransform(_currentZoom, _currentZoom));
        transformGroup.Children.Add(new TranslateTransform(_viewOffset.X, _viewOffset.Y));

        _canvas.RenderTransform = transformGroup;
        _canvas.InvalidateVisual();
    }
}
