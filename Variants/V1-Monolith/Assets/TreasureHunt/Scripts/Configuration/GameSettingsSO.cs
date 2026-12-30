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
        [SerializeField] private RewardDefinitionSO[] rewards = Array.Empty<RewardDefinitionSO>();

        public ChestSkinSO ChestSkin => chestSkin;
        public RewardDefinitionSO[] Rewards => rewards;
        public int ChestCount => chestCount;
        public int MaxAttempts => maxAttempts;
        public float OpeningSeconds => openingSeconds;
    }
}
