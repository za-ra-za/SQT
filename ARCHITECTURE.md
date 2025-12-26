# Архитектура Tactical Sketcher App

## III. Архитектурные улучшения

### Структура проекта

```
TacticalSketcherApp/
├── Models/              # Модели данных
│   ├── CanvasElement.cs
│   ├── CanvasElementManager.cs
│   ├── ProjectState.cs
│   ├── ToolType.cs      # Общий enum для типов инструментов
│   └── ...
├── ViewModels/          # ViewModels для MVVM архитектуры
│   ├── ViewModelBase.cs      # Базовый класс с INotifyPropertyChanged
│   ├── RelayCommand.cs       # Команды для привязки
│   ├── AsyncRelayCommand.cs  # Асинхронные команды
│   ├── MainViewModel.cs      # Главная ViewModel
│   ├── ToolViewModel.cs      # ViewModel для инструментов
│   └── SlideViewModel.cs     # ViewModel для слайдов
├── Services/            # Сервисы бизнес-логики
│   ├── IProjectService.cs    # Интерфейс работы с проектами
│   ├── ProjectService.cs     # Реализация с версионированием и автосохранением
│   ├── IExportService.cs     # Интерфейс экспорта
│   ├── ExportService.cs      # Реализация экспорта
│   ├── INetworkService.cs    # Интерфейс сетевого взаимодействия
│   └── NetworkService.cs     # Реализация сетевого сервиса
├── Plugins/             # Система плагинов
│   ├── IPlugin.cs            # Базовый интерфейс плагина
│   ├── IToolPlugin.cs        # Интерфейс плагина инструмента
│   ├── IExportFormatPlugin.cs # Интерфейс плагина формата экспорта
│   ├── ITemplatePlugin.cs    # Интерфейс плагина шаблона
│   └── PluginManager.cs      # Менеджер загрузки плагинов
└── Views/               # Представления (XAML)
    └── ...
```

## III.1. Реализация MVVM

### Базовые классы

#### ViewModelBase
Базовый класс для всех ViewModels с поддержкой `INotifyPropertyChanged`:
- Метод `SetProperty<T>()` для автоматического обновления свойств
- Метод `OnPropertyChanged()` для уведомления об изменениях

#### RelayCommand и AsyncRelayCommand
Реализация паттерна Command для привязки команд в XAML:
- `RelayCommand` - синхронная команда
- `AsyncRelayCommand` - асинхронная команда с поддержкой состояния выполнения

### ViewModels

#### MainViewModel
Главная ViewModel содержит:
- Коллекцию инструментов (`Tools`)
- Коллекцию слайдов (`Slides`)
- Команды для работы с проектом (сохранение, загрузка, экспорт)
- Состояние интерфейса (зум, сетка, статус)

#### ToolViewModel
ViewModel для инструмента рисования:
- Тип инструмента
- Состояние активности
- Иконка и описание

#### SlideViewModel
ViewModel для слайда:
- Данные слайда
- Индекс и активность
- Путь к превью

## III.2. Система плагинов

### Архитектура плагинов

#### IPlugin
Базовый интерфейс для всех плагинов:
- Уникальный идентификатор
- Название и версия
- Методы инициализации и выгрузки

#### IToolPlugin
Интерфейс для плагинов инструментов рисования:
- Обработка событий мыши
- Создание элементов Canvas

#### IExportFormatPlugin
Интерфейс для плагинов форматов экспорта:
- Экспорт в различные форматы (PNG, PDF, SVG и т.д.)
- Параметры экспорта

#### ITemplatePlugin
Интерфейс для плагинов шаблонов:
- Создание проектов из шаблонов
- Категории и превью

#### PluginManager
Менеджер для загрузки и управления плагинами:
- Загрузка плагинов из DLL
- Регистрация инструментов, форматов и шаблонов
- Управление жизненным циклом плагинов

### Использование плагинов

```csharp
var pluginManager = new PluginManager();
pluginManager.LoadPluginsFromDirectory("./Plugins");

// Доступ к загруженным инструментам
foreach (var tool in pluginManager.Tools)
{
    // Добавить инструмент в UI
}

// Доступ к форматам экспорта
foreach (var format in pluginManager.ExportFormats)
{
    // Добавить в меню экспорта
}
```

## III.3. Слой сохранения/загрузки

### Версионирование формата проекта

Проекты сохраняются в обертке `ProjectFileWrapper`:
```json
{
  "Version": 2,
  "Project": { ... },
  "SavedAt": "2025-12-20T...",
  "IsAutoSave": false
}
```

Поддержка миграции между версиями:
- Версия 1: Старый формат `ProjectState` (без обертки)
- Версия 2: Новый формат `SlideProjectState` с поддержкой слайдов (с оберткой)

Метод `ConvertLegacyToNewFormat()` позволяет конвертировать старый формат в новый для обратной совместимости.

### Автоматическое сохранение

`ProjectService` автоматически сохраняет проект в:
- Windows: `%LOCALAPPDATA%\TacticalSketcherApp\autosave.json`

При следующем запуске приложение может предложить восстановить проект из автосохранения.

### Использование сервисов

```csharp
// Создание сервисов
var projectService = new ProjectService();
var exportService = new ExportService();
var networkService = new NetworkService();

// Создание ViewModel с внедрением зависимостей
var mainViewModel = new MainViewModel(projectService, exportService, networkService);
```

## III.4. Dependency Injection

Для управления зависимостями используется `Microsoft.Extensions.DependencyInjection`.

### Инициализация сервисов

Сервисы регистрируются в `App.axaml.cs` через `AppServices.Initialize()`:

```csharp
public override void OnFrameworkInitializationCompleted()
{
    // Инициализируем DI контейнер с сервисами
    AppServices.Initialize();
    // ...
}
```

### Регистрация сервисов

Сервисы регистрируются через `ServiceCollectionExtensions.AddTacticalSketcherServices()`:

- `IProjectService` → `ProjectService` (Singleton)
- `IExportService` → `ExportService` (Singleton)
- `INetworkService` → `NetworkService` (Singleton)
- `PluginManager` (Singleton)
- `MainViewModel` (Transient)

### Использование сервисов

```csharp
// Получение сервиса
var projectService = AppServices.GetRequiredService<IProjectService>();

// Получение ViewModel с автоматическим разрешением зависимостей
var mainViewModel = AppServices.GetRequiredService<MainViewModel>();
```

## Следующие шаги

Для полного перехода на MVVM:
1. ✅ Добавлен DI контейнер (Microsoft.Extensions.DependencyInjection)
2. Привязать MainWindow к MainViewModel через DataContext
3. Заменить код-бихайнд на привязки данных
4. Перенести логику из MainWindow в ViewModels и Services
5. Интегрировать PluginManager в основное приложение
6. Реализовать полноценную интеграцию команд с UI

