using GameStatsManager.Models;

namespace GameStatsManager.Persistence;

public enum LoadStatus { Loaded, FileMissing, Corrupt }

public sealed record LoadResult(LoadStatus Status, IReadOnlyList<Player> Players, string Message);
