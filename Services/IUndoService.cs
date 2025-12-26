using System;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Интерфейс для системы отмены/повтора действий
/// </summary>
public interface IUndoService
{
    /// <summary>
    /// Можно ли отменить последнее действие
    /// </summary>
    bool CanUndo { get; }

    /// <summary>
    /// Можно ли повторить отмененное действие
    /// </summary>
    bool CanRedo { get; }

    /// <summary>
    /// Отменить последнее действие
    /// </summary>
    /// <returns>Отмененное действие или null</returns>
    IMemento? Undo();

    /// <summary>
    /// Повторить отмененное действие
    /// </summary>
    /// <returns>Повторенное действие или null</returns>
    IMemento? Redo();

    /// <summary>
    /// Зарегистрировать новое действие
    /// </summary>
    /// <param name="action">Действие для отмены</param>
    /// <param name="description">Описание действия</param>
    void RegisterAction(IUndoableAction action, string description);

    /// <summary>
    /// Очистить историю действий
    /// </summary>
    void Clear();
}

/// <summary>
/// Интерфейс для отменяемых действий
/// </summary>
public interface IUndoableAction
{
    /// <summary>
    /// Выполнить действие
    /// </summary>
    void Execute();

    /// <summary>
    /// Отменить действие
    /// </summary>
    void Undo();
}

/// <summary>
/// Интерфейс для снимка состояния (Memento pattern)
/// </summary>
public interface IMemento
{
    /// <summary>
    /// Описание действия
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Получить состояние для сохранения
    /// </summary>
    object GetState();

    /// <summary>
    /// Восстановить состояние
    /// </summary>
    void RestoreState(object state);
}

