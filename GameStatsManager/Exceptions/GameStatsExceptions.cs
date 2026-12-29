namespace GameStatsManager.Exceptions;

/// <summary>Base type so the menu can handle all expected errors in one place.</summary>
public class GameStatsException : Exception
{
    public GameStatsException(string message, Exception? inner = null) : base(message, inner) { }
}

public sealed class ValidationException : GameStatsException
{
    public ValidationException(string message) : base(message) { }
}

public sealed class DuplicatePlayerException : GameStatsException
{
    public DuplicatePlayerException(string message) : base(message) { }
}

public sealed class PlayerNotFoundException : GameStatsException
{
    public PlayerNotFoundException(int id) : base($"No player with ID {id}.") { }
}

public sealed class DataStoreException : GameStatsException
{
    public DataStoreException(string message, Exception inner) : base(message, inner) { }
}
