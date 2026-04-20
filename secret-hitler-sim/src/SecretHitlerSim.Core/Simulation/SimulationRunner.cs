
using SH.GameLogic.Config;
using SH.GameLogic.Game;

namespace SH.GameLogic.Simulation;

public class SimulationRunner
{
    public void RunGames(SimulationConfig simConfig, GameRuleset ruleset)
    {
        
        // gameEngine.PlayGames(gameNumber,seed, ruleset.PlayerCount);
        for (int i = 0; i < simConfig.GamesCount; i++)
        {
            GameEngine gameEngine = new GameEngine();
            gameEngine.PlayGame(i, simConfig.BaseSeed + i, 5); // Increment seed for each game to ensure different randomness
        }
    }

    public void RunSingleGame(int gameId, int seed, byte playerCount)
    {
        
    }
}
