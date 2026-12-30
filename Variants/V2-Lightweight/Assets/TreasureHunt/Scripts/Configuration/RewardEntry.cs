using System;
using UnityEngine;

namespace TreasureHunt
{
    [Serializable]
    public struct RewardEntry
    {
        public RewardDefinitionSO definition;
        [Min(1)] public int min;
        [Min(1)] public int max;
    }
}
