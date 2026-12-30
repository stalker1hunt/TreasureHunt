using UnityEngine;

namespace TreasureHunt
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Reward")]
    public class RewardDefinitionSO : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;
        [Min(1)] [SerializeField] private int min = 1;
        [Min(1)] [SerializeField] private int max = 1;

        public string Id => id;
        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public int Min => min;
        public int Max => max;
    }
}
