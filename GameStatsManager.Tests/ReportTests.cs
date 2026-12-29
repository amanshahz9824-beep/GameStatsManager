using GameStatsManager.Exceptions;
using GameStatsManager.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GameStatsManager.Tests;

[TestClass]
public class ReportTests : TestBase
{
    private void Seed()
    {
        Players.AddPlayer("alice");
        Players.AddPlayer("bob");
        Players.RecordSession(1, "Star Quest", 3, 900);
        Players.RecordSession(2, "Maze, \"Deluxe\"", 8, 400);
    }

    [TestMethod]
    public void MostActiveReport_RanksByTotalHoursAndHonoursLimit()
    {
        Seed();

        var report = Reports.Generate(ReportType.MostActive, 1);

        Assert.AreEqual(1, report.Rows.Count);
        Assert.AreEqual("bob", report.Rows[0][2]);
    }

    [TestMethod]
    public void TopScoreReport_RanksHighestFirst()
    {
        Seed();

        var report = Reports.Generate(ReportType.TopScores);

        Assert.AreEqual("alice", report.Rows[0][2]);
        Assert.AreEqual("900", report.Rows[0][4]);
    }

    [TestMethod]
    public void Report_InvalidLimit_Throws()
    {
        Assert.ThrowsException<ValidationException>(() => Reports.Generate(ReportType.TopScores, 0));
    }

    [TestMethod]
    public void Export_WritesHeaderAndEscapedCsv()
    {
        Seed();

        string path = Reports.Export(Reports.Generate(ReportType.TopScores));

        var lines = File.ReadAllLines(path);
        Assert.AreEqual("Rank,ID,Username,Game,High Score", lines[0]);
        StringAssert.Contains(lines[2], "\"Maze, \"\"Deluxe\"\"\"");
    }

    [TestMethod]
    public void CsvEscape_NeutralisesFormulas()
    {
        Assert.AreEqual("'=1+1", CsvReportExporter.Escape("=1+1"));
    }
}
