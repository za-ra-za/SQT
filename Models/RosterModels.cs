using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media;

namespace TacticalSketcherApp.Models;

/// <summary>
/// Роль игрока в команде
/// </summary>
public enum PlayerRole
{
    Tank,       // ⚔️ Танк
    Damage,     // 🏹 Дамагер
    Support,    // 🛡️ Саппорт
    Healer,     // 🧙 Лекарь
    Captain     // 🏆 Капитан
}

/// <summary>
/// Информация об игроке
/// </summary>
public class Player
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "Новый игрок";
    public string SquadName { get; set; } = "Отряд";
    public PlayerRole Role { get; set; } = PlayerRole.Damage;
    public Color SquadColor { get; set; } = Colors.LightGray;

    public string RoleEmoji => Role switch
    {
        PlayerRole.Tank => "⚔️",
        PlayerRole.Damage => "🏹",
        PlayerRole.Support => "🛡️",
        PlayerRole.Healer => "🧙",
        PlayerRole.Captain => "🏆",
        _ => "❓"
    };
}

/// <summary>
/// Отряд (группа игроков)
/// </summary>
public class Squad
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "Новый отряд";
    public Color BorderColor { get; set; } = Colors.LightGray;
    public ObservableCollection<Player> Players { get; set; } = new();

    // Позиция для отображения в интерфейсе
    public double X { get; set; }
    public double Y { get; set; }

    public string CommanderName => Players.Count > 0 ?
        Players.FirstOrDefault(p => p.Role == PlayerRole.Captain)?.Name ?? Players[0].Name : "Нет командира";
}

/// <summary>
/// Сообщение в тренировке
/// </summary>
public class TrainingMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Author { get; set; } = "Игрок";
    public string Content { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public Color AuthorColor { get; set; } = Colors.Blue;
}

/// <summary>
/// Тренировка
/// </summary>
public class Training
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = "Новая тренировка";
    public DateTime Date { get; set; } = DateTime.Now;
    public TimeSpan Duration { get; set; } = TimeSpan.FromHours(2);
    public ObservableCollection<TrainingMessage> Messages { get; set; } = new();
    public ObservableCollection<Player> Participants { get; set; } = new();
}

/// <summary>
/// Данные ростера команды
/// </summary>
public class RosterData
{
    public ObservableCollection<Player> Players { get; set; } = new();
    public ObservableCollection<Squad> Squads { get; set; } = new();
    public ObservableCollection<Training> Trainings { get; set; } = new();
}
