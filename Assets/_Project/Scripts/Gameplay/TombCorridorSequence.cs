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
        public Image pulseCore, pulseRing, memoryFrame;
        public CanvasGroup pulse;
        public SpriteRenderer[] rims;
        private SpriteRenderer landing;
        private OpeningSequencePlayer story;
        public GameObject sunlight;
        public AudioSource effects;
        public AudioClip slam, ring, answer, score;
        internal AudioSource Music { get; set; }
        public CanvasGroup curtain;
        public Image picture;
        public Sprite duo;
        public TMP_Text caption, navigation;
        public float exit;
        private PlayerController2D player;
        private NiamhMotionV8Presentation rig;
        private ChapterHUD hud;
        private TMP_Text prompt;
        private Camera view;
        private bool modal = true, stepped, onSlab, nearPin;
        private float previousX, impact = -10;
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
            bool skip = false;
            const float drop = 1.22f, closed = drop + .32f;
            for (float t = 0; t < closed; t += Time.deltaTime)
            {
                if (SkipPressed) { skip = true; break; }
                float fall = Mathf.Clamp01((t - drop) / .32f);
                door.position = shut + Vector3.up * (6.6f * (1 - fall * fall));
                curtain.alpha = 1 - Mathf.Clamp01(t / .28f);
                yield return null;
            }
            door.position = shut;
            sunlight.SetActive(false);
            curtain.alpha = 1;
            if (!skip)
            {
                effects.PlayOneShot(slam);
                yield return story.PresentPage(0);
                if (!story.PageSkipped) yield return ChestPulse();
            }
            pulse.gameObject.SetActive(false);
            lights.ChestGlow = .44f;
            lights.SetSeep(1);
            curtain.alpha = 0;
            yield return Release();
        }

        private static bool SkipPressed => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

        private IEnumerator ChestPulse()
        {
            pulse.gameObject.SetActive(true);
            effects.PlayOneShot(answer);
            for (float t = 0; t < 1.75f; t += Time.deltaTime)
            {
                if (SkipPressed) break;
                float wave = Mathf.Clamp01(t / 1.24f);
                float energy = Mathf.Sin(Mathf.PI * Mathf.Sqrt(wave));
                lights.ChestGlow = .44f + energy * .62f;
                pulse.alpha = Mathf.SmoothStep(0, 1, t / .21f) * (1 - Mathf.SmoothStep(0, 1, (t - .65f) / .88f));
                pulseRing.rectTransform.localScale = Vector3.one * (.05f + .95f * (1 - (1 - wave) * (1 - wave)));
                pulseRing.color = new Color(.55f,.9f,1, energy * .82f);
                pulseCore.rectTransform.localScale = Vector3.one * (.24f + energy);
                float reveal = Mathf.SmoothStep(0, 1, (t - .61f) / 1.05f);
                lights.SetSeep(reveal);
                curtain.alpha = 1 - reveal;
                yield return null;
            }
        }

        private IEnumerator Release()
        {
            do { yield return null; } while (OpeningSequencePlayer.NavigationHeld());
            previousX = player.Body.position.x;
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
            float dx = x - previousX;
            previousX = x;
            if (!stepped && grounded && Mathf.Abs(dx) > .002f)
            {
                StartCoroutine(Startled());
                return;
            }
            bool below = grounded && player.GroundPoint.y < -1;
            if (below && !onSlab)
            {
                landing = System.Array.Find(rims, rim => rim.bounds.min.x <= x && x <= rim.bounds.max.x);
                impact = Time.time;
                effects.PlayOneShot(ring);
            }
            onSlab = below;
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
            modal = stepped = true;
            hud.gameObject.SetActive(false);
            lights.OnFirstGroundedStep();
            bool skip = false;
            for (float t = 0; t < 1.18f; t += Time.deltaTime)
            {
                if (SkipPressed) { skip = true; break; }
                player.FaceLeft(t >= .16f && t < .92f);
                yield return null;
            }
            player.FaceLeft(false);
            if (!skip) yield return story.PresentPage(1);
            lights.FinishIgnition();
            yield return SceneManager.UnloadSceneAsync(story.gameObject.scene);
            yield return Release();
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
            bool skip = false, armed = false;
            navigation.enabled = true;
            picture.enabled = true;
            for (int page = 0; page < 2 && !skip; page++)
            {
                picture.sprite = page == 0 ? hairpin.GetComponent<SpriteRenderer>().sprite : duo;
                memoryFrame.enabled = page == 0;
                picture.rectTransform.localScale = Vector3.one * (page == 0 ? .48f : 1f);
                caption.text = page == 0 ? "One petal was always shorter." : "She liked it that way.";
                float duration = page == 0 ? 3.2f : 4.2f;
                for (float t = 0; t < duration; t += Time.deltaTime)
                {
                    curtain.alpha = page == 0 ? Mathf.SmoothStep(0, 1, t / .22f) : 1;
                    if (!OpeningSequencePlayer.NavigationHeld()) armed = true;
                    var kb = Keyboard.current;
                    if (armed && kb != null && kb.anyKey.wasPressedThisFrame)
                    {
                        skip = kb.escapeKey.wasPressedThisFrame;
                        armed = false;
                        break;
                    }
                    yield return null;
                }
            }
            for (float t = 0; t < .25f; t += Time.deltaTime)
            {
                curtain.alpha = 1 - Mathf.SmoothStep(0, 1, t / .25f);
                yield return null;
            }
            curtain.alpha = 0;
            caption.text = "";
            memoryFrame.enabled = picture.enabled = navigation.enabled = false;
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
            iron.position = rig ? rig.ChestCrossPosition : player.transform.position + Vector3.up * 1.22f;
            iron.localScale = lights.ChestGlow > 0 ? Vector3.one : Vector3.zero;
            if (pulse.gameObject.activeSelf)
            {
                var anchor = (RectTransform)pulse.transform;
                anchor.anchorMin = anchor.anchorMax = view.WorldToViewportPoint(iron.position);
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
            foreach (var rim in rims)
            {
                float alpha = rim == landing ? Mathf.Clamp01(1 - (t - impact) / .56f) : 0;
                rim.enabled = alpha > 0;
                rim.color = new Color(.41f, .85f, 1, alpha);
            }
            for (int i = 0; i < lights.fires.Length; i++)
            {
                var fire = lights.fires[i].transform;
                float age = lights.Age - i * .28f;
                float size = Mathf.SmoothStep(0, 1, age / .32f);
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
