using System.Globalization;
using System.Text.RegularExpressions;
using GameStatsManager.Exceptions;

namespace GameStatsManager.Models;

public sealed partial class Player : EntityBase
{
    // Kept private so records can only change through validated methods.
    private readonly List<GameRecord> _games = new();

    public Player(int id, string username) : base(id)
    {
        username = (username ?? string.Empty).Trim();
        if (!UsernamePattern().IsMatch(username))
            throw new ValidationException("Username must be 3-20 letters, digits or underscores.");
        Username = username;
    }

    public string Username { get; }
    public IReadOnlyList<GameRecord> Games => _games.AsReadOnly();
    public double TotalHours => _games.Sum(g => g.HoursPlayed);
    public long TopScore => _games.Count == 0 ? 0 : _games.Max(g => g.HighScore);

    /// <summary>Adds the hours of one session and keeps the better of the two scores.</summary>
    public void RecordSession(string gameTitle, double hours, long score)
    {
        if (!double.IsFinite(hours) || hours <= 0 || hours > 24)
            throw new ValidationException("Session hours must be more than 0 and at most 24.");
        ValidateScore(score);

        var record = FindGame(gameTitle);
        if (record is null)
        {
            _games.Add(new GameRecord(gameTitle, hours, score));
            return;
        }
        record.Set(record.HoursPlayed + hours, Math.Max(record.HighScore, score));
    }

    /// <summary>Overwrites the totals, for correcting mistakes or restoring saved data.</summary>
    public void SetGameRecord(string gameTitle, double totalHours, long highScore)
    {
        var record = FindGame(gameTitle);
        if (record is null) _games.Add(new GameRecord(gameTitle, totalHours, highScore));
        else record.Set(totalHours, highScore);
    }

    public GameRecord? FindGame(string gameTitle) => _games.Find(g =>
        g.GameTitle.Equals((gameTitle ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase));

    public override string Describe() => string.Create(CultureInfo.InvariantCulture,
        $"#{Id} {Username} | games: {_games.Count} | hours: {TotalHours:0.##} | best score: {TopScore}");

    internal static void ValidateScore(long score)
    {
        if (score < 0) throw new ValidationException("Score cannot be negative.");
    }

    [GeneratedRegex(@"\A[A-Za-z0-9_]{3,20}\z")]
    private static partial Regex UsernamePattern();
}
