# Screencast script (target 9:30, limit 10:00)

Use these as speaking notes and say them in your own words. Before recording: build the solution, open Test Explorer, and copy `Data/players.json` somewhere safe.

| Time | Show | Say |
|---|---|---|
| 0:00-0:40 | Solution Explorer | Your name, module, Scenario 1, the two projects and folders. |
| 0:40-1:30 | `Program.cs`, class diagram | Program.cs only wires objects. Menu, services, data layers. |
| 1:30-2:20 | `EntityBase`, `Player` | Abstract base, override of `Describe`, private list, validation. |
| 2:20-2:50 | F5, main menu | Data loads from JSON at start-up. |
| 2:50-3:50 | Options 1 and 2 | Add `LunaByte`; record 2 hours, score 900. Then try `lunabyte` and 30 hours to show errors. |
| 3:50-4:30 | Options 4 and 5 | ID uses binary search, O(log n). `night` shows the partial linear search. Show `PlayerSearch`. |
| 4:30-5:20 | Options 6, 8, 9 | Sort by activity; merge sort with `IComparer`. Export one report and open the CSV. |
| 5:20-6:00 | Option 10, `players.json`, `actions.log` | Show the new player in JSON and the appended log lines. Exit. |
| 6:00-6:50 | Replace `players.json` contents with `{bad`, run | Show the warning and the `.bak` copy. Exit, restore your copy. |
| 6:50-8:20 | `IPlayerRepository`, `IReportStrategy`, `ReportFactory` | Repository: services never touch the collections. Strategy: a new report is a new class. Factory: one place picks it. Give one trade-off for each. |
| 8:20-9:10 | Test > Run All Tests | All pass. Point out one duplicate test and one JSON recovery test. |
| 9:10-9:30 | Debugging screenshot | Seeded defect, how Watch and Call Stack found it, the fix. |
