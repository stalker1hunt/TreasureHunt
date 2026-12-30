using System.Collections.Generic;

namespace TreasureHunt
{
    public class ConfigDocument
    {
        public int ChestCount { get; }
        public int MaxAttempts { get; }
        public float OpeningSeconds { get; }
        public IReadOnlyList<RewardOption> Rewards { get; }

        public ConfigDocument(int chestCount, int maxAttempts, float openingSeconds, IReadOnlyList<RewardOption> rewards)
        {
            ChestCount = chestCount;
            MaxAttempts = maxAttempts;
            OpeningSeconds = openingSeconds;
            Rewards = rewards;
        }
    }
}
