using UnityEngine;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    // All radii are in the same canvas units as the pendant projection.
    public sealed class S3PulseShadow : RawImage
    {
        public const float Fringe = 64;
        public float Radius { get; private set; }
        public float Farthest { get; private set; }

        public void Sweep(RectTransform center, float progress)
        {
            var size = ((RectTransform)center.parent).rect.size;
            Vector2 far = Vector2.Max(center.anchorMin, Vector2.one - center.anchorMin);
            Farthest = Vector2.Scale(size, far).magnitude;
            Radius = progress * (Farthest + Fringe + 10);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            const int sides = 128;
            void Band(float radius, Color32 shade)
            {
                int start = mesh.currentVertCount;
                for (int i = 0; i <= sides; i++)
                {
                    float a = i * (2 * Mathf.PI / sides);
                    mesh.AddVert(new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius), shade, Vector2.zero);
                    if (start == 0 || i == 0) continue;
                    int n = start + i, m = n - sides - 1;
                    mesh.AddTriangle(m - 1, m, n);
                    mesh.AddTriangle(n, n - 1, m - 1);
                }
            }
            Color dim = new Color(0, 0, 0, .46f);
            Band(0, dim);
            Band(Mathf.Max(0, Radius - Fringe), dim);
            Band(Mathf.Max(0, Radius - 19), new Color(.09f, .39f, .63f, .42f));
            Band(Mathf.Max(0, Radius - 4), new Color(.28f, .8f, 1, .72f));
            Band(Radius, new Color(.86f, 1, 1, 1));
            Band(Radius + 4, new Color(.21f, .74f, 1));
            Band(Radius + 18, new Color(.04f, .19f, .32f));
            Band(Radius + Fringe, Color.black);
            Band(Farthest + 2 * Fringe + 20, Color.black);
        }
    }
}
