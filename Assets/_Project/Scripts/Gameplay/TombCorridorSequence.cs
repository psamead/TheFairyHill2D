using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace TheFairyHills.Gameplay
{
    [DefaultExecutionOrder(110)]
    public sealed class TombCorridorSequence : MonoBehaviour
    {
        public const string SceneName = "Ch2_S3_TombCorridor";
        private static TombCorridorSequence active;
        public static bool BlocksGameplay => active && active.modal;
        public S3CorridorLights lights;
        public const string StoryName = "Ch2_S3_CorridorStory";
        public Transform wall, door, hairpin, glint, iron;
        public Image pulseCore, pulseRing, pulseStar, memoryFrame;
        public CanvasGroup pulse;
        public S3RippleStone[] stones;
        private OpeningSequencePlayer story;
        public GameObject sunlight;
        public AudioSource effects;
        public AudioClip slam, ring, answer, ignition, score;
        internal AudioSource Music { get; set; }
        public CanvasGroup curtain;
        public Image picture, outgoing;
        public Sprite painting, wearing;
        public TMP_Text caption, navigation;
        public float exit;
        private PlayerController2D player;
        private NiamhMotionV8Presentation rig;
        private ChapterHUD hud;
        private TMP_Text prompt;
        private Camera view;
        private bool modal = true, skipOpening, nearPin;
        private int nextCue;
        private Vector3 shut;

        private void Awake()
        {
            active = this;
            shut = door.position;
        }

        private IEnumerator Start()
        {
            var level = GetComponent<LevelBootstrap>();
            while (!level.ReadyToReveal) yield return null;
            player = FindFirstObjectByType<PlayerController2D>();
            rig = player.GetComponentInChildren<NiamhMotionV8Presentation>();
            hud = FindFirstObjectByType<ChapterHUD>(FindObjectsInactive.Include);
            hud.gameObject.SetActive(false);
            prompt = hud.CreateLevelPrompt(curtain.transform.parent, "Hairpin prompt", new Vector2(.5f, .18f));
            view = Camera.main;
            lights.player = player.transform;
            hairpin.gameObject.SetActive(!GameState.Instance.HasHairpin);
            // Direct Editor entry has no threshold to donate a voice.
            if (!Music)
            {
                var source = new GameObject("Level Music").AddComponent<AudioSource>();
                source.transform.SetParent(transform, false);
                source.clip = score;
                source.volume = .30f;
                source.loop = true;
                source.Play();
                Music = source;
            }

            yield return SceneManager.LoadSceneAsync(StoryName, LoadSceneMode.Additive);
            var storyScene = SceneManager.GetSceneByName(StoryName);
            story = storyScene.GetRootGameObjects()[0].GetComponent<OpeningSequencePlayer>();
            const float drop = 1.22f, closed = drop + .32f;
            for (float t = 0; t < closed; t += Time.deltaTime)
            {
                if (SkipPressed) { skipOpening = true; break; }
                float fall = Mathf.Clamp01((t - drop) / .32f);
                door.position = shut + Vector3.up * (6.6f * (1 - fall * fall));
                curtain.alpha = 1 - Mathf.Clamp01(t / .28f);
                yield return null;
            }
            door.position = shut;
            sunlight.SetActive(false);
            curtain.alpha = 1;
            if (!skipOpening)
            {
                effects.PlayOneShot(slam);
                yield return story.PresentPage(0);
                skipOpening = story.PageSkipped;
                if (!skipOpening) yield return CloseUp();
                if (!skipOpening) yield return ChestPulse();
            }
            pulse.gameObject.SetActive(false);
            lights.ChestGlow = .44f;
            lights.SetSeep(1);
            curtain.alpha = 0;
            if (!skipOpening)
            {
                yield return story.PresentPage(2);
                skipOpening = story.PageSkipped;
            }
            if (!skipOpening) yield return Startled();
            if (skipOpening)
            {
                effects.Stop();
                nextCue = lights.fires.Length;
                lights.FinishIgnition();
            }
            player.FaceLeft(false);
            yield return SceneManager.UnloadSceneAsync(storyScene);
            yield return Release();
        }

        private static bool SkipPressed => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

        private IEnumerator CloseUp()
        {
            var frame = story.data.frames[1];
            var insert = story.GetComponentInChildren<S3ColdPulse>(true);
            story.picture.sprite = frame.image;
            story.captionGroup.alpha = 0;
            insert.Begin(frame.pulse);
            bool armed = !OpeningSequencePlayer.NavigationHeld();
            bool sounded = false;
            for (float t = 0; t < frame.duration; t += Time.deltaTime)
            {
                if (SkipPressed) { skipOpening = true; break; }
                if (!OpeningSequencePlayer.NavigationHeld()) armed = true;
                // Advance to the white tail without sending the same key to U4.
                if (armed && Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                {
                    t = Mathf.Max(t, 2.16f);
                    armed = false;
                }
                if (!sounded && t >= .98f)
                {
                    effects.PlayOneShot(answer);
                    sounded = true;
                }
                insert.Draw(t, story.picture.rectTransform.rect.width * frame.pulse.brushWidth / 1456f);
                story.interleavedPages.alpha = 1 - Mathf.SmoothStep(0, 1, (t - 2.38f) / .32f);
                yield return null;
            }
            story.interleavedPages.alpha = 0;
            insert.gameObject.SetActive(false);
            story.captionGroup.alpha = 1;
        }

        private IEnumerator ChestPulse()
        {
            var shadow = pulse.GetComponentInChildren<S3PulseShadow>(true);
            var anchor = (RectTransform)pulse.transform;
            pulseRing.enabled = false; // The moving aperture draws its own luminous edge.
            pulse.alpha = 1;
            pulse.gameObject.SetActive(true);
            for (float t = 0; t < 4.12f; t += Time.deltaTime)
            {
                if (SkipPressed) { skipOpening = true; break; }
                float point = Mathf.SmoothStep(0, 1, (t - .4f) / .11f);
                float turn = Mathf.SmoothStep(0, 1, (t - .8f) / 1.18f);
                float star = Mathf.SmoothStep(0, 1, (t - .8f) / .32f)
                    * (1 - Mathf.SmoothStep(0, 1, (t - 1.46f) / .78f));
                float halo = Mathf.SmoothStep(0, 1, (t - 1.04f) / .94f);
                float wave = Mathf.Clamp01((t - 1.4f) / 2.42f);
                float reveal = Mathf.SmoothStep(0, 1, (t - 3.82f) / .3f);
                lights.ChestGlow = point * (.44f + star * .96f);
                pulseStar.color = new Color(1, 1, 1, star);
                pulseStar.rectTransform.localRotation = Quaternion.Euler(0, 0, 115 * turn - 62);
                pulseStar.rectTransform.localScale = Vector3.one * (.12f + star * .88f);
                pulseCore.rectTransform.localScale = Vector3.one * (.075f + halo * .96f);
                pulseCore.color = new Color(.62f, .94f, 1, point * (1 - halo * .58f));
                curtain.alpha = wave > 0 ? 0 : 1;
                shadow.enabled = wave > 0;
                if (wave > 0) shadow.Sweep(anchor, wave * (.28f + .72f * wave));
                lights.SetSeep(reveal);
                pulse.alpha = 1 - reveal;
                yield return null;
            }
        }

        private IEnumerator Release()
        {
            do { yield return null; } while (OpeningSequencePlayer.NavigationHeld());
            hud.gameObject.SetActive(true);
            modal = false;
        }

        private void Update()
        {
            if (!player || modal) return;
            if (ChapterPause.Active || hud.Satchel.ConsumedClose)
            {
                if (nearPin) ChapterHUD.SetLevelPrompt(prompt, "");
                nearPin = false;
                return;
            }
            float x = player.Body.position.x;
            bool grounded = player.IsGrounded;
            bool taken = GameState.Instance.HasHairpin;
            bool close = !taken && grounded && Mathf.Abs(x - hairpin.position.x) < 1.4f;
            if (nearPin != close)
            {
                nearPin = close;
                ChapterHUD.SetLevelPrompt(prompt, close ? KeyHintUnderlines.Format("E   Pick up the hairpin") : "");
            }
            else if (close && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                StartCoroutine(Memory());
            if (taken && grounded && x >= exit) StartCoroutine(EndPreview());
        }

        private IEnumerator Startled()
        {
            // Keep a short, unlit view of the live corridor after the painted fires fade.
            for (float t = 0; t < .4f; t += Time.deltaTime)
            {
                if (SkipPressed) { skipOpening = true; yield break; }
                yield return null;
            }
            lights.BeginIgnition();
            while (lights.Age < lights.Duration)
            {
                if (SkipPressed) { skipOpening = true; yield break; }
                player.FaceLeft(lights.Age >= .16f && lights.Age < .92f);
                yield return null;
            }
        }

        private static void ApplyUnderlay(Material material)
        {
            material.EnableKeyword("UNDERLAY_ON");
            material.SetColor("_UnderlayColor", new Color(.02f, .04f, .06f, .9f));
            material.SetFloat("_UnderlayOffsetY", -.35f);
            material.SetFloat("_UnderlayDilate", .45f);
            material.SetFloat("_UnderlaySoftness", .24f);
        }

        private IEnumerator Memory()
        {
            modal = true;
            nearPin = false;
            ChapterHUD.SetLevelPrompt(prompt, "");
            GameState.Instance.CollectHairpin();
            hud.gameObject.SetActive(false);
            if (rig) rig.BeginTrackInspection(1.2f);
            yield return new WaitForSeconds(.64f);
            hairpin.gameObject.SetActive(false);
            yield return new WaitForSeconds(.56f);
            if (rig) rig.EndInspection();
            var originalPosition = caption.rectTransform.anchoredPosition;
            float originalSize = caption.fontSize;
            var material = caption.fontMaterial;
            bool skip = false;
            navigation.enabled = picture.enabled = true;
            ApplyUnderlay(navigation.fontMaterial);
            const float fade = .4f;
            for (int page = 0; page < 3 && !skip; page++)
            {
                outgoing.sprite = picture.sprite;
                outgoing.rectTransform.localScale = picture.rectTransform.localScale;
                outgoing.enabled = page > 0;
                picture.sprite = page == 0 ? hairpin.GetComponent<SpriteRenderer>().sprite :
                    page == 1 ? painting : wearing;
                memoryFrame.enabled = page == 0;
                picture.rectTransform.localScale = Vector3.one * (page == 0 ? .48f : 1f);
                caption.text = page == 0 ? "One petal was always shorter." :
                    page == 1 ? "" : "She liked it that way.";
                if (page == 2)
                {
                    caption.rectTransform.anchoredPosition = new Vector2(529, -223);
                    caption.fontSize = 45;
                    ApplyUnderlay(material);
                }
                float hold = page == 0 ? 3.5f : page == 1 ? 3f : 4.2f;
                bool armed = !OpeningSequencePlayer.NavigationHeld();
                bool advance = false;
                for (float t = 0; t < fade + hold; t += Time.deltaTime)
                {
                    float blend = Mathf.SmoothStep(0, 1, t / fade);
                    curtain.alpha = page == 0 ? blend : 1;
                    picture.color = new Color(1, 1, 1, page == 0 ? 1 : blend);
                    caption.alpha = page == 2 ? blend : 1;
                    if (blend >= 1) outgoing.enabled = false;
                    if (SkipPressed) { skip = true; break; }
                    if (!OpeningSequencePlayer.NavigationHeld()) armed = true;
                    if (armed && Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                        advance = true;
                    if (advance && blend >= 1) break;
                    yield return null;
                }
            }
            float from = curtain.alpha;
            for (float t = 0; t < fade; t += Time.deltaTime)
            {
                curtain.alpha = from * (1 - Mathf.SmoothStep(0, 1, t / fade));
                yield return null;
            }
            curtain.alpha = 0;
            caption.text = "";
            caption.rectTransform.anchoredPosition = originalPosition;
            caption.fontSize = originalSize;
            caption.alpha = 1;
            material.DisableKeyword("UNDERLAY_ON");
            navigation.fontMaterial.DisableKeyword("UNDERLAY_ON");
            outgoing.enabled = memoryFrame.enabled = picture.enabled = navigation.enabled = false;
            outgoing.sprite = picture.sprite = null;
            outgoing.rectTransform.localScale = picture.rectTransform.localScale = Vector3.one;
            picture.color = Color.white;
            yield return Release();
        }

        private IEnumerator EndPreview()
        {
            modal = true;
            hud.gameObject.SetActive(false);
            caption.rectTransform.anchoredPosition = Vector2.zero;
            caption.text = KeyHintUnderlines.Format("Beyond the threshold\n\nEnd of this preview\nPress E to return to the Main Menu");
            GetComponent<LevelBootstrap>().StopMusic(1);
            for (float t = 0; t < .55f; t += Time.deltaTime)
            {
                curtain.alpha = Mathf.SmoothStep(0, 1, t / .55f);
                yield return null;
            }
            curtain.alpha = 1;
            do { yield return null; } while (OpeningSequencePlayer.NavigationHeld());
            while (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) yield return null;
            FindFirstObjectByType<ChapterSceneLoader>().ReturnToMenu();
        }

        private void LateUpdate()
        {
            if (!player) return;
            float t = Time.time;
            wall.position = Vector3.right * ((view.transform.position.x - 9.6f) * .5f);
            iron.position = rig ? rig.CollarPosition : player.transform.position + Vector3.up * 1.22f;
            iron.localScale = lights.ChestGlow > 0 ? Vector3.one : Vector3.zero;
            if (pulse.gameObject.activeSelf)
            {
                var anchor = (RectTransform)pulse.transform;
                // The crossbar sits 56% down the centered 0.21-unit broken-cord sprite.
                anchor.anchorMin = anchor.anchorMax = view.WorldToViewportPoint(iron.TransformPoint(0, -.0126f, 0));
            }
            float cycle = t / 1.2f;
            float glintPhase = Mathf.Repeat(cycle, 1);
            float breath = Mathf.SmoothStep(0, 1, 1 - Mathf.Abs(glintPhase * 2 - 1));
            float flare = Mathf.FloorToInt(cycle) % 3 == 2 && glintPhase >= .5f && glintPhase < .625f
                ? Mathf.Sin(Mathf.PI * (glintPhase - .5f) / .125f) : 0;
            float proximity = Mathf.SmoothStep(0, 1, Mathf.Abs(player.transform.position.x - hairpin.position.x) / 2);
            glint.localScale = Vector3.one * (player.transform.position.x < 14 ? 0 :
                (.27f + .73f * proximity) * (.68f + .37f * breath + .4f * flare));
            glint.localRotation = Quaternion.Euler(0, 0, 28 + 45 * (Mathf.Floor(cycle) + Mathf.SmoothStep(0, 1, glintPhase * 2)));
            if (!modal)
                foreach (var stone in stones)
                    if (stone.UpdateSurface(player)) effects.PlayOneShot(ring);
            while (nextCue < lights.fires.Length && lights.Age > nextCue * S3CorridorLights.Interval)
            {
                effects.PlayOneShot(ignition, .8f - nextCue * .08f);
                nextCue++;
            }
            for (int i = 0; i < lights.fires.Length; i++)
            {
                var fire = lights.fires[i].transform;
                float age = lights.Age - i * S3CorridorLights.Interval;
                float size = lights.Progress(i);
                float phase = age * 5 + 1.34f * i;
                var plume = fire.GetChild(0);
                plume.localScale = Vector3.one * size;
                plume.localRotation = Quaternion.Euler(0, 0, 9 * Mathf.Sin(phase * 1.27f));
                for (int j = 1; j < fire.childCount; j++)
                {
                    var spark = fire.GetChild(j);
                    float u = Mathf.Repeat(age * .81f + j * .23f, 1);
                    spark.localPosition = new Vector3(.19f * Mathf.Sin(phase + 5 * j), u * 1.05f);
                    spark.localScale = Vector3.one * (size * Mathf.Sin(u * Mathf.PI));
                }
            }
        }

        private void OnDestroy()
        {
            if (active == this) active = null;
        }
    }
}
