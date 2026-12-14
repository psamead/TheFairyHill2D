using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;

namespace TheFairyHills.Gameplay
{
    /// <summary>Loads one level additively while keeping the player, camera and HUD in Core.</summary>
    public sealed class ChapterSceneLoader : MonoBehaviour
    {
        [SerializeField] private PlayerController2D player;
        [SerializeField] private ChapterCameraFollow cameraFollow;
        [SerializeField] private ChapterHUD hud;
        [SerializeField] private Light2D globalLight;
        [SerializeField] private Light2D playerLight;
        private Scene currentLevel;
        private bool loading;
        private LevelBootstrap activeBootstrap;
        public bool IsLoading => loading;
        public bool FadingForest { get; private set; }
        public bool FreeExploration => !loading && activeBootstrap != null && activeBootstrap.IsReady &&
            activeBootstrap.gameObject.scene == SceneManager.GetActiveScene() &&
            (currentLevel.name == "Ch1_S1_Village" || currentLevel.name == "Ch1_S1b_ForestPath" ||
             currentLevel.name == TombEntranceSequence.SceneName || currentLevel.name == TombCorridorSequence.SceneName);

        public bool ReadyToReveal(LevelBootstrap level) => FreeExploration && activeBootstrap == level &&
            player != null && player.StandingForEntry && player.GroundCollider.gameObject.scene == currentLevel &&
            cameraFollow != null && cameraFollow.HasFramedTarget;

        private void BeginTransition()
        {
            loading = true;
            if (hud != null) hud.SetVillageHintLayout(false);
            if (hud != null && hud.Satchel != null) hud.Satchel.Close();
        }
        private float playerLightFadeStart;
        private bool fadingPlayerLight;
        private const float PlayerLightIntensity = 1.2f;

        public void Configure(PlayerController2D corePlayer, ChapterCameraFollow follow, ChapterHUD coreHud,
            Light2D coreGlobalLight, Light2D corePlayerLight)
        {
            player = corePlayer;
            cameraFollow = follow;
            hud = coreHud;
            globalLight = coreGlobalLight;
            playerLight = corePlayerLight;
        }

        private void Start()
        {
            // When a level is opened directly in the Editor, the Core scene loads additively.
            // Apply that active level's lighting as soon as this persistent loader starts.
            Scene active = SceneManager.GetActiveScene();
            if (active.IsValid() && active != gameObject.scene && FindInScene<LevelInfo>(active) != null)
            {
                currentLevel = active;
                ApplyLevel(active, "Spawn_Start");
            }
        }

        private void Update()
        {
            if (playerLight == null || !playerLight.enabled) return;
            float fade = 1f;
            if (fadingPlayerLight)
            {
                fade = Mathf.Clamp01((Time.unscaledTime - playerLightFadeStart) / 1f);
                if (fade >= 1f) fadingPlayerLight = false;
            }
            float breathe = 1f + 0.04f * Mathf.Sin(Time.unscaledTime * (Mathf.PI * 2f / 3f));
            playerLight.intensity = PlayerLightIntensity * fade * breathe;
        }

        public void LoadLevel(string sceneName, string spawnId = "Spawn_Start", OpeningSequencePlayer threshold = null)
        {
            if (loading) return;
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning($"Chapter 1: scene '{sceneName}' is not in Build Settings.", this);
                if (hud != null) hud.ShowMessage($"Scene unavailable: {sceneName}", 3f);
                return;
            }
            StartCoroutine(LoadLevelRoutine(sceneName, spawnId, threshold));
        }

        public void ReturnToMenu()
        {
            if (!loading) StartCoroutine(ReturnToMenuRoutine());
        }

        private IEnumerator ReturnToMenuRoutine()
        {
            BeginTransition();
            EventSystem coreEvents = FindFirstObjectByType<EventSystem>();
            AudioListener coreListener = Camera.main != null ? Camera.main.GetComponent<AudioListener>() : null;
            if (coreEvents != null) coreEvents.enabled = false;
            if (coreListener != null) coreListener.enabled = false;
            AsyncOperation loadMenu = SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
            while (loadMenu != null && !loadMenu.isDone) yield return null;
            Scene menu = SceneManager.GetSceneByName("MainMenu");
            if (menu.IsValid()) SceneManager.SetActiveScene(menu);
            if (currentLevel.IsValid() && currentLevel.isLoaded)
            {
                AsyncOperation unloadLevel = SceneManager.UnloadSceneAsync(currentLevel);
                while (unloadLevel != null && !unloadLevel.isDone) yield return null;
            }
            Scene core = gameObject.scene;
            if (core.IsValid() && core.isLoaded) SceneManager.UnloadSceneAsync(core);
        }

        public void AttachCurrentLevel(Scene level)
        {
            if (level.IsValid() && level.name != "Core_Persistent" && level != currentLevel)
                StartCoroutine(AttachRoutine(level, "Spawn_Start"));
        }

