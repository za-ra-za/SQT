using System;
using System.Linq;
using System.Threading.Tasks;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.Services;
using TacticalSketcherApp.ViewModels;

namespace TacticalSketcherApp.Handlers;

public class SlideHandler
{
    private readonly ICanvasElementService _elementService;
    private readonly IFileService _fileService;
    private readonly MainViewModel _viewModel;
    private int _currentSlideIndex;

    public event Action<int>? SlideChanged;
    public event Action? SlidesUpdated;

    public SlideHandler(ICanvasElementService elementService, IFileService fileService, MainViewModel viewModel)
    {
        _elementService = elementService ?? throw new ArgumentNullException(nameof(elementService));
        _fileService = fileService ?? throw new ArgumentNullException(nameof(fileService));
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }

    public int CurrentSlideIndex => _currentSlideIndex;

    public void Initialize()
    {
        _currentSlideIndex = 0;
        _viewModel.CurrentProject ??= new SlideProjectState();
        if (_viewModel.CurrentProject.Slides.Count == 0)
        {
            AddNewSlide();
        }
    }

    public void AddNewSlide()
    {
        if (_viewModel.CurrentProject == null) return;

        var currentProject = _viewModel.CurrentProject;
        var newSlide = new SlideData
        {
            Name = $"Слайд {currentProject.Slides.Count + 1}",
            CanvasElements = new System.Collections.ObjectModel.ObservableCollection<CanvasElement>(),
            ThumbnailPath = null
        };

        currentProject.Slides.Add(newSlide);
        _viewModel.Slides.Add(new SlideViewModel(currentProject.Slides.Count - 1, newSlide));

        SlidesUpdated?.Invoke();
    }

    public void SwitchToSlide(int slideIndex)
    {
        var currentProject = _viewModel.CurrentProject;
        if (currentProject == null ||
            slideIndex < 0 || slideIndex >= currentProject.Slides.Count)
            return;

        // Сохранить текущий слайд
        SaveCurrentSlide();

        // Загрузить новый слайд
        _currentSlideIndex = slideIndex;
        LoadSlide(slideIndex);

        SlideChanged?.Invoke(slideIndex);
    }

    public void SwitchToPreviousSlide()
    {
        if (_currentSlideIndex > 0)
        {
            SwitchToSlide(_currentSlideIndex - 1);
        }
    }

    public void SwitchToNextSlide()
    {
        var currentProject = _viewModel.CurrentProject;
        if (currentProject != null && _currentSlideIndex < currentProject.Slides.Count - 1)
        {
            SwitchToSlide(_currentSlideIndex + 1);
        }
    }

    public void DeleteCurrentSlide()
    {
        var currentProject = _viewModel.CurrentProject;
        if (currentProject == null || currentProject.Slides.Count <= 1)
            return; // Нельзя удалить последний слайд

        var slideToDelete = _currentSlideIndex;

        currentProject.Slides.RemoveAt(slideToDelete);
        _viewModel.Slides.RemoveAt(slideToDelete);

        // Обновить индексы в оставшихся слайдах
        for (int i = slideToDelete; i < _viewModel.Slides.Count; i++)
        {
            _viewModel.Slides[i].Index = i;
        }

        // Переключиться на предыдущий слайд или первый
        var newIndex = Math.Max(0, slideToDelete - 1);
        SwitchToSlide(newIndex);

        SlidesUpdated?.Invoke();
    }

    public void CopyCurrentSlide()
    {
        var currentProject = _viewModel.CurrentProject;
        if (currentProject == null || currentProject.Slides.Count == 0) return;

        var currentSlide = currentProject.Slides[_currentSlideIndex];
        var copiedElements = currentSlide.CanvasElements.Select(e => CloneElement(e)).ToList();

        var newSlide = new SlideData
        {
            Name = $"{currentSlide.Name} (копия)",
            CanvasElements = new System.Collections.ObjectModel.ObservableCollection<CanvasElement>(copiedElements),
            ThumbnailPath = null
        };

        currentProject.Slides.Add(newSlide);
        _viewModel.Slides.Add(new SlideViewModel(currentProject.Slides.Count - 1, newSlide));

        SlidesUpdated?.Invoke();
    }

    public void ClearCurrentSlide()
    {
        var currentProject = _viewModel.CurrentProject;
        if (currentProject == null || currentProject.Slides.Count == 0) return;

        currentProject.Slides[_currentSlideIndex].CanvasElements.Clear();
        _elementService.ClearAllElements();
    }

    public async Task SaveProjectAsync(SlideProjectState project, string filePath)
    {
        if (project == null) return;

        // Сохранить текущий слайд перед сохранением проекта
        SaveCurrentSlide();

        await _fileService.SaveProjectAsync(project, filePath);
    }

    public async Task LoadProjectAsync(string filePath)
    {
        var project = await _fileService.LoadProjectAsync(filePath);
        if (project != null)
        {
            _viewModel.CurrentProject = project;
            UpdateSlidesFromProject();
            SwitchToSlide(0);
        }
    }

    private void SaveCurrentSlide()
    {
        var currentProject = _viewModel.CurrentProject;
        if (currentProject == null || currentProject.Slides.Count == 0) return;

        currentProject.Slides[_currentSlideIndex].CanvasElements =
            new System.Collections.ObjectModel.ObservableCollection<CanvasElement>(_elementService.Elements);
    }

    private void LoadSlide(int slideIndex)
    {
        var currentProject = _viewModel.CurrentProject;
        if (currentProject == null ||
            slideIndex < 0 || slideIndex >= currentProject.Slides.Count)
            return;

        var slide = currentProject.Slides[slideIndex];

        // Очистить текущие элементы
        _elementService.ClearAllElements();

        // Загрузить элементы слайда
        foreach (var element in slide.CanvasElements)
        {
            _elementService.AddElement(CloneElement(element));
        }
    }

    private void UpdateSlidesFromProject()
    {
        if (_viewModel.CurrentProject == null) return;

        _viewModel.Slides.Clear();
        for (int i = 0; i < _viewModel.CurrentProject.Slides.Count; i++)
        {
            _viewModel.Slides.Add(new SlideViewModel(i, _viewModel.CurrentProject.Slides[i]));
        }
        SlidesUpdated?.Invoke();
    }

    private CanvasElement CloneElement(CanvasElement original)
    {
        // Глубокое клонирование элемента
        return new CanvasElement(original.Visual, original.Name)
        {
            Id = Guid.NewGuid().ToString(), // Новый ID для клона
            Type = original.Type,
            Layer = original.Layer,
            Position = original.Position,
            Size = original.Size,
            IsSelected = false,
            IsVisible = original.IsVisible
        };
    }
}
