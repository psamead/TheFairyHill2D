using UnityEngine;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    // Black out the room without covering the actual, blue-lit collar and face.
    public sealed class S3PulseShadow : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            const int sides = 48;
            void Band(float radius, float opacity)
            {
                int start = mesh.currentVertCount;
                Color32 shade = new Color(0, 0, 0, opacity);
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
            Band(0, 0);
            Band(42, .12f);
            Band(110, .59f);
            Band(184, .92f);
            Band(245, 1);
            Band(4000, 1);
        }
    }
}
