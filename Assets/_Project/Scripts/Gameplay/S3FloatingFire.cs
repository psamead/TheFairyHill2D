using UnityEngine;

namespace TheFairyHills.Gameplay
{
    public sealed class S3FloatingFire : MonoBehaviour
    {
        public Sprite[] shapes;
        public SpriteRenderer flame, next;
        private Flicker flicker;

        // Each plume and the persistent HUD sample the same motion with independent clocks.
        internal sealed class Flicker
        {
            private readonly System.Random random;
            private readonly Sprite[] shapes;
            private float hold;
            internal Sprite Current { get; private set; }
            internal Sprite Next { get; private set; }
            internal float Blend { get; private set; }

            internal Flicker(Sprite[] sprites, int seed)
            {
                shapes = sprites;
                random = new System.Random(seed);
                Current = shapes[random.Next(shapes.Length)];
                hold = (float)random.NextDouble() * .24f;
            }

            internal void Tick(float dt)
            {
                hold -= dt;
                if (hold > 0f) return;
                if (!Next)
                {
                    int frame = System.Array.IndexOf(shapes, Current);
                    Next = shapes[(frame + 1 + random.Next(shapes.Length - 1)) % shapes.Length];
                }
                Blend = Mathf.Min(1f, Blend + dt / .095f);
                if (Blend < 1f) return;
                Current = Next;
                Next = null;
                Blend = 0f;
                hold = .09f + (float)random.NextDouble() * .225f;
            }
        }

        internal static float Sway(float phase) => 9f * Mathf.Sin(phase * 1.27f);
        internal static float Pulse(float age, int i) =>
            .92f + .05f * Mathf.Sin(age * 5.3f + i * 2f) + .03f * Mathf.Cos(age * 8f + i);

        internal static Vector3 Spark(float age, float phase, int j, out float size)
        {
            float u = Mathf.Repeat(age * .81f + j * .23f, 1f);
            size = Mathf.Sin(u * Mathf.PI);
            return new Vector3(.19f * Mathf.Sin(phase + 5f * j), u * 1.05f);
        }

        private void Awake()
        {
            flicker = new Flicker(shapes, GetInstanceID());
            flame.sprite = flicker.Current;
            next.enabled = false;
        }

        private void Update()
        {
            if (Time.deltaTime <= 0f) return;
            flicker.Tick(Time.deltaTime);
            if (!flicker.Next && !next.enabled) return;
            flame.sprite = flicker.Current;
            Color color = flame.color;
            color.a = 1f - flicker.Blend;
            flame.color = color;
            next.enabled = flicker.Next != null;
            if (!next.enabled) return;
            next.sprite = flicker.Next;
            color.a = flicker.Blend;
            next.color = color;
        }
    }
}
