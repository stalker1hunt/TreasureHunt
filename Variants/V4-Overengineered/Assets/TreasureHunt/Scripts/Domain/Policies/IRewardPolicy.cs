using System.Collections.Generic;

namespace TreasureHunt
{
    public interface IRewardPolicy
    {
        Reward Roll(IReadOnlyList<RewardOption> options);
    }
}
