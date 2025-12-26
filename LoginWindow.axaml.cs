using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System.IO;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TacticalSketcherApp;

public partial class LoginWindow : Window
{
    private string? _sessionCode;
    private TcpListener? _listener;
    public TcpClient? _client;
    public NetworkStream? _stream;
    private CancellationTokenSource? _cts;
    private bool _isAuthenticated = false;

    // Класс для хранения информации о сессии
    private class SessionInfo
    {
        public string SessionCode { get; set; } = "";
        public string HostIp { get; set; } = "";
        public int Port { get; set; } = 8080;
        public DateTime Created { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public bool IsHost { get; private set; }
    public string? SessionCode => _sessionCode;
    private Action<bool, string?>? _onCompleteCallback;

    // Dictionary with 30 login:password pairs
    private readonly Dictionary<string, string> _credentials = new()
    {
        {"kXm", "m@9KpL!zQx"},
        {"BqR", "4#VcF6$nJw"},
        {"jLa", "H7&yU2*sEd"},
        {"PnF", "!9RtGv8@Km"},
        {"wZy", "Lp3$XcB6#N"},
        {"DsE", "7!QaS5*fHi"},
        {"rVg", "Jk9@We4%Mn"},
        {"TuL", "2&IoP8^DcF"},
        {"hJb", "Ax5#Zs9*Ut"},
        {"QxK", "6$MnBv3!Op"},
        {"eWi", "Pr7@Lt4&Yg"},
        {"NmA", "#8FcXd2$Zh"},
        {"oHp", "Ku5!Jm6*Bv"},
        {"YtR", "9&GsEw7@Ql"},
        {"cFj", "Mp4#An8*Dx"},
        {"ZvG", "%3LiOu9$Kt"},
        {"sBe", "Wr6@Py2!Hn"},
        {"KqM", "5*JdFv7#Xc"},
        {"gLp", "Bn9$Qr4&Mz"},
        {"XaH", "!8EtYi3@Uo"},
        {"dRj", "Vk6#Mp2*Az"},
        {"LfW", "4@NsXu7!Gb"},
        {"iYu", "Ct5&Bh8$Od"},
        {"PmE", "1*QgRj9#Lv"},
        {"nTx", "Zw3@Ki4%Mf"},
        {"HcB", "6$UpEo2!Sa"},
        {"qJz", "Nd7#Vl8*Xr"},
        {"WaG", "%5YtBp3@Im"},
        {"fOs", "Hu9$Mc6&Dn"},
        {"LkV", "2!XqJe7*Fr"}
    };

    public LoginWindow(Action<bool, string?> onCompleteCallback)
    {
        _onCompleteCallback = onCompleteCallback;
        InitializeComponent();

        // Установка иконки окна
        // TODO: Создать app-icon.ico для панели задач Windows
    }

    // Parameterless constructor required for Avalonia XAML loader
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void OnLoginButtonClick(object? sender, RoutedEventArgs e)
    {
        var loginTextBox = this.FindControl<TextBox>("LoginTextBox")!;
        var passwordTextBox = this.FindControl<TextBox>("PasswordTextBox")!;
        var statusTextBlock = this.FindControl<TextBlock>("StatusTextBlock")!;

        var login = loginTextBox.Text?.Trim();
        var password = passwordTextBox.Text?.Trim();

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            statusTextBlock.Text = "Введите логин и пароль";
            statusTextBlock.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#ff4444"));
            return;
        }

        if (_credentials.TryGetValue(login, out var correctPassword) && correctPassword == password)
        {
            _isAuthenticated = true;
            statusTextBlock.Text = "Авторизация успешна!";
            statusTextBlock.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#00ff88"));

            // Show mode selection panel
            var modeSelectionPanel = this.FindControl<Border>("ModeSelectionPanel")!;
            modeSelectionPanel.IsVisible = true;

            // Hide login form (optional - can keep it visible)
            var loginForm = this.FindControl<Border>("LoginFormBorder");
            if (loginForm != null)
            {
                loginForm.IsVisible = false;
            }
        }
        else
        {
            statusTextBlock.Text = "Неверный логин или пароль";
            statusTextBlock.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#ff4444"));
        }
    }

