using GameStatsManager.Algorithms;
using GameStatsManager.Exceptions;
using GameStatsManager.Interfaces;
using GameStatsManager.Models;

namespace GameStatsManager.Repositories;

/// <summary>Repository pattern: the only class that knows how players are held in memory.</summary>
public sealed class PlayerRepository : IPlayerRepository
{
    // Ordered by ID, so lookups can use binary search.
    private List<Player> _playersById = new();

    // Constant-time, case-insensitive username lookup and duplicate prevention.
    private Dictionary<string, Player> _playersByName = new(StringComparer.OrdinalIgnoreCase);

    public int Count => _playersById.Count;
    public int NextId => Count == 0 ? 1 : checked(_playersById[^1].Id + 1);

    public void Add(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        int index = PlayerSearch.BinarySearchById(_playersById, player.Id);
        if (index >= 0) throw new DuplicatePlayerException($"ID {player.Id} is already in use.");
        if (!_playersByName.TryAdd(player.Username, player))
            throw new DuplicatePlayerException($"Username '{player.Username}' is already taken.");

        _playersById.Insert(~index, player);
    }

    public bool Remove(int id)
    {
        int index = PlayerSearch.BinarySearchById(_playersById, id);
        if (index < 0) return false;
        _playersByName.Remove(_playersById[index].Username);
        _playersById.RemoveAt(index);
        return true;
    }

    public Player? FindById(int id)
    {
        int index = PlayerSearch.BinarySearchById(_playersById, id);
        return index >= 0 ? _playersById[index] : null;
    }

    public Player? FindByUsername(string username) =>
        _playersByName.GetValueOrDefault((username ?? string.Empty).Trim());

    public IReadOnlyList<Player> SearchByUsername(string fragment) =>
        PlayerSearch.LinearSearchByUsername(_playersById, fragment);

    public IReadOnlyList<Player> GetAll() => _playersById.ToList();

    public void ReplaceAll(IEnumerable<Player> players)
    {
        // Build a complete new set first, so a duplicate leaves the current data untouched.
        var fresh = new PlayerRepository();
        foreach (var player in players) fresh.Add(player);
        _playersById = fresh._playersById;
        _playersByName = fresh._playersByName;
    }
}
