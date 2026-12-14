using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    [DefaultExecutionOrder(110)]
    public sealed class TombCorridorSequence : MonoBehaviour
    {
        public const string SceneName = "Ch2_S3_TombCorridor";
        private static TombCorridorSequence active;
        public static bool BlocksGameplay => active && active.modal;
        public S3CorridorLights lights;
        public Transform wall, door, hairpin, glint, landing, iron;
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

            bool armed = false, slammed = false;
            const float drop = 1.22f, closed = drop + .32f, leak = closed + .66f;
            for (float t = 0; t < leak + 1.05f + 1.25f; t += Time.deltaTime)
            {
                if (!OpeningSequencePlayer.NavigationHeld()) armed = true;
                if (armed && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) break;
                float fall = Mathf.Clamp01((t - drop) / .32f);
                door.position = shut + Vector3.up * (6.6f * (1 - fall * fall));
                if (!slammed && t >= closed)
                {
                    effects.PlayOneShot(slam);
                    sunlight.SetActive(false);
                    slammed = true;
                }
                float amount = Mathf.SmoothStep(0, 1, (t - leak) / 1.05f);
                curtain.alpha = t < closed ? 1 - Mathf.Clamp01(t / .28f) : 1 - amount;
                lights.SetSeep(amount);
                yield return null;
            }
            door.position = shut;
            sunlight.SetActive(false);
            lights.SetSeep(1);
            curtain.alpha = 0;
            yield return Release();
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
                landing.position = player.GroundPoint;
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
            lights.OnFirstGroundedStep();
            effects.PlayOneShot(answer);
            yield return new WaitForSeconds(.16f);
            player.FaceLeft(true);
            yield return new WaitForSeconds(.76f);
            player.FaceLeft(false);
            yield return new WaitForSeconds(.26f);
            modal = false;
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
                picture.rectTransform.localScale = Vector3.one * (page == 0 ? .53f : 1f);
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
            picture.enabled = navigation.enabled = false;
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
            float side = player.FacingLeft ? -1 : 1;
            iron.position = player.transform.position + new Vector3(.08f + .27f * side, .88f, 0);
            iron.localScale = Vector3.one * (lights.Age >= .35f ? 1 : 0);
            float flash = player.transform.position.x >= 14 ? 1 + .27f * Mathf.Sin(t * 5) : 0;
            glint.localScale = Vector3.one * flash;
            landing.localScale = Vector3.one * Mathf.Clamp01(1 - (t - impact) / .38f);
            for (int i = 0; i < lights.fires.Length; i++)
            {
                var fire = lights.fires[i].transform;
                float age = lights.Age - i * .28f;
                float size = Mathf.SmoothStep(0, 1, age / .32f);
                float phase = age * 5 + 1.34f * i;
                var plume = fire.GetChild(0);
                plume.localScale = new Vector3(size, size * (1 + .12f * Mathf.Sin(phase)), 1);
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
