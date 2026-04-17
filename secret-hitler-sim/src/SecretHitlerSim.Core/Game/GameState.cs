namespace SecretHitlerSim.Core.Game;

public class GameState
{
    public int GameId;
    public int Seed;
    public byte PlayerCount;
    public byte AliveCount;
    public int Round;
    public GamePhase Phase;
    public byte PresidentIndex;
    public byte? PendingSpecialElectionPresidentIndex;
    public byte LastElectedPresidentIndex;
    public byte LastElectedChancellorIndex;
    public byte ElectionFailures;
    public byte LiberalPolicies;
    public byte FascistPolicies;
    public bool GameOver;
    public PartyType Winner;
    public WinReasonType WinReason;
    // public PlayerSlot[] Players = new PlayerSlot[10];
    // public PolicyDeck Deck;
    // public GovernmentState government;

    // public GameState()
    // {
    //     Players = new PlayerSlot[10];
    //     Deck = new PolicyDeck();
    //     government = new GovernmentState();
    // }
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
