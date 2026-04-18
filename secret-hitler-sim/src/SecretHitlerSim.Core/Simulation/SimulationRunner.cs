
using SH.GameLogic.Config;
using SH.GameLogic.Game;

namespace SH.GameLogic.Simulation;

public class SimulationRunner
{
    public void RunGames(SimulationConfig simConfig, GameRuleset ruleset)
    {
        
    }

    public void RunSingleGame(int seed, byte playerCount)
    {
        GameEngine gameEngine = new GameEngine();
        gameEngine.PlayGame(seed, playerCount);
    }
}
