using GameStatsManager.Models;
using GameStatsManager.Reports;

namespace GameStatsManager.Interfaces;

/// <summary>Strategy pattern: one interchangeable algorithm per kind of report.</summary>
public interface IReportStrategy
{
    Report Generate(IReadOnlyList<Player> players, int limit);
}
