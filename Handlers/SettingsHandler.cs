using System;
using TacticalSketcherApp.Services;
using TacticalSketcherApp.Constants;

namespace TacticalSketcherApp.Handlers;

public class SettingsHandler
{
    private readonly ICanvasElementService _elementService;
    private bool _gridVisible = true;
    private double _currentScale = CanvasConstants.DefaultZoomLevel;

    public event Action<bool>? GridVisibilityChanged;
    public event Action<double>? ZoomChanged;

    public SettingsHandler(ICanvasElementService elementService)
    {
        _elementService = elementService ?? throw new ArgumentNullException(nameof(elementService));
    }

    public bool GridVisible
    {
        get => _gridVisible;
        set
        {
            if (_gridVisible != value)
            {
                _gridVisible = value;
                GridVisibilityChanged?.Invoke(value);
            }
        }
    }

    public double CurrentScale
    {
        get => _currentScale;
        set
        {
            var clampedValue = Math.Clamp(value, CanvasConstants.MinZoomLevel, CanvasConstants.MaxZoomLevel);
            if (Math.Abs(_currentScale - clampedValue) > 0.001)
            {
                _currentScale = clampedValue;
                ZoomChanged?.Invoke(clampedValue);
            }
        }
    }

    public void ToggleGrid()
    {
        GridVisible = !GridVisible;
    }

    public void ShowGrid()
    {
        GridVisible = true;
    }

    public void HideGrid()
    {
        GridVisible = false;
    }

    public void ResetZoom()
    {
        CurrentScale = CanvasConstants.DefaultZoomLevel;
    }

    public void ZoomIn()
    {
        CurrentScale *= 1.2;
    }

    public void ZoomOut()
    {
        CurrentScale /= 1.2;
    }

    public void SetZoomLevel(double zoomLevel)
    {
        CurrentScale = zoomLevel;
    }

    public void SetLayerVisibility(string layerName, bool isVisible)
    {
        _elementService.SetLayerVisibility(layerName, isVisible);
    }

    public bool GetLayerVisibility(string layerName)
    {
        return _elementService.GetLayerVisibility(layerName);
    }

    public void UpdateGridVisual()
    {
        // TODO: Обновить визуальное отображение сетки
        // Это зависит от UI компонентов
    }

    public void UpdateZoomDisplay()
    {
        // TODO: Обновить отображение текущего масштаба в UI
    }

    public void UpdateStatusText(string text)
    {
        // TODO: Обновить текст статуса в UI
    }

    public string GetStatusText()
    {
        return $"Масштаб: {(CurrentScale * 100):F0}%, Сетка: {(GridVisible ? "Вкл" : "Выкл")}";
    }

    public void ToggleFriendlyLayer()
    {
        SetLayerVisibility("Friendly", !GetLayerVisibility("Friendly"));
    }

    public void ToggleEnemyLayer()
    {
        SetLayerVisibility("Enemy", !GetLayerVisibility("Enemy"));
    }

    public void ToggleLinesLayer()
    {
        SetLayerVisibility("Lines", !GetLayerVisibility("Lines"));
    }

    public void ToggleMarkersLayer()
    {
        SetLayerVisibility("Markers", !GetLayerVisibility("Markers"));
    }
}

