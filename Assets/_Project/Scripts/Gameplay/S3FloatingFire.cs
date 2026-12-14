using UnityEngine;

namespace TheFairyHills.Gameplay
{
    // A separate random stream keeps one fire's animation independent of all other effects.
    public sealed class S3FloatingFire : MonoBehaviour
    {
        public Sprite[] shapes;
        public SpriteRenderer flame, next;
        private System.Random random;
        private float hold, blend;
        private int frame;

        private void Awake()
        {
            random = new System.Random(GetInstanceID());
            frame = random.Next(shapes.Length);
            flame.sprite = shapes[frame];
            next.enabled = false;
            hold = (float)random.NextDouble() * .24f;
        }

        private void Update()
        {
            hold -= Time.deltaTime;
            if (hold > 0) return;
            if (!next.enabled)
            {
                frame = (frame + 1 + random.Next(shapes.Length - 1)) % shapes.Length;
                next.sprite = shapes[frame];
                next.enabled = true;
                blend = 0;
            }
            blend = Mathf.Min(1, blend + Time.deltaTime / .095f);
            var color = flame.color;
            color.a = blend;
            next.color = color;
            color.a = 1 - blend;
            flame.color = color;
            if (blend < 1) return;
            flame.sprite = next.sprite;
            flame.color = next.color;
            next.enabled = false;
            hold = .09f + (float)random.NextDouble() * .225f;
        }
    }
}
