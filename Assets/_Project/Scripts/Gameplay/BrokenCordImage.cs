using UnityEngine;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    // Source pixels, top left. Each loop sample is (x, bottom of knot, top of metal).
    public sealed class BrokenCordImage : RawImage
    {
        private static readonly Vector2[] Cut = {
            new(0, 50), new(260, 50), new(277, 65), new(281, 44), new(300, 61),
            new(306, 51), new(327, 69), new(389, 55), new(425, 24), new(431, 33),
            new(448, 14), new(455, 24), new(479, 5), new(731, 5)
        };
        private static readonly Vector3[] Loop = {
            new(0,275,275), new(331,275,275), new(332,268,283), new(336,256,293),
            new(340,250,300), new(345,257,304), new(351,261,303), new(358,259,302),
            new(364,254,301), new(370,258,302), new(379,262,303), new(389,256,305),
            new(393,251,301), new(398,262,294), new(401,273,285), new(402,277,277),
            new(731,277,277)
        };
        private static readonly Vector3[] IconLoop = {
            new(0,30,30), new(60.9f,30,30), new(61.6f,27.35f,31.5f),
            new(64,27.9f,31.2f), new(66.5f,27.35f,31.5f), new(67,30,30), new(128,30,30)
        };

        internal static void MaskIcon(Image image)
        {
            var child = new GameObject("Open loop", typeof(RectTransform), typeof(BrokenCordImage));
            var rect = (RectTransform)child.transform;
            rect.SetParent(image.transform, false);
            rect.sizeDelta = Vector2.one * Mathf.Min(image.rectTransform.rect.width, image.rectTransform.rect.height);
            var icon = child.GetComponent<BrokenCordImage>();
            icon.texture = image.sprite.texture;
            icon.raycastTarget = false;
            image.enabled = false;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (!texture) return;
            Rect rect = GetPixelAdjustedRect();
            void Vertex(float x, float y)
            {
                var uv = new Vector2(x / texture.width, 1 - y / texture.height);
                mesh.AddVert(Rect.NormalizedToPoint(rect, uv), color, uv);
            }
            void Strip(float x, float top, float bottom, bool first)
            {
                int n = mesh.currentVertCount;
                Vertex(x, bottom);
                Vertex(x, top);
                if (first) return;
                mesh.AddTriangle(n - 2, n - 1, n + 1);
                mesh.AddTriangle(n - 2, n + 1, n);
            }
            bool card = texture.width == 731;
            if (card)
                foreach (var pt in Cut) Strip(pt.x, pt.y, 200, pt.x == 0);
            var loop = card ? Loop : IconLoop;
            foreach (var pt in loop) Strip(pt.x, card ? 200 : 0, pt.y, pt.x == 0);
            foreach (var pt in loop) Strip(pt.x, pt.z, texture.height, pt.x == 0);
        }
    }
}
