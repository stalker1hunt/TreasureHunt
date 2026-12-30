using System;
using UnityEngine;

namespace TreasureHunt
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Game Settings")]
    public class GameSettingsSO : ScriptableObject
    {
        [Min(1)] [SerializeField] private int chestCount = 9;
        [Min(1)] [SerializeField] private int maxAttempts = 3;
        [Min(0.01f)] [SerializeField] private float openingSeconds = 2;
        [SerializeField] private ChestSkinSO chestSkin;
        [SerializeField] private RewardEntry[] rewards = Array.Empty<RewardEntry>();

        public ChestSkinSO ChestSkin => chestSkin;
        public RewardEntry[] Rewards => rewards;

        public GameConfig Load()
        {
            if (!chestSkin || !chestSkin.Closed || !chestSkin.Empty)
                throw new ArgumentException("Assign both chest sprites.");
            var options = new RewardOption[rewards.Length];
            for (int i = 0; i < rewards.Length; i++)
            {
                var entry = rewards[i];
                var reward = entry.definition;
                if (!reward || !reward.Icon || string.IsNullOrWhiteSpace(reward.DisplayName))
                    throw new ArgumentException("Each reward needs a name and icon.");

                options[i] = new RewardOption(reward.Id, entry.min, entry.max);
            }
            return new GameConfig(chestCount, maxAttempts, openingSeconds, options);
        }
    }
}
