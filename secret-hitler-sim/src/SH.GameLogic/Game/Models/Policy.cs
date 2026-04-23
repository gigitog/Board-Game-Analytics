using SH.GameLogic.Game;
public class Policy
{
    

    public PolicyType Type { get; init;}
    public bool IsEnacted { get; set;}
    public byte EnactedRound { get; set;}

    public Policy(PolicyType type)
    {
        Type = type;
    }
}

