using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.Constants;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Сервис виртуализации для оптимизации рендеринга холста
/// Управляет видимой областью и кэшированием элементов
/// </summary>
public class VirtualizationService
{
    private readonly ICanvasElementService _elementService;
    private Rect _visibleArea;
    private readonly Dictionary<string, CachedElement> _elementCache = new();
    private readonly object _cacheLock = new();

    // Настройки виртуализации
    public double OverdrawFactor { get; set; } = 1.5; // Коэффициент перерисовки
    public int MaxCachedElements { get; set; } = 1000;
    public bool IsVirtualizationEnabled { get; set; } = true;

    public VirtualizationService(ICanvasElementService elementService)
    {
        _elementService = elementService ?? throw new ArgumentNullException(nameof(elementService));
        _visibleArea = new Rect(0, 0, 1920, 1080); // Размер по умолчанию
    }

    #region Управление видимой областью

    /// <summary>
    /// Обновить видимую область холста
    /// </summary>
    public void UpdateVisibleArea(Rect visibleArea)
    {
        if (_visibleArea != visibleArea)
        {
            _visibleArea = visibleArea;
            OnVisibleAreaChanged();
        }
    }

    /// <summary>
    /// Расширенная видимая область с учетом перерисовки
    /// </summary>
    public Rect ExtendedVisibleArea => new Rect(
        _visibleArea.X - _visibleArea.Width * (OverdrawFactor - 1) / 2,
        _visibleArea.Y - _visibleArea.Height * (OverdrawFactor - 1) / 2,
        _visibleArea.Width * OverdrawFactor,
        _visibleArea.Height * OverdrawFactor
    );

    #endregion

    #region Кэширование элементов

    /// <summary>
    /// Кэшированный элемент с метаданными
    /// </summary>
    private class CachedElement
    {
        public CanvasElement Element { get; set; }
        public Rect Bounds { get; set; }
        public DateTime LastAccess { get; set; }
        public bool IsVisible { get; set; }

        public CachedElement(CanvasElement element)
        {
            Element = element;
            Bounds = new Rect(element.Position, element.Size);
            LastAccess = DateTime.Now;
            IsVisible = true;
        }

        public void UpdateBounds()
        {
            Bounds = new Rect(Element.Position, Element.Size);
            LastAccess = DateTime.Now;
        }
    }

    /// <summary>
    /// Обновить кэш элементов
    /// </summary>
    public void UpdateCache()
    {
        if (!IsVirtualizationEnabled) return;

        lock (_cacheLock)
        {
            // Обновляем существующие элементы
            foreach (var cachedElement in _elementCache.Values)
            {
                cachedElement.UpdateBounds();
            }

            // Добавляем новые элементы
            foreach (var element in _elementService.Elements)
            {
                if (!_elementCache.ContainsKey(element.Id))
                {
                    _elementCache[element.Id] = new CachedElement(element);
                }
            }

            // Удаляем элементы, которых больше нет
            var existingIds = _elementService.Elements.Select(e => e.Id).ToHashSet();
            var toRemove = _elementCache.Keys.Where(id => !existingIds.Contains(id)).ToList();
            foreach (var id in toRemove)
            {
                _elementCache.Remove(id);
            }

            // Очищаем старые элементы если превышен лимит
            CleanupCache();
        }
    }

    /// <summary>
    /// Получить видимые элементы (оптимизированная версия)
    /// </summary>
    public IEnumerable<CanvasElement> GetVisibleElements()
    {
        if (!IsVirtualizationEnabled)
        {
            return _elementService.Elements.Where(e => e.IsVisible);
        }

        lock (_cacheLock)
        {
            return _elementCache.Values
                .Where(cached => cached.IsVisible &&
                                ExtendedVisibleArea.Intersects(cached.Bounds))
                .Select(cached =>
                {
                    cached.LastAccess = DateTime.Now;
                    return cached.Element;
                })
                .ToList();
        }
    }

    /// <summary>
    /// Проверить, находится ли элемент в видимой области
    /// </summary>
    public bool IsElementVisible(CanvasElement element)
    {
        if (!IsVirtualizationEnabled) return element.IsVisible;

        var bounds = new Rect(element.Position, element.Size);
        return element.IsVisible && ExtendedVisibleArea.Intersects(bounds);
    }

