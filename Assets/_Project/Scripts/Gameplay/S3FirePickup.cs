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
        private float collectedAt = float.NegativeInfinity;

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
            if (state.HasClaimedFire(key)) zone.enabled = false;
        }

        private void OnTriggerEnter2D(Collider2D other) => Collect(other);
        private void OnTriggerStay2D(Collider2D other) => Collect(other);

        private void Collect(Collider2D other)
        {
            if (!zone.enabled || ChapterPause.Active || OpeningSequencePlayer.BlocksGameplay ||
                lights.Progress(index) < 1f || !other.GetComponentInParent<PlayerController2D>()) return;
            var state = GameState.Instance;
            if (!state) return;
            if (state.TryClaimFire(key)) collectedAt = Time.time;
            zone.enabled = false;
        }

        internal float FlameScale
        {
            get
            {
                if (zone.enabled) return 1f;
                float t = Mathf.Clamp01((Time.time - collectedAt) / .32f);
                return 1f + .5f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 2f * t))
                    - Mathf.SmoothStep(0f, 1f, t);
            }
        }
    }
}
