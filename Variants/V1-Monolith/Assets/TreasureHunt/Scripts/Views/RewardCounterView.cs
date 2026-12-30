using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt
{
    public class RewardCounterView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Text label;
        [SerializeField] private Text value;

        private bool _compact;
        public Image Icon => icon;

        public void Bind(RewardDefinitionSO definition, bool compact)
        {
            name = definition.Id;
            icon.sprite = definition.Icon;
            label.text = definition.DisplayName;
            _compact = compact;
            ShowBalance(0);
        }

        public void ShowBalance(long balance)
        {
            value.text = balance.ToString("N0");
            bool compact = _compact || value.text.Length > 6;
            label.enabled = !compact;
            value.rectTransform.anchorMin = new Vector2(compact ? 0.32f : 0.49f, 0);
        }

        public void Pulse(float strength)
        {
            icon.transform.localScale = Vector3.one * (1 + strength * 0.22f);
            value.transform.localScale = Vector3.one * (1 + strength * 0.12f);
        }
    }
}
