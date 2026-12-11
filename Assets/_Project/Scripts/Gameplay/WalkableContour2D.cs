using UnityEngine;

namespace TheFairyHills.Gameplay
{
    /// <summary>Follows an authored continuous road while a vertical capsule has ground support.</summary>
    [RequireComponent(typeof(PolygonCollider2D))]
    public sealed class WalkableContour2D : MonoBehaviour
    {
        private PolygonCollider2D road;
        private ContactFilter2D solid;
        private readonly RaycastHit2D[] hits = new RaycastHit2D[8];

        private void Awake()
        {
            road = GetComponent<PolygonCollider2D>();
            solid = ContactFilter2D.noFilter;
            solid.useTriggers = false;
        }

        public float VerticalSpeed(CapsuleCollider2D capsule, float horizontalSpeed, float dt)
        {
            Bounds bounds = capsule.bounds;
            float radius = bounds.extents.x;
            float reach = Mathf.Abs(horizontalSpeed) * dt + radius + Physics2D.defaultContactOffset;
            Vector2 origin = new Vector2(bounds.center.x + horizontalSpeed * dt, bounds.min.y + reach);
            int count = Physics2D.Raycast(origin, Vector2.down, solid, hits, 2f * reach);
            for (int i = 0; i < count; i++)
            {
                var hit = hits[i];
                if (hit.collider != road || hit.normal.y <= 0.5f) continue;
                // On an incline the capsule touches beside its center. Account for the round sole.
                float bottom = hit.point.y + radius * (1f / hit.normal.y - 1f);
                return (bottom + Physics2D.defaultContactOffset * 0.5f - bounds.min.y) / dt;
            }
            return 0f;
        }
    }
}
