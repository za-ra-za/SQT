using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using System.IO;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.Services;
using ToolType = TacticalSketcherApp.Models.ToolType;

namespace TacticalSketcherApp.ViewModels;

/// <summary>
/// Главная ViewModel для основного окна
/// </summary>
public class MainViewModel : ViewModelBase
{
    private ToolViewModel? _selectedTool;
    private double _zoomLevel = 1.0;
    private Point _viewOffset = new Point(0, 0);
    private bool _gridVisible = false;
    private string _statusText = "Готов";
    private string? _backgroundImagePath;
    private SlideProjectState? _currentProject;
    private int _currentSlideIndex;

    private readonly IProjectService _projectService;
    private readonly IExportService _exportService;
    private readonly INetworkService? _networkService;
    private readonly HistoryService _historyService;
    private readonly LocalizationService _localizationService;

    public ObservableCollection<ToolViewModel> Tools { get; }
    public ObservableCollection<SlideViewModel> Slides { get; }
    public RosterViewModel RosterViewModel { get; }
    public TrainingViewModel TrainingViewModel { get; }

    public SlideProjectState? CurrentProject
    {
        get => _currentProject;
        set => SetProperty(ref _currentProject, value);
    }

    public int CurrentSlideIndex
    {
        get => _currentSlideIndex;
        set => SetProperty(ref _currentSlideIndex, value);
    }

    // Команды
    public RelayCommand<ToolType> SelectToolCommand { get; }
    public AsyncRelayCommand OpenImageCommand { get; }
    public AsyncRelayCommand SaveProjectCommand { get; }
    public AsyncRelayCommand LoadProjectCommand { get; }
    public AsyncRelayCommand ExportPngCommand { get; }
    public RelayCommand ToggleGridCommand { get; }
    public RelayCommand ZoomInCommand { get; }
    public RelayCommand ZoomOutCommand { get; }
    public RelayCommand ResetViewCommand { get; }
    public RelayCommand UndoCommand { get; }
    public RelayCommand RedoCommand { get; }
    public AsyncRelayCommand NewProjectCommand { get; }
    public RelayCommand AddSlideCommand { get; }
    public RelayCommand AddMarkerCommand { get; }
    public RelayCommand ToggleFriendlyLayerCommand { get; }
    public RelayCommand ToggleEnemyLayerCommand { get; }
    public RelayCommand ToggleLinesLayerCommand { get; }
    public RelayCommand ToggleMarkersLayerCommand { get; }
    public RelayCommand<string> PanCommand { get; }

    public ToolViewModel? SelectedTool
    {
        get => _selectedTool;
        set
        {
            if (SetProperty(ref _selectedTool, value))
            {
                OnToolChanged();
            }
        }
    }

    public double ZoomLevel
    {
        get => _zoomLevel;
        set => SetProperty(ref _zoomLevel, Math.Max(0.1, Math.Min(5.0, value)));
    }

    public Point ViewOffset
    {
        get => _viewOffset;
        set => SetProperty(ref _viewOffset, value);
    }

