using UnityEngine;

namespace TheFairyHills.Gameplay
{
    [CreateAssetMenu(menuName = "The Fairy Hills/Opening Sequence")]
    public sealed class OpeningSequenceData : ScriptableObject
    {
        [System.Serializable] public sealed class Frame
        {
            public string id;
            public Sprite image;
            [TextArea] public string caption;
            [Min(0.5f)] public float duration = 6;
            public bool darkInk;
            public bool goldEdge;
            public bool alignRight;
            public Vector2 captionAnchorMin = new Vector2(0.12f, 0.12f);
            public Vector2 captionAnchorMax = new Vector2(0.88f, 0.28f);
            [Tooltip("Fixed caption size on the reference canvas. Zero uses the default auto-size range.")]
            [Min(0f)] public float captionFontSize;
            [Tooltip("An alpha of zero uses the standard navigation hint.")]
            public Color navigationTint;
            public Pulse pulse;
        }
        [System.Serializable] public sealed class Pulse
        {
            public Sprite star, arc, ring;
            [Tooltip("Light center in bottom-left artwork UV coordinates.")]
            public Vector2 center;
            [Tooltip("Star and arc side length at 1456 reference pixels wide.")]
            public float brushWidth;
            public float startDelay;
        }

        public bool levelEntry;
        [Tooltip("Play before unloading the current level and hand a fully black frame back to its loader.")]
        public bool beforeLevelChange;
        public Frame[] frames;
        public TMPro.TMP_FontAsset captionFont;
        public Sprite chapterImage;
        public string chapterNumber = "CHAPTER I";
        public string chapterTitle = "ASTRAY";
        public float chapterDuration = 3.5f;
        public float fadeDuration = 1f;
        public string nextScene = "Ch1_S1_Village";
        public AudioClip music;
        [Range(0, 1)] public float musicVolume = 0.85f;
    }
}
