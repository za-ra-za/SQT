using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Сервис управления историей изменений с паттерном Memento
/// Обеспечивает Undo/Redo и автосохранение
/// </summary>
public class HistoryService
{
    private readonly Stack<IMemento> _undoStack = new();
    private readonly Stack<IMemento> _redoStack = new();
    private readonly IFileService _fileService;
    private readonly object _lock = new();

    // Настройки
    public int MaxUndoSteps { get; set; } = 100;
    public TimeSpan AutoSaveInterval { get; set; } = TimeSpan.FromMinutes(5);
    public bool IsAutoSaveEnabled { get; set; } = true;

    // События
    public event Action? HistoryChanged;
    public event Action? AutoSaveTriggered;

    public HistoryService(IFileService fileService)
    {
        _fileService = fileService ?? throw new ArgumentNullException(nameof(fileService));

        // Запуск автосохранения
        StartAutoSaveTimer();
    }

    #region Основные операции с историей

    /// <summary>
    /// Сохранить состояние для возможности отката
    /// </summary>
    public void SaveState(IMemento memento)
    {
        lock (_lock)
        {
            // Очищаем redo стек при новом действии
            _redoStack.Clear();

            // Добавляем в undo стек
            _undoStack.Push(memento);

            // Ограничиваем размер стека
            while (_undoStack.Count > MaxUndoSteps)
            {
                _undoStack.Pop();
            }

            HistoryChanged?.Invoke();
        }
    }

    /// <summary>
    /// Отменить последнее действие
    /// </summary>
    public IMemento? Undo()
    {
        lock (_lock)
        {
            if (_undoStack.Count == 0)
                return null;

            var memento = _undoStack.Pop();
            _redoStack.Push(memento);

            HistoryChanged?.Invoke();
            return memento;
        }
    }

    /// <summary>
    /// Повторить отмененное действие
    /// </summary>
    public IMemento? Redo()
    {
        lock (_lock)
        {
            if (_redoStack.Count == 0)
                return null;

            var memento = _redoStack.Pop();
            _undoStack.Push(memento);

            HistoryChanged?.Invoke();
            return memento;
        }
    }

    /// <summary>
    /// Очистить историю
    /// </summary>
    public void ClearHistory()
    {
        lock (_lock)
        {
            _undoStack.Clear();
            _redoStack.Clear();
            HistoryChanged?.Invoke();
        }
    }

    #endregion

    #region Свойства состояния

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;
    public int UndoCount => _undoStack.Count;
    public int RedoCount => _redoStack.Count;

    #endregion

    #region Автосохранение

    private System.Threading.Timer? _autoSaveTimer;

    private void StartAutoSaveTimer()
    {
        if (!IsAutoSaveEnabled) return;

        _autoSaveTimer = new System.Threading.Timer(
            _ => TriggerAutoSave(),
            null,
            AutoSaveInterval,
            AutoSaveInterval);
    }

    private void TriggerAutoSave()
    {
        try
        {
            AutoSaveTriggered?.Invoke();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Auto-save error: {ex.Message}");
        }
    }

    public void StopAutoSave()
    {
        _autoSaveTimer?.Dispose();
        _autoSaveTimer = null;
    }

    #endregion

    #region Memento паттерн

    /// <summary>
    /// Базовый интерфейс для снимка состояния (Memento)
    /// </summary>
    public interface IMemento
    {
        string Description { get; }
        DateTime Timestamp { get; }
        object? GetState();
        void RestoreState(object? state);
    }

    /// <summary>
    /// Memento для состояния проекта
    /// </summary>
    public class ProjectMemento : IMemento
    {
        private readonly SlideProjectState _state;
        private readonly string _description;

        public string Description => _description;
        public DateTime Timestamp { get; } = DateTime.Now;

        public ProjectMemento(SlideProjectState state, string description)
        {
            _state = state.Clone(); // Глубокое копирование
            _description = description;
        }

        public object? GetState() => _state;

        public void RestoreState(object? state)
        {
            if (state is SlideProjectState projectState)
            {
                // Восстановление состояния проекта
                // TODO: Интегрировать с ViewModel
            }
        }
    }

    /// <summary>
    /// Memento для состояния холста
    /// </summary>
    public class CanvasMemento : IMemento
    {
        private readonly List<CanvasElement> _elements;
        private readonly string _description;

        public string Description => _description;
        public DateTime Timestamp { get; } = DateTime.Now;

        public CanvasMemento(IEnumerable<CanvasElement> elements, string description)
        {
            _elements = elements.Select(e => e.Clone()).ToList(); // Глубокое копирование
            _description = description;
        }

        public object? GetState() => _elements;

        public void RestoreState(object? state)
        {
            if (state is List<CanvasElement> elements)
            {
                // Восстановление элементов холста
                // TODO: Интегрировать с CanvasElementService
            }
        }
    }

    /// <summary>
    /// Memento для состояния слайда
    /// </summary>
    public class SlideMemento : IMemento
    {
        private readonly SlideData _slideData;
        private readonly string _description;

        public string Description => _description;
        public DateTime Timestamp { get; } = DateTime.Now;

        public SlideMemento(SlideData slideData, string description)
        {
            _slideData = slideData.Clone(); // Глубокое копирование
            _description = description;
        }

        public object? GetState() => _slideData;

        public void RestoreState(object? state)
        {
            if (state is SlideData slideData)
            {
                // Восстановление состояния слайда
                // TODO: Интегрировать с SlideHandler
            }
        }
    }

    #endregion

    #region Вспомогательные методы

    /// <summary>
    /// Создать снимок состояния проекта
    /// </summary>
    public ProjectMemento CreateProjectMemento(SlideProjectState project, string description = "Изменение проекта")
    {
        return new ProjectMemento(project, description);
    }

    /// <summary>
    /// Создать снимок состояния холста
    /// </summary>
    public CanvasMemento CreateCanvasMemento(IEnumerable<CanvasElement> elements, string description = "Изменение холста")
    {
        return new CanvasMemento(elements, description);
    }

    /// <summary>
    /// Создать снимок состояния слайда
    /// </summary>
    public SlideMemento CreateSlideMemento(SlideData slideData, string description = "Изменение слайда")
    {
        return new SlideMemento(slideData, description);
    }

    /// <summary>
    /// Получить последние изменения для отображения
    /// </summary>
    public IEnumerable<IMemento> GetRecentChanges(int count = 10)
    {
        return _undoStack.Take(count).Reverse();
    }

    #endregion
}


