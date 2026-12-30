using System;
using System.Collections.Generic;

namespace TreasureHunt
{
    public class GameConfig
    {
        public int ChestCount { get; }
        public int MaxAttempts { get; }
        public float OpeningSeconds { get; }
        public IReadOnlyList<RewardOption> Rewards { get; }

        public GameConfig(int chestCount, int maxAttempts, float openingSeconds, IReadOnlyList<RewardOption> rewards)
        {
            if (chestCount < 1)
                throw new ArgumentException("Set the chest count to at least 1.");
            if (maxAttempts < 1 || maxAttempts > chestCount)
                throw new ArgumentException($"Set attempts between 1 and {chestCount}.");
            if (!float.IsFinite(openingSeconds) || openingSeconds <= 0)
                throw new ArgumentException("Opening time must be a positive, finite number of seconds.");
            if (rewards == null || rewards.Count == 0)
                throw new ArgumentException("Add at least one reward.");

            var ids = new HashSet<string>();
            foreach (var option in rewards)
            {
                if (string.IsNullOrWhiteSpace(option.Id) || !ids.Add(option.Id))
                    throw new ArgumentException("Give each reward a unique, non-empty ID.");
                if (option.Min < 1 || option.Max < option.Min)
                    throw new ArgumentException($"Reward '{option.Id}' needs a minimum of at least 1 and a maximum at least as large.");
            }

            ChestCount = chestCount;
            MaxAttempts = maxAttempts;
            OpeningSeconds = openingSeconds;
            Rewards = new List<RewardOption>(rewards).AsReadOnly();
        }
    }
}
