using System.Xml.Linq;

namespace SH.GameLogic.Game;

// Game engine will be responsible for managing the game state, processing player actions, 
// and enforcing the game rules. It will interact with the strategies to determine player decisions 
// and will also handle the flow of the game phases.
public class GameEngine
{
    private GameState gameState;

    public void RunSmokeTest()
    {
        System.Console.WriteLine("This is our smoke test 1213");
    }

    public void PlayGame(int gameId, int seed, byte playerCount)
    {
        ConsoleWriter.Log(this, $"Starting game {gameId} with seed {seed} and player count {playerCount}");
        PrepareGame(gameId,seed, playerCount);
        byte debugCounter = 0;
        
        // Main game loop
        
        while (!gameState.GameOver)
        {
            ConsoleWriter.RoundStart(gameState.GameId, gameState.Round, gameState.PresidentIndex);
            debugCounter++;
            if (debugCounter > 30)
            {
                break;
                throw new Exception("more than 30 itierations, likely an infinite loop. Check game logic.");
                
            }

            gameState.Round++;

            
            // Process game phases: Election, Legislative, Executive, Discussion
            // Update game state based on player actions and game rules
            // Check for win conditions after each phase
        }
    }

    private void PrepareGame(int gameId, int seed, byte playerCount)
    {
        // Initialize game state, shuffle decks, assign roles, etc.
        ConsoleWriter.Log(this, $"Preparing game {gameId} with seed {seed} and player count {playerCount}");
        IBoard board = new DefaultBoard(playerCount);

        gameState = new GameState(gameId, seed, playerCount, CreatePlayers(playerCount), board);
    }

    private List<Player> CreatePlayers(byte playerCount)
    {
        List<Player> players = new List<Player>();
        Player player1 = new Player(1, RoleType.Hitler, PartyType.Fascist, new DefaultFascistStrategy());
        players.Add(player1);
        return players;
    }
}