using SH.GameLogic.Game;
public interface IPlayerStrategy
{
    // This method will be called during the election phase, where the player will need to decide whether to vote for a proposed government or not.
    public Vote VoteForGovernment(Player player, Player proposedPresident, Player proposedChancellor, List<Player> players);
    
    // This method will be called during the legislative phase, where the player will need to decide which policies to enact.
    public PolicyType ChoosePolicyToEnact(Player player, List<PolicyType> drawnPolicies);
    
    // This method will be called during the executive phase, where the player will need to decide which executive action to take (if any).
    public void ExecutePower(Player player, GameState gameState);
}