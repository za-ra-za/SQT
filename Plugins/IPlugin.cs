using System;

namespace TacticalSketcherApp.Plugins;

/// <summary>
/// Базовый интерфейс для всех плагинов
/// </summary>
public interface IPlugin
{
    /// <summary>
    /// Уникальный идентификатор плагина
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Название плагина
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Версия плагина
    /// </summary>
    string Version { get; }

    /// <summary>
    /// Описание плагина
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Инициализация плагина
    /// </summary>
    void Initialize(IPluginContext context);

    /// <summary>
    /// Выгрузка плагина
    /// </summary>
    void Shutdown();
}

/// <summary>
/// Контекст для инициализации плагина
/// </summary>
public interface IPluginContext
{
    /// <summary>
    /// Регистрация нового инструмента
    /// </summary>
    void RegisterTool(IToolPlugin tool);

    /// <summary>
    /// Регистрация нового формата экспорта
    /// </summary>
    void RegisterExportFormat(IExportFormatPlugin format);

    /// <summary>
    /// Регистрация шаблона
    /// </summary>
    void RegisterTemplate(ITemplatePlugin template);
}










