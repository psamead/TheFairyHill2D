using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TheFairyHills.Gameplay
{
    // S3 only. The opening director owns the door, blackout and ignition.
    [DisallowMultipleComponent]
    public sealed class S3CorridorLights : MonoBehaviour
    {
        [System.NonSerialized] public Transform player;
        public Transform entryMark = null;
        public Light2D cross = null;
        public Light2D[] fires = new Light2D[0];
        public SpriteRenderer[] warmRays = new SpriteRenderer[0];
        [SerializeField, Min(0.1f)] private float fadeDistance = 6.5f;
        [SerializeField, Min(0f)] private float crossPeak = 0.9f;
        [SerializeField, Min(0f)] private float flamePeak = 0.96f;

        public Material pickupDot;
        public Light2D entrance;
        public float Daylight { get; private set; }
        public const float Interval = .32f;
        private const float Rise = .35f;
        public float Duration => (fires.Length - 1) * Interval + Rise;
        public float Age => age;
        public float Progress(int i) => Ease((age - i * Interval) / Rise);
        public float ChestGlow { get; set; }
        private S3FirePickup[] pickups;
        internal float SparkSpread(int i) => pickups[i].FlameScale;
        internal Vector3 FlightOffset(int i) => pickups[i].FlightOffset;
        internal float FlameSize(int i) => Progress(i) * pickups[i].FlameScale;

        internal void RestorePickups(GameState state)
        {
            foreach (var pickup in pickups) pickup.Restore(state);
        }

        private Color[] original;
        private float age;
        private bool lit;

        private void Awake()
        {
            original = new Color[warmRays.Length];
            for (int i = 0; i < warmRays.Length; i++)
                if (warmRays[i]) original[i] = warmRays[i].color;

            Configure(cross, 0.35f, 3.2f);
            pickups = new S3FirePickup[fires.Length];
            for (int i = 0; i < fires.Length; i++)
            {
                Configure(fires[i], 0.55f, 4.6f);
                pickups[i] = fires[i].gameObject.AddComponent<S3FirePickup>();
                pickups[i].Bind(this, i);
            }
            ResetOpening();
        }

        private static void Configure(Light2D source, float inner, float outer)
        {
            if (!source) return;
            source.lightType = Light2D.LightType.Point;
            source.pointLightInnerAngle = source.pointLightOuterAngle = 360f;
            source.pointLightOuterRadius = outer;
            source.pointLightInnerRadius = inner;
            source.color = new Color32(95, 220, 255, 255);
            source.falloffIntensity = 0.7f;
            source.shadowsEnabled = false;
        }

        public void ResetOpening()
        {
            lit = false;
            age = 0f;
            Apply(0f);
        }

        public void BeginIgnition()
        {
            if (lit) return;
            lit = true;
            age = 0f;
        }

        public void FinishIgnition()
        {
            BeginIgnition();
            age = Mathf.Max(age, Duration);
        }

        private static float Ease(float t) => Mathf.SmoothStep(0f, 1f, t);

        private static void SetLight(Light2D source, float intensity)
        {
            if (!source) return;
            source.intensity = intensity;
            bool active = intensity > 0.001f;
            if (source.enabled != active) source.enabled = active;
        }

        private void LateUpdate()
        {
            if (lit) age += Time.deltaTime;
            float distance = player && entryMark ? Mathf.Abs(player.position.x - entryMark.position.x) : 0f;
            // 0.24 was the settled R06 envelope. Modulate only after all fires are steady.
            float warmTime = Mathf.Max(0, age - Duration - .25f);
            float breath = .5f - .5f * Mathf.Cos(warmTime * (2 * Mathf.PI / 3.75f));
            float strength = Mathf.Lerp(.052f, .086f, breath) * Ease(warmTime / 2.28f);
            Apply(strength * (1 - Ease(distance / Mathf.Max(.1f, fadeDistance))));
        }

        private void Apply(float daylight)
        {
            Daylight = daylight;
            SetLight(entrance, daylight * 0.72f);
            for (int i = 0; i < warmRays.Length; i++)
            {
                if (!warmRays[i]) continue;
                Color tint = original[i];
                tint.a *= daylight;
                warmRays[i].color = tint;
            }
            float breathe = 1 + .055f * Mathf.Sin(Time.time * 2f * Mathf.PI / 3f);
            SetLight(cross, crossPeak * ChestGlow * breathe);
            for (int i = 0; i < fires.Length; i++)
            {
                float pulse = S3FloatingFire.Pulse(age, i);
                // Keep reflected blue light after taking the visible flame.
                float energy = .32f + .68f * pickups[i].FlameScale;
                SetLight(fires[i], flamePeak * Progress(i) * pulse * energy);
            }
        }

        private void OnDisable()
        {
            SetLight(entrance, 0f);
            SetLight(cross, 0f);
            foreach (var fire in fires) SetLight(fire, 0f);
            foreach (var ray in warmRays)
                if (ray) { Color tint = ray.color; tint.a = 0f; ray.color = tint; }
        }
    }
}
