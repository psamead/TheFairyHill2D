using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    /// <summary>Keeps Start covered across the Single scene load.</summary>
    internal sealed class MenuEntryFade : MonoBehaviour
    {
        private const float MenuFadeSeconds = 0.5f;
        private const float VillageRevealSeconds = 1f;
        private static MenuEntryFade current;

        public static bool BlocksGameplay => current != null;

        internal static void Begin(string prologue, string village)
        {
            if (current != null) return;
            var root = CreateBlackCurtain("Menu Entry Fade").gameObject;
            current = root.AddComponent<MenuEntryFade>();
            DontDestroyOnLoad(root);
            current.StartCoroutine(current.Enter(prologue, village));
        }

        internal static CanvasGroup CreateBlackCurtain(string name)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Canvas),
                typeof(CanvasGroup), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;

            var image = new GameObject("Black", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(root.transform, false);
            image.rectTransform.anchorMax = Vector2.one;
            image.rectTransform.anchorMin = Vector2.zero;
            image.rectTransform.offsetMax = image.rectTransform.offsetMin = Vector2.zero;
            image.color = Color.black;
            var group = root.GetComponent<CanvasGroup>();
            group.alpha = 0f;
            return group;
        }

        private IEnumerator Enter(string prologue, string village)
        {
            var cover = GetComponent<CanvasGroup>();
            cover.alpha = 0;
            AudioSource[] audio = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
            var initialVolumes = new float[audio.Length];
            for (int i = 0; i < audio.Length; i++) initialVolumes[i] = audio[i].volume;

            for (float t = 0; t < MenuFadeSeconds; t += Time.unscaledDeltaTime)
            {
                float progress = OpeningSequencePlayer.FadeProgress(t, MenuFadeSeconds);
                cover.alpha = progress;
                for (int i = 0; i < audio.Length; i++)
                    if (audio[i] != null && audio[i].loop) audio[i].volume = initialVolumes[i] * (1 - progress);
                yield return null;
            }
            cover.alpha = 1;
            foreach (AudioSource source in audio)
                if (source != null && source.loop) source.volume = 0;

            // Behind the overlay, keep a black render output while the level loads its Core.
            var camera = new GameObject("Entry Black Camera").AddComponent<Camera>();
            camera.transform.SetParent(transform, false);
            camera.depth = -100;
            camera.cullingMask = 0;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;

            yield return SceneManager.LoadSceneAsync(prologue ?? village, LoadSceneMode.Single);
            if (prologue == null)
            {
                LevelBootstrap level = null;
                float deadline = Time.realtimeSinceStartup + 15f;
                while (level == null || !level.ReadyToReveal || Camera.main == null)
                {
                    if (Time.realtimeSinceStartup >= deadline)
                    {
                        Debug.LogError("MainMenu: the first level did not become ready.");
                        yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);
                        Destroy(gameObject);
                        yield break;
                    }
                    level = FindFirstObjectByType<LevelBootstrap>();
                    yield return null;
                }

                level.StartMusic(VillageRevealSeconds);
                for (float t = 0; t < VillageRevealSeconds; t += Time.unscaledDeltaTime)
                {
                    cover.alpha = 1 - OpeningSequencePlayer.FadeProgress(t, VillageRevealSeconds);
                    yield return null;
                }
                cover.alpha = 0;
                while (OpeningSequencePlayer.NavigationHeld()) yield return null;
            }
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (current == this) current = null;
        }
    }
}
