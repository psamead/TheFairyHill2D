using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheFairyHills.Gameplay;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheFairyHills.Editor
{
    public static class TombEntranceBuilder
    {
        private const string Art = "Assets/_Project/Art/Backgrounds/S2_TombEntrance/";
        private const string LayoutPath = "Assets/_Project/Data/Layouts/S2_TombEntrance_layout_r03.json";
        private const string ScenePath = "Assets/Scenes/" + TombEntranceSequence.SceneName + ".unity";

        private const string DesignPath = "Assets/_Project/Data/Layouts/DesignReference/S2_parallax_layout_r01.json";
        private const string Music = "Assets/_Project/Audio/Music/Chapter_II/";
        private const string Exterior = Music + "S2_TombEntrance_BGM_v1_loop.ogg";
        private const string Corridor = Music + "S3_TombCorridor_BGM_v1_loop.ogg";

        [Serializable] private class Layer { public string file; public float p; public bool visible; }
        [Serializable] private class Composition
        {
            public int pixelsPerUnit, routeLeftX, anchorCameraCenterX;
            public float routeLengthUnits;
            public Layer[] layersBackToFront;
        }
        [Serializable] private class Pickup { public string id; public float x, y; }
        [Serializable] private class GrassPlacement { public float x, bottom, width, brightness; }
        [Serializable] private class Layout
        {
            public Vector2 spawn, stone, tracks, threshold, hintAnchor, observationAnchor;
            public float cameraHeight, leftBoundary, musicVolume, clueVolume;
            public Vector2[] floor;
            public Pickup[] shamrocks;
            public string vergeSprite;
            public GrassPlacement crestGrass;
        }

        [MenuItem("Fairy Hills/Chapter II/Rebuild Tomb Entrance from Layout")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetSceneByPath(ScenePath).isLoaded)
                throw new InvalidOperationException("Close the tomb scene and leave Play Mode before rebuilding from the layout.");
            var layout = JsonUtility.FromJson<Layout>(File.ReadAllText(LayoutPath));
            var composition = JsonUtility.FromJson<Composition>(File.ReadAllText(DesignPath));
            float midpoint = (composition.anchorCameraCenterX - composition.routeLeftX) / (float)composition.pixelsPerUnit;
            ConfigureMusicImport(Exterior);
            ConfigureMusicImport(Corridor);
            var cover = Import("Chapter_II_placeholder_r01", 100);
            Scene previous = SceneManager.GetActiveScene();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            try
            {
                var level = new GameObject("Tomb Entrance");
                level.AddComponent<LevelBootstrap>();
                var info = level.AddComponent<LevelInfo>();
                info.Configure("Tomb Entrance", composition.routeLengthUnits, TombCorridorSequence.SceneName, Color.white, 1f, false);
                info.SetCameraHeight(layout.cameraHeight);
                var sequence = level.AddComponent<TombEntranceSequence>();
                var art = Child("Painted landscape", level.transform, new Vector2(midpoint, layout.cameraHeight));
                var layers = new List<TombEntranceSequence.PaintedLayer>();
                SpriteRenderer prints = null;
                bool foreground = false;
                foreach (var layer in composition.layersBackToFront)
                {
                    if (layer.file == "11_character.png")
                    {
                        foreground = true; // The actual Core rig occupies this slot in the painting.
                        continue;
                    }
                    string name = Path.GetFileNameWithoutExtension(layer.file);
                    var renderer = Child(name, art.transform, Vector2.zero).AddComponent<SpriteRenderer>();
                    string spritePath = name == "09_verge" ? layout.vergeSprite : "R03/" + name;
                    renderer.sprite = Import(spritePath, composition.pixelsPerUnit);
                    renderer.sortingOrder = (foreground ? 40 : -100) + layers.Count;
                    renderer.enabled = layer.visible;
                    layers.Add(new TombEntranceSequence.PaintedLayer { renderer = renderer, travel = layer.p });
                    if (name == "10_shoeprints") prints = renderer;
                }
                AddCrestGrass(art.transform.Find("05_crest"), layout.crestGrass);
                var ids = new HashSet<string>();
                foreach (var point in layout.shamrocks ?? Array.Empty<Pickup>())
                {
                    if (string.IsNullOrWhiteSpace(point.id) || !ids.Add(point.id))
                        throw new InvalidDataException($"Missing or duplicate S2 shamrock ID: '{point.id}'.");
                    Chapter1SceneBuilder.CreateShamrockCollectible(point.id, point.x, point.y, level.transform);
                }
                var music = Chapter1SceneBuilder.CreateLevelMusic(Exterior, layout.musicVolume);
                music.transform.SetParent(level.transform, false);
                var clue = Child("Stone reveal chime", level.transform, layout.stone).AddComponent<AudioSource>();
                clue.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/UI/Menu_HoverChime.wav");
                clue.playOnAwake = false;
                clue.volume = layout.clueVolume;
                var floor = Child("Bright soil", level.transform, Vector2.zero).AddComponent<PolygonCollider2D>();
                var outline = new List<Vector2>(layout.floor)
                {
                    new Vector2(layout.floor.Last().x, -4), new Vector2(layout.floor.First().x, -4)
                };
                floor.points = outline.ToArray();
                floor.gameObject.AddComponent<WalkableContour2D>();
                floor.gameObject.AddComponent<GroundSurface2D>().surface = GroundMaterial.Dirt;
                Child("Western tree boundary", level.transform, new Vector2(layout.leftBoundary, 2)).AddComponent<BoxCollider2D>().size = new Vector2(0.4f, 10);
                Child(TombEntranceSequence.ForestSpawn, level.transform, layout.spawn).AddComponent<SpawnPoint>().Configure(TombEntranceSequence.ForestSpawn);
                Marker(level.transform, sequence, TombEntranceMarker.Kind.Stone, layout.stone, new Vector2(0.4f, 0.65f));
                Marker(level.transform, sequence, TombEntranceMarker.Kind.Tracks, layout.tracks, new Vector2(0.55f, 0.65f));
                Marker(level.transform, sequence, TombEntranceMarker.Kind.Doorway, layout.threshold, new Vector2(0.55f, 8f));
                BuildOverlay(level.transform, sequence, layers.ToArray(), midpoint, prints, clue, cover, layout);
                if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("Could not save " + ScenePath);
            }
            finally
            {
                SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene, true);
            }
            var entries = EditorBuildSettings.scenes.ToList();
            var entry = entries.Find(s => s.path == ScenePath);
            if (entry == null) entries.Add(new EditorBuildSettingsScene(ScenePath, true));
            else entry.enabled = true;
            EditorBuildSettings.scenes = entries.ToArray();
        }

        private static void AddCrestGrass(Transform crest, GrassPlacement placement)
        {
            var sprite = Import("S2_L3_verge_r01_B", 100, 64);
            var grass = Child("Crest grass", crest, Vector2.zero).AddComponent<SpriteRenderer>();
            grass.sprite = sprite;
            float scale = placement.width / sprite.bounds.size.x;
            grass.transform.localScale = Vector3.one * scale;
            grass.transform.position = new Vector3(placement.x, placement.bottom - sprite.bounds.min.y * scale, -0.01f);
            grass.sortingOrder = -94; // In front of the earth bank, behind the road and verge.
            grass.color = new Color(placement.brightness, placement.brightness, placement.brightness, 1f);
        }

        private static void ConfigureMusicImport(string path)
        {
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            var settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.preloadAudioData = false;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        private static Sprite Import(string name, int ppu, int maxSize = 4096)
        {
            string path = Art + name + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spritePixelsPerUnit = ppu;
            importer.SetTextureSettings(settings);
            importer.maxTextureSize = maxSize;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path) ?? throw new IOException(path);
        }

        private static GameObject Child(string name, Transform parent, Vector2 position)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            return item;
        }

        private static void Marker(Transform parent, TombEntranceSequence owner, TombEntranceMarker.Kind kind, Vector2 position, Vector2 size)
        {
            var item = Child(kind.ToString(), parent, position);
            var zone = item.AddComponent<BoxCollider2D>();
            zone.isTrigger = true;
            zone.size = size;
            item.AddComponent<TombEntranceMarker>().Configure(kind, owner);
        }

        private static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        internal static SpriteRenderer CreateTrackGlow(SpriteRenderer prints)
        {
            var glow = Child("Shoeprint glow", prints.transform, Vector2.zero).AddComponent<SpriteRenderer>();
            glow.sprite = prints.sprite;
            glow.sortingLayerID = prints.sortingLayerID;
            glow.sortingOrder = prints.sortingOrder + 1;
            glow.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Shaders/ShoeprintGlow.mat");
            glow.enabled = false;
            return glow;
        }

        private static void BuildOverlay(Transform parent, TombEntranceSequence sequence, TombEntranceSequence.PaintedLayer[] layers,
            float midpoint, SpriteRenderer prints, AudioSource clue, Sprite chapter, Layout layout)
        {
            var canvas = new GameObject("Chapter II Presentation", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvas.transform.SetParent(parent, false);
            var screen = canvas.GetComponent<Canvas>();
            screen.renderMode = RenderMode.ScreenSpaceOverlay;
            screen.sortingOrder = 400;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var backdrop = Rect("Curtain", canvas.transform, Vector2.zero, Vector2.one);
            var black = backdrop.gameObject.AddComponent<Image>();
            black.color = Color.black;
            black.raycastTarget = false;
            var group = backdrop.gameObject.AddComponent<CanvasGroup>();
            var cover = Rect("Chapter cover", backdrop, Vector2.zero, Vector2.one).gameObject.AddComponent<Image>();
            cover.sprite = chapter;
            cover.color = new Color(1, 1, 1, 0);
            cover.preserveAspect = true;
            cover.raycastTarget = false;
            Vector2 anchor = new Vector2(0.5f, 0.76f);
            var panel = Rect("Observation panel", canvas.transform, anchor, anchor);
            var backing = panel.gameObject.AddComponent<Image>();
            backing.color = new Color32(33, 35, 28, 216);
            backing.raycastTarget = false;
            var rect = Rect("Observation", panel, Vector2.zero, Vector2.one);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Fonts/Fondamento SDF.asset");
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 45;
            label.color = new Color32(255, 246, 220, 255);
            label.raycastTarget = false;
            KeyHintUnderlines.Attach(label);
            panel.gameObject.SetActive(false);
            sequence.Configure(layers, midpoint, prints, CreateTrackGlow(prints), clue, group, cover, label, layout.hintAnchor, layout.observationAnchor);
        }
    }
}
