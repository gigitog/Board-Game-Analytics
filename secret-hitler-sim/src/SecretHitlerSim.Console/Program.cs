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
            GamesCount = 1,
            BaseSeed = 12345,
            MinPlayers = 5,
            MaxPlayers = 10
        };

        var engine = new GameEngine();
        engine.RunSmokeTest();

        Console.WriteLine($"GamesCount = {config.GamesCount}");
        Console.WriteLine("Environment is OK 2.");
    }
}