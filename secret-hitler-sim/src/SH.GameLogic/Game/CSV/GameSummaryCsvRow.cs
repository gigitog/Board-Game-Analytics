
public class GameSummayCsvRow : IGameListener
{
    public int GameId { get; set; }
    public int Seed { get; set; }
    public int PlayerCount { get; set; }
    public string Winner { get; set; }
    public string WinReason { get; set; }
    public int RoundsCount { get; set; }
    public int LiberalPolicies { get; set; }
    public int FascistPolicies { get; set; }
    public int AliveAtEnd { get; set; }
    public int HitlerPlayer { get; set; }
    public int TotalElectionFailures { get; set; }
    public int TotalChaosEvents { get; set; }
    public int TotalExecutions { get; set; }
    public int TotalInvestigations { get; set; }
    public int TotalSpecialElections { get; set; }
    public bool VetoUnlocked { get; set; }
}