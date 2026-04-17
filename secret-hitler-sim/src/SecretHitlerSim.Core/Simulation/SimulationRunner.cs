
using SecretHitlerSim.Core.Config;
using SecretHitlerSim.Core.Game;

namespace SecretHitlerSim.Core.Simulation;

public class SimulationRunner
{
    public void RunGames(SimulationConfig simConfig, GameRuleset ruleset)
    {
        
    }

    public void RunSingleGame()
    {
        GameEngine gameEngine = new GameEngine();
        gameEngine.StartGame(123); // We will want to pass in a seed here eventually, but for now we can just hardcode it
    }
}
