using System;

namespace TreasureHunt
{
    public class CurrencyRewardHandler : IRewardHandler
    {
        private readonly Wallet _wallet;
        private readonly RewardOption _option;

        public CurrencyRewardHandler(Wallet wallet, RewardOption option)
        {
            _wallet = wallet;
            _option = option;
        }

        public void Grant(Reward reward)
        {
            if (reward.Id != _option.Id || reward.Amount < _option.Min || reward.Amount > _option.Max)
                throw new InvalidOperationException($"Payout outside the configured range for '{_option.Id}'.");

            _wallet.Credit(reward);
        }
    }
}
