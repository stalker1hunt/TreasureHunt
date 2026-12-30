using System.Collections.Generic;

namespace TreasureHunt
{
    public class RewardPipeline
    {
        private readonly Dictionary<string, IRewardHandler> _handlers = new();

        public RewardPipeline(GameConfig config, Wallet wallet)
        {
            foreach (var option in config.Rewards)
                _handlers.Add(option.Id, new CurrencyRewardHandler(wallet, option));
        }

        public void Handle(RoundWon won) => _handlers[won.Prize.Id].Grant(won.Prize);
    }
}
