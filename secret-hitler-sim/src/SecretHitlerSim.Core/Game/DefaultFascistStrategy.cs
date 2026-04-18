using SH.GameLogic.Game;

public class DefaultFascistStrategy : IPlayerStrategy
{
    public PolicyType ChoosePolicyToEnact(Player player, List<PolicyType> drawnPolicies)
    {
        throw new NotImplementedException();
    }

    public void ExecutePower(Player player, GameState gameState)
    {
        throw new NotImplementedException();
    }

    public Vote VoteForGovernment(Player player, Player proposedPresident, Player proposedChancellor, List<Player> players)
    {
        return Vote.Yes;
    }
}