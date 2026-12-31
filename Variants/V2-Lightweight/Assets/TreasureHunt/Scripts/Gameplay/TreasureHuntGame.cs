using System;
using System.Threading;
using System.Threading.Tasks;

namespace TreasureHunt
{
    public class TreasureHuntGame
    {
        private readonly GameConfig _config;
        private readonly RewardService _rewards;
        private readonly Random _random;
        private readonly Func<float, Action<float>, CancellationToken, Task> _wait;
        private CancellationTokenSource _opening;

        public event Action Changed;
        public event Action<int, float> Progress;
        public GameRound Round { get; private set; }
        public int OpeningIndex { get; private set; } = -1;

        public TreasureHuntGame(GameConfig config, RewardService rewards, Random random,
            Func<float, Action<float>, CancellationToken, Task> wait)
        {
            _config = config;
            _rewards = rewards;
            _random = random;
            _wait = wait;
        }

        public void StartRound()
        {
            if (Round?.State == RoundState.Playing)
                return;

            Round = new GameRound(_config, _random.Next(_config.ChestCount), _rewards.Roll(_config.Rewards));
            Changed?.Invoke();
        }

        public async Task SelectChestAsync(int index)
        {
            if (Round == null || !Round.CanOpen(index) || OpeningIndex == index)
                return;

            StopOpening();
            using var current = new CancellationTokenSource();
            _opening = current;
            OpeningIndex = index;
            Changed?.Invoke();

            try
            {
                await _wait(_config.OpeningSeconds, value => Progress?.Invoke(index, value), current.Token);
            }
            catch (OperationCanceledException) when (current.IsCancellationRequested)
            {
                return;
            }

            // A → B → A reuses a chest index, but each tap has its own token source.
            if (_opening != current)
                return;

            _opening = null;
            OpeningIndex = -1;
            if (Round.TryReveal(index) && Round.State == RoundState.Won)
                _rewards.Grant(Round.Prize);
            Changed?.Invoke();
        }

        public void CancelOpening()
        {
            if (_opening == null)
                return;

            StopOpening();
            Changed?.Invoke();
        }

        private void StopOpening()
        {
            var previous = _opening;
            _opening = null;
            OpeningIndex = -1;
            previous?.Cancel();
        }
    }
}
