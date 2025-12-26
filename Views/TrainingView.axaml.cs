// Views/TrainingView.axaml.cs
using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using TacticalSketcherApp.ViewModels;

namespace TacticalSketcherApp.Views;

public partial class TrainingView : UserControl
{

    // Ссылки на элементы управления для отписки от событий
    private Button? _addTrainingButton;
    private Button? _toggleButton;
    private Button? _sendButton;
    private Button? _searchButton;
    private TextBox? _messageTextBox;
    private Control? _miniForum;

    // Делегаты обработчиков для отписки
    private EventHandler<RoutedEventArgs>? _addTrainingButtonClickHandler;
    private EventHandler<RoutedEventArgs>? _toggleButtonClickHandler;
    private EventHandler<RoutedEventArgs>? _sendButtonClickHandler;
    private EventHandler<RoutedEventArgs>? _searchButtonClickHandler;
    private EventHandler<Avalonia.Input.KeyEventArgs>? _messageTextBoxKeyDownHandler;
    private EventHandler<Avalonia.Input.PointerPressedEventArgs>? _miniForumPressedHandler;

    public TrainingView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        Console.WriteLine($"📖 TrainingView DataContext changed: {DataContext?.GetType().Name}");

        // Проверяем доступность TrainingViewModel
        var viewModel = (DataContext as MainViewModel)?.TrainingViewModel;
        if (viewModel != null)
        {
            Console.WriteLine("✅ TrainingView получил доступ к TrainingViewModel");
            // Находим кнопки и добавляем прямые обработчики
            SetupDirectEventHandlers();
        }
        else
        {
            Console.WriteLine("❌ TrainingView: TrainingViewModel не найден!");
        }
    }

    private void SetupDirectEventHandlers()
    {
        // Очищаем старые обработчики перед добавлением новых
        ClearEventHandlers();

        // Находим кнопку добавления тренировки
        _addTrainingButton = this.FindControl<Button>("AddTrainingButton");
        if (_addTrainingButton != null)
        {
            _addTrainingButtonClickHandler = AddTrainingButton_Click;
            _addTrainingButton.Click += _addTrainingButtonClickHandler;
            Console.WriteLine("✅ AddTrainingButton обработчик добавлен");
        }

        // Находим кнопку сворачивания
        _toggleButton = this.FindControl<Button>("ToggleTrainingButton");
        if (_toggleButton != null)
        {
            _toggleButtonClickHandler = ToggleTrainingButton_Click;
            _toggleButton.Click += _toggleButtonClickHandler;
            Console.WriteLine("✅ ToggleTrainingButton обработчик добавлен");
        }

        // Находим кнопку отправки сообщения
        _sendButton = this.FindControl<Button>("SendMessageButton");
        if (_sendButton != null)
        {
            _sendButtonClickHandler = SendMessageButton_Click;
            _sendButton.Click += _sendButtonClickHandler;
            Console.WriteLine("✅ SendMessageButton обработчик добавлен");
        }

        // Находим кнопку поиска
        _searchButton = this.FindControl<Button>("SearchButton");
        if (_searchButton != null)
        {
            _searchButtonClickHandler = SearchButton_Click;
            _searchButton.Click += _searchButtonClickHandler;
            Console.WriteLine("✅ SearchButton обработчик добавлен");
        }

        // Находим текстовое поле сообщения
        _messageTextBox = this.FindControl<TextBox>("MessageTextBox");
        if (_messageTextBox != null)
        {
            _messageTextBoxKeyDownHandler = MessageTextBox_KeyDown;
            _messageTextBox.KeyDown += _messageTextBoxKeyDownHandler;
            Console.WriteLine("✅ MessageTextBox обработчик добавлен");
        }

        // Находим элемент мини-форума
        _miniForum = this.FindControl<Control>("MiniForum");
        if (_miniForum != null)
        {
            _miniForumPressedHandler = OnMiniForumPressed;
            _miniForum.PointerPressed += _miniForumPressedHandler;
            Console.WriteLine("✅ MiniForum обработчик добавлен");
        }
    }

    private void ClearEventHandlers()
    {
        // Отписываемся от старых обработчиков
        if (_addTrainingButton != null && _addTrainingButtonClickHandler != null)
        {
            _addTrainingButton.Click -= _addTrainingButtonClickHandler;
        }

        if (_toggleButton != null && _toggleButtonClickHandler != null)
        {
            _toggleButton.Click -= _toggleButtonClickHandler;
        }

        if (_sendButton != null && _sendButtonClickHandler != null)
        {
            _sendButton.Click -= _sendButtonClickHandler;
        }

        if (_searchButton != null && _searchButtonClickHandler != null)
        {
            _searchButton.Click -= _searchButtonClickHandler;
        }

        if (_messageTextBox != null && _messageTextBoxKeyDownHandler != null)
        {
            _messageTextBox.KeyDown -= _messageTextBoxKeyDownHandler;
        }

        if (_miniForum != null && _miniForumPressedHandler != null)
        {
            _miniForum.PointerPressed -= _miniForumPressedHandler;
        }

        // Сбрасываем ссылки
        _addTrainingButton = null;
        _toggleButton = null;
        _sendButton = null;
        _searchButton = null;
        _messageTextBox = null;
        _miniForum = null;

        _addTrainingButtonClickHandler = null;
        _toggleButtonClickHandler = null;
        _sendButtonClickHandler = null;
        _searchButtonClickHandler = null;
        _messageTextBoxKeyDownHandler = null;
        _miniForumPressedHandler = null;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Console.WriteLine("📖 TrainingView attached to visual tree");
    }

    private void AddTrainingButton_Click(object? sender, RoutedEventArgs e)
    {
        Console.WriteLine("📚 AddTrainingButton нажата напрямую");

        // Проверяем актуальность ViewModel
        var currentViewModel = (DataContext as MainViewModel)?.TrainingViewModel;
        if (currentViewModel == null) return;
        if (currentViewModel?.AddTrainingCommand.CanExecute(null) == true)
        {
            currentViewModel.AddTrainingCommand.Execute(null);
        }
        else
        {
            Console.WriteLine("⚠️ AddTrainingCommand недоступна для выполнения");
        }
    }

    private void ToggleTrainingButton_Click(object? sender, RoutedEventArgs e)
    {
        Console.WriteLine("📖 ToggleTrainingButton нажата напрямую");

        // Проверяем актуальность ViewModel
        var currentViewModel = (DataContext as MainViewModel)?.TrainingViewModel;
        if (currentViewModel == null) return;
        if (currentViewModel?.ToggleExpandedCommand.CanExecute(null) == true)
        {
            currentViewModel.ToggleExpandedCommand.Execute(null);
        }
        else
        {
            Console.WriteLine("⚠️ ToggleExpandedCommand недоступна для выполнения");
        }
    }

    private void SearchButton_Click(object? sender, RoutedEventArgs e)
    {
        Console.WriteLine("🔍 SearchButton нажата напрямую");

        // Проверяем актуальность ViewModel
        var currentViewModel = (DataContext as MainViewModel)?.TrainingViewModel;
        if (currentViewModel == null) return;
        if (currentViewModel != null)
        {
            // TODO: Реализовать поисковую функциональность в ViewModel
            Console.WriteLine("🔍 Поиск не реализован в ViewModel");
        }
        else
        {
            Console.WriteLine("⚠️ TrainingViewModel недоступен");
        }
    }

    private void SendMessageButton_Click(object? sender, RoutedEventArgs e)
    {
        Console.WriteLine("💬 SendMessageButton нажата напрямую");

        // Проверяем актуальность ViewModel
        var currentViewModel = (DataContext as MainViewModel)?.TrainingViewModel;
        if (currentViewModel == null) return;
        if (currentViewModel == null)
        {
            Console.WriteLine("⚠️ TrainingViewModel недоступен");
            return;
        }

        // Валидация перед отправкой
        if (string.IsNullOrWhiteSpace(currentViewModel.NewMessageText))
        {
            Console.WriteLine("⚠️ Невозможно отправить пустое сообщение");
            return;
        }

        if (currentViewModel.SendMessageCommand.CanExecute(null))
        {
            // Сохраняем черновик перед отправкой
            // ((ViewModels.TrainingViewModel)currentViewModel).SaveDraft(); // TODO: Реализовать метод

            // Выполняем команду асинхронно
            Task.Run(async () =>
            {
                try
                {
                    await Task.Run(() => currentViewModel.SendMessageCommand.Execute(null));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Ошибка при отправке сообщения: {ex.Message}");
                }
            });
        }
        else
        {
            Console.WriteLine("⚠️ SendMessageCommand недоступна для выполнения");
        }
    }

    private void MessageTextBox_KeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        // Отправка сообщения по Enter (без Shift)
        if (e.Key == Avalonia.Input.Key.Enter && !e.KeyModifiers.HasFlag(Avalonia.Input.KeyModifiers.Shift))
        {
            e.Handled = true; // Предотвращаем вставку новой строки
            SendMessageButton_Click(sender, e);
        }
        // Shift+Enter для новой строки (уже работает по умолчанию)
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        Console.WriteLine("📖 TrainingView detached from visual tree");

        // Сохраняем состояние перед отсоединением
        SaveState();

        // Отписываемся от всех событий для предотвращения утечек памяти
        ClearEventHandlers();
    }

    private void SaveState()
    {
        try
        {
            var currentViewModel = (DataContext as MainViewModel)?.TrainingViewModel;
        if (currentViewModel == null) return;
            if (currentViewModel != null)
            {
                // Сохраняем черновик сообщения
                // currentViewModel.SaveDraft(); // TODO: Раскомментировать после исправления
                Console.WriteLine("📖 Состояние TrainingView сохранено");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Ошибка при сохранении состояния: {ex.Message}");
        }
    }

    private void OnMiniForumPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        // Проверяем актуальность ViewModel
        var currentViewModel = (DataContext as MainViewModel)?.TrainingViewModel;
        if (currentViewModel == null) return;
        if (currentViewModel == null)
        {
            Console.WriteLine("TrainingView: ViewModel не инициализирован");
            return;
        }

        // Валидация состояния для предотвращения залипания
        if (!currentViewModel.IsExpanded)
        {
            // Сохраняем черновик перед разворачиванием
            // ((ViewModels.TrainingViewModel)currentViewModel).SaveDraft(); // TODO: Реализовать метод

            currentViewModel.IsExpanded = true;
            Console.WriteLine("📖 Мини-форум развернут");
        }
    }
}

