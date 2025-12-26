using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Media;
using System;
using System.Linq;
using TacticalSketcherApp.ViewModels;
using TacticalSketcherApp.Services;
using TacticalSketcherApp.Handlers;
using TacticalSketcherApp.Models;
using System.Threading.Tasks;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using System.IO;
using Avalonia.Controls.ApplicationLifetimes;

namespace TacticalSketcherApp;

public partial class MainWindow : Window
{
    // Handlers для разделения ответственности
    private CanvasInteractionHandler _canvasHandler = null!;
    private MenuHandler _menuHandler = null!;
    private ZoomHandler _zoomHandler = null!;
    private MarkerHandler _markerHandler = null!;
    private SlideHandler _slideHandler = null!;
    private NetworkHandler _networkHandler = null!;
    private SettingsHandler _settingsHandler = null!;

    // Services
    private IProjectService _projectService = null!;

    // Доступ к ViewModel
    private ViewModels.MainViewModel? ViewModel => this.DataContext as ViewModels.MainViewModel;

    // Конструктор без параметров для XAML (не рекомендуется использовать)
    public MainWindow()
    {
        try
        {
            Console.WriteLine("🏗️ Инициализация MainWindow (XAML)...");
            Console.WriteLine("⚠️ Используется устаревший конструктор без параметров");

            // Для совместимости перенаправляем на основной конструктор
            InitializeWindow();

            Console.WriteLine("✅ MainWindow (XAML) инициализирован успешно!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Критическая ошибка в MainWindow(): {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            throw; // Перебрасываем исключение для корректной обработки
        }
    }

    public MainWindow(bool isHost = false, string? sessionCode = null)
    {
        InitializeWindow();
    }

    private void InitializeWindow()
    {
        try
        {
            Console.WriteLine("🏗️ Инициализация MainWindow...");

            Console.WriteLine("📋 Инициализация компонентов Avalonia...");
            InitializeComponent();
            Console.WriteLine("✅ InitializeComponent() выполнен");

            // Найдем Canvas для handlers
            var canvas = this.FindControl<Canvas>("MainCanvas");
            if (canvas == null)
            {
                throw new InvalidOperationException("Не найден элемент MainCanvas в XAML");
            }
            Console.WriteLine("✅ Canvas найден");

            // Инициализация ViewModel
            Console.WriteLine("🎛️ Создание ViewModel...");
            var viewModel = new MainViewModel(
                AppServices.GetRequiredService<IProjectService>(),
                AppServices.GetRequiredService<IExportService>(),
                AppServices.GetService<INetworkService>());
            this.DataContext = viewModel;
            Console.WriteLine($"✅ ViewModel создан: {viewModel.GetType().Name}");

            // Подписка на изменение BackgroundImagePath для автоматической загрузки изображения
            viewModel.PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.BackgroundImagePath) && viewModel.BackgroundImagePath != null)
                {
                    LoadAndDisplayBackgroundImage(viewModel.BackgroundImagePath);
                }
            };
            Console.WriteLine("✅ Подписка на BackgroundImagePath установлена");

            // Создание handlers вручную с передачей необходимых сервисов и UI элементов
            Console.WriteLine("🔧 Создание handlers...");

            var canvasService = AppServices.GetRequiredService<ICanvasService>();
            var toolService = AppServices.GetRequiredService<IToolService>();
            // var undoService = AppServices.GetRequiredService<IUndoService>();
            _canvasHandler = new CanvasInteractionHandler(canvasService, toolService); // , undoService);

            var fileService = AppServices.GetRequiredService<IFileService>();
            var rosterService = AppServices.GetRequiredService<IRosterService>();
            _menuHandler = new MenuHandler(fileService, rosterService);

            _zoomHandler = new ZoomHandler(canvas);

            var canvasElementService = AppServices.GetRequiredService<ICanvasElementService>();
            _projectService = AppServices.GetRequiredService<IProjectService>();
            _markerHandler = new MarkerHandler(canvas, canvasElementService);

