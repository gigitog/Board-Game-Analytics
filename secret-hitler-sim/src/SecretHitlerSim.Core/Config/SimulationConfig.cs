namespace SecretHitlerSim.Core.Config;

public sealed class SimulationConfig
{
    public int GamesCount { get; init; }
    public int BaseSeed { get; init; }
    public int MinPlayers { get; init; }
    public int MaxPlayers { get; init; }
}