using SH.GameLogic.Config;
using SH.GameLogic.Game;

namespace SH.Simulation;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("SecretHitlerSim started.");

        var config = new SimulationConfig
        {
            GamesCount = 1, // (1) means it will be multiplied by 6. We are testing (1) game time for 5, 6, 7, 8, 9 and 10 players
            BaseSeed = 10
        };

        var engine = new GameEngine();
        engine.RunSmokeTest();
        engine.PlayGame(config.BaseSeed, 5); // Test with 5 players

        Console.WriteLine($"GamesCount = {config.GamesCount}");
    }
}