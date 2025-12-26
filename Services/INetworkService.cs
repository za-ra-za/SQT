using System;
using System.Threading.Tasks;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Services;

/// <summary>
/// Сервис для сетевого взаимодействия и совместной работы
/// </summary>
public interface INetworkService
{
    /// <summary>
    /// Создать сессию хоста
    /// </summary>
    Task<string> CreateHostSessionAsync();

    /// <summary>
    /// Присоединиться к сессии
    /// </summary>
    Task<bool> JoinSessionAsync(string sessionCode);

    /// <summary>
    /// Отключиться от сессии
    /// </summary>
    Task DisconnectAsync();

    /// <summary>
    /// Отправить состояние проекта
    /// </summary>
    Task SendProjectStateAsync(ProjectState state);

    /// <summary>
    /// Событие получения обновления проекта
    /// </summary>
    event EventHandler<ProjectState>? ProjectStateReceived;

    /// <summary>
    /// Событие подключения нового клиента
    /// </summary>
    event EventHandler<string>? ClientConnected;

    /// <summary>
    /// Событие отключения клиента
    /// </summary>
    event EventHandler<string>? ClientDisconnected;

    /// <summary>
    /// Проверить статус подключения
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// Код текущей сессии
    /// </summary>
    string? SessionCode { get; }

    /// <summary>
    /// Является ли текущий экземпляр хостом
    /// </summary>
    bool IsHost { get; }
}




