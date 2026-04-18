using SH.GameLogic.Game;

public class Player
{
    public int PlayerId { private get; init;}
    public RoleType Role { private get; init;}
    public PartyType Party { private get; init;}
    public PlayerStatus Status{ private get; init;}
    public bool WasLastElectedPresident{ get; set;}
    public bool WasLastElectedChancellor { get; set;}
    public bool HasBeenInvestigated { get; set;}
    public bool HasBeenExecuted { get; set;}
    public bool IsAlive => Status == PlayerStatus.Alive;
    public bool IsHitler => Role == RoleType.Hitler;

    // This will store the player's beliefs about the other players in the game, which will be updated as the game progresses. 
    // We can use this information to make informed decisions during the game, such as who to vote for or who to investigate.
    public List<Opponent> Opponents { get; set;} 
    public IPlayerStrategy Strategy { get; set;}

    public Player(int playerId, RoleType role, PartyType party, IPlayerStrategy strategy)
    {
        PlayerId = playerId;
        Role = role;
        Party = party;
        Strategy = strategy;
        Status = PlayerStatus.Alive;
        WasLastElectedPresident = false;
        WasLastElectedChancellor = false;
        HasBeenInvestigated = false;
        HasBeenExecuted = false;
        Opponents = new List<Opponent>();
    }

    public override string ToString()
    {
        return $"Player {PlayerId} - Role: {Role}, Party: {Party}, Status: {Status} - Last President: {WasLastElectedPresident}, Last Chancellor: {WasLastElectedChancellor}, Investigated: {HasBeenInvestigated}";
    }
}