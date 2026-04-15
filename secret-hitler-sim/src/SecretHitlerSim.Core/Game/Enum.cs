namespace SecretHitlerSim.Core.Game;

public enum Affiliation
{
    Fascist,
    Liberal
}

public enum Vote
{
    Yes,
    No
}

public enum RoleType
{
    NonHitler,
    Hitler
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