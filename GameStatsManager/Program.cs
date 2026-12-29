using GameStatsManager.Persistence;
using GameStatsManager.Reports;
using GameStatsManager.Repositories;
using GameStatsManager.Services;
using GameStatsManager.UI;

// Composition root: build the objects, connect them, start the menu.
var paths = DataPaths.Locate(AppContext.BaseDirectory);
var logger = new FileActionLogger(paths.LogFile);
var repository = new PlayerRepository();
var players = new PlayerService(repository, new JsonPlayerStore(paths.PlayersFile), logger);
var reports = new ReportService(repository, new ReportFactory(), new CsvReportExporter(paths.ReportsFolder), logger);

new ConsoleMenu(players, reports, Console.In, Console.Out).Run();
