using UnityEngine;

namespace TheFairyHills.Gameplay
{
    // One stationary trigger per authored light. The animated plume is a child of the light.
    public sealed class S3FirePickup : MonoBehaviour
    {
        private S3CorridorLights lights;
        private int index;
        private (string scene, string point) key;
        private BoxCollider2D zone;
        internal Vector3 FlightOffset { get; private set; }
        internal float FlameScale { get; private set; } = 1f;

        internal void Bind(S3CorridorLights owner, int slot)
        {
            lights = owner;
            index = slot;
            key = (gameObject.scene.path, gameObject.name);
            zone = gameObject.AddComponent<BoxCollider2D>();
            zone.isTrigger = true;
            zone.size = new Vector2(1.05f, 4f);
        }

        // Direct Editor entry may create Core after the corridor. Resolve claims at reveal.
        internal void Restore(GameState state)
        {
            if (!state.HasClaimedFire(key)) return;
            zone.enabled = false;
            FlameScale = 0f;
        }

        private void OnTriggerEnter2D(Collider2D other) => Collect(other);
        private void OnTriggerStay2D(Collider2D other) => Collect(other);

        private void Collect(Collider2D other)
        {
            if (!zone.enabled || ChapterPause.Active || OpeningSequencePlayer.BlocksGameplay ||
                lights.Progress(index) < 1f || !other.GetComponentInParent<PlayerController2D>()) return;
            var state = GameState.Instance;
            if (!state) return;
            zone.enabled = false;
            if (state.TryClaimFire(key)) StartCoroutine(FlyToChest());
            else FlameScale = 0f;
        }

        private System.Collections.IEnumerator FlyToChest()
        {
            var rig = lights.player.GetComponentInChildren<NiamhMotionV8Presentation>();
            foreach (var layer in GetComponentsInChildren<SpriteRenderer>(true))
                layer.sortingOrder += 70;

            // Move only the visible children. The stationary light and its trigger never follow Niamh.
            const float duration = .25f;
            Vector3 chest = transform.position;
            for (float elapsed = 0; elapsed < duration && lights.player; elapsed += Time.deltaTime)
            {
                chest = rig ? rig.CollarPosition : lights.player.TransformPoint(Vector3.up * 1.2f);
                float t = elapsed / duration;
                FlightOffset = transform.InverseTransformPoint(chest) * Mathf.SmoothStep(0f, 1f, t);
                FlameScale = 1f - .82f * t;
                yield return null;
            }
            FlameScale = 0f;
            if (lights.player) Burst(rig ? rig.CollarPosition : chest);
        }

        private void Burst(Vector3 chest)
        {
            var dots = new GameObject("Fire pickup burst");
            dots.transform.SetParent(lights.transform, false);
            dots.transform.position = chest;
            dots.SetActive(false);
            var particles = dots.AddComponent<ParticleSystem>();
            var main = particles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = .4f;
            main.startLifetime = .4f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2f);
            main.startSize = new ParticleSystem.MinMaxCurve(.06f, .12f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(.15f, .76f, 1f), Color.white);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 12;
            main.stopAction = ParticleSystemStopAction.Destroy;
            var emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 12) });
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = .04f;
            var fade = particles.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.cyan, 1f) },
                new[] { new GradientAlphaKey(1f, .55f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;
            var renderer = dots.GetComponent<ParticleSystemRenderer>();
            renderer.sortingOrder = 66;
            renderer.sharedMaterial = lights.pickupDot;
            dots.SetActive(true);
            particles.Play();
        }
    }
}
