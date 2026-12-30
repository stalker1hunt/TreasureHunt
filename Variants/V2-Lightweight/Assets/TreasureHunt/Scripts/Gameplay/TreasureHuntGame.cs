using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Random = System.Random;

namespace TreasureHunt
{
    public class TreasureHuntGame
    {
        private readonly GameConfig _config;
        private readonly RewardService _rewards;
        private readonly Random _random;
        private CancellationTokenSource _opening;

        public event Action Changed;
        public event Action<int, float> Progress;
        public GameRound Round { get; private set; }
        public int OpeningIndex { get; private set; } = -1;

        public TreasureHuntGame(GameConfig config, RewardService rewards, Random random)
        {
            _config = config;
            _rewards = rewards;
            _random = random;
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

            _opening?.Cancel();
            using var current = new CancellationTokenSource();
            _opening = current;
            OpeningIndex = index;
            double start = Time.realtimeSinceStartupAsDouble;
            Changed?.Invoke();

            try
            {
                while (true)
                {
                    await Awaitable.NextFrameAsync(current.Token);
                    current.Token.ThrowIfCancellationRequested();
                    double elapsed = Time.realtimeSinceStartupAsDouble - start;
                    if (elapsed >= _config.OpeningSeconds)
                        break;
                    Progress?.Invoke(index, (float)(elapsed / _config.OpeningSeconds));
                }
            }
            catch (OperationCanceledException) when (current.IsCancellationRequested)
            {
                return;
            }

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

            var previous = _opening;
            _opening = null;
            OpeningIndex = -1;
            previous.Cancel();
            Changed?.Invoke();
        }
    }
}