    private void OnSoloButtonClick(object? sender, RoutedEventArgs e)
    {
        if (!CheckAuthentication()) return;

        // Одиночная работа
        IsHost = false;
        _sessionCode = null;
        _onCompleteCallback?.Invoke(false, null);
        // Окно закроется в App.axaml.cs
    }

    // Регистрация сессии на координационном сервере
    private async Task RegisterSessionAsync(string sessionCode, string hostIp, int port)
    {
        try
        {
            var sessionInfo = new SessionInfo
            {
                SessionCode = sessionCode,
                HostIp = hostIp,
                Port = port,
                Created = DateTime.UtcNow,
                IsActive = true
            };

            // Используем JSONBin для хранения сессий (можно заменить на свой сервер)
            // Для демонстрации используем локальный файл, но в продакшене нужен настоящий сервер
            var sessionsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sessions.json");
            var sessions = new Dictionary<string, SessionInfo>();

            if (File.Exists(sessionsFile))
            {
                try
                {
                    var json = await File.ReadAllTextAsync(sessionsFile);
                    sessions = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, SessionInfo>>(json) ?? new Dictionary<string, SessionInfo>();
                }
                catch { }
            }

            // Очищаем старые сессии (старше 1 часа)
            var expiredSessions = sessions.Where(s => (DateTime.UtcNow - s.Value.Created).TotalHours > 1).Select(s => s.Key).ToList();
            foreach (var expired in expiredSessions)
            {
                sessions.Remove(expired);
            }

            sessions[sessionCode] = sessionInfo;
            var updatedJson = System.Text.Json.JsonSerializer.Serialize(sessions, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(sessionsFile, updatedJson);

            Console.WriteLine($"Session {sessionCode} registered for {hostIp}:{port}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to register session: {ex.Message}");
            // Не выбрасываем исключение, чтобы сессия могла работать локально
        }
    }

    // Получение информации о сессии с координационного сервера
    private async Task<SessionInfo?> GetSessionInfoFromServer(string sessionCode)
    {
        try
        {
            // Для демонстрации читаем из файла (можно заменить на HTTP API)
            var sessionsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sessions.json");

            if (!File.Exists(sessionsFile))
                return null;

            var json = await File.ReadAllTextAsync(sessionsFile);
            var sessions = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, SessionInfo>>(json);

            if (sessions != null && sessions.TryGetValue(sessionCode, out var sessionInfo))
            {
                // Проверяем, что сессия не слишком старая (например, 1 час)
                if (sessionInfo.IsActive && (DateTime.UtcNow - sessionInfo.Created).TotalHours < 1)
                {
                    return sessionInfo;
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to get session info: {ex.Message}");
            return null;
        }
    }

    // Получение IP адреса для сессии (предпочитаем внешний)
    private async Task<string> GetLocalIpAddressAsync()
    {
        // Сначала пробуем получить внешний IP
        var externalIp = await GetExternalIpAddressAsync();
        if (!string.IsNullOrEmpty(externalIp) && externalIp != "127.0.0.1")
        {
            return externalIp;
        }

        // Если внешний IP не доступен, используем локальный
        return GetLocalIpAddressSync();
    }

    // Получение внешнего IP адреса
    private async Task<string> GetExternalIpAddressAsync()
    {
        try
        {
            using (var client = new System.Net.Http.HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(10);
                var response = await client.GetStringAsync("https://api.ipify.org");
                return response.Trim();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to get external IP: {ex.Message}");
            // Возвращаем локальный IP как fallback
            return GetLocalIpAddressSync();
        }
    }

    // Синхронная версия для fallback
    private string GetLocalIpAddressSync()
    {
        try
        {
            var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            var localIp = host.AddressList.FirstOrDefault(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?.ToString();

            if (!string.IsNullOrEmpty(localIp) && !localIp.StartsWith("127."))
            {
                return localIp;
            }

            return "127.0.0.1";
        }
        catch
        {
            return "127.0.0.1";
        }
    }

    private async void OnCreateSessionButtonClick(object? sender, RoutedEventArgs e)
    {
        if (!CheckAuthentication()) return;

        try
        {
            // Генерируем уникальный код сессии
            _sessionCode = GenerateSessionCode();
            IsHost = true;

            // Запускаем P2P сервер для сессии
            await StartServerAsync();

            // Регистрируем сессию на координационном сервере
            try
            {
                var ipAddress = await GetLocalIpAddressAsync();
                await RegisterSessionAsync(_sessionCode, ipAddress, 8080);
                Console.WriteLine($"Session registered with IP: {ipAddress}");

                // Показываем информацию пользователю
                var statusTextBlock = this.FindControl<TextBlock>("StatusTextBlock")!;
                statusTextBlock.Text = $"Сессия создана! Код: {_sessionCode}";
                statusTextBlock.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#00ff88"));
            }
            catch (Exception regEx)
            {
                Console.WriteLine($"Session registration failed, but continuing: {regEx.Message}");
            }

            // Вызываем callback для перехода к главному окну с кодом сессии
            _onCompleteCallback?.Invoke(true, _sessionCode);

            // Скрываем окно после успешного создания сессии
            this.Hide();
        }
        catch (Exception ex)
        {
            ShowError($"Ошибка создания сессии: {ex.Message}");
            // Очищаем состояние при ошибке
            IsHost = false;
            _sessionCode = null;
            StopServerAsync();
        }
    }

    private void OnJoinSessionButtonClick(object? sender, RoutedEventArgs e)
    {
        if (!CheckAuthentication()) return;

        // Скрываем кнопки выбора режима
        this.FindControl<Button>("SoloButton")!.IsVisible = false;
        this.FindControl<Button>("CreateSessionButton")!.IsVisible = false;
        this.FindControl<Button>("JoinSessionButton")!.IsVisible = false;

        // Показываем панель присоединения
        var joinPanel = this.FindControl<Border>("JoinPanel")!;
        joinPanel.IsVisible = true;
    }

    private bool CheckAuthentication()
    {
        if (!_isAuthenticated)
        {
            var statusTextBlock = this.FindControl<TextBlock>("StatusTextBlock")!;
            statusTextBlock.Text = "Сначала выполните авторизацию";
            statusTextBlock.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#ff4444"));
            return false;
        }
        return true;
    }

    private async void OnConnectButtonClick(object? sender, RoutedEventArgs e)
    {
        if (!CheckAuthentication()) return;

        var codeTextBox = this.FindControl<TextBox>("SessionCodeTextBox")!;
        var sessionCode = codeTextBox.Text?.Trim();

        if (string.IsNullOrEmpty(sessionCode) || sessionCode.Length != 6)
        {
            ShowError("Введите корректный 6-значный код сессии");
            return;
        }

        try
        {
            _sessionCode = sessionCode;
            IsHost = false;

            // Показываем статус подключения
            var statusTextBlock = this.FindControl<TextBlock>("StatusTextBlock")!;
            statusTextBlock.Text = "Ищем сессию...";
            statusTextBlock.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#ffff88"));

            // Попытка подключения к сессии
            await ConnectToSessionAsync(sessionCode);

            // Если подключение успешно
            _onCompleteCallback?.Invoke(IsHost, _sessionCode);
            // Окно закроется в App.axaml.cs
        }
        catch (Exception ex)
        {
            var statusTextBlock = this.FindControl<TextBlock>("StatusTextBlock")!;
            statusTextBlock.Text = $"Ошибка подключения: {ex.Message}";
            statusTextBlock.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#ff4444"));
        }
    }

    private void OnBackButtonClick(object? sender, RoutedEventArgs e)
    {
        // Скрываем панель присоединения
        var joinPanel = this.FindControl<Border>("JoinPanel")!;
        joinPanel.IsVisible = false;

        // Показываем кнопки выбора режима
        this.FindControl<Button>("SoloButton")!.IsVisible = true;
        this.FindControl<Button>("CreateSessionButton")!.IsVisible = true;
        this.FindControl<Button>("JoinSessionButton")!.IsVisible = true;
    }


    private string GenerateSessionCode()
    {
        // Генерируем 6-значный код из цифр и букв
        var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        var code = new char[6];

        for (int i = 0; i < code.Length; i++)
        {
            code[i] = chars[random.Next(chars.Length)];
        }

        return new string(code);
    }

    private Task StartServerAsync()
    {
        try
        {
            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, 8080); // Фиксированный порт для P2P

            _listener.Start();
            Console.WriteLine("P2P server started on port 8080");

            // Запускаем задачу прослушивания в фоне
            _ = Task.Run(async () =>
            {
                try
                {
                    while (!_cts.Token.IsCancellationRequested)
                    {
                        var client = await _listener.AcceptTcpClientAsync(_cts.Token);
                        // Обработка подключения клиента
                        await HandleClientConnection(client);
                        break; // Пока поддерживаем только одного клиента
                    }
                }
                catch (OperationCanceledException)
                {
                    // Сервер остановлен
                }
                catch (Exception ex)
                {
                    // Обработка ошибок сервера
                    _ = Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        ShowError($"Ошибка сервера: {ex.Message}");
                    });
                }
            });
        }
        catch (Exception ex)
        {
            throw new Exception($"Не удалось запустить P2P сервер: {ex.Message}", ex);
        }

        return Task.CompletedTask;
    }

    private async Task HandleClientConnection(TcpClient client)
    {
        try
        {
            _client = client;
            _stream = client.GetStream();

            // Читаем код сессии от клиента
            var buffer = new byte[1024];
            var bytesRead = await _stream.ReadAsync(buffer);
            var receivedCode = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

            Console.WriteLine($"Client sent session code: {receivedCode}, expected: {_sessionCode}");

            // Проверяем код сессии
            if (receivedCode == _sessionCode)
            {
                // Отправляем подтверждение
                var response = Encoding.UTF8.GetBytes("OK");
                await _stream.WriteAsync(response);
                Console.WriteLine("Session code verified, client connected successfully");
            }
            else
            {
                // Отправляем отказ
                var response = Encoding.UTF8.GetBytes("INVALID");
                await _stream.WriteAsync(response);
                client.Close();
                Console.WriteLine("Invalid session code, connection rejected");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling client connection: {ex.Message}");
            client.Close();
        }
    }

    private async Task ConnectToSessionAsync(string sessionCode)
    {
        try
        {
            // Сначала пытаемся получить информацию о сессии с координационного сервера
            var sessionInfo = await GetSessionInfoFromServer(sessionCode);

            if (sessionInfo == null)
            {
                throw new Exception("Сессия не найдена. Возможно, код неверный или сессия истекла.");
            }

            Console.WriteLine($"Found session: {sessionInfo.HostIp}:{sessionInfo.Port} for code {sessionCode}");
            _client = new TcpClient();

            // Пробуем подключиться напрямую
            await _client.ConnectAsync(sessionInfo.HostIp, sessionInfo.Port);
            _stream = _client.GetStream();

            // Отправляем код сессии для верификации
            var codeBytes = Encoding.UTF8.GetBytes(sessionCode);
            await _stream.WriteAsync(codeBytes);

            // Ждем подтверждения
            var buffer = new byte[1024];
            var bytesRead = await _stream.ReadAsync(buffer);
            var response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            if (response == "OK")
            {
                Console.WriteLine("Successfully connected to session!");
                // Подключение успешно, MainWindow будет открыт через callback
            }
            else
            {
                throw new Exception("Неверный код сессии или сервер отклонил подключение");
            }
        }
        catch (Exception)
        {
            // Для тестирования просто закрываем окно
            Close();
        }
    }

    private void StopServerAsync()
    {
        _cts?.Cancel();

        if (_listener != null)
        {
            _listener.Stop();
            _listener = null;
        }

        if (_stream != null)
        {
            _stream.Close();
            _stream = null;
        }

        if (_client != null)
        {
            _client.Close();
            _client = null;
        }
    }

    private void ShowError(string message)
    {
        // Показываем сообщение об ошибке
        var dialog = new Window
        {
            Title = "Ошибка",
            Content = new TextBlock { Text = message, Margin = new Thickness(20) },
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        dialog.ShowDialog(this);
    }

    protected override void OnClosed(EventArgs e)
    {
        StopServerAsync();
        base.OnClosed(e);
    }
}
