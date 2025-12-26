// Models/SlidePreviewData.cs
using Avalonia.Media.Imaging;
using System.ComponentModel;

namespace TacticalSketcherApp.Models;

public class SlidePreviewData : INotifyPropertyChanged
{
    private string _name = "Слайд";
    private bool _isActive;
    private Bitmap? _thumbnail;
    private int _slideIndex;

    public string Name
    {
        get => _name;
        set
        {
            if (_name != value)
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
    }

    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive != value)
            {
                _isActive = value;
                OnPropertyChanged(nameof(IsActive));
            }
        }
    }

    public Bitmap? Thumbnail
    {
        get => _thumbnail;
        set
        {
            if (_thumbnail != value)
            {
                _thumbnail = value;
                OnPropertyChanged(nameof(Thumbnail));
            }
        }
    }

    public int SlideIndex
    {
        get => _slideIndex;
        set
        {
            if (_slideIndex != value)
            {
                _slideIndex = value;
                OnPropertyChanged(nameof(SlideIndex));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

