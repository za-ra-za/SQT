using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Plugins;

/// <summary>
/// Интерфейс для плагина шаблона тактической схемы
/// </summary>
public interface ITemplatePlugin
{
    /// <summary>
    /// Уникальный идентификатор шаблона
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Название шаблона
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Категория шаблона (например, "Наступление", "Оборона")
    /// </summary>
    string Category { get; }

    /// <summary>
    /// Описание шаблона
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Путь к превью изображению
    /// </summary>
    string? PreviewImagePath { get; }

    /// <summary>
    /// Создать проект из шаблона
    /// </summary>
    SlideProjectState CreateProject();
}










