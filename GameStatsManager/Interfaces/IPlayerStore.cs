using GameStatsManager.Models;
using GameStatsManager.Persistence;

namespace GameStatsManager.Interfaces;

public interface IPlayerStore
{
    LoadResult Load();
    void Save(IEnumerable<Player> players);
}
