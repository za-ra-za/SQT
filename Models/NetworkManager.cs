using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace TacticalSketcherApp.Models;

/// <summary>
/// Управление сетевым подключением для синхронизации между клиентами
/// </summary>
public class NetworkManager : IDisposable
{
    private TcpListener? _listener;
    private TcpClient? _client;
    private NetworkStream? _stream;
    private CancellationTokenSource? _cts;
    private bool _isHost;
    private bool _isConnected;
    private Thread? _receiveThread;
    private readonly object _lockObject = new();

    public event Action<string>? OnMessageReceived;
    public event Action? OnConnected;
    public event Action? OnDisconnected;
    public event Action<string>? OnError;

    public bool IsHost => _isHost;
    public bool IsConnected => _isConnected && _client?.Connected == true;
    public string? SessionCode { get; private set; }

    /// <summary>
    /// Запустить сервер (хост)
    /// </summary>
    public Task<bool> StartServerAsync(int port = 8080)
    {
        try
        {
            _isHost = true;
            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();

            SessionCode = GenerateSessionCode();

            // Запускаем задачу прослушивания в фоне
            _ = Task.Run(async () =>
            {
                try
                {
                    while (!_cts.Token.IsCancellationRequested)
                    {
                        var client = await _listener.AcceptTcpClientAsync(_cts.Token);
                        lock (_lockObject)
                        {
                            _client = client;
                            _stream = client.GetStream();
                            _isConnected = true;
                        }
                        OnConnected?.Invoke();

                        // Запускаем поток для приема сообщений
                        StartReceiveThread();
                        break; // Поддерживаем только одного клиента
                    }
                }
                catch (OperationCanceledException)
                {
                    // Сервер остановлен
                }
                catch (Exception ex)
                {
                    OnError?.Invoke($"Ошибка сервера: {ex.Message}");
                }
            });

            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            OnError?.Invoke($"Не удалось запустить сервер: {ex.Message}");
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// Подключиться к серверу (клиент)
    /// </summary>
    public async Task<bool> ConnectToServerAsync(string hostIp, int port, string sessionCode)
    {
        try
        {
            _isHost = false;
            SessionCode = sessionCode;
            _client = new TcpClient();
            await _client.ConnectAsync(hostIp, port);
            _stream = _client.GetStream();
            _isConnected = true;

            // Отправляем код сессии для верификации
            var codeBytes = Encoding.UTF8.GetBytes(sessionCode);
            await _stream.WriteAsync(codeBytes, 0, codeBytes.Length);

            // Ждем подтверждения
            var buffer = new byte[1024];
            var bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);
            var response = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

            if (response == "OK")
            {
                OnConnected?.Invoke();
                StartReceiveThread();
                return true;
            }
            else
            {
                _client.Close();
                _isConnected = false;
                OnError?.Invoke("Неверный код сессии");
                return false;
            }
        }
        catch (Exception ex)
        {
            _isConnected = false;
            OnError?.Invoke($"Ошибка подключения: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Отправить сообщение
    /// </summary>
    public bool SendMessage(string message)
    {
        if (!IsConnected || _stream == null) return false;

        try
        {
            lock (_lockObject)
            {
                if (_stream == null || !_isConnected) return false;
                var data = Encoding.UTF8.GetBytes(message + "\n");
                _stream.Write(data, 0, data.Length);
                _stream.Flush();
            }
            return true;
        }
        catch (Exception ex)
        {
            OnError?.Invoke($"Ошибка отправки: {ex.Message}");
            _isConnected = false;
            return false;
        }
    }

    /// <summary>
    /// Запустить поток приема сообщений
    /// </summary>
    private void StartReceiveThread()
    {
        if (_receiveThread != null && _receiveThread.IsAlive) return;

        _receiveThread = new Thread(async () =>
        {
            var buffer = new byte[8192];
            var messageBuilder = new StringBuilder();

            while (_isConnected && _stream != null)
            {
                try
                {
                    if (!_stream.DataAvailable)
                    {
                        await Task.Delay(10);
                        continue;
                    }

                    int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0)
                    {
                        // Соединение закрыто
                        _isConnected = false;
                        OnDisconnected?.Invoke();
                        break;
                    }

                    messageBuilder.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));

                    // Обрабатываем полные сообщения (разделенные \n)
                    string received = messageBuilder.ToString();
                    int newlineIndex;
                    while ((newlineIndex = received.IndexOf('\n')) >= 0)
                    {
                        string message = received.Substring(0, newlineIndex).Trim();
                        if (!string.IsNullOrEmpty(message))
                        {
                            OnMessageReceived?.Invoke(message);
                        }
                        received = received.Substring(newlineIndex + 1);
                    }
                    messageBuilder.Clear();
                    messageBuilder.Append(received);
                }
                catch (Exception ex)
                {
                    if (_isConnected)
                    {
                        OnError?.Invoke($"Ошибка приема: {ex.Message}");
                    }
                    _isConnected = false;
                    OnDisconnected?.Invoke();
                    break;
                }
            }
        })
        {
            IsBackground = true
        };
        _receiveThread.Start();
    }

    /// <summary>
    /// Получить локальный IP адрес
    /// </summary>
    public static string GetLocalIpAddress()
    {
        try
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            var localIp = host.AddressList
                .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip))
                ?.ToString();

            return localIp ?? "127.0.0.1";
        }
        catch
        {
            return "127.0.0.1";
        }
    }

    /// <summary>
    /// Генерация кода сессии
    /// </summary>
    private static string GenerateSessionCode()
    {
        var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        var code = new char[6];

        for (int i = 0; i < code.Length; i++)
        {
            code[i] = chars[random.Next(chars.Length)];
        }

        return new string(code);
    }

    public void Dispose()
    {
        _cts?.Cancel();

        // Ждем завершения потока
        if (_receiveThread != null && _receiveThread.IsAlive)
        {
            _receiveThread.Join(1000); // Ждем максимум 1 секунду
        }
        _receiveThread = null;

        _cts?.Dispose();

        lock (_lockObject)
        {
            _stream?.Close();
            _stream?.Dispose();
            _stream = null;

            _client?.Close();
            _client?.Dispose();
            _client = null;

            _listener?.Stop();
            _listener = null;
        }

        _isConnected = false;
    }
}

