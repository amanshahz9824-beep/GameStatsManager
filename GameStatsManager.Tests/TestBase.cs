using GameStatsManager.Persistence;
using GameStatsManager.Reports;
using GameStatsManager.Repositories;
using GameStatsManager.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GameStatsManager.Tests;

/// <summary>Gives every test its own temporary folder and a fresh set of objects.</summary>
public abstract class TestBase
{
    protected string Folder = null!;
    protected PlayerRepository Repository = null!;
    protected PlayerService Players = null!;
    protected ReportService Reports = null!;

    protected string JsonFile => Path.Combine(Folder, "players.json");
    protected string LogFile => Path.Combine(Folder, "actions.log");

    [TestInitialize]
    public void SetUp()
    {
        Folder = Path.Combine(Path.GetTempPath(), "gsm-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Folder);
        var logger = new FileActionLogger(LogFile);
        Repository = new PlayerRepository();
        Players = new PlayerService(Repository, new JsonPlayerStore(JsonFile), logger);
        Reports = new ReportService(Repository, new ReportFactory(),
            new CsvReportExporter(Path.Combine(Folder, "reports")), logger);
    }

    [TestCleanup]
    public void CleanUp()
    {
        if (Directory.Exists(Folder)) Directory.Delete(Folder, recursive: true);
    }
}
