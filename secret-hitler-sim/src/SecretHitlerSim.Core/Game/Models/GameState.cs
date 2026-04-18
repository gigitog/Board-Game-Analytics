namespace SH.GameLogic.Game;

public class GameState
{
    public int GameId;
    public int Seed;
    public byte PlayerCount; // Total number of players in the game. Defaults are 5-10
    public List<Player> Players;
    public List<Player> AlivePlayers => Players.Where(p => p.IsAlive).ToList();
    
    // we need alive count to determine game mechanics like elegibility.
    public byte AliveCount => (byte)AlivePlayers.Count;

    // Round logic
    public int Round;
    public GamePhase Phase;
    public byte PresidentIndex;
    public byte? PendingSpecialElectionPresidentIndex;
    public byte LastElectedPresidentIndex;
    public byte LastElectedChancellorIndex;
    public byte ElectionFailures;

    // Board logic
    public IBoard Board;
    public byte LiberalPoliciesEnacted {get => Board.LiberalPoliciesEnacted;}
    public byte FascistPoliciesEnacted {get => Board.FascistPoliciesEnacted;}
    public bool GameOver;
    public PartyType Winner;
    public WinReasonType WinReason;
    public PolicyDeck Deck;
    // public GovernmentState government;

    // public GameState()
    // {
    //     Players = new PlayerSlot[10];
    //     Deck = new PolicyDeck();
    //     government = new GovernmentState();
    // }

    public GameState(int gameId, int seed, byte playerCount, List<Player> players, IBoard board)
    {
        GameId = gameId;
        Seed = seed;
        PlayerCount = playerCount;
        Players = players;
        Board = board;
        Deck = new PolicyDeck(seed);
    }
}

public class GovernmentState
{
    public byte PresidentialCandidateId;
    public byte ChancellorCandidateId;
    public byte ElectedPresidentId;
    public byte ElectedChancellorId;
    public bool IsGovernmentElected;
    public bool IsSpecialElection; // Dont know what this is for yet, but it is a game mechanic that we will need to support
}