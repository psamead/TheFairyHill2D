using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace TheFairyHills.Gameplay
{
    /// <summary>Menu-only story scene. The opaque overlay survives until Core is ready.</summary>
    public sealed class OpeningSequencePlayer : MonoBehaviour
    {
        public OpeningSequenceData data;
        public UnityEngine.UI.Image picture;
        public CanvasGroup captionGroup;
        public TMP_Text caption, pageLabel, chapterNumber, chapterTitle;
        public UnityEngine.UI.Image chapterDim;
        public CanvasGroup blackFade;
        public UnityEngine.UI.Button nextButton, skipButton;
        public AudioSource music;
        public Camera storyCamera;
        public AudioListener storyListener;
        public EventSystem storyEvents;
        public static bool BlocksGameplay => sequenceBlocksGameplay || MenuEntryFade.BlocksGameplay;
        private static bool sequenceBlocksGameplay;
        public int CurrentIndex { get; private set; }
        public bool IsChapterCard { get; private set; }
        public bool IsLoading { get; private set; }
        public float PageElapsed { get; private set; }
        public int CompletionCount { get; private set; }
        private float acceptAfter;
        private bool transitioning;
        private ChapterHUD hiddenHud;
        [SerializeField] private bool storybookLayout = true;
        private UnityEngine.UI.Image previousPicture;
        private AudioSource spareMusic;
        private Coroutine musicBlend;
        private double pageStart;
        private bool useAudioClock;
        private bool waitingForOpening;
        private bool awaitingKeyRelease = true;
        private bool skipAfterDissolve;
        private bool fadingMusicIn;
        private const string NavigationHint = "ANY KEY — NEXT · ESC — SKIP";

        private static readonly Color StoryCaptionColor = new Color32(239, 227, 194, 255);

        private double TimelineTime => useAudioClock ? AudioSettings.dspTime : Time.unscaledTimeAsDouble;
        private bool textSwitched;
        private float previousDim;
        private Material captionMaterial;
        private Vector2 lastStoryScreenSize;
        private Sprite lastStorySprite;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession() => sequenceBlocksGameplay = false;

        private void Awake()
        {
            sequenceBlocksGameplay = true;
            if (storybookLayout) ApplyStorybookLayout();
            blackFade.alpha = 1;
            nextButton.gameObject.SetActive(false);
            skipButton.gameObject.SetActive(false);
            previousPicture = Instantiate(picture, picture.transform.parent);
            previousPicture.name = "Outgoing Story Picture";
            previousPicture.transform.SetSiblingIndex(picture.transform.GetSiblingIndex() + 1);
            previousPicture.raycastTarget = false;
            previousPicture.enabled = false;
        }

        private void Start()
        {
            if (data == null || data.frames == null || data.frames.Length == 0)
            {
                Debug.LogError("Opening sequence has no frames.", this);
                ReturnToMenu();
                return;
            }
            useAudioClock = music != null && data.music != null && AudioSettings.outputSampleRate > 0;
            double start = TimelineTime;
            if (useAudioClock)
            {
                music.clip = data.music;
                music.loop = false;
                music.volume = 0;
                fadingMusicIn = true;
                // Give the mixer room to queue the clip and reveal the picture at the same DSP time.
                start += 0.15;
                music.PlayScheduled(start);
                waitingForOpening = true;
            }
            SetPage(0, start, true);
        }

        private float Duration => IsChapterCard ? data.chapterDuration : data.frames[CurrentIndex].duration;

        private void Update()
        {
            if (IsLoading || Time.timeScale <= 0) return;
            double now = TimelineTime;
            if (waitingForOpening)
            {
                if (now < pageStart) return;
                waitingForOpening = false;
            }
            PageElapsed = (float)(now - pageStart);
            if (CurrentIndex == 0)
                blackFade.alpha = 1 - FadeProgress(PageElapsed, data.fadeDuration);
            if (fadingMusicIn)
            {
                float gain = Mathf.Clamp01(PageElapsed / 1.5f);
                music.volume = data.musicVolume * gain;
                fadingMusicIn = gain < 1;
            }
            while (PageElapsed >= Mathf.Max(0.01f, Duration))
            {
                if (IsChapterCard)
                {
                    StartCoroutine(Complete());
                    return;
                }
                // Carry frame-time overshoot into the next shot, including the dissolve.
                SetPage(CurrentIndex + 1, pageStart + Mathf.Max(0.01f, Duration), false);
                PageElapsed = (float)(now - pageStart);
            }
            DrawTransition();
            if (skipAfterDissolve && !transitioning)
            {
                skipAfterDissolve = false;
                RequestSkip();
                return;
            }
            Keyboard k = Keyboard.current;
            if (CurrentIndex == 0 && blackFade.alpha > 0) return;
            if (awaitingKeyRelease)
            {
                awaitingKeyRelease = NavigationHeld();
                return;
            }
            if (k == null || IsChapterCard) return;
            if (k.escapeKey.wasPressedThisFrame) RequestSkip();
            else
                foreach (var key in k.allKeys)
                    if (key.wasPressedThisFrame) { RequestAdvance(); break; }
        }

        public void RequestAdvance() => RequestPage(CurrentIndex + 1);
        public void RequestSkip() => RequestPage(data.frames.Length);

        private void RequestPage(int target)
        {
            if (IsLoading || IsChapterCard || waitingForOpening || (CurrentIndex == 0 && blackFade.alpha > 0) ||
                Time.timeScale <= 0) return;
            if (transitioning)
            {
                // Finish the current image and score blend before fading them into the cover.
                if (target >= data.frames.Length) skipAfterDissolve = true;
                return;
            }
            if (target < data.frames.Length && Time.unscaledTime < acceptAfter) return;
            if (musicBlend != null)
            {
                StopCoroutine(musicBlend);
                if (spareMusic != null) spareMusic.Stop();
                musicBlend = null;
            }
            fadingMusicIn = false;
            SetPage(target, TimelineTime, false);
            if (music != null && data.music != null)
                musicBlend = StartCoroutine(BlendToScorePosition(target));
        }

        private IEnumerator BlendToScorePosition(int target)
        {
            const float seconds = 0.18f;
            AudioSource outgoing = music;
            AudioSource incoming = null;
            if (target < data.frames.Length)
            {
                if (spareMusic == null)
                {
                    spareMusic = gameObject.AddComponent<AudioSource>();
                    spareMusic.playOnAwake = false;
                    spareMusic.spatialBlend = 0;
                    spareMusic.loop = false;
                    spareMusic.outputAudioMixerGroup = music.outputAudioMixerGroup;
                }
                incoming = spareMusic;
                spareMusic = outgoing;
                music = incoming;
                float offset = 0;
                for (int i = 0; i < target; i++) offset += data.frames[i].duration;
                incoming.clip = data.music;
                incoming.volume = 0;
                incoming.timeSamples = Mathf.Clamp(Mathf.RoundToInt(offset * data.music.frequency), 0, data.music.samples - 1);
                incoming.Play();
            }
            float startVolume = outgoing.volume;
            double start = Time.unscaledTimeAsDouble;
            float blend;
            do
            {
                blend = Mathf.Clamp01((float)(Time.unscaledTimeAsDouble - start) / seconds);
                outgoing.volume = startVolume * (1 - blend);
                if (incoming != null) incoming.volume = data.musicVolume * blend;
                yield return null;
            } while (blend < 1);
            outgoing.Stop();
            musicBlend = null;
        }

        private void SetPage(int index, double start, bool first)
        {
            previousPicture.sprite = picture.sprite;
            previousPicture.enabled = !first;
            previousDim = chapterDim.color.a;
            CurrentIndex = index;
            IsChapterCard = index >= data.frames.Length;
            pageStart = start;
            PageElapsed = Mathf.Max(0, (float)(TimelineTime - start));
            acceptAfter = Time.unscaledTime + 0.2f;
            picture.sprite = IsChapterCard ? data.chapterImage : data.frames[index].image;
            picture.preserveAspect = true;
            if (storybookLayout) FitStoryPicture();
            textSwitched = first;
            transitioning = !first;
            if (first) ApplyPageText();
            DrawTransition();
        }

        internal static float FadeProgress(float elapsed, float duration) =>
            duration > 0 ? Mathf.Clamp01(elapsed / duration) : 1;

        private void DrawTransition()
        {
            if (!transitioning) return;
            float progress = data.fadeDuration > 0 ? Mathf.Clamp01(PageElapsed / data.fadeDuration) : 1;
            // Draw the old opaque frame over the new opaque frame for a constant-brightness dissolve.
            if (IsChapterCard)
            {
                // Cut the underlying artwork at black, between the two halves of the fade.
                previousPicture.enabled = progress < 0.5f;
                previousPicture.color = Color.white;
                chapterDim.color = new Color(0, 0, 0, progress < 0.5f ? previousDim : 0.64f);
                blackFade.alpha = 1 - Mathf.Abs(2 * progress - 1);
            }
            else
            {
                previousPicture.color = new Color(1, 1, 1, 1 - progress);
                chapterDim.color = new Color(0, 0, 0, Mathf.Lerp(previousDim, 0, progress));
            }
            if (progress >= 0.5f && !textSwitched)
            {
                ApplyPageText();
                textSwitched = true;
            }
            captionGroup.alpha = Mathf.Abs(2 * progress - 1);
            if (progress >= 1)
            {
                previousPicture.enabled = false;
                transitioning = false;
            }
        }

        private void ApplyPageText()
        {
            pageLabel.text = IsChapterCard ? "" : NavigationHint;
            chapterNumber.text = IsChapterCard ? data.chapterNumber : "";
            chapterTitle.text = IsChapterCard ? data.chapterTitle : "";
            caption.text = IsChapterCard ? "" : data.frames[CurrentIndex].caption;
            captionGroup.alpha = 1;
            if (IsChapterCard || !storybookLayout) return;
            var frame = data.frames[CurrentIndex];
            Vector2 min = frame.captionAnchorMin, max = frame.captionAnchorMax;
            if (max.x <= min.x || max.y <= min.y)
            {
                min = new Vector2(0.1f, 0.07f);
                max = new Vector2(0.90f, 0.24f);
            }
            SetRect(caption.rectTransform, min, max);
            caption.enableAutoSizing = frame.captionFontSize <= 0f;
            caption.fontSize = caption.enableAutoSizing ? caption.fontSizeMax : frame.captionFontSize;
            caption.color = frame.darkInk ? new Color(0.12f, 0.15f, 0.16f) : StoryCaptionColor;
            if (frame.darkInk) captionMaterial.DisableKeyword("UNDERLAY_ON");
            else captionMaterial.EnableKeyword("UNDERLAY_ON");
            caption.SetMaterialDirty();
        }

        private IEnumerator Complete()
        {
            IsLoading = true; transitioning = true; CompletionCount++;
            float initialVolume = music != null ? music.volume : 0;
            for (float t = 0; t < data.fadeDuration; t += Time.unscaledDeltaTime)
            {
                float u = t / data.fadeDuration;
                blackFade.alpha = u;
                if (music != null) music.volume = initialVolume * (1 - u);
                yield return null;
            }
            blackFade.alpha = 1;
            if (music != null) music.Stop();
            // Reveal the village through the black overlay, clearing the opaque story artwork behind it.
            foreach (Transform layer in blackFade.transform.parent)
                if (layer != blackFade.transform) layer.gameObject.SetActive(false);
            DontDestroyOnLoad(gameObject);
            // Keep rendering the black frame until the Core camera takes over.
            if (storyEvents != null) storyEvents.enabled = false;
            SceneManager.sceneLoaded += OnHandoffSceneLoaded;
            AsyncOperation load = SceneManager.LoadSceneAsync(data.nextScene, LoadSceneMode.Single);
            while (load != null && !load.isDone) yield return null;
            LevelBootstrap level = null;
            float readyDeadline = Time.realtimeSinceStartup + 15;
            while (level == null || !level.ReadyToReveal || Camera.main == null)
            {
                if (Time.realtimeSinceStartup > readyDeadline)
                { Debug.LogError("Opening: Core did not become ready; returning to menu.", this); ReturnToMenu(); yield break; }
                level = FindFirstObjectByType<LevelBootstrap>();
                yield return null;
            }
            ReleaseStoryOutput();
            hiddenHud = FindFirstObjectByType<ChapterHUD>();
            if (hiddenHud != null) hiddenHud.gameObject.SetActive(false);
            level.StartMusic(data.fadeDuration);
            for (float t = 0; t < data.fadeDuration; t += Time.unscaledDeltaTime)
            {
                blackFade.alpha = 1 - FadeProgress(t, data.fadeDuration);
                yield return null;
            }
            // Wait for the advancing press to be released, including held/repeated keys.
            while (NavigationHeld()) yield return null;
            yield return null;
            sequenceBlocksGameplay = false;
            if (hiddenHud != null) hiddenHud.gameObject.SetActive(true);
            blackFade.alpha = 0;
            Destroy(gameObject);
        }

        private void OnHandoffSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Camera incoming = Camera.main;
            if (incoming == null || incoming == storyCamera || incoming.gameObject.scene != scene)
                return;

            AudioListener listener = incoming.GetComponent<AudioListener>();
            if (listener != null && listener.isActiveAndEnabled) ReleaseStoryOutput();
        }

        private void ReleaseStoryOutput()
        {
            SceneManager.sceneLoaded -= OnHandoffSceneLoaded;
            if (storyCamera != null) storyCamera.enabled = false;
            if (storyListener != null) storyListener.enabled = false;
        }

        internal static bool NavigationHeld()
        {
            Keyboard k = Keyboard.current;
            return (k != null && k.anyKey.isPressed) ||
                (Mouse.current != null && Mouse.current.leftButton.isPressed);
        }

        public void ReturnToMenu()
        {
            if (music != null && music.isPlaying && !IsLoading)
            {
                IsLoading = true;
                if (musicBlend != null) StopCoroutine(musicBlend);
                StartCoroutine(FadeToMenu());
                return;
            }
            LoadMenu();
        }

        private IEnumerator FadeToMenu()
        {
            float mainVolume = music.volume;
            float spareVolume = spareMusic != null ? spareMusic.volume : 0;
            for (float t = 0; t < 0.18f; t += Time.unscaledDeltaTime)
            {
                float level = 1 - t / 0.18f;
                music.volume = mainVolume * level;
                if (spareMusic != null) spareMusic.volume = spareVolume * level;
                yield return null;
            }
            LoadMenu();
        }

        private void LoadMenu()
        {
            StopAllCoroutines(); sequenceBlocksGameplay = false;
            if (hiddenHud != null) hiddenHud.gameObject.SetActive(true);
            SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnHandoffSceneLoaded;
            if (captionMaterial != null) Destroy(captionMaterial);
            sequenceBlocksGameplay = false;
            if (hiddenHud != null) hiddenHud.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            sequenceBlocksGameplay = false;
            if (hiddenHud != null) hiddenHud.gameObject.SetActive(true);
            if (blackFade != null) blackFade.alpha = 0;
            if (music != null) music.Stop();
            if (spareMusic != null) spareMusic.Stop();
        }

        private static void SetRect(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        // Reuse the authored Canvas and controls; this trial is reversible in the Inspector.
        private void ApplyStorybookLayout()
        {
            picture.preserveAspect = false;
            picture.raycastTarget = false;
            Transform divider = captionGroup.transform.Find("Caption Divider");
            if (divider != null) divider.gameObject.SetActive(false);
            pageLabel.gameObject.SetActive(true);
            SetRect(pageLabel.rectTransform, new Vector2(0.60f, 0.026f), new Vector2(0.972f, 0.073f));
            pageLabel.alignment = TextAlignmentOptions.BottomRight;
            pageLabel.fontSize = 20;
            pageLabel.color = new Color32(239, 227, 194, 223);
            pageLabel.textWrappingMode = TextWrappingModes.NoWrap;
            caption.fontSize = 36;
            caption.color = StoryCaptionColor;
            caption.alignment = TextAlignmentOptions.TopLeft;
            caption.textWrappingMode = TextWrappingModes.Normal;
            caption.enableAutoSizing = true;
            caption.fontSizeMin = 32;
            caption.fontSizeMax = 36;
            captionMaterial = new Material(caption.fontSharedMaterial) { name = "Opening Caption Readability" };
            captionMaterial.EnableKeyword("UNDERLAY_ON");
            captionMaterial.SetColor("_UnderlayColor", new Color(0.02f, 0.04f, 0.06f, 0.9f));
            // Keep the warm caption legible when it sits on similarly light sky.
            captionMaterial.SetFloat("_UnderlayOffsetY", -0.35f);
            captionMaterial.SetFloat("_UnderlayDilate", 0.45f);
            captionMaterial.SetFloat("_UnderlaySoftness", 0.24f);
            caption.fontSharedMaterial = captionMaterial;
            pageLabel.fontSharedMaterial = captionMaterial;
        }

        private void LateUpdate()
        {
            if (storybookLayout && !IsLoading) FitStoryPicture();
        }

        private void FitStoryPicture()
        {
            if (picture == null || picture.sprite == null) return;
            var parent = picture.rectTransform.parent as RectTransform;
            if (parent == null || parent.rect.height <= 0 || parent.rect.width <= 0) return;
            if (lastStoryScreenSize == parent.rect.size && lastStorySprite == picture.sprite) return;
            lastStoryScreenSize = parent.rect.size;
            lastStorySprite = picture.sprite;
            float aspect = picture.sprite.rect.width / picture.sprite.rect.height;
            float width = Mathf.Max(parent.rect.width, parent.rect.height * aspect);
            RectTransform rect = picture.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(width, width / aspect);
            if (previousPicture != null && previousPicture.enabled && previousPicture.sprite != null)
            {
                var outgoing = previousPicture.rectTransform;
                float oldAspect = previousPicture.sprite.rect.width / previousPicture.sprite.rect.height;
                float oldWidth = Mathf.Max(parent.rect.width, parent.rect.height * oldAspect);
                outgoing.anchorMin = outgoing.anchorMax = outgoing.pivot = rect.pivot;
                outgoing.anchoredPosition = Vector2.zero;
                outgoing.sizeDelta = new Vector2(oldWidth, oldWidth / oldAspect);
            }
        }
    }
}
