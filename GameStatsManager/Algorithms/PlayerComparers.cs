using GameStatsManager.Models;

namespace GameStatsManager.Algorithms;

/// <summary>Most hours first; ties broken by username.</summary>
public sealed class MostActiveComparer : IComparer<Player>
{
    public int Compare(Player? x, Player? y)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);
        int byHours = y.TotalHours.CompareTo(x.TotalHours);
        return byHours != 0 ? byHours : StringComparer.OrdinalIgnoreCase.Compare(x.Username, y.Username);
    }
}

public sealed record ScoreEntry(int PlayerId, string Username, string Game, long Score);

/// <summary>Highest score first; ties broken by username, then game.</summary>
public sealed class TopScoreComparer : IComparer<ScoreEntry>
{
    public int Compare(ScoreEntry? x, ScoreEntry? y)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);
        int result = y.Score.CompareTo(x.Score);
        if (result == 0) result = StringComparer.OrdinalIgnoreCase.Compare(x.Username, y.Username);
        if (result == 0) result = StringComparer.OrdinalIgnoreCase.Compare(x.Game, y.Game);
        return result;
    }
}
