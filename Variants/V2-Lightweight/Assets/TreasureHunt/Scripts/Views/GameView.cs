using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt
{
    public class GameView : MonoBehaviour
    {
        [SerializeField] private RectTransform wallet;
        [SerializeField] private RectTransform logo;
        [SerializeField] private GameObject island;
        [SerializeField] private TMP_Text attempts;
        [SerializeField] private GridLayoutGroup board;
        [SerializeField] private TMP_Text status;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private Button start;
        [SerializeField] private ChestView chestPrefab;
        [SerializeField] private RewardCounterView counterPrefab;
        [SerializeField] private RewardFlightView rewardFlight;

        private readonly Dictionary<string, RewardCounterView> _counters = new();
        private readonly List<ChestView> _chests = new();
        private Rect _safeArea;
        private Vector2Int _resolution;

        public void Bind(int chestCount, int maxAttempts, ChestSkinSO skin, RewardEntry[] rewards,
            Action startRound, Action<int> selectChest)
        {
            start.onClick.AddListener(startRound.Invoke);
            foreach (var reward in rewards)
            {
                var counter = Instantiate(counterPrefab, wallet);
                counter.Bind(reward.definition, rewards.Length > 2);
                _counters.Add(reward.definition.Id, counter);
            }

            board.constraintCount = Mathf.CeilToInt(Mathf.Sqrt(chestCount));
            for (int i = 0; i < chestCount; i++)
            {
                var chest = Instantiate(chestPrefab, board.transform);
                chest.Bind(i, skin, selectChest);
                _chests.Add(chest);
            }

            string tries = maxAttempts == 1 ? "attempt" : "attempts";
            hint.text = $"Find the treasure in {maxAttempts} {tries}!";
            FitScreen();
        }

        private void Update()
        {
            if (Screen.safeArea != _safeArea || Screen.width != _resolution.x || Screen.height != _resolution.y)
                FitScreen();
        }

        private void FitScreen()
        {
            _resolution = new Vector2Int(Screen.width, Screen.height);
            _safeArea = Screen.safeArea;
            // Keep the play area portrait even when a desktop window is wide.
            var frame = (RectTransform)transform;
            var center = _safeArea.center;
            float width = Mathf.Min(_safeArea.width, _safeArea.height * 0.7f);
            var half = new Vector2(width, Mathf.Min(_safeArea.height, width * 2.2f)) / 2;
            frame.anchorMin = (center - half) / (Vector2)_resolution;
            frame.anchorMax = (center + half) / (Vector2)_resolution;
            if (_chests.Count == 0)
                return;

            int columns = board.constraintCount;
            int rows = (_chests.Count + columns - 1) / columns;
            var size = ((RectTransform)board.transform).rect.size;
            board.cellSize = new Vector2(size.x / columns, Mathf.Min(size.y / rows, size.x / columns));
        }

        public void ShowAttempts(int remaining, int max) => attempts.text = $"Attempts   {remaining} / {max}";

        public void ShowChest(int index, bool closed, bool won, bool opening, bool playing) =>
            _chests[index].Show(closed, won, opening, playing);

        public void ShowProgress(int index, float progress) => _chests[index].SetProgress(progress);

        public void ShowStatus(string message, string detail, bool finished = false)
        {
            rewardFlight.Clear();
            island.SetActive(false);
            attempts.transform.parent.gameObject.SetActive(true);
            board.gameObject.SetActive(true);
            status.gameObject.SetActive(true);
            start.gameObject.SetActive(finished);
            logo.anchorMin = new Vector2(0.2f, 0.755f);
            logo.anchorMax = new Vector2(0.8f, 0.905f);
            status.rectTransform.anchoredPosition = new Vector2(0, string.IsNullOrEmpty(detail) ? -23 : 0);
            hint.rectTransform.anchorMin = new Vector2(0.02f, 0.135f);
            hint.rectTransform.anchorMax = new Vector2(0.98f, 0.2f);
            var button = (RectTransform)start.transform;
            button.anchorMin = new Vector2(0.205f, 0.03f);
            button.anchorMax = new Vector2(0.795f, 0.135f);
            status.text = message;
            hint.text = detail;
        }

        public void ShowWin(int index, string rewardId, int amount, long balance)
        {
            ShowStatus("Treasure found!", string.Empty, true);
            var counter = _counters[rewardId];
            var chest = _chests[index];
            chest.Fill(counter.Icon.sprite, amount);
            rewardFlight.Play(chest, counter, amount, balance);
        }

        public void FinishReward() => rewardFlight.Finish();

        public void ShowError(string message)
        {
            island.SetActive(false);
            start.gameObject.SetActive(false);
            status.gameObject.SetActive(true);
            status.rectTransform.anchorMin = new Vector2(0, 0.5f);
            status.rectTransform.anchorMax = new Vector2(1, 0.62f);
            status.text = "Check game settings";
            hint.rectTransform.anchorMin = new Vector2(0.02f, 0.3f);
            hint.rectTransform.anchorMax = new Vector2(0.98f, 0.5f);
            hint.text = message;
        }

        public void Unbind()
        {
            rewardFlight.Clear();
            start.onClick.RemoveAllListeners();
            foreach (var chest in _chests)
                chest.Unbind();
        }
    }
}
