namespace SH.GameLogic.Game;

public enum PolicyType
{
    Fascist,
    Liberal
}

public enum PartyType
{
    Fascist,
    Liberal
}

public enum RoleType
{
    Fascist,
    Liberal,
    Hitler
}

public enum Vote
{
    Yes,
    No
}

public enum Position
{
    President,
    Chancellor
}

public enum GamePhase
{
    Setup,
    Election,
    Legislative,
    Executive,
    Discussion,
    Finished
}

public enum WinReasonType
{
    FiveLiberalPolicies, SixFascistPolicies, HitlerElectedChancellor, HitlerExecuted
}

public enum GameResult
{
    Ongoing,
    LiberalWin,
    FascistWin
}

public enum PlayerStatus
{
    Alive, Executed
}

public enum PresidentialPower
{
    None,
    InvestigateLoyalty,
    CallSpecialElection,
    PolicyPeek,
    Execution
}