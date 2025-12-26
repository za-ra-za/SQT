using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace TacticalSketcherApp.Plugins;

/// <summary>
/// Менеджер для загрузки и управления плагинами
/// </summary>
public class PluginManager : IPluginContext
{
    private readonly List<IPlugin> _loadedPlugins = new();
    private readonly List<IToolPlugin> _tools = new();
    private readonly List<IExportFormatPlugin> _exportFormats = new();
    private readonly List<ITemplatePlugin> _templates = new();

    /// <summary>
    /// Загруженные плагины
    /// </summary>
    public IReadOnlyList<IPlugin> Plugins => _loadedPlugins;

    /// <summary>
    /// Зарегистрированные инструменты
    /// </summary>
    public IReadOnlyList<IToolPlugin> Tools => _tools;

    /// <summary>
    /// Зарегистрированные форматы экспорта
    /// </summary>
    public IReadOnlyList<IExportFormatPlugin> ExportFormats => _exportFormats;

    /// <summary>
    /// Зарегистрированные шаблоны
    /// </summary>
    public IReadOnlyList<ITemplatePlugin> Templates => _templates;

    /// <summary>
    /// Загрузить плагины из директории
    /// </summary>
    public void LoadPluginsFromDirectory(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
            return;
        }

        var dllFiles = Directory.GetFiles(directoryPath, "*.dll", SearchOption.TopDirectoryOnly);

        foreach (var dllPath in dllFiles)
        {
            try
            {
                LoadPluginFromFile(dllPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load plugin from {dllPath}: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Загрузить плагин из файла
    /// </summary>
    public void LoadPluginFromFile(string filePath)
    {
        var assembly = Assembly.LoadFrom(filePath);
        var pluginTypes = assembly.GetTypes()
            .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

        foreach (var pluginType in pluginTypes)
        {
            try
            {
                var plugin = Activator.CreateInstance(pluginType) as IPlugin;
                if (plugin != null)
                {
                    plugin.Initialize(this);
                    _loadedPlugins.Add(plugin);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to instantiate plugin {pluginType.Name}: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Выгрузить все плагины
    /// </summary>
    public void UnloadAll()
    {
        foreach (var plugin in _loadedPlugins)
        {
            try
            {
                plugin.Shutdown();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error shutting down plugin {plugin.Id}: {ex.Message}");
            }
        }

        _loadedPlugins.Clear();
        _tools.Clear();
        _exportFormats.Clear();
        _templates.Clear();
    }

    void IPluginContext.RegisterTool(IToolPlugin tool)
    {
        if (!_tools.Any(t => t.Id == tool.Id))
        {
            _tools.Add(tool);
        }
    }

    void IPluginContext.RegisterExportFormat(IExportFormatPlugin format)
    {
        if (!_exportFormats.Any(f => f.Id == format.Id))
        {
            _exportFormats.Add(format);
        }
    }

    void IPluginContext.RegisterTemplate(ITemplatePlugin template)
    {
        if (!_templates.Any(t => t.Id == template.Id))
        {
            _templates.Add(template);
        }
    }
}










