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

        public Light2D entrance;
        public float Daylight { get; private set; }
        public const float Interval = .28f;
        private const float Rise = .34f;
        public float Duration => (fires.Length - 1) * Interval + Rise;
        public float Age => age;
        public float Progress(int i) => Ease((age - i * Interval) / Rise);
        public float ChestGlow { get; set; }
        private Color[] original;
        private float seep, age;
        private bool lit;

        private void Awake()
        {
            original = new Color[warmRays.Length];
            for (int i = 0; i < warmRays.Length; i++)
                if (warmRays[i]) original[i] = warmRays[i].color;

            Configure(cross, 0.35f, 3.2f);
            foreach (var fire in fires) Configure(fire, 0.55f, 4.6f);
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
            age = seep = 0f;
            Apply(0f);
        }

        public void SetSeep(float amount)
        {
            if (!lit) seep = Mathf.Clamp01(amount);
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
            Apply(seep * (1f - 0.76f * Ease((age - 0.08f) / 0.9f))
                * (1f - Ease(distance / Mathf.Max(0.1f, fadeDistance))));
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
                float pulse = 0.92f + 0.05f * Mathf.Sin(age * 5.3f + i * 2f)
                    + 0.03f * Mathf.Cos(age * 8f + i);
                SetLight(fires[i], flamePeak * Progress(i) * pulse);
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
