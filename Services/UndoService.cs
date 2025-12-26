using System.Collections.Generic;
using TacticalSketcherApp.Services;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Базовая реализация системы отмены/повтора
/// </summary>
public class UndoService : IUndoService
{
    private readonly Stack<IUndoableAction> _undoStack = new Stack<IUndoableAction>();
    private readonly Stack<IUndoableAction> _redoStack = new Stack<IUndoableAction>();

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    public IMemento? Undo()
    {
        if (!CanUndo) return null;

        var action = _undoStack.Pop();
        action.Undo();
        _redoStack.Push(action);

        Console.WriteLine($"↩️ Отменено действие: {action.GetType().Name}");
        return null; // TODO: Вернуть Memento если нужно
    }

    public IMemento? Redo()
    {
        if (!CanRedo) return null;

        var action = _redoStack.Pop();
        action.Execute();
        _undoStack.Push(action);

        Console.WriteLine($"↪️ Повторено действие: {action.GetType().Name}");
        return null; // TODO: Вернуть Memento если нужно
    }

    public void RegisterAction(IUndoableAction action, string description)
    {
        _undoStack.Push(action);
        _redoStack.Clear(); // Очищаем redo при новом действии
        Console.WriteLine($"📝 Зарегистрировано действие: {description}");
    }

    public void Clear()
    {
        _undoStack.Clear();
        _redoStack.Clear();
    }
}

