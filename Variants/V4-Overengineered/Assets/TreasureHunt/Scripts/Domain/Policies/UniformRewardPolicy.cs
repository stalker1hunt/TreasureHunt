using System;
using System.Collections.Generic;

namespace TreasureHunt
{
    public class UniformRewardPolicy : IRewardPolicy
    {
        private readonly Random _random;

        public UniformRewardPolicy(Random random) => _random = random;

        public Reward Roll(IReadOnlyList<RewardOption> options)
        {
            var option = options[_random.Next(options.Count)];
            int amount = option.Min + _random.Next(option.Max - option.Min + 1);
            return new Reward(option.Id, amount);
        }
    }
}
