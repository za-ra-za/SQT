using System;
using System.ComponentModel;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Services;

public class ToolService : IToolService, INotifyPropertyChanged
{
    private ToolType _currentTool = ToolType.Selection;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ToolType CurrentTool
    {
        get => _currentTool;
        set => SetTool(value);
    }

    public void SetTool(ToolType toolType)
    {
        if (_currentTool != toolType)
        {
            _currentTool = toolType;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentTool)));
            Console.WriteLine($"🔧 ToolService: инструмент изменен на {toolType}");
        }
    }

    public bool IsToolActive(ToolType toolType)
    {
        return _currentTool == toolType;
    }

    public void ResetToDefaultTool()
    {
        CurrentTool = ToolType.Selection;
    }
}
