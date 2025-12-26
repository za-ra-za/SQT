using System;
using System.Globalization;
using System.Threading;
using TacticalSketcherApp.Resources;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Сервис локализации для управления языками приложения
/// </summary>
public class LocalizationService
{
    private static LocalizationService? _instance;
    public static LocalizationService Instance => _instance ??= new LocalizationService();

    private CultureInfo _currentCulture;

    public event Action? CultureChanged;

    public LocalizationService()
    {
        // Устанавливаем культуру по умолчанию
        _currentCulture = CultureInfo.CurrentCulture;

        // Если культура не поддерживается, используем английский
        if (!IsCultureSupported(_currentCulture))
        {
            _currentCulture = new CultureInfo("en-US");
        }

        ApplyCulture(_currentCulture);
    }

    /// <summary>
    /// Текущая культура
    /// </summary>
    public CultureInfo CurrentCulture
    {
        get => _currentCulture;
        set
        {
            if (_currentCulture.Equals(value)) return;

            if (!IsCultureSupported(value))
                throw new ArgumentException($"Culture '{value.Name}' is not supported", nameof(value));

            _currentCulture = value;
            ApplyCulture(_currentCulture);
            CultureChanged?.Invoke();
        }
    }

    /// <summary>
    /// Поддерживаемые культуры
    /// </summary>
    public CultureInfo[] SupportedCultures { get; } =
    {
        new CultureInfo("en-US"),
        new CultureInfo("ru-RU")
    };

    /// <summary>
    /// Проверить, поддерживается ли культура
    /// </summary>
    public bool IsCultureSupported(CultureInfo culture)
    {
        return Array.Exists(SupportedCultures, c => c.Name == culture.Name);
    }

    /// <summary>
    /// Установить культуру по имени
    /// </summary>
    public void SetCulture(string cultureName)
    {
        var culture = new CultureInfo(cultureName);
        CurrentCulture = culture;
    }

    /// <summary>
    /// Переключить на следующий поддерживаемый язык
    /// </summary>
    public void SwitchToNextCulture()
    {
        var currentIndex = Array.FindIndex(SupportedCultures, c => c.Name == _currentCulture.Name);
        var nextIndex = (currentIndex + 1) % SupportedCultures.Length;
        CurrentCulture = SupportedCultures[nextIndex];
    }

    /// <summary>
    /// Получить отображаемое имя культуры
    /// </summary>
    public string GetCultureDisplayName(CultureInfo culture)
    {
        return culture.Name switch
        {
            "en-US" => "English",
            "ru-RU" => "Русский",
            _ => culture.DisplayName
        };
    }

    /// <summary>
    /// Применить культуру к текущему потоку
    /// </summary>
    private void ApplyCulture(CultureInfo culture)
    {
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;

        // Принудительно обновляем ресурсы
        // Strings.Culture = culture; // Временно отключено до генерации
    }

    /// <summary>
    /// Сохранить настройки культуры
    /// </summary>
    public void SaveCultureSettings()
    {
        try
        {
            // TODO: Сохранить в настройки приложения
            // Properties.Settings.Default.Language = _currentCulture.Name;
            // Properties.Settings.Default.Save();
        }
        catch
        {
            // Игнорируем ошибки сохранения
        }
    }

    /// <summary>
    /// Загрузить настройки культуры
    /// </summary>
    public void LoadCultureSettings()
    {
        try
        {
            // TODO: Загрузить из настроек приложения
            // var savedCulture = Properties.Settings.Default.Language;
            // if (!string.IsNullOrEmpty(savedCulture))
            // {
            //     SetCulture(savedCulture);
            // }
        }
        catch
        {
            // Игнорируем ошибки загрузки
        }
    }
}
