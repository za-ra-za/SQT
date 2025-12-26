using System.Collections.ObjectModel;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Services;

public interface IRosterService
{
    RosterData GetCurrentRoster();
    void AddPlayer(Player player);
    void RemovePlayer(string playerId);
    void UpdatePlayer(Player player);
    bool PlayerExists(string name);
    void AddSquad(Squad squad);
    void RemoveSquad(string squadId);
    void UpdateSquad(Squad squad);
    ObservableCollection<Player> Players { get; }
    ObservableCollection<Squad> Squads { get; }
}
