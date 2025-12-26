using System;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.ViewModels;

/// <summary>
/// ViewModel для слайда
/// </summary>
public class SlideViewModel : ViewModelBase
{
    private string _name;
    private bool _isActive;
    private string? _thumbnailPath;

    public int Index { get; set; }
    public SlideData Data { get; }

    public string Name
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value))
            {
                Data.Name = value;
            }
        }
    }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    public string? ThumbnailPath
    {
        get => _thumbnailPath;
        set => SetProperty(ref _thumbnailPath, value);
    }

    public string? Thumbnail => ThumbnailPath;

    public SlideViewModel(int index, SlideData data)
    {
        Index = index;
        Data = data;
        _name = data.Name;
    }
}




