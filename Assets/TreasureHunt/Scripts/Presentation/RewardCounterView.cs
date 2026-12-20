using UnityEngine;
using UnityEngine.UIElements;

namespace TreasureHunt
{
    public class RewardCounterView
    {
        private readonly VisualElement _counter = new();
        private readonly Label _value = new("0");

        public RewardDefinition Definition { get; }
        public VisualElement Icon { get; } = new();

        public RewardCounterView(VisualElement wallet, RewardDefinition reward)
        {
            Definition = reward;
            _counter.AddToClassList("counter");
            Icon.AddToClassList("counter-icon");
            Icon.style.backgroundImage = Background.FromSprite(reward.Icon);
            _counter.Add(Icon);

            var name = new Label(reward.DisplayName);
            name.AddToClassList("counter-name");
            _counter.Add(name);
            _value.AddToClassList("counter-value");
            _counter.Add(_value);
            wallet.Add(_counter);
        }

        public void ShowBalance(long balance)
        {
            _value.text = balance.ToString("N0");
            _counter.EnableInClassList("compact", _value.text.Length > 6);
        }

        public void Pulse(float strength)
        {
            Icon.style.scale = new Scale(Vector3.one * (1f + 0.22f * strength));
            _value.style.scale = new Scale(Vector3.one * (1f + 0.12f * strength));
        }
    }
}
