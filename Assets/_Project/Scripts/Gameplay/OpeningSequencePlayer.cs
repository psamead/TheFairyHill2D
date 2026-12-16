using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace TheFairyHills.Gameplay
{
    /// <summary>Plays story pages and hands off to a new scene or reveals the current level.</summary>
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
        [SerializeField] private VideoPlayer openingVideo;
        [SerializeField] private RawImage openingVideoImage;
        public Camera storyCamera;
        public AudioListener storyListener;
        public EventSystem storyEvents;
        public static bool BlocksGameplay => sequenceBlocksGameplay || MenuEntryFade.BlocksGameplay || TombEntranceSequence.BlocksGameplay || TombCorridorSequence.BlocksGameplay;
        private static bool sequenceBlocksGameplay;
        public int CurrentIndex { get; private set; }
        public bool IsChapterCard { get; private set; }
        public bool IsLoading { get; private set; }
        internal bool ReadyForLevelChange { get; private set; }
        private bool BeforeLevelChange => data != null && data.beforeLevelChange;
        public float PageElapsed { get; private set; }
        public int CompletionCount { get; private set; }
        private float acceptAfter;
        private bool transitioning;
        private ChapterHUD hiddenHud;
        [SerializeField] private bool storybookLayout = true;
        private UnityEngine.UI.Image previousPicture;
        private StoryPagePulse pulse, outgoingPulse;
        private AudioSource spareMusic;
        private Coroutine musicBlend;
        private double pageStart;
        private bool useAudioClock;
        private bool waitingForOpening;
        private bool awaitingKeyRelease = true;
        private bool skipAfterDissolve;
        private bool fadingMusicIn;
        [SerializeField] private CanvasGroup inLevelPages;
        private int inLevelEntryFrame;
        private bool awaitingLevel;
        internal void RevealLevelEntry()
        {
            awaitingLevel = false;
            pageStart = TimelineTime;
        }
        private const string NavigationHint = "ANY KEY — NEXT · ESC — SKIP";

        private static readonly Color StoryCaptionColor = new Color32(239, 227, 194, 255);

        private double TimelineTime => useAudioClock ? AudioSettings.dspTime : Time.unscaledTimeAsDouble;
        private bool textSwitched;
        private float previousDim;
        private Material captionMaterial;
        private Material goldEdgeMaterial;
        private Material tintedHintMaterial;
        private static readonly Color DefaultHintColor = new Color32(239, 227, 194, 223);
        private Vector2 lastStoryScreenSize;
        private Sprite lastStorySprite;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession() => sequenceBlocksGameplay = false;

        // Interleaved pages use the opening layout. The level owns the input lock.
        public CanvasGroup interleavedPages;
        public bool PageSkipped { get; private set; }

        internal IEnumerator PresentPage(int index)
        {
            var frame = data.frames[index];
            CurrentIndex = index;
            picture.sprite = frame.image;
            FitStoryPicture();
            ApplyPageText();
            caption.alignment = TextAlignmentOptions.Center;
            PageSkipped = false;
            bool armed = !NavigationHeld();
            float fade = data.fadeDuration;
            float end = frame.duration + fade;
            for (PageElapsed = 0; PageElapsed < end + fade; PageElapsed += Time.deltaTime)
            {
                if (!NavigationHeld()) armed = true;
                var kb = Keyboard.current;
                if (kb != null && kb.escapeKey.wasPressedThisFrame)
                {
                    PageSkipped = true;
                    break;
                }
                if (armed && kb != null && kb.anyKey.wasPressedThisFrame && PageElapsed < end)
                {
                    end = PageElapsed;
                    armed = false;
                }
                float visible = Mathf.Min(PageElapsed, end + fade - PageElapsed);
                interleavedPages.alpha = Mathf.SmoothStep(0, 1, visible / fade);
                yield return null;
            }
            interleavedPages.alpha = 0;
            CompletionCount++;
        }

        private void Awake()
        {
            if (interleavedPages)
            {
                ApplyStorybookLayout();
                interleavedPages.alpha = 0;
                return;
            }
            awaitingLevel = data != null && data.levelEntry;
            sequenceBlocksGameplay = true;
            if (storybookLayout) ApplyStorybookLayout();
            blackFade.alpha = inLevelPages == null || awaitingLevel || BeforeLevelChange ? 1 : 0;
            if (awaitingLevel || BeforeLevelChange)
            {
                inLevelPages.alpha = 1;
                hiddenHud = FindFirstObjectByType<ChapterHUD>();
                if (hiddenHud != null) hiddenHud.gameObject.SetActive(false);
            }
            if (nextButton != null) nextButton.gameObject.SetActive(false);
            if (skipButton != null) skipButton.gameObject.SetActive(false);
            PrepareOutgoingPicture();
        }

        private void PrepareOutgoingPicture()
        {
            previousPicture = Instantiate(picture, picture.transform.parent);
            previousPicture.name = "Outgoing Story Picture";
            previousPicture.transform.SetSiblingIndex(picture.transform.GetSiblingIndex() + 1);
            previousPicture.raycastTarget = false;
            previousPicture.enabled = false;
        }

        // The threshold can hand the running DSP voice to the next scene, independently of its Canvas.
        private bool replayMode;

        // The satchel owns the pause and selection. Only borrow the page renderer.
        internal IEnumerator Replay(OpeningSequenceData pages)
        {
            replayMode = true;
            data = pages;
            gameObject.SetActive(true);
            if (!previousPicture) PrepareOutgoingPicture();
            interleavedPages.alpha = 1;
            bool skip = false;
            for (int i = 0; i < data.frames.Length && !skip; i++)
            {
                SetPage(i, Time.unscaledTimeAsDouble, i == 0);
                bool armed = !NavigationHeld();
                bool advance = false;
                while (PageElapsed < Duration)
                {
                    yield return null;
                    PageElapsed = (float)(Time.unscaledTimeAsDouble - pageStart);
                    DrawTransition();
                    if (!NavigationHeld()) armed = true;
                    if (!armed) continue;
                    if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                    {
                        skip = true;
                        break;
                    }
                    if ((Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                        || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
                        advance = true;
                    if (advance && PageElapsed >= data.fadeDuration) break;
                }
            }
            while (NavigationHeld()) yield return null;
            outgoingPulse?.Dispose();
            pulse?.Dispose();
            outgoingPulse = pulse = null;
            previousPicture.enabled = false;
            picture.sprite = null;
            gameObject.SetActive(false);
        }

        private bool carryMusic;
        internal void HandOffToCorridor(TombCorridorSequence destination)
        {
            hiddenHud = null; // The door reveal owns the HUD until input resumes.
            if (!carryMusic) return;
            music.transform.SetParent(null);
            SceneManager.MoveGameObjectToScene(music.gameObject, destination.gameObject.scene);
            destination.Music = music;
            music.volume = data.musicVolume;
            music = null;
        }

        private IEnumerator Start()
        {
            if (interleavedPages)
            {
                if (!replayMode && SceneManager.sceneCount == 1)
                {
                    for (int i = 0; i < data.frames.Length; i++)
                    {
                        yield return PresentPage(i);
                        if (PageSkipped) break;
                    }
                }
                yield break;
            }
            if (data == null || data.frames == null || data.frames.Length == 0)
            {
                Debug.LogError("Opening sequence has no frames.", this);
                ReturnToMenu();
                yield break;
            }
            int firstPage = 0;
            if (openingVideo != null)
            {
                awaitingLevel = true;
                carryMusic = SceneManager.GetSceneByName(TombEntranceSequence.SceneName).isLoaded && music != null;
                if (carryMusic)
                {
                    var voice = new GameObject("Level Music").AddComponent<AudioSource>();
                    voice.transform.SetParent(transform, false);
                    voice.playOnAwake = false;
                    voice.outputAudioMixerGroup = music.outputAudioMixerGroup;
                    music = voice;
                }
                // Keep the screen black until the decoder has actually delivered a picture.
                openingVideo.Play();
                double deadline = Time.realtimeSinceStartupAsDouble + 10;
                while ((openingVideo.texture == null || openingVideo.frame < 0) &&
                       Time.realtimeSinceStartupAsDouble < deadline) yield return null;
                if (openingVideo.texture != null && openingVideo.frame >= 0)
                    openingVideoImage.texture = openingVideo.texture;
                else
                {
                    Debug.LogWarning("Opening video failed to deliver a frame. Continuing with the next page.", this);
                    openingVideo.Stop();
                    openingVideoImage.enabled = false;
                    firstPage = 1;
                    blackFade.alpha = 0;
                }
                awaitingLevel = false;
            }
            useAudioClock = music != null && data.music != null && AudioSettings.outputSampleRate > 0;
            double start = TimelineTime;
            if (useAudioClock)
            {
                music.clip = data.music;
                music.loop = BeforeLevelChange;
                music.volume = 0;
                fadingMusicIn = true;
                // Give the mixer room to queue the clip and reveal the picture at the same DSP time.
                if (!BeforeLevelChange) start += 0.15;
                music.PlayScheduled(start);
                waitingForOpening = true;
            }
            SetPage(firstPage, start, true);
            if (TryGetComponent<ChestMemoryTransition>(out var memory))
            {
                awaitingLevel = true;
                yield return memory.Reveal(inLevelPages);
                inLevelEntryFrame = Time.frameCount;
                awaitingLevel = false;
                pageStart = TimelineTime;
            }
        }

        private float Duration => IsChapterCard ? data.chapterDuration : data.frames[CurrentIndex].duration;

        private void Update()
        {
            if (interleavedPages || awaitingLevel || IsLoading || Time.timeScale <= 0) return;
            double now = TimelineTime;
            if (waitingForOpening)
            {
                if (now < pageStart) return;
                waitingForOpening = false;
            }
            PageElapsed = (float)(now - pageStart);
            if (CurrentIndex == 0 && (inLevelPages == null || data.levelEntry || BeforeLevelChange))
                blackFade.alpha = 1 - FadeProgress(PageElapsed, data.fadeDuration);
            if (fadingMusicIn)
            {
                float gain = Mathf.Clamp01((BeforeLevelChange ? music.time : PageElapsed) / 1.5f);
                music.volume = data.musicVolume * gain;
                fadingMusicIn = gain < 1;
            }
            while (PageElapsed >= Mathf.Max(0.01f, Duration))
            {
                if (IsChapterCard || (inLevelPages != null && CurrentIndex == data.frames.Length - 1))
                {
                    StartCoroutine(Complete());
                    return;
                }
                // Carry frame-time overshoot into the next shot, including the dissolve.
                SetPage(CurrentIndex + 1, pageStart + Mathf.Max(0.01f, Duration), false);
                PageElapsed = (float)(now - pageStart);
            }
            DrawTransition();
            bool entering = CurrentIndex == 0 && PageElapsed < data.fadeDuration;
            if (skipAfterDissolve && !transitioning && !entering)
            {
                skipAfterDissolve = false;
                RequestSkip();
                return;
            }
            Keyboard k = Keyboard.current;
            if (inLevelPages != null)
            {
                // Only a fresh press after the triggering Q can navigate the in-level story.
                if (Time.frameCount == inLevelEntryFrame) return;
                if (entering)
                {
                    if (k != null && k.escapeKey.wasPressedThisFrame) skipAfterDissolve = true;
                    return;
                }
            }
            else
            {
                if (CurrentIndex == 0 && blackFade.alpha > 0) return;
                if (awaitingKeyRelease)
                {
                    awaitingKeyRelease = NavigationHeld();
                    return;
                }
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
            if (inLevelPages != null && target >= data.frames.Length)
            {
                StartCoroutine(Complete());
                return;
            }
            if (musicBlend != null)
            {
                StopCoroutine(musicBlend);
                if (spareMusic != null) spareMusic.Stop();
                musicBlend = null;
            }
            if (!BeforeLevelChange) fadingMusicIn = false;
            SetPage(target, TimelineTime, false);
            if (!BeforeLevelChange && music != null && data.music != null)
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
            outgoingPulse?.Dispose();
            outgoingPulse = pulse;
            outgoingPulse?.MoveTo(previousPicture.rectTransform);
            pulse = null;
            previousPicture.sprite = picture.sprite;
            previousPicture.enabled = !first && previousPicture.sprite != null;
            previousDim = chapterDim.color.a;
            CurrentIndex = index;
            IsChapterCard = index >= data.frames.Length;
            pageStart = start;
            PageElapsed = Mathf.Max(0, (float)(TimelineTime - start));
            acceptAfter = Time.unscaledTime + 0.2f;
            picture.sprite = IsChapterCard ? data.chapterImage : data.frames[index].image;
            if (openingVideo != null) picture.enabled = picture.sprite != null;
            picture.preserveAspect = true;
            if (storybookLayout) FitStoryPicture();
            var fx = IsChapterCard ? null : data.frames[index].pulse;
            if (fx != null && fx.star != null && fx.arc != null && fx.ring != null)
                pulse = new StoryPagePulse(picture.rectTransform, fx);
            textSwitched = first;
            transitioning = !first;
            if (first) ApplyPageText();
            DrawTransition();
        }

        internal static float FadeProgress(float elapsed, float duration) =>
            duration > 0 ? Mathf.Clamp01(elapsed / duration) : 1;

        private void DrawTransition()
        {
            pulse?.Draw(PageElapsed);
            if (!transitioning)
            {
                if (pulse != null) captionGroup.alpha = 1 - pulse.WhiteAlpha;
                return;
            }
            float progress = data.fadeDuration > 0 ? Mathf.Clamp01(PageElapsed / data.fadeDuration) : 1;
            if (openingVideo != null && CurrentIndex == 1 && openingVideoImage.enabled)
            {
                openingVideoImage.color = new Color(1, 1, 1, 1 - progress);
                if (progress >= 1)
                {
                    openingVideoImage.enabled = false;
                    openingVideo.Stop();
                }
            }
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
                // At peak white only the outgoing white layer dissolves into the next page.
                float artworkAlpha = outgoingPulse?.WhiteAlpha >= 1f ? 0 : 1 - progress;
                previousPicture.color = new Color(1, 1, 1, artworkAlpha);
                chapterDim.color = new Color(0, 0, 0, Mathf.Lerp(previousDim, 0, progress));
            }
            if (progress >= 0.5f && !textSwitched)
            {
                ApplyPageText();
                textSwitched = true;
            }
            outgoingPulse?.SetOpacity(1 - progress);
            float white = progress < 0.5f ? outgoingPulse?.WhiteAlpha ?? 0 : pulse?.WhiteAlpha ?? 0;
            captionGroup.alpha = Mathf.Abs(2 * progress - 1) * (1 - white);
            if (progress >= 1)
            {
                previousPicture.enabled = false;
                outgoingPulse?.Dispose();
                outgoingPulse = null;
                transitioning = false;
            }
        }

        private void ApplyPageText()
        {
            pageLabel.text = IsChapterCard ? "" : NavigationHint;
            if (chapterNumber != null) chapterNumber.text = IsChapterCard ? data.chapterNumber : "";
            if (chapterTitle != null) chapterTitle.text = IsChapterCard ? data.chapterTitle : "";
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
            if (frame.goldEdge && goldEdgeMaterial == null)
            {
                goldEdgeMaterial = new Material(captionMaterial) { name = "Story Caption Fine Gold Edge" };
                goldEdgeMaterial.DisableKeyword("UNDERLAY_ON");
                goldEdgeMaterial.SetColor("_OutlineColor", new Color32(245, 207, 128, 255));
                goldEdgeMaterial.SetFloat("_OutlineWidth", 0.12f);
                goldEdgeMaterial.EnableKeyword("OUTLINE_ON");
            }
            caption.fontSharedMaterial = frame.goldEdge ? goldEdgeMaterial : captionMaterial;
            if (frame.navigationTint.a > 0f)
            {
                if (tintedHintMaterial == null)
                {
                    tintedHintMaterial = new Material(captionMaterial);
                    tintedHintMaterial.EnableKeyword("UNDERLAY_ON");
                }
                pageLabel.fontSharedMaterial = tintedHintMaterial;
                pageLabel.color = frame.navigationTint;
            }
            else
            {
                pageLabel.fontSharedMaterial = captionMaterial;
                pageLabel.color = DefaultHintColor;
            }
            if (data.levelEntry)
            {
                caption.alignment = frame.alignRight ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.MidlineLeft;
                caption.textWrappingMode = TextWrappingModes.NoWrap;
                caption.text = "<line-height=1.44em>" + frame.caption;
            }
            else if (BeforeLevelChange)
            {
                caption.alignment = TextAlignmentOptions.Center;
                caption.textWrappingMode = TextWrappingModes.NoWrap;
            }
            caption.SetMaterialDirty();
        }

        private IEnumerator Complete()
        {
            IsLoading = true; transitioning = true; CompletionCount++;
            if (data.levelEntry)
            {
                for (float elapsed = 0; elapsed < data.fadeDuration; elapsed += Time.unscaledDeltaTime)
                {
                    inLevelPages.alpha = 1 - FadeProgress(elapsed, data.fadeDuration);
                    yield return null;
                }
                inLevelPages.alpha = 0;
                SceneManager.UnloadSceneAsync(gameObject.scene);
                yield break;
            }
            // The last memory page already ends in white. Reveal the retained forest through that white.
            if (inLevelPages != null && pulse != null)
                blackFade.GetComponent<Image>().color = Color.white;
            float initialVolume = music != null ? music.volume : 0;
            for (float t = 0; t < data.fadeDuration; t += Time.unscaledDeltaTime)
            {
                float u = t / data.fadeDuration;
                blackFade.alpha = u;
                if (!carryMusic && music != null) music.volume = initialVolume * (1 - u);
                yield return null;
            }
            blackFade.alpha = 1;
            if (!carryMusic && music != null) music.Stop();
            if (BeforeLevelChange)
            {
                ReadyForLevelChange = true;
                // A standalone Editor preview has no persistent loader to receive the handoff.
                if (SceneManager.sceneCount == 1)
                    SceneManager.LoadSceneAsync(data.nextScene);
                yield break;
            }
            // Clear the story artwork under black before revealing the destination.
            foreach (Transform layer in blackFade.transform.parent)
                if (layer != blackFade.transform) layer.gameObject.SetActive(false);
            if (inLevelPages != null)
            {
                for (float t = 0; t < data.fadeDuration; t += Time.unscaledDeltaTime)
                {
                    blackFade.alpha = 1 - FadeProgress(t, data.fadeDuration);
                    yield return null;
                }
                blackFade.alpha = 0;
                SceneManager.UnloadSceneAsync(gameObject.scene);
                yield break;
            }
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
            if (goldEdgeMaterial != null) Destroy(goldEdgeMaterial);
            if (tintedHintMaterial != null) Destroy(tintedHintMaterial);
            if (interleavedPages) return;
            sequenceBlocksGameplay = false;
            if (hiddenHud != null) hiddenHud.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            if (interleavedPages) return;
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
            pageLabel.color = DefaultHintColor;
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
