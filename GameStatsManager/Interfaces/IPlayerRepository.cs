using GameStatsManager.Models;

namespace GameStatsManager.Interfaces;

public interface IPlayerRepository
{
    int Count { get; }
    int NextId { get; }
    void Add(Player player);
    bool Remove(int id);
    Player? FindById(int id);
    Player? FindByUsername(string username);
    IReadOnlyList<Player> SearchByUsername(string fragment);
    IReadOnlyList<Player> GetAll();
    void ReplaceAll(IEnumerable<Player> players);
}
