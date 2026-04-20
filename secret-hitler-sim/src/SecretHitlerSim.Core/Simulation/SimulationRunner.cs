
using SH.GameLogic.Config;
using SH.GameLogic.Game;

namespace SH.GameLogic.Simulation;

public class SimulationRunner
{
    public void RunGames(int gameNumber, int seed, SimulationConfig simConfig, GameRuleset ruleset)
    {
        GameEngine gameEngine = new GameEngine();
        // gameEngine.PlayGames(gameNumber,seed, ruleset.PlayerCount);
    }

    public void RunSingleGame(int gameId, int seed, byte playerCount)
    {
        
    }
}
