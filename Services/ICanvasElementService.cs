using System.Collections.ObjectModel;
using TacticalSketcherApp.Models;
using Avalonia;

namespace TacticalSketcherApp.Services;

public interface ICanvasElementService
{
    ObservableCollection<CanvasElement> Elements { get; }
    void AddElement(CanvasElement element);
    void RemoveElement(string id);
    void UpdateElement(string id, CanvasElement updatedElement);
    CanvasElement? GetElementById(string id);
    void ClearAllElements();
    void SetLayerVisibility(string layer, bool isVisible);
    bool GetLayerVisibility(string layer);
    void MoveElement(string id, Point newPosition);
    void ResizeElement(string id, Size newSize);
}
