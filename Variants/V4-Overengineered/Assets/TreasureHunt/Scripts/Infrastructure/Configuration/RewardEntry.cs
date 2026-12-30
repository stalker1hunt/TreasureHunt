using System;
using UnityEngine;

namespace TreasureHunt
{
    [Serializable]
    public struct RewardEntry
    {
        public RewardDefinition definition;
        [Min(1)] public int min;
        [Min(1)] public int max;
    }
}
