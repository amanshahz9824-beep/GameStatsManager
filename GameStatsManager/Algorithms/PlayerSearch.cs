using GameStatsManager.Models;

namespace GameStatsManager.Algorithms;

public static class PlayerSearch
{
    /// <summary>
    /// Binary search, O(log n). The list MUST be in ascending ID order.
    /// Returns the index if found, otherwise the bitwise complement (~index)
    /// of the position where the ID should be inserted.
    /// </summary>
    public static int BinarySearchById(IReadOnlyList<Player> sortedPlayers, int id)
    {
        int low = 0;
        int high = sortedPlayers.Count - 1;

        while (low <= high)
        {
            int mid = low + (high - low) / 2; // avoids integer overflow
            int midId = sortedPlayers[mid].Id;

            if (midId == id) return mid;
            if (midId < id) low = mid + 1;
            else high = mid - 1;
        }

        return ~low;
    }

    /// <summary>Linear search, O(n): checks every player for a partial username match.</summary>
    public static List<Player> LinearSearchByUsername(IEnumerable<Player> players, string fragment)
    {
        var matches = new List<Player>();
        fragment = (fragment ?? string.Empty).Trim();
        if (fragment.Length == 0) return matches;

        foreach (var player in players)
        {
            if (player.Username.Contains(fragment, StringComparison.OrdinalIgnoreCase))
                matches.Add(player);
        }
        return matches;
    }
}
