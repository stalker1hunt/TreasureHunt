using UnityEngine;

namespace TreasureHunt
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Reward")]
    public class RewardDefinitionSO : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;

        public string Id => id;
        public string DisplayName => displayName;
        public Sprite Icon => icon;
    }
}
