namespace SH.GameLogic.Config;

public class SimulationConfig
{
    public int GamesCount { get; init; }
    public int BaseSeed { get; init; }   

    public SimulationConfig()
    {
        GamesCount = 1; // Default to 1 game per player count (5-10)
        BaseSeed = 12345; // Default seed for reproducibility
        ConsoleWriter.Log(this, "SimulationConfig initialized with default values");
    }
}