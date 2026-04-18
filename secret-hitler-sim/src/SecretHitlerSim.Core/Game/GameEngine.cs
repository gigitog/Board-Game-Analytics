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

    public void PlayGame(int seed, byte playerCount)
    {
        PrepareGame(seed, playerCount);
        // Main game loop
        while (!gameState.GameOver)
        {
            // Process game phases: Election, Legislative, Executive, Discussion
            // Update game state based on player actions and game rules
            // Check for win conditions after each phase
        }
    }

    private void PrepareGame(int seed, byte playerCount)
    {
        // Initialize game state, shuffle decks, assign roles, etc.
        IBoard board = new DefaultBoard(playerCount);

        gameState = new GameState(1, 1, playerCount, CreatePlayers(playerCount), board);
    }

    private List<Player> CreatePlayers(byte playerCount)
    {
        List<Player> players = new List<Player>();
        Player player1 = new Player(1, RoleType.Hitler, PartyType.Fascist, new DefaultFascistStrategy());
        players.Add(player1);
        return players;
    }
}