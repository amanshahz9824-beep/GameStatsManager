using GameStatsManager.Interfaces;

namespace GameStatsManager.Persistence;

/// <summary>Append-only text log: existing lines are never rewritten.</summary>
public sealed class FileActionLogger : IActionLogger
{
    private readonly string _path;

    public FileActionLogger(string path) => _path = path;

    public void Log(string action)
    {
        string oneLine = action.ReplaceLineEndings(" ");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
            File.AppendAllText(_path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {oneLine}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A logging failure must not stop the user's work.
            Console.Error.WriteLine($"Warning: could not write the log ({ex.Message})");
        }
    }
}
