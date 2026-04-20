using SH.GameLogic.Config;
using SH.GameLogic.Game;
using SH.GameLogic.Simulation;

namespace SH.Simulation;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("SecretHitlerSim started.");

        var config = new SimulationConfig
        {
            GamesCount = 15, // (1) means it will be multiplied by 6. We are testing (1) game time for 5, 6, 7, 8, 9 and 10 players
            BaseSeed = 12344
        };

        SimulationRunner runner = new SimulationRunner();
        runner.RunGames(config, new GameRuleset());

        Console.WriteLine($"GamesCount = {config.GamesCount}");
    }
}