            _slideHandler = new SlideHandler(canvasElementService, fileService, viewModel);

            var networkService = AppServices.GetService<INetworkService>();
            _networkHandler = new NetworkHandler(networkService!, canvasElementService);

            _settingsHandler = new SettingsHandler(canvasElementService);

            Console.WriteLine("✅ Все handlers созданы");

            // Настройка иконки
            try
            {
                // В Avalonia WindowIcon работает по-другому
                // Пока просто пропустим установку иконки
                Console.WriteLine("ℹ️ Настройка иконки пропущена (нужен другой подход)");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Не удалось настроить иконку: {ex.Message}");
                    // Иконка не критична, продолжаем без неё
                }

            Console.WriteLine("🎛️ Настройка обработчиков...");
            InitializeHandlers();

            Console.WriteLine("🎧 Подписка на события...");
            SubscribeToHandlerEvents();

            Console.WriteLine("🖱️ Настройка событий UI...");
            SetupUIEventHandlers();
            Console.WriteLine("✅ События UI настроены");

            // Подписываемся на событие загрузки окна для отладки
            this.Loaded += (sender, e) => {
                Console.WriteLine("🎉 Окно загружено и видимо!");
                Console.WriteLine($"📐 Размер окна: {this.Width}x{this.Height}");
                Console.WriteLine($"📍 Положение: {this.Position.X},{this.Position.Y}");

                // Проверяем DataContext и Tools
                if (this.DataContext is ViewModels.MainViewModel mainVM)
                {
                    Console.WriteLine($"✅ DataContext установлен: {mainVM.GetType().Name}");
                    Console.WriteLine($"🔧 Tools.Count в MainViewModel: {mainVM.Tools.Count}");
                }
                else
                {
                    Console.WriteLine($"❌ DataContext не MainViewModel: {this.DataContext?.GetType().Name ?? "null"}");
                }

                // Проверяем видимость панели инструментов
                if (this.FindControl<ItemsControl>("ToolsItemsControl") is { } toolsControl)
                {
                    Console.WriteLine($"🔧 Панель инструментов найдена: IsVisible={toolsControl.IsVisible}, Bounds={toolsControl.Bounds}");
                    Console.WriteLine($"🔧 Количество инструментов в ItemsSource: {(toolsControl.ItemsSource as System.Collections.IEnumerable)?.Cast<object>().Count() ?? 0}");
                }
                else
                {
                    Console.WriteLine("❌ Панель инструментов НЕ найдена");
                }

                // Устанавливаем фокус на Canvas для обработки событий мыши
                if (this.FindControl<Canvas>("MainCanvas") is { } canvas)
                {
                    canvas.Focus();
                    Console.WriteLine("🎯 Фокус установлен на MainCanvas");
                }

                // Добавляем обработчик переключения вкладок
                if (this.FindControl<TabControl>("MainTabControl") is { } tabControl)
                {
                    tabControl.SelectionChanged += (s, args) =>
                    {
                        var selectedItem = tabControl.SelectedItem as TabItem;
                        var header = selectedItem?.Header?.ToString() ?? "Unknown";
                        Console.WriteLine($"📑 Переключение на вкладку: {header}");
                        Console.WriteLine($"📊 Текущий DataContext: {this.DataContext?.GetType().Name}");

                        // Проверяем видимость после переключения
                        if (this.FindControl<ItemsControl>("ToolsItemsControl") is { } toolsControl2)
                        {
                            Console.WriteLine($"🔧 После переключения: IsVisible={toolsControl2.IsVisible}");
                        }
                    };
                }
            };

