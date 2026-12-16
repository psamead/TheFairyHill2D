using UnityEngine;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    // Dedicated to S3 insert 01b. Keep the forest's gold pulse and its timing independent.
    public sealed class S3ColdPulse : MonoBehaviour
    {
        public Image arc, ring, star, white;
        public float Elapsed { get; private set; }

        private Image point;
        public void Begin(OpeningSequenceData.Pulse fx, Image glow)
        {
            point = Instantiate(glow, transform, false);
            point.rectTransform.anchorMin = point.rectTransform.anchorMax = fx.center;
            point.rectTransform.sizeDelta = Vector2.one * 116;
            point.rectTransform.SetAsFirstSibling();
            arc.sprite = fx.arc;
            ring.sprite = fx.ring;
            star.sprite = fx.star;
            foreach (var layer in new[] { arc, ring, star })
                layer.rectTransform.anchorMin = layer.rectTransform.anchorMax = fx.center;
            gameObject.SetActive(true);
        }

        private static float Ease(float t, float a, float b) => Mathf.SmoothStep(0, 1, (t - a) / (b - a));

        private static void Set(Image layer, float size, float alpha, float angle = 0)
        {
            layer.rectTransform.sizeDelta = Vector2.one * size;
            layer.rectTransform.localRotation = Quaternion.Euler(0, 0, -angle);
            layer.color = new Color(1, 1, 1, alpha);
        }

        public void Draw(float t, float brush)
        {
            Elapsed = t;
            // Hold the same point through the portrait fade, then blend it into the rays.
            point.color = new Color(.24f, .84f, 1, Ease(t, .32f, .52f) * (1 - Ease(t, 2.62f, 2.98f)));
            t = Mathf.Max(0, t - 2.33f);
            float first = Ease(t, .24f, .50f) - Ease(t, .50f, .72f);
            float second = Ease(t, .72f, .98f);
            float expand = Ease(t, .98f, 1.96f);
            float size = .08f + .69f * first + .1f * Ease(t, .50f, .72f) + .82f * second + 7.6f * expand;
            float angle = -14 + 11 * Ease(t, .24f, .72f) + 19 * Ease(t, .72f, 1.96f);
            float arcSize = .38f + 1.15f * Ease(t, .92f, 1.15f) + 1.57f * Ease(t, 1.15f, 1.40f);
            float ringSize = .52f + .78f * Ease(t, 1, 1.23f) + 5.6f * Ease(t, 1.23f, 1.96f)
                + .65f * Ease(t, 1.96f, 2.16f);
            Set(arc, brush * arcSize, Ease(t, .92f, 1.11f) * (1 - Ease(t, 1.17f, 1.4f)), angle + 15);
            Set(ring, brush * ringSize, .8f * Ease(t, 1, 1.2f));
            Set(star, brush * size, first + .2f * Ease(t, .50f, .72f) + .8f * second, angle);
            white.color = new Color(1, 1, 1, Ease(t, 1.63f, 2.16f));
        }
    }
}
