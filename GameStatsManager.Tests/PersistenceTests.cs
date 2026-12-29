using GameStatsManager.Persistence;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GameStatsManager.Tests;

[TestClass]
public class PersistenceTests : TestBase
{
    [TestMethod]
    public void SaveThenLoad_RestoresPlayersAndStats()
    {
        Players.AddPlayer("alice");
        Players.RecordSession(1, "Star Quest", 2.5, 700);
        Players.Save();
        Players.RemovePlayer(1);

        var result = Players.Load();

        Assert.AreEqual(LoadStatus.Loaded, result.Status);
        Assert.AreEqual(700L, Players.GetPlayer(1).TopScore);
        Assert.AreEqual(2.5, Players.GetPlayer(1).TotalHours, 0.0001);
    }

    [TestMethod]
    public void Load_MissingFile_ReportsMissingAndKeepsMemory()
    {
        Players.AddPlayer("alice");

        var result = Players.Load();

        Assert.AreEqual(LoadStatus.FileMissing, result.Status);
        Assert.AreEqual(1, Repository.Count);
    }

    [DataTestMethod]
    [DataRow("{ not json")]
    [DataRow("")]
    [DataRow("null")]
    [DataRow("[null]")]
    [DataRow("[{\"Id\":-1,\"Username\":\"alice\"}]")]
    [DataRow("[{\"Id\":1,\"Username\":\"alice\"},{\"Id\":1,\"Username\":\"bob\"}]")]
    [DataRow("[{\"Id\":1,\"Username\":\"alice\",\"Games\":[null]}]")]
    public void Load_BadData_IsReportedAndBackedUp(string content)
    {
        File.WriteAllText(JsonFile, content);

        var result = Players.Load();

        Assert.AreEqual(LoadStatus.Corrupt, result.Status);
        var backups = Directory.GetFiles(Folder, "*.bak");
        Assert.AreEqual(1, backups.Length);
        Assert.AreEqual(content, File.ReadAllText(backups[0]));
    }
}
