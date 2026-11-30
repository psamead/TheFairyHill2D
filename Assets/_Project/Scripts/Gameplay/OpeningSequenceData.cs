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
            public Vector2 captionAnchorMin = new Vector2(0.12f, 0.12f);
            public Vector2 captionAnchorMax = new Vector2(0.88f, 0.28f);
            [Tooltip("Fixed caption size on the reference canvas. Zero uses the default auto-size range.")]
            [Min(0f)] public float captionFontSize;
        }
        public Frame[] frames;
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
