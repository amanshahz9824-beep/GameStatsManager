# Game Library & Player Stats Manager

CET2007 Scenario 1. A C# (.NET 10) console application for a fictional indie game studio.

## Features
- Add and remove players (automatic or chosen ID; duplicate IDs and usernames are rejected)
- Record play sessions (hours accumulate, the best score is kept) and correct mistakes
- Search by ID (binary search) or username (exact, then partial)
- Most-active and top-score reports, with CSV export
- JSON save/load with recovery from missing or damaged files
- Append-only action log

## How to run (Visual Studio 2026)
1. Open `GameStatsManager.sln`.
2. Set `GameStatsManager` as the startup project and press F5.
3. Run tests with Test > Run All Tests.

Command line, from the solution folder:

```
dotnet restore GameStatsManager.sln
dotnet build GameStatsManager.sln --no-restore
dotnet test GameStatsManager.sln --no-build
```

The first restore needs internet access to download the MSTest packages.

## Data files
| File | Purpose |
|---|---|
| `Data/players.json` | Saved players. Loaded at start-up; written only when you save. |
| `Data/actions.log` | Timestamped, append-only history. |
| `Data/reports/*.csv` | Exported reports. |

An invalid `players.json` is copied to `players.json.corrupt-<time>.bak` and the program starts empty.

## Design choices
- **Layers:** `ConsoleMenu` (input/output), services (rules), repository and persistence (data). `Program.cs` only wires them.
- **Repository:** hides the collections. A `List<Player>` kept in ID order supports binary search; a case-insensitive `Dictionary` gives fast username checks.
- **Strategy:** each report is its own `IReportStrategy`, so a new report does not change the existing ones.
- **Factory:** `ReportFactory` maps a `ReportType` to a strategy in one place.
- **Dependency injection:** services receive their collaborators, so tests use temporary folders.

## Limitations
Single user; data is held in memory; insertion into the sorted list is O(n); enter decimals with a full stop.
