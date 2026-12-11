using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    [DefaultExecutionOrder(100)]
    public sealed class TombEntranceSequence : MonoBehaviour
    {
        public const string SceneName = "Ch2_S2_TombEntrance";
        public const string ForestSpawn = "Spawn_FromForest";
        private static TombEntranceSequence active;
        public static bool BlocksGameplay => active != null && active.modal;
        [System.Serializable]
        public struct PaintedLayer
        {
            public SpriteRenderer renderer;
            public float travel;
        }

        [SerializeField] private PaintedLayer[] landscape;
        [SerializeField] private float midpoint;
        [SerializeField] private SpriteRenderer prints, trackGlow;
        [SerializeField] private AudioSource clue;
        public bool StoneRead => GameState.Instance != null && GameState.Instance.StoneRead;
        public bool TracksExamined => GameState.Instance != null && GameState.Instance.TracksExamined;
        private float[] restX;
        [SerializeField] private CanvasGroup curtain;
        [SerializeField] private Image cover;
        [SerializeField] private TMP_Text caption;
        [SerializeField] private Vector2 hintAnchor, observationAnchor;
        private TMP_Text hint, observation;
        private string locationPrompt, feedback, lastHint;
        private float feedbackUntil;
        private bool modal = true;
        private bool framed;
        private LevelBootstrap level;
        private Camera view;
        private ChapterSceneLoader loader;
        private NiamhMotionV8Presentation inspectingRig;

        public void Configure(PaintedLayer[] layers, float cameraMidpoint, SpriteRenderer shoeprints, SpriteRenderer glow,
            AudioSource clueSound, CanvasGroup backdrop, Image chapter, TMP_Text label, Vector2 hintPosition, Vector2 observationPosition)
        {
            landscape = layers;
            midpoint = cameraMidpoint;
            prints = shoeprints;
            trackGlow = glow;
            clue = clueSound;
            curtain = backdrop;
            cover = chapter;
            caption = label;
            hintAnchor = hintPosition;
            observationAnchor = observationPosition;
        }

        private void Awake()
        {
            active = this;
            restX = new float[landscape.Length];
            for (int i = 0; i < landscape.Length; i++)
                restX[i] = landscape[i].renderer.transform.position.x;
        }

        // The S2 hint has its own position below the painted road.
        public static bool ShowLocationPrompt(string prompt)
        {
            if (active == null) return false;
            active.locationPrompt = prompt;
            active.RefreshHint();
            return true;
        }

        public static bool TryShowInteractionFeedback(string text, float seconds)
        {
            if (active == null) return false;
            active.feedback = text;
            active.feedbackUntil = Time.unscaledTime + seconds;
            active.RefreshHint();
            return true;
        }

        private void RefreshHint()
        {
            if (hint == null) return;
            bool hidden = modal || ChapterPause.Active || (loader != null && loader.IsLoading);
            if (hidden || Time.unscaledTime >= feedbackUntil) feedback = null;
            string next = hidden ? string.Empty : feedback ?? locationPrompt;
            if (lastHint == next) return;
            lastHint = next;
            ChapterHUD.SetLevelPrompt(hint, KeyHintUnderlines.Format(next));
        }

        private void SetCaption(string line)
        {
            var panel = (RectTransform)caption.transform.parent;
            bool visible = !string.IsNullOrEmpty(line);
            if (visible && caption.text != line)
            {
                caption.text = line;
                Vector2 size = caption.GetPreferredValues(line);
                panel.sizeDelta = new Vector2(Mathf.Ceil(size.x) + 60, Mathf.Ceil(size.y) + 32);
            }
            if (panel.gameObject.activeSelf != visible) panel.gameObject.SetActive(visible);
        }

        private IEnumerator Start()
        {
            level = GetComponent<LevelBootstrap>();
            while (!level.ReadyToReveal) yield return null;
            prints.enabled = StoneRead;
            var hud = FindFirstObjectByType<ChapterHUD>();
            hint = hud.CreateLevelPrompt(curtain.transform.parent, "S2 interaction hint", hintAnchor);
            observation = hud.CreateLevelPrompt(curtain.transform.parent, "S2 investigation", observationAnchor);
            observation.fontSize = caption.fontSize;
            // The Forest frame's outer gold stroke occupies source pixels 10 and 11.
            var backing = observation.transform.parent.Find("Dark Backing").GetComponent<Image>();
            float inset = 12f / backing.pixelsPerUnit;
            backing.sprite = null;
            backing.type = Image.Type.Simple;
            backing.color = caption.transform.parent.GetComponent<Image>().color;
            backing.rectTransform.offsetMin = Vector2.one * inset;
            backing.rectTransform.offsetMax = -Vector2.one * inset;
            hud.SetPrompt(string.Empty);
            view = Camera.main;
            loader = FindFirstObjectByType<ChapterSceneLoader>();
            framed = true;
            for (float t = 0; t < 0.65f; t += Time.unscaledDeltaTime)
            {
                cover.color = new Color(1, 1, 1, Mathf.SmoothStep(0, 1, t / 0.65f));
                yield return null;
            }
            cover.color = Color.white;
            yield return new WaitForSecondsRealtime(1.75f);
            level.StartMusic(0.85f);
            yield return Fade(1, 0, 0.85f);
            cover.enabled = false;
            curtain.gameObject.SetActive(false);
            modal = false;
        }

        private void LateUpdate()
        {
            RefreshHint();
            if (!framed || view == null) return;
            float delta = view.transform.position.x - midpoint;
            for (int i = 0; i < landscape.Length; i++)
            {
                var layer = landscape[i];
                if (layer.travel == 1f) continue;
                Transform painted = layer.renderer.transform;
                Vector3 pos = painted.position;
                pos.x = restX[i] + delta * (1f - layer.travel);
                painted.position = pos;
            }
        }

        public void Inspect(PlayerController2D player, bool tracks)
        {
            if (modal || ChapterPause.Active || !player.IsGrounded || (tracks && !StoneRead)) return;
            StartCoroutine(InspectRoutine(player, tracks));
        }

        private IEnumerator InspectRoutine(PlayerController2D player, bool tracks)
        {
            modal = true;
            FindFirstObjectByType<ChapterHUD>()?.SetPrompt(string.Empty);
            if (!tracks && !StoneRead)
            {
                prints.enabled = true;
                clue.Play();
            }
            const float observationSeconds = 2.4f;
            ChapterHUD.SetLevelPrompt(observation, tracks ? GameState.TracksObservation : GameState.StoneObservation);
            if (tracks)
            {
                yield return new WaitForSeconds(0.65f);
                yield return FlashTracks();
                inspectingRig = player.GetComponentInChildren<NiamhMotionV8Presentation>();
                if (inspectingRig != null) inspectingRig.BeginTrackInspection(observationSeconds);
            }
            yield return new WaitForSeconds(observationSeconds);
            if (inspectingRig != null) inspectingRig.EndTrackInspection();
            inspectingRig = null;
            if (tracks) GameState.Instance.RecordTracks();
            else GameState.Instance.RecordStone();
            ChapterHUD.SetLevelPrompt(observation, string.Empty);
            // A held inspection key must be released before the next action.
            while (Keyboard.current != null && Keyboard.current.eKey.isPressed) yield return null;
            modal = false;
        }

        private IEnumerator FlashTracks()
        {
            const float duration = 1f;
            float start = Time.time;
            trackGlow.enabled = true;
            while (Time.time - start < duration)
            {
                float phase = (Time.time - start) / duration;
                float pulse = Mathf.Sin(phase * Mathf.PI * 2f);
                float fade = Mathf.Clamp01(Mathf.Min(phase, 1f - phase) / 0.08f);
                trackGlow.color = new Color(1f, 1f, 1f, fade * (0.35f + 0.65f * pulse * pulse));
                yield return null;
            }
            trackGlow.enabled = false;
        }

        public void EnterDoorway()
        {
            if (!modal && StoneRead && TracksExamined) StartCoroutine(Ending());
        }

        private IEnumerator Ending()
        {
            modal = true;
            FindFirstObjectByType<ChapterHUD>()?.SetPrompt(string.Empty);
            SetCaption(string.Empty);
            level.StopMusic(0.9f);
            curtain.gameObject.SetActive(true);
            yield return Fade(0, 1, 0.9f);
            const string storyName = "Ch2_S3_ThresholdStory";
            yield return SceneManager.LoadSceneAsync(storyName, LoadSceneMode.Additive);
            Scene storyScene = SceneManager.GetSceneByName(storyName);
            var story = storyScene.GetRootGameObjects()[0].GetComponent<OpeningSequencePlayer>();
            while (!story.ReadyForLevelChange) yield return null;
            yield return SceneManager.UnloadSceneAsync(storyScene);
            var panel = (RectTransform)caption.transform.parent;
            panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.5f);
            panel.GetComponent<Image>().enabled = false;
            SetCaption(KeyHintUnderlines.Format("Beyond the threshold\n\nEnd of this preview\nPress E to return to the Main Menu"));
            do { yield return null; } while (OpeningSequencePlayer.NavigationHeld());
            while (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) yield return null;
            loader.ReturnToMenu();
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                curtain.alpha = Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, elapsed / duration));
                yield return null;
            }
            curtain.alpha = to;
        }

        private void OnDestroy()
        {
            if (inspectingRig != null) inspectingRig.EndTrackInspection();
            if (trackGlow != null) trackGlow.enabled = false;
            if (active == this) active = null;
        }
    }
}
