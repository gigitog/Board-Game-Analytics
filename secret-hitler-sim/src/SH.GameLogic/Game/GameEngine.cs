using System.Xml.Linq;
using SH.GameLogic.Config;

namespace SH.GameLogic.Game;

// Game engine will be responsible for managing the game state, processing player actions, 
// and enforcing the game rules. It will interact with the strategies to determine player decisions 
// and will also handle the flow of the game phases.
/*
1. Setup
- Create Players
- Give them roles and strategies
- Create Board and Deck
- choose first presdent
2. Main Game Loop
- Election Phase
    - Nomination
    - Voting
    - If election fails, increase election failure counter and check for chaos
- Legislative Phase
    - President draws 3 cards
    - President discards 1 card and gives 2 to Chancellor
    - Chancellor discards 1 card and enacts the remaining card
- Executive Phase

*/
public class GameEngine
{
    private GameState gameState;
    private byte maxRounds = 5;

    public GameEngine(int gameId, int seed, byte playerCount, GameRuleset ruleset)
    {
        PrepareGame(gameId,seed, playerCount, ruleset);
    }

    public void RunSmokeTest()
    {
        System.Console.WriteLine("This is our smoke test 1213");
    }

    public void PlayGame()
    {
        ConsoleWriter.Log(this, $"Starting game {gameState.GameId} with seed {gameState.Seed} and player count {gameState.PlayerCount}");
        byte debugCounter = 0;
        
        // Main game loop
        gameState.Round--;

        ConsoleWriter.Separator();
        while (!gameState.GameOver)
        {
            gameState.Round++;

            ConsoleWriter.RoundStart(gameState.GameId, gameState.Round, gameState.PresidentIndex);
            debugCounter++;
            if (debugCounter > maxRounds)
            {
                break;
                throw new Exception($"more than {maxRounds} itierations, likely an infinite loop. Check game logic.");
                
            }

            

            // Process game phases: Election, Legislative, Executive, Discussion
            ConsoleWriter.Section("Election Phase", 2);
            ConsoleWriter.ElectionResult(1, 2, true, 0);
            ConsoleWriter.Section("Legislative Phase", 2);
            ConsoleWriter.DrawCards(gameState.Deck.PeekThree());
            ConsoleWriter.PolicyEnacted("Liberal", gameState.Deck.TotalLiberal, gameState.Deck.TotalFascist);
            ConsoleWriter.Section("Executive Phase", 2);
            // Update game state based on player actions and game rules
            // Check for win conditions after each phase
            
        }
        ConsoleWriter.Success($"Game {gameState.GameId} ended after {gameState.Round} rounds. Winner: {gameState.Winner}", 1);
        ConsoleWriter.GameResult(gameState.GameId,  PartyType.Liberal.ToString(), "Normal End", gameState.Round);
    }

    private void PrepareGame(int gameId, int seed, byte playerCount, GameRuleset ruleset)
    {
        // Initialize game state, shuffle decks, assign roles, etc.
        ConsoleWriter.Separator();
        ConsoleWriter.Log(this, $"Preparing game {gameId} with seed {seed} and player count {playerCount}");
        IBoard board = new DefaultBoard(playerCount);
        List<Player> players = CreatePlayers(playerCount);
        gameState = new GameState(gameId, seed, playerCount, players, board);
        ConsoleWriter.Log(this, $"Game is prepared. Players are: {string.Join(", ", players.Select(p => $"{p.PlayerId}({p.Role})"))}");
    }

    private List<Player> CreatePlayers(byte playerCount)
    {
        List<Player> players = new List<Player>();
        for (byte i = 1; i < playerCount; i++)
        {
        
        }
        Player player1 = new Player(1, RoleType.Hitler, PartyType.Fascist, new DefaultFascistStrategy());
        players.Add(player1);
        return players;
    }
}