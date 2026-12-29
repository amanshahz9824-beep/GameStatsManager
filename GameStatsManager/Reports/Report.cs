namespace GameStatsManager.Reports;

/// <summary>A finished table, shared by the console display and the CSV export.</summary>
public sealed record Report(string Name, string Title, IReadOnlyList<string> Headers,
    IReadOnlyList<IReadOnlyList<string>> Rows);
