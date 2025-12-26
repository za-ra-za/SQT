using System;
using System.Threading.Tasks;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.Services;
using TacticalSketcherApp.Constants;

namespace TacticalSketcherApp.Handlers;

public class NetworkHandler
{
    private readonly INetworkService _networkService;
    private readonly ICanvasElementService _elementService;

    public event Action? NetworkConnected;
    public event Action? NetworkDisconnected;
    public event Action<string>? NetworkError;
    public event Action<string>? MessageReceived;

    public NetworkHandler(INetworkService networkService, ICanvasElementService elementService)
    {
        _networkService = networkService ?? throw new ArgumentNullException(nameof(networkService));
        _elementService = elementService ?? throw new ArgumentNullException(nameof(elementService));

        // Подписаться на события сети
        SubscribeToNetworkEvents();
    }

    public bool IsConnected => _networkService.IsConnected;
    public bool IsHost => _networkService.IsHost;
    public string? SessionCode => _networkService.SessionCode;

    public async Task<string> CreateHostSessionAsync()
    {
        try
        {
            return await _networkService.CreateHostSessionAsync();
        }
        catch (Exception ex)
        {
            HandleNetworkError($"Ошибка создания сессии: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> JoinSessionAsync(string sessionCode)
    {
        try
        {
            return await _networkService.JoinSessionAsync(sessionCode);
        }
        catch (Exception ex)
        {
            HandleNetworkError($"Ошибка подключения к сессии: {ex.Message}");
            throw;
        }
    }

    public async Task DisconnectAsync()
    {
        try
        {
            await _networkService.DisconnectAsync();
        }
        catch (Exception ex)
        {
            HandleNetworkError($"Ошибка отключения: {ex.Message}");
            throw;
        }
    }

    public async Task SendProjectStateAsync()
    {
        try
        {
            // TODO: Получить текущее состояние проекта
            var projectState = new ProjectState
            {
                // Заполнить данными проекта
            };

            await _networkService.SendProjectStateAsync(projectState);
        }
        catch (Exception ex)
        {
            HandleNetworkError($"Ошибка отправки состояния проекта: {ex.Message}");
        }
    }

    public void SendElementChange(string elementId, string changeType, object changeData)
    {
        try
        {
            var changeMessage = new
            {
                Type = "ElementChange",
                ElementId = elementId,
                ChangeType = changeType,
                Data = changeData,
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            // TODO: Отправить через сеть
            // _networkService.SendMessage(JsonSerializer.Serialize(changeMessage));
        }
        catch (Exception ex)
        {
            HandleNetworkError($"Ошибка отправки изменения элемента: {ex.Message}");
        }
    }

    public void SendSlideChange(int slideIndex, string changeType)
    {
        try
        {
            var changeMessage = new
            {
                Type = "SlideChange",
                SlideIndex = slideIndex,
                ChangeType = changeType,
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            // TODO: Отправить через сеть
            // _networkService.SendMessage(JsonSerializer.Serialize(changeMessage));
        }
        catch (Exception ex)
        {
            HandleNetworkError($"Ошибка отправки изменения слайда: {ex.Message}");
        }
    }

    public async Task StartNetworkSessionAsync(int port = NetworkConstants.DefaultPort)
    {
        try
        {
            var sessionCode = await CreateHostSessionAsync();
            NetworkConnected?.Invoke();
            // sessionCode можно использовать для дальнейшей обработки
        }
        catch (Exception ex)
        {
            HandleNetworkError($"Ошибка запуска сетевой сессии: {ex.Message}");
            throw;
        }
    }

    public async Task ConnectToNetworkSessionAsync(string hostIp, int port, string sessionCode)
    {
        try
        {
            var success = await JoinSessionAsync(sessionCode);
            if (success)
            {
                NetworkConnected?.Invoke();
            }
            else
            {
                HandleNetworkError("Не удалось подключиться к сессии");
            }
        }
        catch (Exception ex)
        {
            HandleNetworkError($"Ошибка подключения к сессии: {ex.Message}");
            throw;
        }
    }

    public string UpdateWindowTitle(string baseTitle)
    {
        var title = baseTitle;
        if (IsConnected)
        {
            title += IsHost ? " [Хост]" : " [Клиент]";
            if (!string.IsNullOrEmpty(SessionCode))
            {
                title += $" - Код: {SessionCode}";
            }
        }
        return title;
    }

    private void SubscribeToNetworkEvents()
    {
        // Подписка на события сети
        // TODO: Реализовать после создания NetworkService с событиями
        /*
        _networkService.Connected += OnNetworkConnected;
        _networkService.Disconnected += OnNetworkDisconnected;
        _networkService.Error += OnNetworkError;
        _networkService.MessageReceived += OnMessageReceived;
        */
    }

    private void OnNetworkConnected()
    {
        NetworkConnected?.Invoke();
    }

    private void OnNetworkDisconnected()
    {
        NetworkDisconnected?.Invoke();
    }

    private void OnNetworkError(string error)
    {
        HandleNetworkError(error);
    }

    private void OnMessageReceived(string message)
    {
        try
        {
            // Обработать входящее сообщение
            MessageReceived?.Invoke(message);
        }
        catch (Exception ex)
        {
            HandleNetworkError($"Ошибка обработки сообщения: {ex.Message}");
        }
    }

    private void HandleNetworkError(string error)
    {
        NetworkError?.Invoke(error);
        // TODO: Логировать ошибку
        Console.WriteLine($"Network Error: {error}");
    }
}
