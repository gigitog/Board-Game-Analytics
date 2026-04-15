using SecretHitlerSim.Core.Config;
using SecretHitlerSim.Core.Game;

namespace SecretHitlerSim.ConsoleApp;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("SecretHitlerSim started.");

        var config = new SimulationConfig
        {
            GamesCount = 1, // (1) means it will be multiplied by 6. We are testing (1) game time for 5, 6, 7, 8, 9 and 10 players
            BaseSeed = 1
        };

        var engine = new GameEngine();
        engine.RunSmokeTest();

        Console.WriteLine($"GamesCount = {config.GamesCount}");
    }
}