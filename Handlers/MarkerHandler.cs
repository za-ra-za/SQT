using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.Services;
using TacticalSketcherApp.ViewModels;
using TacticalSketcherApp.Constants;

namespace TacticalSketcherApp.Handlers;

public class MarkerHandler
{
    private readonly Canvas _canvas;
    private readonly ICanvasElementService _elementService;
    private List<RecentMapEntry> _recentMaps = new();
    private string _currentMarkerSearch = "";

    // Коллекция маркеров для отображения в UI
    public ObservableCollection<MarkerViewModel> Markers { get; } = new();

    public MarkerHandler(Canvas canvas, ICanvasElementService elementService)
    {
        _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        _elementService = elementService ?? throw new ArgumentNullException(nameof(elementService));
    }

    public void SetupMarkerSearch()
    {
        // Настройка поиска маркеров
        _recentMaps = LoadRecentMaps();
    }

    public void ClearMarkerSelection()
    {
        // Очистить выделение маркеров
    }

    public void UpdateMarkerCounters()
    {
        // Обновить счетчики маркеров на карте
        var markerCount = _elementService.Elements.Count(e => e.Type == ElementType.Image && !string.IsNullOrEmpty(e.SourcePath));
        // TODO: Обновить UI с количеством маркеров
    }

    public void OnAddMarkerButtonClicked(Point position)
    {
        try
        {
            Console.WriteLine($"📍 Создание маркера в позиции: {position.X}, {position.Y}");

            // Создаем элемент маркера
            var markerElement = CreateMarkerElement(position);
            _elementService.AddElement(markerElement);

            // Создаем ViewModel для маркера
            var markerViewModel = new MarkerViewModel
            {
                Id = markerElement.Id,
                Name = markerElement.Name,
                Position = position,
                ImagePath = "placeholder.png" // TODO: Добавить реальный путь к изображению
            };

            Markers.Add(markerViewModel);
            Console.WriteLine($"✅ Маркер добавлен: {markerViewModel.Name}");

            UpdateMarkerCounters();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error adding marker: {ex.Message}");
        }
    }

    public void SearchMarkers(string searchText)
    {
        _currentMarkerSearch = searchText;
        // Фильтрация маркеров по поисковому запросу
        var filteredElements = _elementService.Elements
            .Where(e => e.Type == ElementType.Image &&
                       (string.IsNullOrEmpty(searchText) ||
                        e.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase)));

        // TODO: Обновить отображение отфильтрованных маркеров
    }

    public void SelectMarker(string markerId)
    {
        var marker = _elementService.GetElementById(markerId);
        if (marker != null)
        {
            // Выделить маркер
            marker.IsSelected = true;
        }
    }

    public void MoveSelectedMarkers(Point delta)
    {
        var selectedMarkers = _elementService.Elements
            .Where(e => e.IsSelected && e.Type == ElementType.Image);

        foreach (var marker in selectedMarkers)
        {
            var newPosition = marker.Position + delta;
            _elementService.MoveElement(marker.Id, newPosition);
        }
    }

    private CanvasElement CreateMarkerElement(Point position)
    {
        // Создать элемент маркера
        var image = new Avalonia.Controls.Image
        {
            Width = 32,
            Height = 32,
            Stretch = Avalonia.Media.Stretch.Uniform
        };

        // TODO: Загрузить изображение маркера
        // image.Source = await LoadMarkerImageAsync();

        return new CanvasElement(image, "Marker")
        {
            Type = ElementType.Image,
            Position = position
        };
    }

    private List<RecentMapEntry> LoadRecentMaps()
    {
        // Загрузить список недавних карт
        return new List<RecentMapEntry>(); // Заглушка
    }

    public void RemoveMarker(string markerId)
    {
        _elementService.RemoveElement(markerId);
        UpdateMarkerCounters();
    }

    public void UpdateMarkerPosition(string markerId, Point newPosition)
    {
        _elementService.MoveElement(markerId, newPosition);
    }

    public void AddMarker()
    {
        Console.WriteLine("📍 AddMarker вызван");
        // Добавить маркер в центр видимой области
        var centerPoint = new Point(_canvas.Bounds.Width / 2, _canvas.Bounds.Height / 2);
        Console.WriteLine($"📍 Добавление маркера в точку: {centerPoint.X}, {centerPoint.Y}");
        OnAddMarkerButtonClicked(centerPoint);
    }

    public void FilterMarkers(string? searchText)
    {
        Console.WriteLine($"🔍 FilterMarkers: поиск '{searchText}'");
        SearchMarkers(searchText ?? "");
    }
}
