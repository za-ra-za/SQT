using System;
using Avalonia;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Plugins;

/// <summary>
/// Интерфейс для плагина инструмента рисования
/// </summary>
public interface IToolPlugin
{
    /// <summary>
    /// Уникальный идентификатор инструмента
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Название инструмента
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Иконка инструмента (символ или путь к изображению)
    /// </summary>
    string Icon { get; }

    /// <summary>
    /// Описание инструмента
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Обработка нажатия мыши
    /// </summary>
    void OnPointerPressed(Point position);

    /// <summary>
    /// Обработка движения мыши
    /// </summary>
    void OnPointerMoved(Point position);

    /// <summary>
    /// Обработка отпускания мыши
    /// </summary>
    CanvasElement? OnPointerReleased(Point position);

    /// <summary>
    /// Отмена операции
    /// </summary>
    void Cancel();
}










