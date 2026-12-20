using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TreasureHunt
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Game Settings")]
    public class GameSettings : ScriptableObject, IGameConfigProvider
    {
        [Min(1)] [SerializeField] private int chestCount = 9;
        [Min(1)] [SerializeField] private int maxAttempts = 3;
        [Min(0.01f)] [SerializeField] private float openingSeconds = 2;
        [SerializeField] private ChestSkin chestSkin;
        [SerializeField] private RewardEntry[] rewards = Array.Empty<RewardEntry>();

        public ChestSkin ChestSkin => chestSkin;

        public UniTask<GameConfig> LoadAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var options = new List<RewardOption>(rewards.Length);
            foreach (var entry in rewards)
            {
                if (!entry.definition)
                    throw new ArgumentException("Assign a definition to each reward.");

                options.Add(new RewardOption(entry.definition.Id, entry.min, entry.max));
            }
            return UniTask.FromResult(new GameConfig(chestCount, maxAttempts, openingSeconds, options));
        }

        public IReadOnlyList<RewardDefinition> ResolveRewards(GameConfig config)
        {
            if (!chestSkin || !chestSkin.Closed || !chestSkin.Empty)
                throw new ArgumentException("Assign the closed and empty chest sprites.");

            var active = new List<RewardDefinition>(config.Rewards.Count);
            foreach (var option in config.Rewards)
            {
                var entry = Array.Find(rewards, item => item.definition && item.definition.Id == option.Id);
                var reward = entry.definition;
                if (!reward || !reward.Icon || string.IsNullOrWhiteSpace(reward.DisplayName))
                    throw new ArgumentException($"Assign a local name and icon for reward '{option.Id}'.");

                active.Add(reward);
            }
            return active;
        }
    }
}
