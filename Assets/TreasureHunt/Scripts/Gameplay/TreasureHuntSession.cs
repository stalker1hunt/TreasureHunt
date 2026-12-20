using System;

namespace TreasureHunt
{
    public class TreasureHuntSession
    {
        private readonly GameConfig _config;
        private readonly Random _random;
        private readonly IRewardService _rewardService;
        private readonly IChestOpeningService _openingService;

        public event Action StateChanged;
        public GameRound Round { get; private set; }
        public ChestOpeningOperation Opening => _openingService.Current;

        public TreasureHuntSession(GameConfig config, Random random,
            IRewardService rewardService, IChestOpeningService openingService)
        {
            _config = config;
            _random = random;
            _rewardService = rewardService;
            _openingService = openingService;
        }

        public void StartRound()
        {
            if (Round?.State == RoundState.Playing)
                return;

            int winningIndex = _random.Next(_config.ChestCount);
            var reward = _rewardService.Roll(_config.Rewards);
            Round = new GameRound(_config, winningIndex, reward);
            StateChanged?.Invoke();
        }

        public void SelectChest(int index)
        {
            if (Round == null || !Round.CanOpen(index) || Opening?.ChestIndex == index)
                return;

            _openingService.Open(index, _config.OpeningSeconds, Reveal);
            StateChanged?.Invoke();
        }

        public void CancelOpening()
        {
            if (_openingService.CancelCurrent())
                StateChanged?.Invoke();
        }

        private void Reveal(int index)
        {
            if (!Round.TryReveal(index))
                return;

            if (Round.State == RoundState.Won)
                _rewardService.Grant(Round.Reward);

            StateChanged?.Invoke();
        }
    }
}
