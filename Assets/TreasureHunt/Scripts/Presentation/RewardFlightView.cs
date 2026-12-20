using UnityEngine;
using UnityEngine.UIElements;

namespace TreasureHunt
{
    public class RewardFlightView
    {
        private const float Reveal = 0.22f;
        private const float Stagger = 0.055f;
        private const float Flight = 0.74f;
        private const float Pulse = 0.18f;

        private readonly VisualElement _layer = new() { pickingMode = PickingMode.Ignore };
        private readonly ChestContentsView _pile = new();
        private readonly IVisualElementScheduledItem _animation;
        private RewardCounterView _counter;
        private double _start;
        private long _balance;
        private int _amount;
        private int _count;
        private int _landed;

        public RewardFlightView(VisualElement screen)
        {
            _layer.AddToClassList("reward-layer");
            screen.Add(_layer);
            for (int i = 0; i < 10; i++)
            {
                var piece = new VisualElement { pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform };
                piece.AddToClassList("flying-reward");
                _layer.Add(piece);
            }
            _animation = screen.schedule.Execute(Animate).Every(1);
            _animation.Pause();
            _layer.style.display = DisplayStyle.None;
        }

        public void Play(VisualElement chest, RewardCounterView counter, int amount, long balance)
        {
            _counter = counter;
            _balance = balance;
            _amount = amount;
            _count = Mathf.Min(amount, _layer.childCount);
            _landed = 0;
            _start = Time.unscaledTimeAsDouble;

            _pile.Show(chest, counter.Definition.Icon, amount);
            for (int i = 0; i < _count; i++)
                _layer[i].style.backgroundImage = Background.FromSprite(counter.Definition.Icon);
            _layer.style.display = DisplayStyle.Flex;
            _animation.Resume();
        }

        private void Animate()
        {
            float elapsed = (float)(Time.unscaledTimeAsDouble - _start);
            float pop = Mathf.Clamp01(elapsed / Reveal);
            _pile.style.scale = new Scale(Vector3.one * (0.45f + 0.55f * pop + 0.4f * Mathf.Sin(Mathf.PI * pop)));
            Vector2 from = _layer.WorldToLocal(_pile.worldBound.center);
            Vector2 to = _layer.WorldToLocal(_counter.Icon.worldBound.center);
            int landed = 0;
            for (int i = 0; i < _count; i++)
            {
                float t = (elapsed - Reveal - i * Stagger) / Flight;
                if (t >= 1)
                    landed++;
                var piece = _layer[i];
                bool flying = t > 0 && t < 1;
                piece.visible = flying;
                if (flying)
                    Fly(piece, i, from, to, t);
            }

            if (landed == 0)
                return;

            if (landed != _landed)
            {
                _landed = landed;
                // Split the credited amount across arrivals, including any remainder on the final hit.
                _counter.ShowBalance(_balance - _amount + (long)_amount * landed / _count);
            }
            float sinceHit = elapsed - Reveal - Flight - (landed - 1) * Stagger;
            if (sinceHit >= Pulse)
                Finish();
            else
                _counter.Pulse(1 - sinceHit / Pulse);
        }

        private void Fly(VisualElement piece, int index, Vector2 from, Vector2 to, float t)
        {
            float spread = Mathf.Sin(index * 2.4f);
            float bend = from.x < _layer.layout.width / 2 ? 165 : -165;
            Vector2 control = (from + to) / 2 + new Vector2(bend + spread * 115, -155 + spread * 65);
            control.x = Mathf.Clamp(control.x, 40, _layer.layout.width - 40);
            float u = t * (0.65f + 0.35f * t);
            Vector2 position = (1 - u) * (1 - u) * from + 2 * (1 - u) * u * control + u * u * to;
            piece.style.translate = new Translate(position.x, position.y);
            piece.style.scale = new Scale(Vector3.one * (0.58f + 0.54f * Mathf.Sin(Mathf.PI * t)));
            piece.style.rotate = new Rotate(Angle.Degrees(spread * 30 * (1 - t)));
        }

        public void Finish()
        {
            if (_counter == null)
                return;

            _animation.Pause();
            _layer.style.display = DisplayStyle.None;
            for (int i = 0; i < _count; i++)
                _layer[i].visible = false;
            _pile.style.scale = Scale.None();
            if (_landed < _count)
                _counter.ShowBalance(_balance);
            _counter.Pulse(0);
            _counter = null;
        }

        public void Clear()
        {
            Finish();
            _pile.Hide();
        }
    }
}