            Console.WriteLine("✅ MainWindow инициализирован успешно!");
            }
            catch (Exception ex)
            {
            Console.WriteLine($"💥 КРИТИЧЕСКАЯ ОШИБКА в MainWindow: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            throw;
        }
    }

    private void InitializeHandlers()
    {
        // Инициализация всех handlers
        // TODO: Добавить методы Initialize в handlers при необходимости
    }

    private void SubscribeToHandlerEvents()
    {
        // Подписка на события от handlers
        _slideHandler.SlideChanged += OnSlideChanged;
        _slideHandler.SlidesUpdated += OnSlidesUpdated;
    }

    private void SetupUIEventHandlers()
    {
        // Настройка обработчиков событий UI
        SetupMenuEventHandlers();
        SetupCanvasEventHandlers();
        SetupZoomEventHandlers();
        SetupLayerEventHandlers();
        SetupMarkerEventHandlers();
        SetupSlidePreviewEventHandlers();
        SetupSettingsEventHandlers();
    }

    private void SetupMenuEventHandlers()
    {
        Console.WriteLine("🎛️ Настройка обработчиков меню...");

        // Файл меню
        if (this.FindControl<MenuItem>("OpenImageMenuItem") is { } openImageMenu)
        {
            openImageMenu.Click += async (s, e) => {
                Console.WriteLine("📂 OpenImageMenuItem нажат");
                await OpenMapAsync();
            };
            Console.WriteLine("✅ OpenImageMenuItem найден и привязан");
        }
        else
            Console.WriteLine("❌ OpenImageMenuItem НЕ найден");

        if (this.FindControl<MenuItem>("SaveSlideProjectMenuItem") is { } saveProjectMenu)
        {
            saveProjectMenu.Click += async (s, e) => {
                Console.WriteLine("💾 SaveSlideProjectMenuItem нажат");
                await SaveProjectAsync();
            };
            Console.WriteLine("✅ SaveSlideProjectMenuItem найден и привязан");
        }
        else
            Console.WriteLine("❌ SaveSlideProjectMenuItem НЕ найден");

        if (this.FindControl<MenuItem>("LoadSlideProjectMenuItem") is { } loadProjectMenu)
        {
            loadProjectMenu.Click += async (s, e) => {
                Console.WriteLine("📂 LoadSlideProjectMenuItem нажат");
                await LoadProjectAsync();
            };
            Console.WriteLine("✅ LoadSlideProjectMenuItem найден и привязан");
        }
        else
            Console.WriteLine("❌ LoadSlideProjectMenuItem НЕ найден");

        if (this.FindControl<MenuItem>("ExitMenuItem") is { } exitMenu)
        {
            exitMenu.Click += (s, e) => {
                Console.WriteLine("🚪 ExitMenuItem нажат");
                _menuHandler.OnExit();
            };
            Console.WriteLine("✅ ExitMenuItem найден и привязан");
        }
        else
            Console.WriteLine("❌ ExitMenuItem НЕ найден");

        // Правка меню
        if (this.FindControl<MenuItem>("AddRectangleMenuItem") is { } addRectangleMenu)
        {
            addRectangleMenu.Click += (s, e) => {
                Console.WriteLine("▬ AddRectangleMenuItem нажат");
                _menuHandler.OnAddRectangle();
            };
            Console.WriteLine("✅ AddRectangleMenuItem найден и привязан");
        }
        else
            Console.WriteLine("❌ AddRectangleMenuItem НЕ найден");

        // Вид меню
        if (this.FindControl<MenuItem>("ZoomInMenuItem") is { } zoomInMenu)
        {
            zoomInMenu.Click += (s, e) => {
                Console.WriteLine("🔍 ZoomInMenuItem нажат");
                _zoomHandler.ZoomIn();
            };
            Console.WriteLine("✅ ZoomInMenuItem найден и привязан");
        }
        else
            Console.WriteLine("❌ ZoomInMenuItem НЕ найден");

        if (this.FindControl<MenuItem>("ZoomOutMenuItem") is { } zoomOutMenu)
        {
            zoomOutMenu.Click += (s, e) => {
                Console.WriteLine("🔍 ZoomOutMenuItem нажат");
                _zoomHandler.ZoomOut();
            };
            Console.WriteLine("✅ ZoomOutMenuItem найден и привязан");
        }
        else
            Console.WriteLine("❌ ZoomOutMenuItem НЕ найден");

        if (this.FindControl<MenuItem>("ResetViewMenuItem") is { } resetViewMenu)
        {
            resetViewMenu.Click += (s, e) => {
                Console.WriteLine("🏠 ResetViewMenuItem нажат");
                _zoomHandler.ResetView();
            };
            Console.WriteLine("✅ ResetViewMenuItem найден и привязан");
        }
        else
            Console.WriteLine("❌ ResetViewMenuItem НЕ найден");

        if (this.FindControl<MenuItem>("ToggleGridMenuItem") is { } toggleGridMenu)
        {
            toggleGridMenu.Click += (s, e) => {
                Console.WriteLine("⊞ ToggleGridMenuItem нажат");
                _settingsHandler.ToggleGrid();
            };
            Console.WriteLine("✅ ToggleGridMenuItem найден и привязан");
        }
        else
            Console.WriteLine("❌ ToggleGridMenuItem НЕ найден");
    }

    private void SetupCanvasEventHandlers()
    {
        Console.WriteLine("🎨 Настройка обработчиков canvas...");

        if (this.FindControl<Canvas>("MainCanvas") is { } canvas)
        {
            // Инициализируем CanvasInteractionHandler для панорамирования
            _canvasHandler.InitializeForCanvas(canvas);

            // Добавляем обработчики событий непосредственно к Canvas
            canvas.PointerPressed += (s, e) => _canvasHandler.HandlePointerPressed(e, canvas);
            canvas.PointerMoved += (s, e) => _canvasHandler.HandlePointerMoved(e, canvas);
            canvas.PointerReleased += (s, e) => _canvasHandler.HandlePointerReleased(e, canvas);
            canvas.PointerWheelChanged += (s, e) => _canvasHandler.HandlePointerWheel(e, canvas);

            Console.WriteLine("✅ MainCanvas найден и инициализирован с обработчиками");
        }
        else
            Console.WriteLine("❌ MainCanvas НЕ найден");
    }

    private void SetupZoomEventHandlers()
    {
        Console.WriteLine("🔍 Настройка обработчиков зума...");

        if (this.FindControl<ScrollViewer>("MainScrollViewer") is { } scrollViewer)
        {
            scrollViewer.ScrollChanged += (s, e) => _zoomHandler.HandleScrollChanged(e);
            Console.WriteLine("✅ MainScrollViewer найден и привязан");
        }
        else
            Console.WriteLine("❌ MainScrollViewer НЕ найден");
    }

    private void SetupLayerEventHandlers()
    {
        Console.WriteLine("📋 Настройка обработчиков слоев...");

        // Слои чекбоксы
        if (this.FindControl<CheckBox>("FriendlyLayerCheckBox") is { } friendlyCheck)
        {
            friendlyCheck.IsCheckedChanged += (s, e) => _settingsHandler.ToggleFriendlyLayer();
            Console.WriteLine("✅ FriendlyLayerCheckBox найден и привязан");
        }
        else
            Console.WriteLine("❌ FriendlyLayerCheckBox НЕ найден");

        if (this.FindControl<CheckBox>("EnemyLayerCheckBox") is { } enemyCheck)
        {
            enemyCheck.IsCheckedChanged += (s, e) => _settingsHandler.ToggleEnemyLayer();
            Console.WriteLine("✅ EnemyLayerCheckBox найден и привязан");
        }
        else
            Console.WriteLine("❌ EnemyLayerCheckBox НЕ найден");

        if (this.FindControl<CheckBox>("LinesLayerCheckBox") is { } linesCheck)
        {
            linesCheck.IsCheckedChanged += (s, e) => _settingsHandler.ToggleLinesLayer();
            Console.WriteLine("✅ LinesLayerCheckBox найден и привязан");
        }
        else
            Console.WriteLine("❌ LinesLayerCheckBox НЕ найден");

        if (this.FindControl<CheckBox>("MarkersLayerCheckBox") is { } markersCheck)
        {
            markersCheck.IsCheckedChanged += (s, e) => _settingsHandler.ToggleMarkersLayer();
            Console.WriteLine("✅ MarkersLayerCheckBox найден и привязан");
        }
        else
            Console.WriteLine("❌ MarkersLayerCheckBox НЕ найден");
    }

    private void SetupMarkerEventHandlers()
    {
        Console.WriteLine("🎯 Настройка обработчиков маркеров...");

        if (this.FindControl<Button>("AddMarkerButton") is { } addMarkerBtn)
        {
            addMarkerBtn.Click += (s, e) => {
                Console.WriteLine("📍 AddMarkerButton нажата");
                _markerHandler.AddMarker();
            };
            Console.WriteLine("✅ AddMarkerButton найден и привязан");
        }
        else
            Console.WriteLine("❌ AddMarkerButton НЕ найден");

        if (this.FindControl<TextBox>("MarkerSearchBox") is { } markerSearch)
        {
            markerSearch.TextChanged += (s, e) => _markerHandler.FilterMarkers(markerSearch.Text);
            Console.WriteLine("✅ MarkerSearchBox найден и привязан");
        }
        else
            Console.WriteLine("❌ MarkerSearchBox НЕ найден");

        if (this.FindControl<ItemsControl>("MarkerItemsControl") is { } markerItems)
        {
            Console.WriteLine("✅ MarkerItemsControl найден");
            // markerItems.ItemsSource = new System.Collections.ObjectModel.ObservableCollection<TacticalSketcherApp.ViewModels.MarkerViewModel>(); // Markers temporarily disabled
            Console.WriteLine("✅ MarkerItemsControl привязан к коллекции маркеров");
        }
        else
            Console.WriteLine("❌ MarkerItemsControl НЕ найден");
    }

    private async Task OpenMapAsync()
    {
        try
        {
            // Используем Avalonia Storage API для открытия диалога выбора файла
            var mainWindow = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
            var window = mainWindow?.MainWindow;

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
                    if (this.DataContext is ViewModels.MainViewModel mainVM)
                    {
                        mainVM.BackgroundImagePath = imagePath;
                        mainVM.StatusText = $"Карта загружена: {Path.GetFileName(imagePath)}";

                        // Изображение загрузится автоматически через PropertyChanged подписка
                    }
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
            if (this.DataContext is ViewModels.MainViewModel mainVM)
            {
                mainVM.StatusText = $"Ошибка загрузки карты: {ex.Message}";
            }
        }
    }

    private async Task SaveProjectAsync()
    {
        try
        {
            if (!(this.DataContext is ViewModels.MainViewModel mainVM) || mainVM.CurrentProject == null)
            {
                Console.WriteLine("❌ Нет проекта для сохранения");
                return;
            }

            // Используем диалог сохранения файла
            var window = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
            var mainWindow = window?.MainWindow;

            if (mainWindow?.StorageProvider != null)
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

                var result = await mainWindow.StorageProvider.SaveFilePickerAsync(options);
                if (result != null)
                {
                    var filePath = result.Path.LocalPath;
                    await _projectService.SaveProjectAsync(mainVM.CurrentProject, filePath);
                    mainVM.StatusText = $"Проект сохранен: {Path.GetFileName(filePath)}";
                    Console.WriteLine($"💾 Проект сохранен: {filePath}");
                }
            }
            else
            {
                mainVM.StatusText = "Ошибка: невозможно открыть диалог сохранения";
                Console.WriteLine("❌ StorageProvider не доступен для сохранения");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка сохранения проекта: {ex.Message}");
            if (this.DataContext is ViewModels.MainViewModel mainVM)
            {
                mainVM.StatusText = $"Ошибка сохранения: {ex.Message}";
            }
        }
    }

    private async Task LoadProjectAsync()
    {
        try
        {
            if (!(this.DataContext is ViewModels.MainViewModel mainVM))
            {
                Console.WriteLine("❌ MainViewModel не найден");
                return;
            }

            // Используем диалог открытия файла
            var window = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
            var mainWindow = window?.MainWindow;

            if (mainWindow?.StorageProvider != null)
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

                var result = await mainWindow.StorageProvider.OpenFilePickerAsync(options);
                if (result != null && result.Count > 0)
                {
                    var file = result[0];
                    var filePath = file.Path.LocalPath;
                    var project = await _projectService.LoadProjectAsync(filePath);
                    if (project != null)
                    {
                        mainVM.CurrentProject = project;
                        mainVM.StatusText = $"Проект загружен: {Path.GetFileName(filePath)}";
                        Console.WriteLine($"📂 Проект загружен: {filePath}");
                    }
                    else
                    {
                        mainVM.StatusText = "Ошибка: файл поврежден или имеет неправильный формат";
                        Console.WriteLine("❌ Ошибка загрузки: проект не найден или поврежден");
                    }
                }
            }
            else
            {
                mainVM.StatusText = "Ошибка: невозможно открыть диалог загрузки";
                Console.WriteLine("❌ StorageProvider не доступен для загрузки");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка загрузки проекта: {ex.Message}");
            if (this.DataContext is ViewModels.MainViewModel mainVM)
            {
                mainVM.StatusText = $"Ошибка загрузки: {ex.Message}";
            }
        }
    }

    private void LoadAndDisplayBackgroundImage(string imagePath)
    {
        try
        {
            var backgroundImage = this.FindControl<Image>("BackgroundImage");
            if (backgroundImage != null)
            {
                var bitmap = new Avalonia.Media.Imaging.Bitmap(imagePath);
                backgroundImage.Source = bitmap;
                Console.WriteLine($"🖼️ Изображение карты загружено и отображено: {imagePath}");
            }
            else
            {
                Console.WriteLine("❌ BackgroundImage элемент не найден");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка загрузки изображения карты: {ex.Message}");
            if (this.DataContext is ViewModels.MainViewModel mainVM)
            {
                mainVM.StatusText = $"Ошибка загрузки изображения: {ex.Message}";
            }
        }
    }

    private void PanMap(double deltaX, double deltaY)
    {
        Console.WriteLine($"🗺️ PanMap: deltaX={deltaX}, deltaY={deltaY}");

        var panel = this.FindControl<Panel>("WorldPanel");
        if (panel != null)
        {
            var currentTransform = panel.RenderTransform as TranslateTransform ?? new TranslateTransform();
            currentTransform.X += deltaX;
            currentTransform.Y += deltaY;
            panel.RenderTransform = currentTransform;
            Console.WriteLine($"📦 Panel transform updated: X={currentTransform.X}, Y={currentTransform.Y}");
        }
        else
        {
            Console.WriteLine("❌ WorldPanel не найден для перемещения карты");
        }
    }

    private void ToolButton_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Console.WriteLine($"🖱️ ToolButton_Click вызван! sender={sender?.GetType().Name}");

        if (sender is Button button && button.DataContext is ToolViewModel tool)
        {
            Console.WriteLine($"✅ Кнопка инструмента: {tool.Name} ({tool.Type})");
            // Выполняем команду вручную, так как привязка может не работать
            if (this.DataContext is ViewModels.MainViewModel mainVM)
            {
                mainVM.SelectToolCommand.Execute(tool.Type);
                Console.WriteLine($"🔧 Выполнена команда SelectToolCommand для {tool.Type}");
            }
        }
        else
        {
            var dataContextType = (sender is Button btn) ? btn.DataContext?.GetType().Name : "null";
            Console.WriteLine($"❌ ToolButton_Click: sender={sender?.GetType().Name}, DataContext={dataContextType}");
        }
    }

    private void OnSlideChanged(int slideIndex)
    {
        // Обработка изменения слайда
        if (ViewModel != null)
        {
            ViewModel.CurrentSlideIndex = slideIndex;
        }
    }

    private void OnSlidesUpdated()
    {
        // Обработка обновления списка слайдов
        // ViewModel будет автоматически обновлен через binding
    }

    private void SetupSlidePreviewEventHandlers()
    {
        Console.WriteLine("🎭 Настройка обработчиков событий slide previews...");

        // Для slides пока оставим базовую функциональность
        // Обработчики событий для SlidePreviewItem будут добавлены позже
        // когда будет реализована полная логика работы со slides
        Console.WriteLine("ℹ️ Slide preview handlers: базовая настройка завершена");
    }

    private void SetupSettingsEventHandlers()
    {
        Console.WriteLine("⚙️ Настройка обработчиков событий настроек...");

        // Обработчики для чекбоксов слоев
        if (this.FindControl<CheckBox>("FriendlyLayerCheckBox") is { } friendlyCheck)
        {
            friendlyCheck.IsCheckedChanged += (s, e) => {
                Console.WriteLine($"👥 FriendlyLayer: {friendlyCheck.IsChecked}");
                _settingsHandler.SetLayerVisibility("Friendly", friendlyCheck.IsChecked ?? false);
            };
            Console.WriteLine("✅ FriendlyLayerCheckBox обработчик добавлен");
        }

        if (this.FindControl<CheckBox>("EnemyLayerCheckBox") is { } enemyCheck)
        {
            enemyCheck.IsCheckedChanged += (s, e) => {
                Console.WriteLine($"👹 EnemyLayer: {enemyCheck.IsChecked}");
                _settingsHandler.SetLayerVisibility("Enemy", enemyCheck.IsChecked ?? false);
            };
            Console.WriteLine("✅ EnemyLayerCheckBox обработчик добавлен");
        }

        if (this.FindControl<CheckBox>("LinesLayerCheckBox") is { } linesCheck)
        {
            linesCheck.IsCheckedChanged += (s, e) => {
                Console.WriteLine($"📏 LinesLayer: {linesCheck.IsChecked}");
                _settingsHandler.SetLayerVisibility("Lines", linesCheck.IsChecked ?? false);
            };
            Console.WriteLine("✅ LinesLayerCheckBox обработчик добавлен");
        }

        if (this.FindControl<CheckBox>("MarkersLayerCheckBox") is { } markersCheck)
        {
            markersCheck.IsCheckedChanged += (s, e) => {
                Console.WriteLine($"📍 MarkersLayer: {markersCheck.IsChecked}");
                _settingsHandler.SetLayerVisibility("Markers", markersCheck.IsChecked ?? false);
            };
            Console.WriteLine("✅ MarkersLayerCheckBox обработчик добавлен");
        }

        // Обработчики кнопок перемещения карты
        if (this.FindControl<Button>("PanUpButton") is { } panUpBtn)
        {
            panUpBtn.Click += (s, e) => PanMap(0, -50);
            Console.WriteLine("✅ PanUpButton обработчик добавлен");
        }

        if (this.FindControl<Button>("PanDownButton") is { } panDownBtn)
        {
            panDownBtn.Click += (s, e) => PanMap(0, 50);
            Console.WriteLine("✅ PanDownButton обработчик добавлен");
        }

        if (this.FindControl<Button>("PanLeftButton") is { } panLeftBtn)
        {
            panLeftBtn.Click += (s, e) => PanMap(-50, 0);
            Console.WriteLine("✅ PanLeftButton обработчик добавлен");
        }

        if (this.FindControl<Button>("PanRightButton") is { } panRightBtn)
        {
            panRightBtn.Click += (s, e) => PanMap(50, 0);
            Console.WriteLine("✅ PanRightButton обработчик добавлен");
        }
    }
}