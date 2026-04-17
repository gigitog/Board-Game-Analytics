namespace SecretHitlerSim.Core.Game;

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

public enum PlayerStatus
{
    Alive, Executed
}