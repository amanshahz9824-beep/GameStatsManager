---
title: "CET2007 Design Document: Game Library & Player Stats Manager"
---

# 1. Overview
A layered C# console application for Scenario 1. The menu calls services, and services use interfaces for storage and logging.

# 2. UML class diagram

![Class diagram](diagrams/class.png){width=6.3in}

Exception types, `DataPaths`, `LoadResult` and the small `ScoreEntry` record are left out for readability.

# 3. Sequence diagram: recording a play session

![Sequence diagram](diagrams/sequence.png){width=6.3in}

# 4. Design decisions

| Decision | Reason | Trade-off |
|---|---|---|
| Abstract `EntityBase` | Shares ID validation; forces each entity to define `Describe()` | Only one entity type uses it at present |
| Repository | Services do not depend on how players are stored | One more layer |
| Strategy | Reports are interchangeable | A class per report |
| Factory | One place chooses the report class | New types need a new case |
| Sorted `List` + binary search | O(log n) lookup by ID | O(n) insertion |
| `Dictionary` by username | Fast, case-insensitive duplicate check | Must stay in step with the list |
| Hand-written merge sort | Stable, O(n log n), shows the algorithm | `List.Sort` would be shorter |
| DTOs for JSON | Loaded data passes the same validation as typed data | Extra mapping code |

# 5. Version control evidence

Commit each part when you actually add, check or change it, with a message saying what you did. Do not back-date commits: the history should show your real work. A sensible order:

1. `Create solution, app and test projects`
2. `Add EntityBase, Player and GameRecord`
3. `Add exceptions and interfaces`
4. `Add binary search, linear search and merge sort`
5. `Add player repository`
6. `Add JSON store and action logger`
7. `Add player service`
8. `Add report strategies, factory and CSV export`
9. `Add console menu and wire up Program.cs`
10. `Add player and search tests`
11. `Add persistence and report tests`
12. `Add README and design document`

# 6. Agile board (Trello)

Lists: **Backlog**, **To Do**, **In Progress**, **Testing**, **Done**. Move cards as the work really happens.

| Card | Done when |
|---|---|
| Set up solution and repository | Solution builds; first commit pushed |
| Domain model | Invalid names, hours and scores are rejected |
| Repository and search | Duplicates rejected; ID and username search work |
| Persistence and logging | Missing and damaged files handled |
| Reports and CSV | Both reports display and export |
| Console menu | Every option reachable; bad input handled |
| Unit tests | All tests pass in Test Explorer |
| Debugging exercise | Screenshots and reflection finished |
| Design document | All evidence inserted |
| Screencast | MP4 of 10 minutes or less |

# 7. Debugging reflection (seeded defect)

This defect was introduced on purpose as a debugging exercise. To reproduce it, in `PlayerSearch.BinarySearchById` change `while (low <= high)` to `while (low < high)`.

**Symptom.** The test `RecordSession_AddsHoursAndKeepsHighestScore` fails with "No player with ID 1", although the player was just added.

**Investigation in Visual Studio 2026.**

1. Set a breakpoint (F9) on `return ~low;`. Right-click the test in Test Explorer and choose Debug.
2. In the Watch window add `id`, `low`, `high`, `sortedPlayers.Count` and `sortedPlayers[0].Id`. Expected values: 1, 0, 0, 1, 1. The wanted ID is at index 0, but the loop never examined it.
3. In the Call Stack window, read downwards: `BinarySearchById`, `FindById`, `GetPlayer`, `RecordSession`, then the test. This shows the failed lookup caused the error, not the recording logic.

**Cause.** `low` and `high` are both inclusive bounds, so the range still holds one item when they are equal. The `<` condition skips it.

**Fix.** Restore `while (low <= high)`.

**Verification.** Run all tests again; all should pass. When the defect was seeded during preparation, 18 of 35 test cases failed, and all 35 passed without it.

**Prevention.** Keep tests that search for the first and last items and for a list of one.

Add one or two sentences in your own words about what you learned after doing the exercise.

# 8. Testing summary
There are 22 test methods (35 cases with data rows), covering adding, updating, removing, duplicates, invalid input, search, sort, JSON round trip and recovery, logging, reports and CSV.

# 9. Screenshot evidence
Insert each screenshot under this heading with its caption.

1. Solution Explorer showing both projects.
2. Test Explorer with all tests passing.
3. Breakpoint hit with the Watch window visible.
4. Call Stack window during the same session.
5. GitHub commit history.
6. README as shown on GitHub.
7. Trello board part-way through the work.
8. Trello board at the end.
9. Running menu with a report on screen.
