using GameStatsManager.Algorithms;
using GameStatsManager.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GameStatsManager.Tests;

[TestClass]
public class SearchAndSortTests : TestBase
{
    [TestMethod]
    public void FindById_FindsFirstMiddleAndLast()
    {
        foreach (int id in new[] { 30, 10, 50, 20, 40 }) Players.AddPlayer($"user{id}", id);

        foreach (int id in new[] { 10, 30, 50 })
            Assert.AreEqual(id, Repository.FindById(id)?.Id);
        Assert.IsNull(Repository.FindById(35));
    }

    [TestMethod]
    public void BinarySearch_MissingId_ReturnsInsertionPoint()
    {
        var sorted = new List<Player> { new(10, "aaa"), new(30, "bbb") };

        Assert.AreEqual(1, ~PlayerSearch.BinarySearchById(sorted, 20));
        Assert.AreEqual(2, ~PlayerSearch.BinarySearchById(sorted, 99));
    }

    [TestMethod]
    public void SearchByUsername_MatchesPartialTextIgnoringCase()
    {
        Players.AddPlayer("DragonSlayer");
        Players.AddPlayer("night_dragon");
        Players.AddPlayer("pixel");

        Assert.AreEqual(2, Players.SearchByUsername("DRAGON").Count);
        Assert.AreEqual(0, Players.SearchByUsername("zzz").Count);
        Assert.AreEqual(0, Players.SearchByUsername("   ").Count);
    }

    [TestMethod]
    public void MergeSort_SortsWithoutChangingInput()
    {
        var input = new List<int> { 5, 1, 4, 1, 3 };

        var sorted = MergeSort.Sort(input, Comparer<int>.Default);

        CollectionAssert.AreEqual(new[] { 1, 1, 3, 4, 5 }, sorted);
        CollectionAssert.AreEqual(new[] { 5, 1, 4, 1, 3 }, input);
    }

    [TestMethod]
    public void GetAllByActivity_OrdersByHoursThenName()
    {
        Players.AddPlayer("zed");
        Players.AddPlayer("amy");
        Players.AddPlayer("bob");
        Players.RecordSession(1, "G", 2, 0);
        Players.RecordSession(2, "G", 2, 0);
        Players.RecordSession(3, "G", 9, 0);

        var names = Players.GetAllByActivity().Select(p => p.Username).ToList();

        CollectionAssert.AreEqual(new[] { "bob", "amy", "zed" }, names);
    }
}
