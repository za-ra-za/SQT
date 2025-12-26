using System;
using TacticalSketcherApp.Models;
using Avalonia;

namespace TacticalSketcherApp.Services;

public interface ICanvasService
{
    void StartSelection(Point position);
    void UpdateSelection(Point currentPosition);
    void EndSelection();
    void AddElement(CanvasElement element, Point position);
    void RemoveElement(string id);
    void ClearSelection();
    void MoveSelectedElements(Point delta);
    void UpdateElementPosition(string id, Point newPosition);
    CanvasElement? GetElementAt(Point position);
    void UpdateCanvasVisuals();
}
