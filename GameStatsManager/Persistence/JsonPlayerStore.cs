using System.Text.Json;
using GameStatsManager.Exceptions;
using GameStatsManager.Interfaces;
using GameStatsManager.Models;
using GameStatsManager.Repositories;

namespace GameStatsManager.Persistence;

public sealed class JsonPlayerStore : IPlayerStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    // Plain transfer objects keep JSON concerns out of the domain model.
    private sealed record GameDto(string? GameTitle, double HoursPlayed, long HighScore);
    private sealed record PlayerDto(int Id, string? Username, List<GameDto?>? Games);

    private readonly string _path;

    public JsonPlayerStore(string path) => _path = path;

    public LoadResult Load()
    {
        if (!File.Exists(_path))
            return new LoadResult(LoadStatus.FileMissing, [], "No save file yet; starting empty.");

        try
        {
            var dtos = JsonSerializer.Deserialize<List<PlayerDto?>>(File.ReadAllText(_path), Options)
                       ?? throw new ValidationException("The file does not contain a player list.");

            // Rebuilding through the domain rejects bad values and duplicates.
            var checker = new PlayerRepository();
            foreach (var dto in dtos) checker.Add(ToPlayer(dto));

            var players = checker.GetAll();
            return new LoadResult(LoadStatus.Loaded, players, $"Loaded {players.Count} player(s).");
        }
        catch (Exception ex) when (ex is JsonException or ValidationException or DuplicatePlayerException)
        {
            string backup = BackUpCorruptFile();
            return new LoadResult(LoadStatus.Corrupt, [],
                $"Save file is invalid ({ex.Message}) A copy was kept at {Path.GetFileName(backup)}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataStoreException($"Could not read {_path}: {ex.Message}", ex);
        }
    }

    public void Save(IEnumerable<Player> players)
    {
        var dtos = players.Select(p => new PlayerDto(p.Id, p.Username,
            p.Games.Select(g => (GameDto?)new GameDto(g.GameTitle, g.HoursPlayed, g.HighScore)).ToList()));

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
            // Write a temporary file first so a failed save cannot truncate the real one.
            string temp = _path + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(dtos, Options));
            File.Move(temp, _path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataStoreException($"Could not save {_path}: {ex.Message}", ex);
        }
    }

    private static Player ToPlayer(PlayerDto? dto)
    {
        if (dto is null) throw new ValidationException("A player entry is null.");
        var player = new Player(dto.Id, dto.Username!);
        foreach (var game in dto.Games ?? [])
        {
            if (game is null) throw new ValidationException("A game entry is null.");
            if (player.FindGame(game.GameTitle!) is not null)
                throw new ValidationException("A game appears twice for one player.");
            player.SetGameRecord(game.GameTitle!, game.HoursPlayed, game.HighScore);
        }
        return player;
    }

    private string BackUpCorruptFile()
    {
        string backup = $"{_path}.corrupt-{DateTime.Now:yyyyMMdd-HHmmss-fff}.bak";
        try
        {
            File.Copy(_path, backup);
            return backup;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Without a backup, do not continue: a later save would destroy the data.
            throw new DataStoreException($"Invalid save file could not be backed up: {ex.Message}", ex);
        }
    }
}
