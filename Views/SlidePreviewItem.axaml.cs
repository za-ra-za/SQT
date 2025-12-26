// Views/SlidePreviewItem.axaml.cs
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Input;
using System;

namespace TacticalSketcherApp.Views;

public partial class SlidePreviewItem : UserControl
{
    public static readonly StyledProperty<string> SlideNameProperty =
        AvaloniaProperty.Register<SlidePreviewItem, string>(nameof(SlideName), "Слайд");

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<SlidePreviewItem, bool>(nameof(IsActive), false);

    public static readonly StyledProperty<Bitmap?> ThumbnailProperty =
        AvaloniaProperty.Register<SlidePreviewItem, Bitmap?>(nameof(Thumbnail));

    public string SlideName
    {
        get => GetValue(SlideNameProperty);
        set => SetValue(SlideNameProperty, value);
    }

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public Bitmap? Thumbnail
    {
        get => GetValue(ThumbnailProperty);
        set => SetValue(ThumbnailProperty, value);
    }

    public event EventHandler? Clicked;
    public event EventHandler? MenuClicked;

    public SlidePreviewItem()
    {
        InitializeComponent();

        // Setup handlers after XAML is loaded
        this.AttachedToVisualTree += (s, e) => SetupEventHandlers();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SlideNameProperty)
        {
            if (SlideNameText != null)
            SlideNameText.Text = SlideName;
        }
        else if (change.Property == IsActiveProperty)
        {
            UpdateActiveState();
        }
        else if (change.Property == ThumbnailProperty)
        {
            if (ThumbnailImage != null)
            ThumbnailImage.Source = Thumbnail;
        }
    }

    private void UpdateActiveState()
    {
        if (RootBorder == null || ActiveIndicator == null) return;

        if (IsActive)
        {
            RootBorder.Classes.Add("active");
            ActiveIndicator.IsVisible = true;
        }
        else
        {
            RootBorder.Classes.Remove("active");
            ActiveIndicator.IsVisible = false;
        }
    }

    private void InitializeComponent()
    {
        Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
    }

    private void SetupEventHandlers()
    {
        // Setup click handler
        if (RootBorder != null)
        {
            RootBorder.PointerPressed += (s, e) =>
            {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                Clicked?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
            }
        };
        }

        // Setup menu button handler
        if (MenuButton != null)
        {
        MenuButton.Click += (s, e) =>
        {
            MenuClicked?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
        };
        }
    }
}