    /// <summary>
    /// Получить элементы в указанной области
    /// </summary>
    public IEnumerable<CanvasElement> GetElementsInArea(Rect area)
    {
        if (!IsVirtualizationEnabled)
        {
            return _elementService.Elements.Where(e => e.IsVisible &&
                new Rect(e.Position, e.Size).Intersects(area));
        }

        lock (_cacheLock)
        {
            return _elementCache.Values
                .Where(cached => cached.IsVisible &&
                                cached.Bounds.Intersects(area))
                .Select(cached =>
                {
                    cached.LastAccess = DateTime.Now;
                    return cached.Element;
                })
                .ToList();
        }
    }

    #endregion

    #region Оптимизации рендеринга

    /// <summary>
    /// Проверить необходимость перерисовки
    /// </summary>
    public bool ShouldRedraw()
    {
        if (!IsVirtualizationEnabled) return true;

        // Проверяем, изменились ли видимые элементы
        var visibleElements = GetVisibleElements().ToList();
        var changedElements = visibleElements.Where(e =>
            !_elementCache.ContainsKey(e.Id) ||
            !_elementCache[e.Id].Bounds.Contains(new Rect(e.Position, e.Size))
        ).ToList();

        return changedElements.Any();
    }

    /// <summary>
    /// Получить приоритет рендеринга для элемента
    /// </summary>
    public int GetRenderPriority(CanvasElement element)
    {
        if (!IsVirtualizationEnabled) return 0;

        // Элементы в центре видимой области имеют высший приоритет
        var elementCenter = element.Position + new Point(element.Size.Width / 2, element.Size.Height / 2);
        var visibleCenter = _visibleArea.Center;

        var distance = Math.Sqrt(
            Math.Pow(elementCenter.X - visibleCenter.X, 2) +
            Math.Pow(elementCenter.Y - visibleCenter.Y, 2)
        );

        // Обратный приоритет: чем ближе к центру, тем выше приоритет
        return (int)(1000 / (1 + distance));
    }

    #endregion

    #region Служебные методы

    private void OnVisibleAreaChanged()
    {
        // Обновляем видимость элементов в кэше
        lock (_cacheLock)
        {
            foreach (var cachedElement in _elementCache.Values)
            {
                cachedElement.IsVisible = IsElementVisible(cachedElement.Element);
            }
        }
    }

    private void CleanupCache()
    {
        if (_elementCache.Count <= MaxCachedElements) return;

        // Удаляем самые старые элементы
        var toRemove = _elementCache.Values
            .OrderBy(c => c.LastAccess)
            .Take(_elementCache.Count - MaxCachedElements)
            .Select(c => c.Element.Id)
            .ToList();

        foreach (var id in toRemove)
        {
            _elementCache.Remove(id);
        }
    }

    /// <summary>
    /// Очистить кэш (принудительно)
    /// </summary>
    public void ClearCache()
    {
        lock (_cacheLock)
        {
            _elementCache.Clear();
        }
    }

    /// <summary>
    /// Получить статистику виртуализации
    /// </summary>
    public VirtualizationStats GetStats()
    {
        lock (_cacheLock)
        {
            return new VirtualizationStats
            {
                TotalElements = _elementService.Elements.Count,
                CachedElements = _elementCache.Count,
                VisibleElements = _elementCache.Values.Count(c => c.IsVisible),
                VisibleArea = _visibleArea,
                ExtendedVisibleArea = ExtendedVisibleArea
            };
        }
    }

    #endregion
}

/// <summary>
/// Статистика виртуализации для отладки
/// </summary>
public class VirtualizationStats
{
    public int TotalElements { get; set; }
    public int CachedElements { get; set; }
    public int VisibleElements { get; set; }
    public Rect VisibleArea { get; set; }
    public Rect ExtendedVisibleArea { get; set; }

    public override string ToString()
    {
        return $"Total: {TotalElements}, Cached: {CachedElements}, Visible: {VisibleElements}";
    }
}


