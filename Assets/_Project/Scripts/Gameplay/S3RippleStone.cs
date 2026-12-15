using System.Collections.Generic;
using UnityEngine;

namespace TheFairyHills.Gameplay
{
    // One mesh per slab, with a bounded history of contacts in slab coordinates.
    [RequireComponent(typeof(PolygonCollider2D), typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class S3RippleStone : MonoBehaviour
    {
        public SpriteRenderer stone, rim, reflection, foot;
        public bool Occupied { get; private set; }
        public float Visibility { get; private set; }
        private struct Contact { public float x, time, strength; }
        private readonly Contact[] contacts = new Contact[12];
        private readonly List<Vector3> vertices = new(4096);
        private readonly List<Color32> colors = new(4096);
        private readonly List<int> indices = new(16384);
        private Mesh waves;
        private Collider2D support;
        private float left, right, top, lastX, walked, activated, idleX, previousPhase = 1;
        private int cursor;

        private void Awake()
        {
            support = GetComponent<PolygonCollider2D>();
            var bounds = support.bounds;
            left = bounds.min.x;
            right = bounds.max.x;
            top = bounds.max.y;
            waves = new Mesh { name = "Stone surface ripples" };
            waves.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = waves;
        }

        public bool UpdateSurface(PlayerController2D player)
        {
            if (ChapterPause.Active) return false;
            bool standing = player.IsGrounded && player.GroundCollider == support;
            bool landed = standing && !Occupied;
            float now = Time.time;
            float x = Mathf.Clamp(player.Body.position.x, left, right);
            if (landed)
            {
                activated = now;
                walked = 0;
                AddContact(x, now, 1);
            }
            else if (standing)
            {
                walked += Mathf.Abs(x - lastX);
                if (walked >= .42f)
                {
                    walked %= .42f;
                    AddContact(x, now, .78f);
                }
            }
            if (standing) lastX = x;
            Occupied = standing;
            Visibility = Mathf.MoveTowards(Visibility, standing ? 1 : 0, Time.deltaTime / (standing ? .15f : .7f));
            Draw(now);
            return landed;
        }

        private void AddContact(float x, float now, float strength)
        {
            contacts[cursor] = new Contact { x = x, time = now, strength = strength };
            cursor = (cursor + 1) % contacts.Length;
        }

        private void Draw(float now)
        {
            float visible = Mathf.SmoothStep(0, 1, Visibility);
            float hit = visible * Mathf.Clamp01(1 - (now - activated) / .6f);
            stone.enabled = rim.enabled = foot.enabled = visible > 0;
            stone.color = new Color(.55f, .83f, 1, .61f * visible + .15f * hit);
            rim.color = new Color(.27f, .84f, 1, .64f * visible + .32f * hit);
            reflection.color = new Color(.22f, .74f, 1, .12f * visible + .08f * hit);
            reflection.enabled = visible > 0;
            foot.transform.position = new Vector3(Mathf.Clamp(lastX, left + .09f, right - .09f), top);
            foot.color = new Color(.55f, .96f, 1, visible * (.67f + .05f * Mathf.Sin(now * 4)) + .24f * hit);

            vertices.Clear();
            colors.Clear();
            indices.Clear();
            float phase = Mathf.Repeat(now * .54f + left, 1);
            if (phase < previousPhase) idleX = Occupied ? lastX : (left + right) * .5f;
            previousPhase = phase;
            Ellipse(idleX, phase, Occupied ? .085f : .16f, .53f);
            foreach (var contact in contacts)
            {
                float age = now - contact.time;
                if (age >= 1.16f || contact.strength == 0) continue;
                float amplitude = contact.strength * visible;
                Ellipse(contact.x, age / .96f, amplitude, .93f);
                Ellipse(contact.x, (age - .21f) / .95f, amplitude * .66f, .74f);
            }
            waves.Clear();
            waves.SetVertices(vertices);
            waves.SetColors(colors);
            waves.SetTriangles(indices, 0);
        }

        private void Ellipse(float center, float age, float strength, float reach)
        {
            if (age <= 0 || age >= 1 || strength <= 0) return;
            float radius = .075f + reach * age * (1.65f - .65f * age);
            float alpha = strength * Mathf.SmoothStep(0, 1, age / .09f)
                * (1 - Mathf.SmoothStep(0, 1, (age - .28f) / .72f));
            const int segments = 64;
            for (int i = 0; i <= segments; i++)
            {
                float a = i * (Mathf.PI * 2 / segments);
                float r = radius * (1 + .027f * Mathf.Sin(5 * a + age * 5) + .018f * Mathf.Cos(3 * a - age * 4));
                float dx = Mathf.Cos(a), dy = Mathf.Sin(a);
                float x = center + dx * r;
                float y = top + dy * r * .16f + .004f * Mathf.Sin(4 * a + age * 5);
                float edge = Mathf.Min(x - left, right - x);
                float light = alpha * Mathf.SmoothStep(0, 1, edge / .14f) * (.84f + .16f * Mathf.Sin(7 * a + age * 5));
                var normal = new Vector2(dx * .16f, dy).normalized;
                for (int j = -1; j <= 1; j++)
                {
                    int n = vertices.Count;
                    vertices.Add(transform.InverseTransformPoint(new Vector3(x + j * .019f * normal.x, y + j * .019f * normal.y)));
                    colors.Add(new Color(.48f, .94f, 1, j == 0 ? light : 0));
                    if (i == 0 || j == -1) continue;
                    indices.Add(n - 4); indices.Add(n - 1); indices.Add(n);
                    indices.Add(n); indices.Add(n - 3); indices.Add(n - 4);
                }
            }
        }

        private void OnDisable()
        {
            Occupied = false;
            Visibility = 0;
            previousPhase = 1;
            System.Array.Clear(contacts, 0, contacts.Length);
            if (waves) waves.Clear();
        }

        private void OnDestroy()
        {
            if (waves) Destroy(waves);
        }
    }
}
