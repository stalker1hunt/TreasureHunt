using UnityEngine;

namespace TreasureHunt
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Chest Skin")]
    public class ChestSkinSO : ScriptableObject
    {
        [SerializeField] private Sprite closed;
        [SerializeField] private Sprite empty;

        public Sprite Closed => closed;
        public Sprite Empty => empty;
    }
}
