using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheFairyHills.Gameplay
{
    /// <summary>Lets a chapter scene opened by itself in the Editor load its shared Core scene.</summary>
    public sealed class LevelBootstrap : MonoBehaviour
    {
        public bool IsReady { get; private set; }
        private ChapterSceneLoader loader;
        public bool ReadyToReveal => IsReady && loader != null && loader.ReadyToReveal(this);
        private bool startedMusic;
        private Coroutine musicFade;

        private IEnumerator Start()
        {
            Scene level = gameObject.scene;
            SurfaceAudioProfile.ApplyLevel(level);
            bool loadedCoreHere = false;
            Scene core = SceneManager.GetSceneByName("Core_Persistent");
            if (!core.isLoaded)
            {
                if (!Application.CanStreamedLevelBeLoaded("Core_Persistent"))
                {
                    Debug.LogError("LevelBootstrap: Core_Persistent is missing from Build Settings.", this);
                    yield break;
                }

                AsyncOperation load = SceneManager.LoadSceneAsync("Core_Persistent", LoadSceneMode.Additive);
                while (load != null && !load.isDone) yield return null;
                core = SceneManager.GetSceneByName("Core_Persistent");
                loadedCoreHere = true;
            }

            if (!core.isLoaded || !EnableCoreAudioListener(core)) yield break;
            loader = FindFirstObjectByType<ChapterSceneLoader>();
            if (loadedCoreHere && loader != null) loader.AttachCurrentLevel(level);

            // Allow the loader to apply the camera, lighting and spawn before an entry reveal.
            yield return null;
            yield return null;
            IsReady = true;
            if (!OpeningSequencePlayer.BlocksGameplay) StartMusic(1f);
        }

        public void StartMusic(float fadeDuration)
        {
            if (!IsReady || startedMusic) return;
            startedMusic = true;
            AudioSource music = FindLevelMusic(gameObject.scene);
            if (music != null) musicFade = StartCoroutine(FadeInMusic(music, fadeDuration));
        }

        private static IEnumerator FadeInMusic(AudioSource music, float duration)
        {
            float targetVolume = music.volume;
            music.volume = 0;
            music.Play();
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                music.volume = targetVolume * OpeningSequencePlayer.FadeProgress(t, duration);
                yield return null;
            }
            music.volume = targetVolume;
        }

        public void StopMusic(float duration)
        {
            var music = FindLevelMusic(gameObject.scene);
            if (music == null || !music.isPlaying) return;
            if (musicFade != null) StopCoroutine(musicFade);
            musicFade = StartCoroutine(FadeOutMusic(music, duration));
        }

        private static IEnumerator FadeOutMusic(AudioSource music, float duration)
        {
            float start = music.volume;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                music.volume = start * (1f - Mathf.SmoothStep(0f, 1f, t / duration));
                yield return null;
            }
            music.Stop();
            music.volume = 0f;
        }

        private bool EnableCoreAudioListener(Scene core)
        {
            AudioListener coreListener = null;
            int count = 0;
            foreach (GameObject root in core.GetRootGameObjects())
            {
                foreach (AudioListener listener in root.GetComponentsInChildren<AudioListener>(true))
                {
                    coreListener = listener;
                    count++;
                }
            }

            if (count != 1)
            {
                Debug.LogError($"LevelBootstrap: expected one Core AudioListener, found {count}.", this);
                return false;
            }
            if (!coreListener.gameObject.activeInHierarchy)
            {
                Debug.LogError("LevelBootstrap: Core AudioListener GameObject is inactive.", coreListener);
                return false;
            }
            if (!coreListener.enabled) coreListener.enabled = true;
            return true;
        }

        private static AudioSource FindLevelMusic(Scene level)
        {
            foreach (GameObject root in level.GetRootGameObjects())
            {
                foreach (AudioSource source in root.GetComponentsInChildren<AudioSource>(true))
                    if (source.gameObject.name == "Level Music") return source;
            }
            return null;
        }
    }
}
