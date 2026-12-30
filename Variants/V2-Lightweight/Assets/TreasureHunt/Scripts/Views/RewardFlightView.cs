using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt
{
    public class RewardFlightView : MonoBehaviour
    {
        [SerializeField] private Image[] particles;
        private Coroutine _animation;
        private RewardCounterView _counter;
        private RectTransform _pile;
        private long _balance;

        public void Play(ChestView chest, RewardCounterView counter, int amount, long balance)
        {
            _pile = chest.Pile;
            _counter = counter;
            _balance = balance;
            _animation = StartCoroutine(Animate(amount));
        }

        private IEnumerator Animate(int amount)
        {
            const float reveal = 0.22f, stagger = 0.055f, travel = 0.74f, pulse = 0.18f;
            int count = Mathf.Min(amount, particles.Length);
            for (int i = 0; i < count; i++)
                particles[i].sprite = _counter.Icon.sprite;

            int previous = 0;
            double start = Time.unscaledTimeAsDouble;
            while (true)
            {
                float elapsed = (float)(Time.unscaledTimeAsDouble - start);
                float pop = Mathf.Clamp01(elapsed / reveal);
                _pile.localScale = Vector3.one * (0.45f + 0.55f * pop + 0.4f * Mathf.Sin(Mathf.PI * pop));
                Vector2 from = transform.InverseTransformPoint(_pile.position);
                Vector2 to = transform.InverseTransformPoint(_counter.Icon.transform.position);
                int landed = 0;
                for (int i = 0; i < count; i++)
                {
                    float t = (elapsed - reveal - i * stagger) / travel;
                    if (t >= 1) landed++;
                    particles[i].enabled = t > 0 && t < 1;
                    if (particles[i].enabled)
                        Fly(particles[i].rectTransform, i, from, to, t);
                }

                if (landed > previous)
                {
                    previous = landed;
                    _counter.ShowBalance(_balance - amount + (long)amount * landed / count);
                }

                float sinceHit = elapsed - reveal - travel - (landed - 1) * stagger;
                if (landed > 0)
                    _counter.Pulse(Mathf.Clamp01(1 - sinceHit / pulse));
                if (landed == count && sinceHit >= pulse)
                    break;
                yield return null;
            }
            _animation = null;
        }

        private static void Fly(RectTransform particle, int index, Vector2 from, Vector2 to, float t)
        {
            float spread = Mathf.Sin(index * 2.4f);
            float bend = from.x < 0 ? 165 : -165;
            Vector2 control = (from + to) / 2 + new Vector2(bend + spread * 115, 155 + spread * 65);
            float u = t * (0.65f + 0.35f * t);
            particle.anchoredPosition = (1 - u) * (1 - u) * from + 2 * (1 - u) * u * control + u * u * to;
            particle.localScale = Vector3.one * (0.58f + 0.54f * Mathf.Sin(t * Mathf.PI));
            particle.localRotation = Quaternion.Euler(0, 0, spread * 30 * (1 - t));
        }

        public void Finish()
        {
            if (_animation == null) return;
            StopCoroutine(_animation);
            _animation = null;
            foreach (var particle in particles)
                particle.enabled = false;
            _pile.localScale = Vector3.one;
            _counter.ShowBalance(_balance);
            _counter.Pulse(0);
        }

        public void Clear()
        {
            Finish();
            if (_pile)
                _pile.gameObject.SetActive(false);
        }
    }
}
