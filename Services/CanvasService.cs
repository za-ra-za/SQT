using System;
using System.Linq;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.Constants;
using Avalonia;

namespace TacticalSketcherApp.Services;

public class CanvasService : ICanvasService
{
    private readonly ICanvasElementService _elementService;
    private Point _selectionStart;
    private bool _isSelecting;

    public CanvasService(ICanvasElementService elementService)
    {
        _elementService = elementService ?? throw new ArgumentNullException(nameof(elementService));
    }

    public void StartSelection(Point position)
    {
        _selectionStart = position;
        _isSelecting = true;
    }

    public void UpdateSelection(Point currentPosition)
    {
        if (!_isSelecting) return;

        // Логика обновления выделения
        var bounds = new Rect(_selectionStart, currentPosition);

        // Выделить элементы в области
        foreach (var element in _elementService.Elements)
        {
            element.IsSelected = bounds.Contains(element.Position);
        }
    }

    public void EndSelection()
    {
        _isSelecting = false;
    }

    public void AddElement(CanvasElement element, Point position)
    {
        element.Position = position;
        _elementService.AddElement(element);
    }

    public void RemoveElement(string id)
    {
        _elementService.RemoveElement(id);
    }

    public void ClearSelection()
    {
        foreach (var element in _elementService.Elements)
        {
            element.IsSelected = false;
        }
    }

    public void MoveSelectedElements(Point delta)
    {
        foreach (var element in _elementService.Elements.Where(e => e.IsSelected))
        {
            var newPosition = element.Position + delta;
            _elementService.MoveElement(element.Id, newPosition);
        }
    }

    public void UpdateElementPosition(string id, Point newPosition)
    {
        _elementService.MoveElement(id, newPosition);
    }

    public CanvasElement? GetElementAt(Point position)
    {
        // Поиск элемента под курсором (с конца списка, чтобы получить верхний элемент)
        for (int i = _elementService.Elements.Count - 1; i >= 0; i--)
        {
            var element = _elementService.Elements[i];
            if (element.ContainsPoint(position))
            {
                return element;
            }
        }
        return null;
    }

    public void UpdateCanvasVisuals()
    {
        // Обновление визуального состояния холста
        // Этот метод может быть использован для инвалидации Canvas
    }
}
