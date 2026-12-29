namespace GameStatsManager.Persistence;

/// <summary>Finds the Data folder beside the .sln, wherever the program is run from.</summary>
public sealed record DataPaths(string Root)
{
    public string PlayersFile => Path.Combine(Root, "players.json");
    public string LogFile => Path.Combine(Root, "actions.log");
    public string ReportsFolder => Path.Combine(Root, "reports");

    public static DataPaths Locate(string startFolder)
    {
        for (var folder = new DirectoryInfo(startFolder); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "GameStatsManager.sln")))
                return new DataPaths(Path.Combine(folder.FullName, "Data"));
        }
        return new DataPaths(Path.Combine(startFolder, "Data"));
    }
}
