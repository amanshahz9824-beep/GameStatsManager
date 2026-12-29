using System.Globalization;
using GameStatsManager.Exceptions;
using GameStatsManager.Models;
using GameStatsManager.Persistence;
using GameStatsManager.Reports;
using GameStatsManager.Services;

namespace GameStatsManager.UI;

/// <summary>All console input and output. Business rules live in the services.</summary>
public sealed class ConsoleMenu
{
    private readonly PlayerService _players;
    private readonly ReportService _reports;
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private bool _loadFailed;

    public ConsoleMenu(PlayerService players, ReportService reports, TextReader input, TextWriter output)
    {
        _players = players;
        _reports = reports;
        _input = input;
        _output = output;
    }

    public void Run()
    {
        try
        {
            Attempt(Load);
            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Ask("Choose an option");
                Attempt(() => running = Handle(choice));
            }
        }
        catch (EndOfStreamException)
        {
            _output.WriteLine("Input closed. Goodbye.");
        }
    }

    private void ShowMenu() => _output.WriteLine("""

        ===== Game Library & Player Stats Manager =====
         1. Add player              7. Remove player
         2. Record play session     8. Report: most active players
         3. Correct a game record   9. Report: top scores
         4. Search by ID           10. Save to JSON
         5. Search by username     11. Load from JSON
         6. List players            0. Exit
        """);

    private bool Handle(string choice)
    {
        switch (choice)
        {
            case "1": AddPlayer(); break;
            case "2": RecordSession(); break;
            case "3": CorrectRecord(); break;
            case "4": ShowDetails(_players.GetPlayer(AskInt("Player ID"))); break;
            case "5": SearchByName(); break;
            case "6": ListPlayers(); break;
            case "7": RemovePlayer(); break;
            case "8": RunReport(ReportType.MostActive); break;
            case "9": RunReport(ReportType.TopScores); break;
            case "10": Save(); break;
            case "11":
                if (!_players.HasUnsavedChanges || Confirm("Discard unsaved changes?")) Load();
                break;
            case "0": return !ReadyToExit();
            default: _output.WriteLine("Unknown option."); break;
        }
        return true;
    }

    /// <summary>One place that turns expected errors into friendly messages.</summary>
    private void Attempt(Action action)
    {
        try
        {
            action();
        }
        catch (GameStatsException ex)
        {
            _output.WriteLine($"Error: {ex.Message}");
        }
        catch (OverflowException)
        {
            _output.WriteLine("Error: that number is too large.");
        }
    }

    private void AddPlayer()
    {
        string name = Ask("Username");
        string idText = Ask("ID (leave blank for automatic)");
        int? id = idText.Length == 0 ? null : ParseInt(idText);
        var player = _players.AddPlayer(name, id);
        _output.WriteLine($"Added {player}");
    }

    private void RecordSession()
    {
        var player = _players.GetPlayer(AskInt("Player ID"));
        string game = Ask("Game title");
        double hours = AskHours("Hours played this session (e.g. 1.5)");
        long score = AskScore("Score this session");
        _players.RecordSession(player.Id, game, hours, score);
        ShowDetails(player);
    }

    private void CorrectRecord()
    {
        var player = _players.GetPlayer(AskInt("Player ID"));
        ShowDetails(player);
        string game = Ask("Game title to correct");
        double hours = AskHours("Correct TOTAL hours");
        long score = AskScore("Correct high score");
        _players.CorrectRecord(player.Id, game, hours, score);
        ShowDetails(player);
    }

    private void SearchByName()
    {
        var matches = _players.SearchByUsername(Ask("Username (full or part)"));
        if (matches.Count == 0) _output.WriteLine("No matching players.");
        foreach (var player in matches) ShowDetails(player);
    }

    private void ListPlayers()
    {
        var list = Ask("Sort by (1) ID or (2) activity") == "2"
            ? _players.GetAllByActivity()
            : _players.GetAllById();
        if (list.Count == 0) _output.WriteLine("No players yet.");
        foreach (var player in list) _output.WriteLine(player.Describe());
    }

    private void RemovePlayer()
    {
        var player = _players.GetPlayer(AskInt("Player ID"));
        if (!Confirm($"Remove {player.Username}?")) return;
        _players.RemovePlayer(player.Id);
        _output.WriteLine("Player removed.");
    }

    private void RunReport(ReportType type)
    {
        var report = _reports.Generate(type);
        _output.WriteLine($"\n--- {report.Title} ---");
        if (report.Rows.Count == 0)
        {
            _output.WriteLine("No data to report.");
            return;
        }
        _output.WriteLine(FormatRow(report.Headers));
        foreach (var row in report.Rows) _output.WriteLine(FormatRow(row));
        if (Confirm("Export to CSV?")) _output.WriteLine($"Saved {_reports.Export(report)}");
    }

    private static string FormatRow(IEnumerable<string> cells) =>
        string.Concat(cells.Select(c => c.PadRight(22)));

    private void Save()
    {
        if (_loadFailed && !Confirm("The save file could not be read earlier. Overwrite it?")) return;
        _players.Save();
        _loadFailed = false;
        _output.WriteLine("Saved.");
    }

    private void Load()
    {
        try
        {
            var result = _players.Load();
            _loadFailed = false;
            _output.WriteLine(result.Status == LoadStatus.Corrupt ? $"Warning: {result.Message}" : result.Message);
        }
        catch (DataStoreException)
        {
            _loadFailed = true;
            throw;
        }
    }

    private bool ReadyToExit()
    {
        if (!_players.HasUnsavedChanges) return true;
        if (Confirm("Save changes before exiting?"))
        {
            Save();
            return !_players.HasUnsavedChanges;
        }
        return true;
    }

    private void ShowDetails(Player player)
    {
        _output.WriteLine(player.Describe());
        foreach (var game in player.Games)
            _output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"   - {game.GameTitle}: {game.HoursPlayed:0.##} h, high score {game.HighScore}"));
    }

    private string Ask(string prompt)
    {
        _output.Write($"{prompt}: ");
        return _input.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    private bool Confirm(string question) =>
        Ask($"{question} (y/n)").Equals("y", StringComparison.OrdinalIgnoreCase);

    private int AskInt(string prompt) => ParseInt(Ask(prompt));

    private static int ParseInt(string text) =>
        int.TryParse(text, out int value) ? value : throw new ValidationException("Enter a whole number.");

    private double AskHours(string prompt) =>
        double.TryParse(Ask(prompt), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            ? value
            : throw new ValidationException("Enter hours as a number, using '.' for decimals.");

    private long AskScore(string prompt) =>
        long.TryParse(Ask(prompt), out long value)
            ? value
            : throw new ValidationException("Enter the score as a whole number.");
}