        private IEnumerator LoadLevelRoutine(string sceneName, string spawnId, OpeningSequencePlayer threshold)
        {
            BeginTransition();
            CanvasGroup forestCurtain = null;
            if (currentLevel.name == "Ch1_S1b_ForestPath" && sceneName == TombEntranceSequence.SceneName)
            {
                FadingForest = true;
                const float duration = 0.75f;
                forestCurtain = MenuEntryFade.CreateBlackCurtain("Forest exit fade");
                forestCurtain.transform.SetParent(transform, false);
                for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
                {
                    forestCurtain.alpha = Mathf.SmoothStep(0, 1, t / duration);
                    yield return null;
                }
                forestCurtain.alpha = 1;
                FadingForest = false;
                yield return PlayTombApproach(forestCurtain);
            }
            OpeningSequencePlayer entry = null;
            if (currentLevel.name == "Ch1_S1_Village" && sceneName == "Ch1_S1b_ForestPath")
            {
                const string storySceneName = "Ch1_S1b_ForestEntryStory";
                yield return SceneManager.LoadSceneAsync(storySceneName, LoadSceneMode.Additive);
                entry = FindInScene<OpeningSequencePlayer>(SceneManager.GetSceneByName(storySceneName));
            }
            AsyncOperation load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            while (load != null && !load.isDone) yield return null;
            Scene next = SceneManager.GetSceneByName(sceneName);
            if (next.IsValid() && next.isLoaded)
            {
                SceneManager.SetActiveScene(next);
                ApplyLevel(next, spawnId);
                if (currentLevel.IsValid() && currentLevel.isLoaded && currentLevel != next)
                {
                    AsyncOperation unload = SceneManager.UnloadSceneAsync(currentLevel);
                    while (unload != null && !unload.isDone) yield return null;
                }
                currentLevel = next;
                if (threshold != null)
                {
                    threshold.HandOffToCorridor(FindInScene<TombCorridorSequence>(next));
                    yield return SceneManager.UnloadSceneAsync(threshold.gameObject.scene);
                }
                if (entry != null)
                {
                    while (activeBootstrap != null && !activeBootstrap.IsReady) yield return null;
                    if (activeBootstrap != null) activeBootstrap.StartMusic(entry.data.fadeDuration);
                    entry.RevealLevelEntry();
                }
            }
            else if (entry != null) SceneManager.UnloadSceneAsync(entry.gameObject.scene);
            if (forestCurtain != null) Destroy(forestCurtain.gameObject);
            loading = false;
        }

        private IEnumerator PlayTombApproach(CanvasGroup curtain)
        {
            const string storyName = "Ch2_S2_TombApproachStory";
            const float forestFadeSeconds = 2f;
            yield return SceneManager.LoadSceneAsync(storyName, LoadSceneMode.Additive);
            Scene scene = SceneManager.GetSceneByName(storyName);
            var story = FindInScene<OpeningSequencePlayer>(scene);
            curtain.alpha = 0;
            bool fading = false;
            while (!story.IsLoading)
            {
                var pages = story.data.frames;
                if (!fading && story.CurrentIndex == pages.Length - 1 &&
                    story.PageElapsed >= pages[story.CurrentIndex].duration - forestFadeSeconds)
                {
                    activeBootstrap.StopMusic(forestFadeSeconds);
                    fading = true;
                }
                yield return null;
            }
            // An early advance or skip shortens the remaining forest tail to the exit fade.
            activeBootstrap.StopMusic(story.data.fadeDuration);
            while (!story.ReadyForLevelChange) yield return null;
            curtain.alpha = 1;
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        private IEnumerator AttachRoutine(Scene level, string spawnId)
        {
            // The level may be the active scene before Core finishes loading.
            yield return null;
            if (!SceneManager.GetSceneByName("Core_Persistent").isLoaded) yield break;
            ApplyLevel(level, spawnId);
            currentLevel = level;
        }

        private void ApplyLevel(Scene level, string spawnId)
        {
            if (hud != null) hud.SetVillageHintLayout(level.name == "Ch1_S1_Village");
            activeBootstrap = FindInScene<LevelBootstrap>(level);
            LevelInfo info = FindInScene<LevelInfo>(level);
            ApplyLevelLighting(info);
            SpawnPoint[] spawns = FindAllInScene<SpawnPoint>(level);
            SpawnPoint spawn = null;
            foreach (SpawnPoint candidate in spawns)
                if (candidate.SpawnId == spawnId) { spawn = candidate; break; }
            if (spawn == null && spawns.Length > 0) spawn = spawns[0];

            if (player != null)
            {
                if (spawn != null)
                {
                    player.transform.position = spawn.transform.position;
                    if (player.Body != null) player.Body.position = spawn.transform.position;
                }
                player.ConfigureLevel(hud, info != null ? info.LevelLength : 38.4f);
            }
            if (cameraFollow != null && player != null)
                cameraFollow.Configure(player.transform, Camera.main, info != null ? info.LevelLength : 38.4f,
                    info != null ? info.CameraHeight : 2.7f);
        }

        public void ApplyLevelLighting(LevelInfo info)
        {
            if (globalLight != null)
            {
                globalLight.color = info != null ? info.AmbientColor : Color.white;
                globalLight.intensity = info != null ? info.AmbientIntensity : 1f;
                globalLight.enabled = true;
            }

            if (playerLight != null)
            {
                bool enabledForLevel = info != null && info.PlayerLight;
                playerLight.enabled = enabledForLevel;
                fadingPlayerLight = enabledForLevel;
                playerLightFadeStart = Time.unscaledTime;
                playerLight.intensity = enabledForLevel ? 0f : PlayerLightIntensity;
            }
        }

        private static T FindInScene<T>(Scene scene) where T : Component
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                T component = root.GetComponentInChildren<T>(true);
                if (component != null) return component;
            }
            return null;
        }

        private static T[] FindAllInScene<T>(Scene scene) where T : Component
        {
            var found = new System.Collections.Generic.List<T>();
            foreach (GameObject root in scene.GetRootGameObjects()) found.AddRange(root.GetComponentsInChildren<T>(true));
            return found.ToArray();
        }

    }
}
