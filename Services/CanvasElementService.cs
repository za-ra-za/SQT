using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.Constants;
using Avalonia;

namespace TacticalSketcherApp.Services;

public class CanvasElementService : ICanvasElementService
{
    private readonly Dictionary<string, bool> _layerVisibility = new();
    private readonly Dictionary<string, CanvasElement> _elementsById = new();

    public ObservableCollection<CanvasElement> Elements { get; } = new();

    public void AddElement(CanvasElement element)
    {
        if (Elements.Count >= CanvasConstants.MaxConcurrentElements)
        {
            throw new InvalidOperationException($"Достигнут лимит элементов на холсте ({CanvasConstants.MaxConcurrentElements})");
        }

        if (string.IsNullOrEmpty(element.Id))
        {
            element.Id = Guid.NewGuid().ToString();
        }

        if (_elementsById.ContainsKey(element.Id))
        {
            throw new ArgumentException($"Элемент с ID '{element.Id}' уже существует");
        }

        Elements.Add(element);
        _elementsById[element.Id] = element;
    }

    public void RemoveElement(string id)
    {
        if (_elementsById.TryGetValue(id, out var element))
        {
            Elements.Remove(element);
            _elementsById.Remove(id);
        }
    }

    public void UpdateElement(string id, CanvasElement updatedElement)
    {
        if (_elementsById.TryGetValue(id, out var existingElement))
        {
            var index = Elements.IndexOf(existingElement);
            updatedElement.Id = id; // Сохраняем оригинальный ID
            Elements[index] = updatedElement;
            _elementsById[id] = updatedElement;
        }
    }

    public CanvasElement? GetElementById(string id)
    {
        return _elementsById.TryGetValue(id, out var element) ? element : null;
    }

    public void ClearAllElements()
    {
        Elements.Clear();
        _elementsById.Clear();
    }

    public void SetLayerVisibility(string layer, bool isVisible)
    {
        _layerVisibility[layer] = isVisible;

        // Обновляем видимость элементов на этом слое
        foreach (var element in Elements.Where(e => e.Layer == layer))
        {
            element.IsVisible = isVisible;
        }
    }

    public bool GetLayerVisibility(string layer)
    {
        return _layerVisibility.TryGetValue(layer, out var isVisible) ? isVisible : true;
    }

    public void MoveElement(string id, Point newPosition)
    {
        if (_elementsById.TryGetValue(id, out var element))
        {
            element.Position = newPosition;
        }
    }

    public void ResizeElement(string id, Size newSize)
    {
        if (_elementsById.TryGetValue(id, out var element))
        {
            element.Size = newSize;
        }
    }
}
