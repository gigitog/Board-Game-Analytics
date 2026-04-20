using SH.GameLogic.Config;
using SH.GameLogic.Game;
using SH.GameLogic.Simulation;

namespace SH.Simulation;

internal static class Program
{
    private static void Main(string[] args)
    {
        ConsoleWriter.ImportantSeparator();
        ConsoleWriter.Important(nameof(Program), "START!");
        ConsoleWriter.ImportantSeparator();

        var config = new SimulationConfig
        {
            GamesCount = 1, // (1) means it will be multiplied by 6. We are testing (1) game time for 5, 6, 7, 8, 9 and 10 players
            BaseSeed = 1000
        };

        // Setup logging based on the num of games to avoid overwhelming the console with too much output
        if (config.GamesCount > 5) ConsoleWriter.IsEnabled = false;

        SimulationRunner runner = new SimulationRunner();
        runner.RunGames(config, new GameRuleset());

        Console.WriteLine($"GamesCount = {config.GamesCount}");
    }
}