public class RoundCsvRow
{
    public int GameId { get; set; }
    public byte Round { get; set; }
    public byte PlayerAliveCount { get; set; }

    // Election phase
    public byte PresidentIndex { get; set; }
    public byte ChancellorIndex { get; set; }
    /*
    For analysis of how different roles perform as president and chancellor, and how they influence the game
    Trace the percent of enacted policies from:
    liberals (70% Liberal 30% Fascist)
    fascists (40% Liberal 60% Fascist)
    hitler (65% Liberal 35% Fascist)
    The Numbers above are just examples
    */
    public string PresidentRole { get; set; } 
    public string ChancellorRole { get; set; }
    public short JaVotes { get; set; }
    public short NeinVotes { get; set; }
    public bool ElectionSuccess { get; set; }
    public byte ElectionFailuresBefore { get; set; } // 0-3, for analysis of chaos events
    public bool Chaos {get; set;} // Whether chaos happend

    // Legislative phase
    public byte TotalLiberalPoliciesInDeck { get; set; } // For analysis of card distribution in Deck in general
    public byte TotalFascistPoliciesInDeck { get; set; }
    public string EnactedPolicy {get; set;} // What policy was enacted this round
    public byte EnactedLiberalPolicies {get; set;} // Default max value is 5
    public byte EnactedFascistPolicies {get; set;} // Default max value is 6

    // Executive phase
    public string ExecutivePower {get; set;} // See Enum.PresidentialPower for possible values
    public byte? ExecutiveTargetIndex {get; set;}
    public bool VetoUsed {get; set;}

    // Game end conditions
    public bool HitlerElected {get; set;}
    public bool HitlerExecuted  {get; set;}
    public string GameEndReason {get; set;} // see Enum.WinReasonType for possible values
    // Game end
    public bool GameEnded { get; set; } = false;
}