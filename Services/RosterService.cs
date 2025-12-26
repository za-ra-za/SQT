using System;
using System.Collections.ObjectModel;
using System.Linq;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.Constants;

namespace TacticalSketcherApp.Services;

public class RosterService : IRosterService
{
    public ObservableCollection<Player> Players { get; } = new();
    public ObservableCollection<Squad> Squads { get; } = new();

    public RosterData GetCurrentRoster()
    {
        return new RosterData
        {
            Players = new ObservableCollection<Player>(Players),
            Squads = new ObservableCollection<Squad>(Squads)
        };
    }

    public void AddPlayer(Player player)
    {
        if (player == null) throw new ArgumentNullException(nameof(player));

        ValidatePlayer(player);
        Players.Add(player);
    }

    public void RemovePlayer(string playerId)
    {
        var player = Players.FirstOrDefault(p => p.Id == playerId);
        if (player != null)
        {
            Players.Remove(player);

            // Удалить игрока из всех отрядов
            foreach (var squad in Squads)
            {
                var squadPlayer = squad.Players.FirstOrDefault(p => p.Id == playerId);
                if (squadPlayer != null)
                {
                    squad.Players.Remove(squadPlayer);
                }
            }
        }
    }

    public void UpdatePlayer(Player player)
    {
        if (player == null) throw new ArgumentNullException(nameof(player));

        ValidatePlayer(player);

        var existingPlayer = Players.FirstOrDefault(p => p.Id == player.Id);
        if (existingPlayer != null)
        {
            var index = Players.IndexOf(existingPlayer);
            Players[index] = player;
        }
    }

    public bool PlayerExists(string name)
    {
        return Players.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public void AddSquad(Squad squad)
    {
        if (squad == null) throw new ArgumentNullException(nameof(squad));

        if (Squads.Count >= RosterConstants.MaxSquads)
        {
            throw new InvalidOperationException($"Достигнуто максимальное количество отрядов ({RosterConstants.MaxSquads})");
        }

        Squads.Add(squad);
    }

    public void RemoveSquad(string squadId)
    {
        var squad = Squads.FirstOrDefault(s => s.Id == squadId);
        if (squad != null)
        {
            Squads.Remove(squad);
        }
    }

    public void UpdateSquad(Squad squad)
    {
        if (squad == null) throw new ArgumentNullException(nameof(squad));

        var existingSquad = Squads.FirstOrDefault(s => s.Id == squad.Id);
        if (existingSquad != null)
        {
            var index = Squads.IndexOf(existingSquad);
            Squads[index] = squad;
        }
    }

    private void ValidatePlayer(Player player)
    {
        if (string.IsNullOrWhiteSpace(player.Name))
        {
            throw new ArgumentException("Имя игрока не может быть пустым");
        }

        if (player.Name.Length > RosterConstants.MaxPlayerNameLength)
        {
            throw new ArgumentException($"Имя игрока слишком длинное (макс. {RosterConstants.MaxPlayerNameLength} символов)");
        }
    }
}
