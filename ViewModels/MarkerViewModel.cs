using System;
using Avalonia;

namespace TacticalSketcherApp.ViewModels;

/// <summary>
/// ViewModel для маркера
/// </summary>
public class MarkerViewModel : ViewModelBase
{
    private string _id = "";
    private string _name = "";
    private Point _position;
    private string _imagePath = "";

    public string Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public Point Position
    {
        get => _position;
        set => SetProperty(ref _position, value);
    }

    public string ImagePath
    {
        get => _imagePath;
        set => SetProperty(ref _imagePath, value);
    }
}