using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TreasureHunt
{
    public class MonoTreasureHuntController : MonoBehaviour
    {
        [SerializeField] private GameSettingsSO settings;
        [SerializeField] private GameView view;

        private readonly System.Random _random = new();
        private readonly Dictionary<string, long> _balances = new();
        private bool[] _opened;
        private int _attempts;
        private int _winner;
        private string _prizeId;
        private int _amount;
        private int _opening = -1;
        private Coroutine _timer;

        private bool IsPlaying => _attempts > 0 && !_opened[_winner];

        private void Start()
        {
            string error = ValidationError();
            if (error != null)
            {
                view.ShowError(error);
                return;
            }

            _opened = new bool[settings.ChestCount];
            view.Bind(settings, StartRound, SelectChest);
        }

        private string ValidationError()
        {
            if (!settings)
                return "Assign Game Settings to the scene.";
            if (settings.ChestCount < 1 || settings.MaxAttempts < 1 || settings.MaxAttempts > settings.ChestCount)
                return "Set at least one chest and between one and N attempts.";
            if (!float.IsFinite(settings.OpeningSeconds) || settings.OpeningSeconds <= 0)
                return "Opening time must be positive and finite.";
            var chestSkin = settings.ChestSkin;
            if (!chestSkin || !chestSkin.Closed || !chestSkin.Empty)
                return "Assign both chest sprites.";
            if (settings.Rewards == null || settings.Rewards.Length == 0)
                return "Add at least one reward.";

            var ids = new HashSet<string>();
            foreach (var reward in settings.Rewards)
            {
                if (!reward || !reward.Icon || string.IsNullOrWhiteSpace(reward.DisplayName))
                    return "Each reward needs a name and icon.";
                if (string.IsNullOrWhiteSpace(reward.Id) || !ids.Add(reward.Id))
                    return "Each reward needs a unique ID.";
                if (reward.Min < 1 || reward.Max < reward.Min)
                    return $"Check the payout range for '{reward.Id}'.";
            }
            return null;
        }

        private void StartRound()
        {
            if (IsPlaying)
                return;

            System.Array.Clear(_opened, 0, _opened.Length);
            _attempts = settings.MaxAttempts;
            _winner = _random.Next(_opened.Length);
            var prize = settings.Rewards[_random.Next(settings.Rewards.Length)];
            _prizeId = prize.Id;
            _amount = prize.Min + _random.Next(prize.Max - prize.Min + 1);
            Render();
        }

        private void SelectChest(int index)
        {
            if (!IsPlaying || index < 0 || index >= _opened.Length ||
                _opened[index] || _opening == index)
                return;

            CancelOpening();
            _opening = index;
            _timer = StartCoroutine(OpenChest(index, settings.OpeningSeconds));
            Render();
        }

        private IEnumerator OpenChest(int index, float seconds)
        {
            double start = Time.realtimeSinceStartupAsDouble;
            while (true)
            {
                yield return null;
                double elapsed = Time.realtimeSinceStartupAsDouble - start;
                if (elapsed >= seconds)
                    break;

                view.ShowProgress(index, (float)(elapsed / seconds));
            }

            _timer = null;
            _opening = -1;
            _opened[index] = true;
            if (index == _winner)
                _balances[_prizeId] = _balances.GetValueOrDefault(_prizeId) + _amount;
            else
                _attempts--;
            Render();
        }

        private void CancelOpening()
        {
            if (_timer == null)
                return;

            StopCoroutine(_timer);
            _timer = null;
            _opening = -1;
        }

        private void Render()
        {
            view.ShowAttempts(_attempts, settings.MaxAttempts);
            int closed = 0;
            for (int i = 0; i < _opened.Length; i++)
            {
                if (!_opened[i])
                    closed++;
                view.ShowChest(i, !_opened[i], _opened[i] && i == _winner,
                    i == _opening, IsPlaying);
            }

            if (_opened[_winner])
                view.ShowWin(_winner, _prizeId, _amount, _balances[_prizeId]);
            else if (_attempts == 0)
                view.ShowStatus("Out of attempts!", "Try your luck in a new round.", true);
            else if (_opening >= 0)
                view.ShowStatus("Opening...", closed > 1 ? "Tap another chest to switch for free." : "");
            else
                view.ShowStatus(_attempts == settings.MaxAttempts ? "Pick a chest" : "Keep looking!",
                    "One chest holds the treasure.");
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused)
                return;

            if (_timer != null)
            {
                CancelOpening();
                Render();
            }
            view.FinishReward();
        }

        private void OnDisable()
        {
            if (_timer != null)
            {
                CancelOpening();
                Render();
            }
        }

        private void OnDestroy()
        {
            if (view && _opened != null)
                view.Unbind();
        }
    }
}
