using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    // The story canvas composites the sampled forest until FP01 has rendered underneath.
    public sealed class ChestMemoryTransition : MonoBehaviour
    {
        [SerializeField] private Shader transitionShader;
        private const float WhiteStart = 2.06f;
        private const float WhiteDuration = 0.96f;
        private Texture2D forest;
        private Material glow;

        internal IEnumerator Reveal(CanvasGroup pages)
        {
            yield return new WaitForEndOfFrame();
            var rig = FindFirstObjectByType<NiamhMotionV8Presentation>();
            var camera = Camera.main;
            if (rig != null && camera != null)
            {
                forest = ScreenCapture.CaptureScreenshotAsTexture();
                var layer = new GameObject("Chest light", typeof(RectTransform)).AddComponent<RawImage>();
                layer.transform.SetParent(transform, false);
                layer.rectTransform.anchorMin = Vector2.zero;
                layer.rectTransform.anchorMax = Vector2.one;
                layer.rectTransform.offsetMin = layer.rectTransform.offsetMax = Vector2.zero;
                layer.raycastTarget = false;
                glow = new Material(transitionShader);
                glow.SetFloat("_WhiteStart", WhiteStart);
                layer.material = glow;
                layer.texture = forest;
                double start = Time.unscaledTimeAsDouble;
                float age;
                do
                {
                    age = (float)(Time.unscaledTimeAsDouble - start);
                    glow.SetVector("_Center", camera.WorldToViewportPoint(rig.ChestCrossPosition));
                    glow.SetFloat("_Age", age);
                    glow.SetFloat("_WhiteProgress", Mathf.Clamp01((age - WhiteStart) / WhiteDuration));
                    yield return null;
                } while (age < WhiteStart + WhiteDuration);
                pages.alpha = 1;
                layer.material = null;
                layer.texture = Texture2D.whiteTexture;
                yield return new WaitForEndOfFrame();
                start = Time.unscaledTimeAsDouble;
                while (Time.unscaledTimeAsDouble - start < 0.5)
                {
                    layer.color = new Color(1, 1, 1, 1 - (float)(Time.unscaledTimeAsDouble - start) / 0.5f);
                    yield return null;
                }
                Destroy(layer.gameObject);
            }
            pages.alpha = 1;
        }

        private void OnDestroy()
        {
            if (glow != null) Destroy(glow);
            if (forest != null) Destroy(forest);
        }
    }
}
