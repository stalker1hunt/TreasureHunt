using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TreasureHunt
{
    public class GameView
    {
        private readonly UIDocument _document;
        private readonly List<ChestView> _chests = new();
        private readonly Dictionary<string, RewardCounterView> _counters = new();

        private VisualElement _screen;
        private Label _attempts;
        private Label _status;
        private Label _hint;
        private Button _start;
        private RewardFlightView _flight;
        private Action _startRound;

        public GameView(UIDocument document) => _document = document;

        public void ShowLoading()
        {
            var root = _document.rootVisualElement;
            root.Q<Button>("start").SetEnabled(false);
            root.Q<Label>("hint").text = "Loading game settings…";
        }

        public void Bind(GameConfig config, ChestSkin skin, IReadOnlyList<RewardDefinition> rewards,
            Action startRound, Action<int> selectChest)
        {
            var root = _document.rootVisualElement;
            root.RegisterCallback<GeometryChangedEvent>(ApplySafeArea);
            _screen = root.Q("screen");
            _flight = new RewardFlightView(_screen);
            _attempts = root.Q<Label>("attempts");
            _status = root.Q<Label>("status");
            _hint = root.Q<Label>("hint");
            _start = root.Q<Button>("start");
            _startRound = startRound;
            _start.clicked += _startRound;
            _start.SetEnabled(true);

            var wallet = _screen.Q("wallet");
            wallet.EnableInClassList("compact", rewards.Count > 2);
            foreach (var reward in rewards)
                _counters.Add(reward.Id, new RewardCounterView(wallet, reward));

            var board = _screen.Q("board");
            int columns = Mathf.CeilToInt(Mathf.Sqrt(config.ChestCount));
            for (int first = 0; first < config.ChestCount; first += columns)
            {
                var row = new VisualElement();
                row.AddToClassList("row");
                row.style.maxHeight = _document.panelSettings.referenceResolution.x / (float)columns;
                board.Add(row);
                for (int i = first; i < Mathf.Min(first + columns, config.ChestCount); i++)
                    _chests.Add(new ChestView(row, skin, i, columns, selectChest));
            }

            string tries = config.MaxAttempts == 1 ? "attempt" : "attempts";
            _hint.text = $"Find the treasure in {config.MaxAttempts} {tries}!";
        }

        public void ShowError(string message)
        {
            var screen = _document.rootVisualElement.Q("screen");
            screen.RemoveFromClassList("title");
            screen.AddToClassList("error");
            screen.Q<Label>("status").text = "Check game settings";
            screen.Q<Label>("hint").text = message;
        }

        public void ShowAttempts(int remaining, int max) => _attempts.text = $"Attempts   {remaining} / {max}";

        public void ShowChest(int index, ChestState state, bool opening, bool playing) =>
            _chests[index].Show(state, opening, playing);

        public void ShowProgress(int index, float progress) => _chests[index].Progress = progress;

        public void ShowStatus(string status, string hint, bool finished = false)
        {
            _flight.Clear();
            _screen.RemoveFromClassList("title");
            _screen.RemoveFromClassList("won");
            _screen.EnableInClassList("playing", !finished);
            _status.text = status;
            _hint.text = hint;
        }

        public void ShowWin(int index, Reward reward, long balance)
        {
            var counter = _counters[reward.Id];
            ShowStatus("Treasure found!", string.Empty, true);
            _screen.AddToClassList("won");
            _flight.Play(_chests[index].Image, counter, reward.Amount, balance);
        }

        public void FinishReward() => _flight?.Finish();

        private void ApplySafeArea(GeometryChangedEvent evt)
        {
            var safe = Screen.safeArea;
            var area = _document.rootVisualElement.Q("safe-area");
            area.style.marginTop = evt.newRect.height * (1 - safe.yMax / Screen.height);
            area.style.marginBottom = evt.newRect.height * safe.yMin / Screen.height;
            area.style.marginLeft = evt.newRect.width * safe.xMin / Screen.width;
            area.style.marginRight = evt.newRect.width * (1 - safe.xMax / Screen.width);
        }

        public void Unbind()
        {
            _flight.Clear();
            _start.clicked -= _startRound;
            foreach (var chest in _chests)
                chest.Unbind();
            _document.rootVisualElement?.UnregisterCallback<GeometryChangedEvent>(ApplySafeArea);
        }
    }
}
