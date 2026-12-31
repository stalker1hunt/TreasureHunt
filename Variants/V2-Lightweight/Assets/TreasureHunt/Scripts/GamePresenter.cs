using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace TreasureHunt
{
    public class GamePresenter : MonoBehaviour
    {
        [SerializeField] private GameSettingsSO settings;
        [SerializeField] private GameView view;

        private TreasureHuntGame _game;
        private GameConfig _config;
        private RewardService _rewards;

        private void Start()
        {
            if (!settings)
            {
                view.ShowError("Assign Game Settings to the scene.");
                return;
            }
            try
            {
                _config = settings.Load();
            }
            catch (ArgumentException error)
            {
                view.ShowError(error.Message);
                return;
            }

            var random = new System.Random();
            _rewards = new RewardService(random);
            _game = new TreasureHuntGame(_config, _rewards, random, WaitAsync);
            _game.Changed += Render;
            _game.Progress += view.ShowProgress;
            view.Bind(_config.ChestCount, _config.MaxAttempts, settings.ChestSkin, settings.Rewards,
                _game.StartRound, SelectChest);
        }

        private async void SelectChest(int index)
        {
            await _game.SelectChestAsync(index);
        }

        private static async Task WaitAsync(float seconds, Action<float> progress, CancellationToken token)
        {
            double start = Time.realtimeSinceStartupAsDouble;
            while (true)
            {
                await Awaitable.NextFrameAsync(token);
                token.ThrowIfCancellationRequested();
                double elapsed = Time.realtimeSinceStartupAsDouble - start;
                if (elapsed >= seconds)
                    return;
                progress((float)(elapsed / seconds));
            }
        }

        private void Render()
        {
            var round = _game.Round;
            view.ShowAttempts(round.AttemptsLeft, _config.MaxAttempts);
            int closed = 0;
            for (int i = 0; i < _config.ChestCount; i++)
            {
                if (round.IsClosed(i))
                    closed++;
                view.ShowChest(i, round.IsClosed(i), round.TreasureIndex == i,
                    _game.OpeningIndex == i, round.State == RoundState.Playing);
            }

            if (round.State == RoundState.Won)
                view.ShowWin(round.TreasureIndex, round.Prize.Id, round.Prize.Amount,
                    _rewards.Balance(round.Prize.Id));
            else if (round.State == RoundState.Lost)
                view.ShowStatus("Out of attempts!", "Try your luck in a new round.", true);
            else if (_game.OpeningIndex >= 0)
                view.ShowStatus("Opening...", closed > 1 ? "Tap another chest to switch for free." : "");
            else
                view.ShowStatus(round.AttemptsLeft == _config.MaxAttempts ? "Pick a chest" : "Keep looking!",
                    "One chest holds the treasure.");
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused)
                return;

            _game?.CancelOpening();
            view.FinishReward();
        }

        private void OnDisable() => _game?.CancelOpening();

        private void OnDestroy()
        {
            if (_game == null)
                return;
            _game.Changed -= Render;
            _game.Progress -= view.ShowProgress;
            if (view)
                view.Unbind();
        }
    }
}
