using System;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.ViewModels;

/// <summary>
/// ViewModel для инструмента рисования
/// </summary>
public class ToolViewModel : ViewModelBase
{
    private bool _isActive;

    public ToolType Type { get; }
    public string Name { get; }
    public string Icon { get; }
    public string Description { get; }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    public ToolViewModel(ToolType type, string name, string icon, string description)
    {
        Type = type;
        Name = name;
        Icon = icon;
        Description = description;
    }
}

