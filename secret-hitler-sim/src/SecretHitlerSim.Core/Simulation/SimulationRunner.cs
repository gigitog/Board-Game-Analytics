
using SH.GameLogic.Config;
using SH.GameLogic.Game;

namespace SH.GameLogic.Simulation;

public class SimulationRunner
{
    public void RunGames(SimulationConfig simConfig, GameRuleset ruleset)
    {
        ConsoleWriter.Important(this,$"We are running {simConfig.GamesCount} games");
        // gameEngine.PlayGames(gameNumber,seed, ruleset.PlayerCount);
        for (int i = 0; i < simConfig.GamesCount; i++)
        {
            ConsoleWriter.Separator();
            ConsoleWriter.Log(this,$"Starting game {i + 1} with seed {simConfig.BaseSeed + i}"); 

            GameEngine gameEngine = new GameEngine(i, simConfig.BaseSeed + i, 5); // Increment seed for each game to ensure different randomness
            gameEngine.PlayGame(); 
            
            ConsoleWriter.Separator();
        }
    }

    public void RunSingleGame(int gameId, int seed, byte playerCount)
    {
        
    }
}
