using System;

namespace TreasureHunt
{
    public class RoundFactory
    {
        private readonly GameConfig _config;
        private readonly Random _random;
        private readonly IRewardPolicy _prizes;

        public RoundFactory(GameConfig config, Random random, IRewardPolicy prizes)
        {
            _config = config;
            _random = random;
            _prizes = prizes;
        }

        public GameRound Create() => new(_config, _random.Next(_config.ChestCount), _prizes.Roll(_config.Rewards));
    }
}
