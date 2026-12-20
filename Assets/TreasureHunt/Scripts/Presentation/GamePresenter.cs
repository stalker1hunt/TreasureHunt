using System;
using System.Collections.Generic;

namespace TreasureHunt
{
    public class GamePresenter : IDisposable
    {
        private readonly GameView _view;
        private readonly TreasureHuntSession _session;
        private readonly GameConfig _config;
        private readonly IRewardService _rewardService;

        public GamePresenter(GameView view, TreasureHuntSession session, GameConfig config, IRewardService rewardService)
        {
            _view = view;
            _session = session;
            _config = config;
            _rewardService = rewardService;
        }

        public void Start(ChestSkin skin, IReadOnlyList<RewardDefinition> rewards)
        {
            _session.StateChanged += Render;
            _view.Bind(_config, skin, rewards, _session.StartRound, _session.SelectChest);
        }

        private void Render()
        {
            var round = _session.Round;
            _view.ShowAttempts(round.AttemptsLeft, _config.MaxAttempts);
            int treasureIndex = -1;
            int closedCount = 0;
            for (int i = 0; i < _config.ChestCount; i++)
            {
                var state = round.GetChest(i);
                _view.ShowChest(i, state, _session.Opening?.ChestIndex == i, round.State == RoundState.Playing);
                if (state == ChestState.Treasure)
                    treasureIndex = i;
                else if (state == ChestState.Closed)
                    closedCount++;
            }

            switch (round.State)
            {
                case RoundState.Won:
                    var reward = round.Reward;
                    _view.ShowWin(treasureIndex, reward, _rewardService.Balance(reward.Id));
                    break;
                case RoundState.Lost:
                    _view.ShowStatus("Out of attempts!", "Try your luck in a new round.", true);
                    break;
                default:
                    if (_session.Opening != null)
                        _view.ShowStatus("Opening...", closedCount > 1 ? "Tap another chest to switch for free." : string.Empty);
                    else
                        _view.ShowStatus(round.AttemptsLeft == _config.MaxAttempts ? "Pick a chest" : "Keep looking!",
                            "One chest holds the treasure.");
                    break;
            }
        }

        public void Tick()
        {
            if (_session.Opening is { } opening)
                _view.ShowProgress(opening.ChestIndex, opening.Progress);
        }

        public void Dispose()
        {
            _session.StateChanged -= Render;
            _view.Unbind();
        }
    }
}
