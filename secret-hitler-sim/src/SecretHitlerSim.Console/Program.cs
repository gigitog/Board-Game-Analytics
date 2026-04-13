namespace SecretHitlerSim.ConsoleApp;

internal static class Program
{
    private static void Main(string[] args)
    {
        System.Console.WriteLine("SecretHitlerSim from Kostia started.");

        var config = new SecretHitlerSim.Core.Config.SimulationConfig
        {
            GamesCount = 1,
            BaseSeed = 12345,
            MinPlayers = 5,
            MaxPlayers = 10
        };

        var engine = new SecretHitlerSim.Core.Game.GameEngine();
        engine.RunSmokeTest();

        System.Console.WriteLine("Environment is OK.");
    }
}