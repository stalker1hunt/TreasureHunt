using System.Collections.Generic;

namespace TreasureHunt
{
    public interface IRewardService
    {
        long Balance(string id);
        Reward Roll(IReadOnlyList<RewardOption> options);
        void Grant(Reward reward);
    }
}
