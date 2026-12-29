using GameStatsManager.Interfaces;

namespace GameStatsManager.Reports;

public enum ReportType { MostActive, TopScores }

/// <summary>Factory pattern: callers ask for a report type, not a concrete class.</summary>
public sealed class ReportFactory
{
    public IReportStrategy Create(ReportType type) => type switch
    {
        ReportType.MostActive => new MostActiveReportStrategy(),
        ReportType.TopScores => new TopScoreReportStrategy(),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown report type.")
    };
}
