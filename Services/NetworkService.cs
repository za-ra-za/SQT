using System;
using System.Text.Json;
using System.Threading.Tasks;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Реализация сетевого сервиса (использует NetworkManager из Models)
/// </summary>
public class NetworkService : INetworkService
{
    private readonly NetworkManager _networkManager;
    private bool _isConnected;

    public NetworkService()
    {
        _networkManager = new NetworkManager();
        _networkManager.OnConnected += OnClientConnected;
        _networkManager.OnDisconnected += OnClientDisconnected;
        _networkManager.OnMessageReceived += OnMessageReceived;
    }

    public async Task<string> CreateHostSessionAsync()
    {
        var result = await _networkManager.StartServerAsync();
        _isConnected = result;
        return _networkManager.SessionCode ?? "";
    }

    public async Task<bool> JoinSessionAsync(string sessionCode)
    {
        if (string.IsNullOrWhiteSpace(sessionCode))
            throw new ArgumentException("Session code cannot be null or empty", nameof(sessionCode));

        // Для подключения нужно знать IP хоста, поэтому используем локальный IP
        // В реальном приложении это должно передаваться отдельно
        var hostIp = NetworkManager.GetLocalIpAddress();
        var result = await _networkManager.ConnectToServerAsync(hostIp, 8080, sessionCode);
        _isConnected = result;
        return result;
    }

    public async Task DisconnectAsync()
    {
        _networkManager.Dispose();
        _isConnected = false;
        await Task.CompletedTask;
    }

    public async Task SendProjectStateAsync(ProjectState state)
    {
        if (_isConnected && state != null)
        {
            try
            {
                var json = JsonSerializer.Serialize(state);
                _networkManager.SendMessage($"STATE:{json}");
            }
            catch (Exception)
            {
                // Ошибка отправки
            }
        }
        await Task.CompletedTask;
    }

    public event EventHandler<ProjectState>? ProjectStateReceived;
    public event EventHandler<string>? ClientConnected;
    public event EventHandler<string>? ClientDisconnected;

    public bool IsConnected => _isConnected && _networkManager.IsConnected;
    public bool IsHost => _networkManager.IsHost;

    public string? SessionCode => _networkManager.SessionCode;

    private void OnMessageReceived(string message)
    {
        if (message.StartsWith("STATE:"))
        {
            try
            {
                var json = message.Substring(6);
                var state = JsonSerializer.Deserialize<ProjectState>(json);
                if (state != null)
                {
                    ProjectStateReceived?.Invoke(this, state);
                }
            }
            catch
            {
                // Ошибка десериализации
            }
        }
    }

    private void OnClientConnected()
    {
        _isConnected = true;
        ClientConnected?.Invoke(this, "Client");
    }

    private void OnClientDisconnected()
    {
        _isConnected = false;
        ClientDisconnected?.Invoke(this, "Client");
    }
}

