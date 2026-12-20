using System;
using System.Collections.Generic;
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
        public IReadOnlyList<RewardEntry> Rewards => rewards;

        public GameConfig Load()
        {
            if (!chestSkin || !chestSkin.Closed || !chestSkin.Empty)
                throw new ArgumentException("Assign the closed and empty chest sprites.");

            var options = new List<RewardOption>();
            foreach (var entry in rewards)
            {
                var reward = entry.definition;
                if (!reward || !reward.Icon || string.IsNullOrWhiteSpace(reward.DisplayName))
                    throw new ArgumentException("Each reward needs a definition, name and icon.");

                options.Add(new RewardOption(reward.Id, entry.min, entry.max));
            }
            return new GameConfig(chestCount, maxAttempts, openingSeconds, options);
        }
    }
}
