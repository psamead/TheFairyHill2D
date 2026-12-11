using UnityEngine;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    // All layers share the cropped artwork rect, so the light stays on the cross at any aspect.
    internal sealed class StoryPagePulse
    {
        private readonly OpeningSequenceData.Pulse settings;
        private readonly RectTransform root;
        private readonly CanvasGroup group;
        private readonly Image arc, ring, star, white;
        internal float WhiteAlpha => white.color.a;

        internal StoryPagePulse(RectTransform artwork, OpeningSequenceData.Pulse settings)
        {
            this.settings = settings;
            root = new GameObject("Cross light", typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(artwork, false);
            Stretch(root);
            group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            arc = Layer("Brush arc", settings.arc);
            ring = Layer("Lens ring", settings.ring);
            star = Layer("Four-point star", settings.star);
            white = Layer("White fade", null);
            Stretch(white.rectTransform);
            Draw(0);
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private Image Layer(string name, Sprite sprite)
        {
            var image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
            var rect = image.rectTransform;
            rect.SetParent(root, false);
            rect.anchorMin = rect.anchorMax = settings.center;
            rect.anchoredPosition = Vector2.zero;
            image.raycastTarget = false;
            image.sprite = sprite;
            return image;
        }

        private static float Ramp(float t, float from, float to) =>
            Mathf.SmoothStep(0, 1, Mathf.InverseLerp(from, to, t));

        private static void SetLayer(Image image, float side, float alpha)
        {
            image.rectTransform.sizeDelta = Vector2.one * side;
            image.color = new Color(1, 1, 1, alpha);
        }

        internal void Draw(float elapsed)
        {
            float t = elapsed - settings.startDelay;
            float unit = root.rect.width / 1456f;
            float brush = settings.brushWidth * unit;
            float first = Ramp(t, .24f, .50f) * (1 - Ramp(t, .50f, .72f));
            float second = Ramp(t, .72f, .98f);
            float scale = t < .72f ? .17f + .60f * first :
                .17f + .83f * second + 7.6f * Ramp(t, .98f, 1.92f);
            SetLayer(star, brush * scale, t < .72f ? first : second);
            star.rectTransform.localRotation = Quaternion.Euler(0, 0, 18 - 30 * Ramp(t, .18f, 1.43f));
            SetLayer(arc, brush * (.65f + .95f * Ramp(t, .92f, 1.36f)),
                .75f * Ramp(t, .92f, 1.09f) * (1 - Ramp(t, 1.09f, 1.40f)));
            SetLayer(ring, unit * 320 * (.25f + 1.05f * Ramp(t, .92f, 1.23f) + 5.6f * Ramp(t, 1.23f, 1.96f)),
                .98f * Ramp(t, 1f, 1.20f));
            white.color = new Color(1, 1, 1, Ramp(t, 1.63f, 2.16f));
        }

        internal void MoveTo(RectTransform artwork)
        {
            root.SetParent(artwork, false);
            if (WhiteAlpha >= 1f)
                arc.enabled = ring.enabled = star.enabled = false;
        }

        internal void SetOpacity(float alpha) => group.alpha = alpha;
        internal void Dispose()
        {
            root.gameObject.SetActive(false);
            Object.Destroy(root.gameObject);
        }
    }
}
