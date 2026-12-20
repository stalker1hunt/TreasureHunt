using System;
using System.Collections.Generic;

namespace TreasureHunt
{
    public class RewardService : IRewardService
    {
        private readonly Random _random;
        private readonly Dictionary<string, long> _balances = new();

        public RewardService(Random random) => _random = random;

        public long Balance(string id) => _balances.GetValueOrDefault(id);

        public Reward Roll(IReadOnlyList<RewardOption> options)
        {
            var option = options[_random.Next(options.Count)];
            int amount = option.Min + _random.Next(option.Max - option.Min + 1);
            return new Reward(option.Id, amount);
        }

        public void Grant(Reward reward) => _balances[reward.Id] = Balance(reward.Id) + reward.Amount;
    }
}
