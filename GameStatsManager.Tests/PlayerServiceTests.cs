using GameStatsManager.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GameStatsManager.Tests;

[TestClass]
public class PlayerServiceTests : TestBase
{
    [TestMethod]
    public void AddPlayer_AssignsSequentialIds()
    {
        Assert.AreEqual(1, Players.AddPlayer("alice").Id);
        Assert.AreEqual(2, Players.AddPlayer("bob").Id);
    }

    [TestMethod]
    public void AddPlayer_DuplicateUsernameIgnoringCase_Throws()
    {
        Players.AddPlayer("Alice");
        Assert.ThrowsException<DuplicatePlayerException>(() => Players.AddPlayer("ALICE"));
        Assert.AreEqual(1, Repository.Count);
    }

    [TestMethod]
    public void AddPlayer_DuplicateId_ThrowsAndDoesNotReserveName()
    {
        Players.AddPlayer("alice", 5);
        Assert.ThrowsException<DuplicatePlayerException>(() => Players.AddPlayer("bob", 5));
        Assert.AreEqual(6, Players.AddPlayer("bob").Id);
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("ab")]
    [DataRow("has space")]
    [DataRow("=cmd")]
    public void AddPlayer_InvalidUsername_Throws(string name)
    {
        Assert.ThrowsException<ValidationException>(() => Players.AddPlayer(name));
        Assert.AreEqual(0, Repository.Count);
    }

    [TestMethod]
    public void RecordSession_AddsHoursAndKeepsHighestScore()
    {
        Players.AddPlayer("alice");
        Players.RecordSession(1, "Star Quest", 2, 500);
        Players.RecordSession(1, "star quest", 1.5, 300);

        var record = Players.GetPlayer(1).FindGame("Star Quest")!;
        Assert.AreEqual(3.5, record.HoursPlayed, 0.0001);
        Assert.AreEqual(500L, record.HighScore);
    }

    [DataTestMethod]
    [DataRow(0d, 10L)]
    [DataRow(-1d, 10L)]
    [DataRow(25d, 10L)]
    [DataRow(double.NaN, 10L)]
    [DataRow(1d, -5L)]
    public void RecordSession_InvalidValues_ThrowAndChangeNothing(double hours, long score)
    {
        Players.AddPlayer("alice");
        Assert.ThrowsException<ValidationException>(() => Players.RecordSession(1, "Star Quest", hours, score));
        Assert.AreEqual(0, Players.GetPlayer(1).Games.Count);
    }

    [TestMethod]
    public void CorrectRecord_OverwritesTotals()
    {
        Players.AddPlayer("alice");
        Players.RecordSession(1, "Star Quest", 5, 900);
        Players.CorrectRecord(1, "Star Quest", 4, 800);

        Assert.AreEqual(4, Players.GetPlayer(1).TotalHours, 0.0001);
        Assert.AreEqual(800L, Players.GetPlayer(1).TopScore);
    }

    [TestMethod]
    public void RemovePlayer_DeletesAndFreesUsername()
    {
        Players.AddPlayer("alice");
        Players.RemovePlayer(1);

        Assert.ThrowsException<PlayerNotFoundException>(() => Players.GetPlayer(1));
        Players.AddPlayer("alice");
        Assert.AreEqual(1, Repository.Count);
    }

    [TestMethod]
    public void Actions_AreAppendedToLog()
    {
        Players.AddPlayer("alice");
        Players.AddPlayer("bob");

        var lines = File.ReadAllLines(LogFile);
        Assert.AreEqual(2, lines.Length);
        StringAssert.Contains(lines[0], "ADD player #1 alice");
        StringAssert.Contains(lines[1], "ADD player #2 bob");
    }
}
