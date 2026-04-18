using SH.GameLogic.Game;

public class DefaultBoard : IBoard
{
    public byte LiberalPoliciesEnacted { get; private set; } = 0;
    public byte FascistPoliciesEnacted { get; private set; } = 0;
    public byte PlayerCount { get; }

    public DefaultBoard(byte playerCount)
    {
        PlayerCount = playerCount;
    }

    public void EnactPolicy(PolicyType type)
    {
        // Temporal debug
        byte maxLiberalPolicies = 5;
        byte maxFascistPolicies = 6;

        if (type == PolicyType.Liberal  && LiberalPoliciesEnacted >= maxLiberalPolicies)
            throw new InvalidOperationException($"Cannot enact more than {maxLiberalPolicies}");

        if (type == PolicyType.Fascist && FascistPoliciesEnacted >= maxFascistPolicies)
            throw new InvalidOperationException($"Cannot enact more than {maxFascistPolicies}");

        if (type == PolicyType.Liberal)
            LiberalPoliciesEnacted++;
        else
            FascistPoliciesEnacted++;
    }

    // Какая способность открывается при текущем кол-ве фашистских политик
    public PresidentialPower GetCurrentPower()
    {
        return PlayerCount switch
        {
            5 or 6 => FascistPoliciesEnacted switch
            {
                3 => PresidentialPower.PolicyPeek,
                4 => PresidentialPower.Execution,
                5 => PresidentialPower.Execution,
                _ => PresidentialPower.None
            },
            7 or 8 => FascistPoliciesEnacted switch
            {
                2 => PresidentialPower.InvestigateLoyalty,
                3 => PresidentialPower.CallSpecialElection,
                4 => PresidentialPower.Execution,
                5 => PresidentialPower.Execution,
                _ => PresidentialPower.None
            },
            9 or 10 => FascistPoliciesEnacted switch
            {
                1 => PresidentialPower.InvestigateLoyalty,
                2 => PresidentialPower.InvestigateLoyalty,
                3 => PresidentialPower.CallSpecialElection,
                4 => PresidentialPower.Execution,
                5 => PresidentialPower.Execution,
                _ => PresidentialPower.None
            },
            _ => PresidentialPower.None
        };
    }

    public bool IsVetoPowerUnlocked => FascistPoliciesEnacted >= 5;

    public override string ToString() =>
        $"Liberal: {LiberalPoliciesEnacted}/5 | Fascist: {FascistPoliciesEnacted}/6";
}

public interface IBoard
{
    public byte LiberalPoliciesEnacted { get; }
    public byte FascistPoliciesEnacted { get; }
    public byte PlayerCount { get; }

    public PresidentialPower GetCurrentPower();
    public bool IsVetoPowerUnlocked { get; }
    public void EnactPolicy(PolicyType type);
}