    public bool GridVisible
    {
        get => _gridVisible;
        set => SetProperty(ref _gridVisible, value);
    }

    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }

    public string? BackgroundImagePath
    {
        get => _backgroundImagePath;
        set => SetProperty(ref _backgroundImagePath, value);
    }

    public double CanvasWidth
    {
        get => 2000;
        set { /* Только для чтения в данный момент */ }
    }

    public double CanvasHeight
    {
        get => 1500;
        set { /* Только для чтения в данный момент */ }
    }

    public MainViewModel() : this(
        AppServices.GetRequiredService<IProjectService>(),
        AppServices.GetRequiredService<IExportService>(),
        AppServices.GetService<INetworkService>(),
        AppServices.GetRequiredService<HistoryService>(),
        null) // LocalizationService будет получен позже или использован статический экземпляр
    {
    }

    public MainViewModel(
        IProjectService projectService,
        IExportService exportService,
        INetworkService? networkService = null,
        HistoryService? historyService = null,
        LocalizationService? localizationService = null)
    {
        Console.WriteLine("🎛️ MainViewModel конструктор вызван");

        _projectService = projectService;
        _exportService = exportService;
        _networkService = networkService;
        _historyService = historyService ?? new HistoryService(AppServices.GetRequiredService<IFileService>());
        _localizationService = localizationService ?? LocalizationService.Instance;

        // Инициализируем суб-ViewModel
        RosterViewModel = new RosterViewModel();
        TrainingViewModel = new TrainingViewModel(RosterViewModel.RosterData);

        Tools = new ObservableCollection<ToolViewModel>
        {
            new ToolViewModel(ToolType.Selection, "Выделение", "↖", "Выделение элементов"),
            new ToolViewModel(ToolType.SelectionBox, "Выделение", "◻", "Масштабное выделение"),
            new ToolViewModel(ToolType.Line, "Линия", "━", "Рисование линии"),
            new ToolViewModel(ToolType.Curve, "Кривая", "⨪", "Рисование кривой"),
            new ToolViewModel(ToolType.CurveArrow, "Кривая со стрелкой", "➤", "Кривая со стрелкой"),
            new ToolViewModel(ToolType.Rectangle, "Прямоугольник", "▬", "Рисование прямоугольника"),
            new ToolViewModel(ToolType.Ellipse, "Эллипс", "○", "Рисование эллипса"),
            new ToolViewModel(ToolType.Text, "Текст", "T", "Добавление текста"),
            new ToolViewModel(ToolType.Ping, "Ping", "●", "Ping (круг)")
        };

        Console.WriteLine($"🔧 Создано инструментов: {Tools.Count}");

        foreach (var tool in Tools)
        {
            Console.WriteLine($"  - {tool.Name}: {tool.Icon}");
        }

        Slides = new ObservableCollection<SlideViewModel>();

        // Инициализация команд
        SelectToolCommand = new RelayCommand<ToolType>(toolType =>
        {
            Console.WriteLine($"🔧 SelectToolCommand вызвана для типа: {toolType}");
            var tool = Tools.FirstOrDefault(t => t.Type == toolType);
            if (tool != null)
            {
                SelectedTool = tool;
                // Обновляем ToolService
                var toolService = AppServices.GetRequiredService<IToolService>();
                toolService.CurrentTool = toolType;
                Console.WriteLine($"✅ Выбран инструмент: {tool.Name}, ToolService обновлен");
                StatusText = $"Инструмент: {tool.Name}";
            }
            else
            {
                Console.WriteLine($"❌ Инструмент типа {toolType} не найден из {Tools.Count} инструментов");
                StatusText = $"Инструмент не найден: {toolType}";
            }
        });

        Console.WriteLine($"✅ SelectToolCommand инициализирована");

        OpenImageCommand = new AsyncRelayCommand(async () =>
        {
            Console.WriteLine("🖼️ OpenImageCommand вызвана!");
            try
            {
                // Используем Avalonia Storage API для открытия диалога выбора файла
                var mainWindow = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
                var window = mainWindow?.MainWindow;
                Console.WriteLine($"🖼️ MainWindow найдена: {window != null}");

                if (window?.StorageProvider != null)
                {
                    var options = new FilePickerOpenOptions
                    {
                        Title = "Выберите изображение карты",
                        FileTypeFilter = new[]
                        {
                            new FilePickerFileType("Изображения")
                            {
                                Patterns = new[] { "*.png", "*.jpg", "*.jpeg", "*.bmp", "*.gif" },
                                MimeTypes = new[] { "image/png", "image/jpeg", "image/bmp", "image/gif" }
                            },
                            new FilePickerFileType("Все файлы")
                            {
                                Patterns = new[] { "*" }
                            }
                        },
                        AllowMultiple = false
                    };

                    var result = await window.StorageProvider.OpenFilePickerAsync(options);
                    if (result != null && result.Count > 0)
                    {
                        var file = result[0];
                        var imagePath = file.Path.LocalPath;
                        BackgroundImagePath = imagePath;
                        StatusText = $"Карта загружена: {Path.GetFileName(imagePath)}";
                        Console.WriteLine($"🗺️ Карта загружена: {imagePath}");
                    }
                }
                else
                {
                    Console.WriteLine("❌ StorageProvider не доступен");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка загрузки карты: {ex.Message}");
                StatusText = $"Ошибка загрузки карты: {ex.Message}";
            }
        });

        ToggleGridCommand = new RelayCommand(() =>
        {
            GridVisible = !GridVisible;
            Console.WriteLine($"🔲 ToggleGridCommand: GridVisible = {GridVisible}");
        });

        ZoomInCommand = new RelayCommand(() =>
        {
            ZoomLevel *= 1.1;
            Console.WriteLine($"🔍 ZoomInCommand: ZoomLevel = {ZoomLevel}");
        });

        ZoomOutCommand = new RelayCommand(() =>
        {
            ZoomLevel /= 1.1;
            Console.WriteLine($"🔍 ZoomOutCommand: ZoomLevel = {ZoomLevel}");
        });
        ResetViewCommand = new RelayCommand(() =>
        {
            ZoomLevel = 1.0;
            ViewOffset = new Point(0, 0);
        });

        UndoCommand = new RelayCommand(() =>
        {
            var memento = _historyService.Undo();
            if (memento != null)
            {
                memento.RestoreState(memento.GetState());
                StatusText = $"Отменено: {memento.Description}";
            }
            else
            {
                StatusText = "Нечего отменять";
            }
        }, () => _historyService.CanUndo);

        RedoCommand = new RelayCommand(() =>
        {
            var memento = _historyService.Redo();
            if (memento != null)
            {
                memento.RestoreState(memento.GetState());
                StatusText = $"Повторено: {memento.Description}";
            }
            else
            {
                StatusText = "Нечего повторять";
            }
        }, () => _historyService.CanRedo);

        PanCommand = new RelayCommand<string>(direction =>
        {
            double deltaX = 0, deltaY = 0;
            switch (direction?.ToLower())
            {
                case "up":
                    deltaY = -50;
                    break;
                case "down":
                    deltaY = 50;
                    break;
                case "left":
                    deltaX = -50;
                    break;
                case "right":
                    deltaX = 50;
                    break;
            }

            if (deltaX != 0 || deltaY != 0)
            {
                // Здесь нужно получить доступ к CanvasInteractionHandler для панорамирования
                // Пока просто логируем
                StatusText = $"Перемещение: {direction}";
                Console.WriteLine($"🗺️ Пан команда: {direction} ({deltaX}, {deltaY})");
            }
        });

        NewProjectCommand = new AsyncRelayCommand(async () =>
        {
            StatusText = "Создание нового проекта...";
            await CreateNewProjectAsync();
            StatusText = "Новый проект создан";
        });

        AddSlideCommand = new RelayCommand(() => AddNewSlide());

        AddMarkerCommand = new RelayCommand(() =>
        {
            StatusText = "Функция добавления маркера пока не реализована";
            Console.WriteLine("📍 AddMarkerCommand вызвана (пока не реализована)");
        });

        ToggleFriendlyLayerCommand = new RelayCommand(() =>
        {
            // TODO: Реализовать переключение слоя дружественных объектов
            StatusText = "Слой дружественных объектов переключен";
            Console.WriteLine("👥 ToggleFriendlyLayerCommand");
        });

        ToggleEnemyLayerCommand = new RelayCommand(() =>
        {
            // TODO: Реализовать переключение слоя вражеских объектов
            StatusText = "Слой вражеских объектов переключен";
            Console.WriteLine("👹 ToggleEnemyLayerCommand");
        });

        ToggleLinesLayerCommand = new RelayCommand(() =>
        {
            // TODO: Реализовать переключение слоя линий
            StatusText = "Слой линий переключен";
            Console.WriteLine("📏 ToggleLinesLayerCommand");
        });

        ToggleMarkersLayerCommand = new RelayCommand(() =>
        {
            // TODO: Реализовать переключение слоя маркеров
            StatusText = "Слой маркеров переключен";
            Console.WriteLine("📍 ToggleMarkersLayerCommand");
        });

        SaveProjectCommand = new AsyncRelayCommand(async () =>
        {
            if (CurrentProject == null) return;

            StatusText = "Сохранение...";
            try
            {
                // Используем диалог сохранения файла
                var mainWindow = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
                var window = mainWindow?.MainWindow;

                if (window?.StorageProvider != null)
                {
                    var options = new FilePickerSaveOptions
                    {
                        Title = "Сохранить проект",
                        FileTypeChoices = new[]
                        {
                            new FilePickerFileType("Проект Tactical Sketcher")
                            {
                                Patterns = new[] { "*.json" },
                                MimeTypes = new[] { "application/json" }
                            }
                        },
                        SuggestedFileName = $"project_{DateTime.Now:yyyyMMdd_HHmmss}.json"
                    };

                    var result = await window.StorageProvider.SaveFilePickerAsync(options);
                    if (result != null)
                    {
                        var filePath = result.Path.LocalPath;
                        await _projectService.SaveProjectAsync(CurrentProject, filePath);
                        StatusText = $"Проект сохранен: {Path.GetFileName(filePath)}";
                        Console.WriteLine($"💾 Проект сохранен: {filePath}");
                    }
                }
                else
                {
                    StatusText = "Ошибка: невозможно открыть диалог сохранения";
                    Console.WriteLine("❌ StorageProvider не доступен для сохранения");
                }
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка сохранения: {ex.Message}";
                Console.WriteLine($"❌ Ошибка сохранения проекта: {ex.Message}");
            }
        });

        LoadProjectCommand = new AsyncRelayCommand(async () =>
        {
            StatusText = "Загрузка...";
            try
            {
                // Используем диалог открытия файла
                var mainWindow = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
                var window = mainWindow?.MainWindow;

                if (window?.StorageProvider != null)
                {
                    var options = new FilePickerOpenOptions
                    {
                        Title = "Загрузить проект",
                        FileTypeFilter = new[]
                        {
                            new FilePickerFileType("Проект Tactical Sketcher")
                            {
                                Patterns = new[] { "*.json" },
                                MimeTypes = new[] { "application/json" }
                            }
                        },
                        AllowMultiple = false
                    };

                    var result = await window.StorageProvider.OpenFilePickerAsync(options);
                    if (result != null && result.Count > 0)
                    {
                        var file = result[0];
                        var filePath = file.Path.LocalPath;
                        var project = await _projectService.LoadProjectAsync(filePath);
                        if (project != null)
                        {
                            CurrentProject = project;
                            UpdateSlidesFromProject();
                            StatusText = $"Проект загружен: {Path.GetFileName(filePath)}";
                            Console.WriteLine($"📂 Проект загружен: {filePath}");
                        }
                        else
                        {
                            StatusText = "Ошибка: файл поврежден или имеет неправильный формат";
                            Console.WriteLine("❌ Ошибка загрузки: проект не найден или поврежден");
                        }
                    }
                }
                else
                {
                    StatusText = "Ошибка: невозможно открыть диалог загрузки";
                    Console.WriteLine("❌ StorageProvider не доступен для загрузки");
                }
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка загрузки: {ex.Message}";
            }
        });

        ExportPngCommand = new AsyncRelayCommand(async () =>
        {
            StatusText = "Экспорт PNG...";
            try
            {
                // Здесь нужно получить путь от пользователя через диалог
                var filePath = $"export_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                var success = await _exportService.ExportToPngAsync(filePath, 1920, 1080);
                StatusText = success ? $"Экспорт завершен: {filePath}" : "Ошибка экспорта";
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка экспорта: {ex.Message}";
            }
        });

        // Выбираем первый инструмент по умолчанию
        SelectedTool = Tools.FirstOrDefault();

        // Инициализируем новый проект
        _ = CreateNewProjectAsync();
    }

    private void OnToolChanged()
    {
        foreach (var tool in Tools)
        {
            tool.IsActive = tool == SelectedTool;
        }
        StatusText = $"Инструмент: {SelectedTool?.Name ?? "Не выбран"}";
    }

    private Task CreateNewProjectAsync()
    {
        CurrentProject = new SlideProjectState
        {
            ProjectName = "Новый проект",
            Slides = new List<SlideData>
            {
                new SlideData
                {
                    Name = "Слайд 1",
                    Elements = new List<SerializableElement>()
                }
            }
        };
        CurrentSlideIndex = 0;
        UpdateSlidesFromProject();
        return Task.CompletedTask;
    }

    private void UpdateSlidesFromProject()
    {
        if (CurrentProject == null)
        {
            Slides.Clear();
            return;
        }

        Slides.Clear();
        for (int i = 0; i < CurrentProject.Slides.Count; i++)
        {
            var slideData = CurrentProject.Slides[i];
            var slideVm = new SlideViewModel(i, slideData)
            {
                IsActive = i == CurrentSlideIndex
            };
            Slides.Add(slideVm);
        }
    }

    public void SwitchToSlide(int slideIndex)
    {
        if (CurrentProject == null || slideIndex < 0 || slideIndex >= CurrentProject.Slides.Count)
            return;

        CurrentSlideIndex = slideIndex;
        UpdateSlidesFromProject();

        // Событие для уведомления UI о необходимости загрузки данных слайда
        SlideChanged?.Invoke(this, slideIndex);
    }

    public event EventHandler<int>? SlideChanged;

    public void AddNewSlide()
    {
        if (CurrentProject == null) return;

        var newSlide = new SlideData
        {
            Name = $"Слайд {CurrentProject.Slides.Count + 1}",
            Elements = new List<SerializableElement>()
        };

        CurrentProject.Slides.Add(newSlide);
        CurrentSlideIndex = CurrentProject.Slides.Count - 1;
        UpdateSlidesFromProject();
    }

    public SlideData? GetCurrentSlideData()
    {
        if (CurrentProject == null || CurrentSlideIndex < 0 || CurrentSlideIndex >= CurrentProject.Slides.Count)
            return null;

        return CurrentProject.Slides[CurrentSlideIndex];
    }
}

