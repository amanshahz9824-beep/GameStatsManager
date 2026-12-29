using System.Globalization;
using GameStatsManager.Algorithms;
using GameStatsManager.Exceptions;
using GameStatsManager.Interfaces;
using GameStatsManager.Models;
using GameStatsManager.Persistence;

namespace GameStatsManager.Services;

/// <summary>Application rules. Depends on interfaces, which are passed in (dependency injection).</summary>
public sealed class PlayerService
{
    private readonly IPlayerRepository _repository;
    private readonly IPlayerStore _store;
    private readonly IActionLogger _logger;

    public PlayerService(IPlayerRepository repository, IPlayerStore store, IActionLogger logger)
    {
        _repository = repository;
        _store = store;
        _logger = logger;
    }

    public bool HasUnsavedChanges { get; private set; }

    public Player AddPlayer(string username, int? id = null)
    {
        var player = new Player(id ?? _repository.NextId, username);
        _repository.Add(player);
        Changed($"ADD player #{player.Id} {player.Username}");
        return player;
    }

    public void RemovePlayer(int id)
    {
        if (!_repository.Remove(id)) throw new PlayerNotFoundException(id);
        Changed($"REMOVE player #{id}");
    }

    public void RecordSession(int id, string game, double hours, long score)
    {
        GetPlayer(id).RecordSession(game, hours, score);
        Changed(string.Create(CultureInfo.InvariantCulture,
            $"SESSION player #{id} game='{game.Trim()}' hours={hours} score={score}"));
    }

    public void CorrectRecord(int id, string game, double totalHours, long highScore)
    {
        var player = GetPlayer(id);
        if (player.FindGame(game) is null)
            throw new ValidationException($"{player.Username} has no record for that game.");
        player.SetGameRecord(game, totalHours, highScore);
        Changed(string.Create(CultureInfo.InvariantCulture,
            $"CORRECT player #{id} game='{game.Trim()}' hours={totalHours} score={highScore}"));
    }

    public Player GetPlayer(int id) => _repository.FindById(id) ?? throw new PlayerNotFoundException(id);

    public IReadOnlyList<Player> SearchByUsername(string text)
    {
        // Exact match first (dictionary), otherwise partial match (linear search).
        var exact = _repository.FindByUsername(text);
        return exact is not null ? new[] { exact } : _repository.SearchByUsername(text);
    }

    public IReadOnlyList<Player> GetAllById() => _repository.GetAll();

    public IReadOnlyList<Player> GetAllByActivity() =>
        MergeSort.Sort(_repository.GetAll(), new MostActiveComparer());

    public void Save()
    {
        _store.Save(_repository.GetAll());
        HasUnsavedChanges = false;
        _logger.Log($"SAVE {_repository.Count} player(s)");
    }

    public LoadResult Load()
    {
        var result = _store.Load();
        // A missing or corrupt file never wipes what is already in memory.
        if (result.Status == LoadStatus.Loaded)
        {
            _repository.ReplaceAll(result.Players);
            HasUnsavedChanges = false;
        }
        _logger.Log($"LOAD {result.Status}: {result.Message}");
        return result;
    }

    private void Changed(string logEntry)
    {
        HasUnsavedChanges = true;
        _logger.Log(logEntry);
    }
}
