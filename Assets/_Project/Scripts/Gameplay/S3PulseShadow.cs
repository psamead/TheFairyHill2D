using UnityEngine;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    // A full-viewport aperture. Its parent follows the live pendant in LateUpdate.
    public sealed class S3PulseShadow : RawImage
    {
        private Material instance;
        public float Elapsed { get; private set; }

        internal void Sweep(float elapsed)
        {
            if (!instance)
            {
                instance = new Material(material);
                material = instance;
            }
            Elapsed = elapsed;
            instance.SetFloat("_Age", elapsed);
        }

        internal void SetCenter(RectTransform anchor)
        {
            if (!instance) return;
            var viewport = (RectTransform)anchor.parent;
            rectTransform.sizeDelta = viewport.rect.size;
            rectTransform.position = viewport.TransformPoint(viewport.rect.center);
            instance.SetVector("_Center", (Vector4)anchor.anchorMin);
        }

        protected override void OnDestroy()
        {
            if (instance) Destroy(instance);
            base.OnDestroy();
        }
    }
}
