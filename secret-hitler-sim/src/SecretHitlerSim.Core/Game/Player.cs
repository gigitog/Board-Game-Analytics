using SecretHitlerSim.Core.Game;

public class Player
{
    public int PlayerId { get; init;}
    public RoleType SecretRole { get; init;}
    public Affiliation Party { get; init;}
    public PlayerStatus Status{ get; init;}
    public bool WasLastElectedPresident{ get; set;}
    public bool WasLastElectedChancellor { get; set;}
    public bool HasBeenInvestigated { get; set;}
    // TODO PlayerMemory Memory { get; set;}
    // IPlayerStrategy Strategy { get; set;}
}