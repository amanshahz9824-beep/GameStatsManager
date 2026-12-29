using GameStatsManager.Exceptions;

namespace GameStatsManager.Models;

/// <summary>One player's statistics for one game.</summary>
public sealed class GameRecord
{
    public const double MaxTotalHours = 100_000;

    public GameRecord(string gameTitle, double hoursPlayed, long highScore)
    {
        gameTitle = (gameTitle ?? string.Empty).Trim();
        if (gameTitle.Length is 0 or > 40 || gameTitle.Any(char.IsControl))
            throw new ValidationException("Game title must be 1-40 printable characters.");
        GameTitle = gameTitle;
        Set(hoursPlayed, highScore);
    }

    public string GameTitle { get; }
    public double HoursPlayed { get; private set; }
    public long HighScore { get; private set; }

    internal void Set(double hours, long score)
    {
        // Validate both values before changing either one.
        if (!double.IsFinite(hours) || hours < 0 || hours > MaxTotalHours)
            throw new ValidationException($"Total hours must be between 0 and {MaxTotalHours}.");
        Player.ValidateScore(score);
        HoursPlayed = hours;
        HighScore = score;
    }
}
