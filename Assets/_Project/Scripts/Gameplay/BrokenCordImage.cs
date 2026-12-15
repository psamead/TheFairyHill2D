using UnityEngine;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    // Clip the two strands in the card mesh only. Coordinates are measured on the 731 x 1230 prop.
    public sealed class BrokenCordImage : RawImage
    {
        private static readonly Vector2[] Cut = {
            new(0, 50), new(260, 50), new(277, 65), new(281, 44), new(300, 61),
            new(306, 51), new(327, 69), new(389, 55), new(425, 24), new(431, 33),
            new(448, 14), new(455, 24), new(479, 5), new(731, 5)
        };

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = GetPixelAdjustedRect();
            for (int i = 0; i < Cut.Length; i++)
            {
                float u = Cut[i].x / texture.width;
                float v = 1 - Cut[i].y / texture.height;
                float x = rect.xMin + u * rect.width;
                mesh.AddVert(new Vector3(x, rect.yMin), color, new Vector2(u, 0));
                mesh.AddVert(new Vector3(x, rect.yMin + v * rect.height), color, new Vector2(u, v));
                if (i == 0) continue;
                int n = i * 2;
                mesh.AddTriangle(n - 2, n - 1, n + 1);
                mesh.AddTriangle(n - 2, n + 1, n);
            }
        }
    }
}
