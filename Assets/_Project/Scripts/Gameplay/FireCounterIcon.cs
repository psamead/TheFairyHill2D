using UnityEngine;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    // Only retain sprite assets and values. The source light belongs to an unloadable scene.
    internal sealed class FireCounterIcon
    {
        private const float Units = 100f * 1.13f;
        private readonly S3FloatingFire.Flicker flicker;
        private readonly Image glow, flame, next;
        private readonly Image[] sparks;
        private readonly Color blue;
        private readonly RectTransform plume;
        private float age;

        internal FireCounterIcon(RectTransform root, S3FloatingFire source)
        {
            flicker = new S3FloatingFire.Flicker(source.shapes, root.GetInstanceID());
            blue = source.flame.color;
            blue.a = 1f;
            Sprite halo = source.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite;
            Sprite core = source.transform.GetChild(3).GetComponent<SpriteRenderer>().sprite;
            glow = ChapterHUD.AddCounterImage(root, "Fire glow", halo, 150f);
            plume = new GameObject("Plume", typeof(RectTransform)).GetComponent<RectTransform>();
            plume.SetParent(root, false);
            plume.sizeDelta = root.sizeDelta;
            flame = ChapterHUD.AddCounterImage(plume, "Flame", flicker.Current, .86f * Units);
            next = ChapterHUD.AddCounterImage(plume, "Blend", flicker.Current, .86f * Units);
            var white = ChapterHUD.AddCounterImage(plume, "White core", core, .5f * Units);
            white.rectTransform.anchoredPosition = Vector2.down * (.16f * Units);
            sparks = new Image[source.transform.parent.childCount - 1];
            for (int i = 0; i < sparks.Length; i++)
            {
                sparks[i] = ChapterHUD.AddCounterImage(root, "Spark", halo, .135f * Units);
                sparks[i].color = blue;
            }
            Draw(false);
        }

        internal void Draw(bool front)
        {
            glow.enabled = front;
            if (!front)
            {
                // Freeze a complete silhouette, even if the previous frame was a crossfade.
                plume.localRotation = Quaternion.identity;
                next.enabled = false;
                flame.sprite = flicker.Current;
                flame.color = blue;
                foreach (var spark in sparks) spark.enabled = false;
                return;
            }

            age += Time.deltaTime;
            flicker.Tick(Time.deltaTime);
            float phase = age * 5f;
            plume.localRotation = Quaternion.Euler(0, 0, S3FloatingFire.Sway(phase));
            Color tint = blue;
            tint.a = S3FloatingFire.Pulse(age, 0);
            glow.color = tint;
            flame.sprite = flicker.Current;
            tint.a = 1f - flicker.Blend;
            flame.color = tint;
            next.enabled = flicker.Next != null;
            if (next.enabled)
            {
                next.sprite = flicker.Next;
                tint.a = flicker.Blend;
                next.color = tint;
            }
            for (int i = 0; i < sparks.Length; i++)
            {
                var spark = sparks[i];
                spark.enabled = true;
                Vector3 position = S3FloatingFire.Spark(age, phase, i + 1, out float size);
                spark.rectTransform.anchoredPosition = (position - Vector3.up * .14f) * Units;
                spark.rectTransform.localScale = Vector3.one * size;
            }
        }
    }
}
