using System.Globalization;
using GameStatsManager.Algorithms;
using GameStatsManager.Interfaces;
using GameStatsManager.Models;

namespace GameStatsManager.Reports;

public sealed class MostActiveReportStrategy : IReportStrategy
{
    public Report Generate(IReadOnlyList<Player> players, int limit)
    {
        var rows = MergeSort.Sort(players, new MostActiveComparer())
            .Take(limit)
            .Select((p, i) => (IReadOnlyList<string>)new[]
            {
                (i + 1).ToString(), p.Id.ToString(), p.Username,
                p.TotalHours.ToString("0.##", CultureInfo.InvariantCulture)
            })
            .ToList();

        return new Report("most-active", "Most Active Players",
            new[] { "Rank", "ID", "Username", "Total Hours" }, rows);
    }
}

public sealed class TopScoreReportStrategy : IReportStrategy
{
    public Report Generate(IReadOnlyList<Player> players, int limit)
    {
        var entries = players.SelectMany(p =>
            p.Games.Select(g => new ScoreEntry(p.Id, p.Username, g.GameTitle, g.HighScore)));

        var rows = MergeSort.Sort(entries, new TopScoreComparer())
            .Take(limit)
            .Select((e, i) => (IReadOnlyList<string>)new[]
            {
                (i + 1).ToString(), e.PlayerId.ToString(), e.Username, e.Game, e.Score.ToString()
            })
            .ToList();

        return new Report("top-scores", "Top Scores",
            new[] { "Rank", "ID", "Username", "Game", "High Score" }, rows);
    }
}
