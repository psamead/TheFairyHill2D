using System;
using System.IO;
using System.Linq;
using TheFairyHills.Gameplay;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheFairyHills.Editor
{
    public static class TombCorridorBuilder
    {
        private const string ScenePath = "Assets/Scenes/" + TombCorridorSequence.SceneName + ".unity";
        private const string Art = "Assets/_Project/Art/Backgrounds/S3_TombCorridor/";
        private const string Materials = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/";
        [Serializable] private class Layout
        {
            public float entry = 2.7f, hairpin = 23.8f, exit = 37.6f;
            public float[] fires = null;
            public Vector4[] course = null; // left, right, left height, right height
        }

        [MenuItem("Fairy Hills/Chapter II/Rebuild Tomb Corridor from Layout")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetSceneByPath(ScenePath).isLoaded)
                throw new InvalidOperationException("Close the corridor and exit Play Mode before rebuilding.");
            var layout = JsonUtility.FromJson<Layout>(File.ReadAllText("Assets/_Project/Data/Layouts/S3_TombCorridor_layout_r01.json"));
            foreach (string file in Directory.GetFiles(Art, "*.png"))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(file);
                if (importer.spriteImportMode == SpriteImportMode.Single && importer.maxTextureSize == 4096 &&
                    importer.textureCompression == TextureImporterCompression.CompressedHQ) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteGenerateFallbackPhysicsShape = false;
                importer.SetTextureSettings(settings);
                importer.maxTextureSize = 4096;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }
            var previous = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            try
            {
                var root = new GameObject("Tomb Corridor");
                root.AddComponent<LevelBootstrap>();
                root.AddComponent<LevelInfo>().Configure("Tomb Corridor", layout.course.Last().y, "MainMenu",
                    new Color(.76f, .85f, 1), .32f, false);
                var seq = root.AddComponent<TombCorridorSequence>();
                seq.lights = root.AddComponent<S3CorridorLights>();
                seq.exit = layout.exit;
                Terrain(seq, layout);
                Opening(seq);
                Effects(seq, layout);
                Overlay(seq);
                if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException(ScenePath);
            }
            finally
            {
                SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene, true);
            }
            var entries = EditorBuildSettings.scenes.ToList();
            var entry = entries.Find(item => item.path == ScenePath);
            if (entry == null) entries.Add(new EditorBuildSettingsScene(ScenePath, true));
            else entry.enabled = true;
            EditorBuildSettings.scenes = entries.ToArray();
        }

        private static T Asset<T>(string path) where T : UnityEngine.Object =>
            AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new FileNotFoundException(path);

        private static Transform Node(Transform parent, string name, float x = 0, float y = 0)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent, false);
            child.localPosition = new Vector3(x, y);
            return child;
        }

        private static SpriteRenderer Paint(Transform parent, string file, float x, float y, float w, float h,
            int order, bool lit = false, Color? tint = null)
        {
            var r = Node(parent, Path.GetFileNameWithoutExtension(file), x, y).gameObject.AddComponent<SpriteRenderer>();
            r.sprite = Asset<Sprite>(file.StartsWith("Assets/") ? file : Art + file + ".png");
            var size = r.sprite.bounds.size;
            r.transform.localScale = new Vector3(w / size.x, h / size.y, 1);
            r.sharedMaterial = Asset<Material>(Materials + (lit ? "Sprite-Lit-Default.mat" : "Sprite-Unlit-Default.mat"));
            r.sortingOrder = order;
            r.color = tint ?? Color.white;
            return r;
        }

        private static Light2D Light(Transform parent, string name, float x, float y, float radius)
        {
            var source = Node(parent, name, x, y).gameObject.AddComponent<Light2D>();
            source.lightType = Light2D.LightType.Point;
            source.pointLightOuterAngle = source.pointLightInnerAngle = 360;
            source.pointLightOuterRadius = radius;
            source.color = new Color(1, .72f, .39f);
            source.intensity = 0;
            return source;
        }

        private static void Terrain(TombCorridorSequence s, Layout layout)
        {
            s.lights.entryMark = Node(s.transform, "Spawn_Start", layout.entry, .025f);
            s.lights.entryMark.gameObject.AddComponent<SpawnPoint>().Configure("Spawn_Start");
            s.wall = Node(s.transform, "L2 • Half speed");
            Paint(s.wall, "Wall", 14.4f, 2.7f, 28.8f, 10.8f, -100, true);
            var road = Node(s.transform, "L3 • Stone");
            Paint(road, "Road0", 9.6f, -1, 19.2f, 3.4f, -45, true);
            Paint(road, "Road1", 28.8f, -1, 19.2f, 3.4f, -45, true);
            Node(road, "Sealed boundary", 1.35f, 3).gameObject.AddComponent<BoxCollider2D>().size = new Vector2(.3f, 9);
            foreach (var p in layout.course)
            {
                var slab = Node(road, "Stone " + p.x).gameObject;
                var shape = slab.AddComponent<PolygonCollider2D>();
                shape.points = new[] { new Vector2(p.x,p.z), new Vector2(p.y,p.w), new Vector2(p.y,-4), new Vector2(p.x,-4) };
                slab.AddComponent<WalkableContour2D>();
                slab.AddComponent<GroundSurface2D>().surface = GroundMaterial.Stone;
                if (p.z >= -1) continue;
                for (int j = 1; j <= 4; j++)
                    Paint(slab.transform, "Glow", Mathf.Lerp(p.x, p.y, j / 5f), p.z + .04f, .095f, .095f, -11,
                        false, new Color(.54f, .82f, 1, .53f));
            }
        }

        private static void Opening(TombCorridorSequence s)
        {
            var gate = Node(s.transform, "U3 • Sealed entrance");
            s.sunlight = Node(gate, "Open doorway").gameObject;
            var direct = s.sunlight.transform;
            Paint(direct, "Slab", .64f, 2.97f, 1.6f, 6, -82, false, new Color(1, .81f, .5f));
            Paint(direct, "Glow", .22f, 3.24f, 5, 19, -81, false, new Color(1, .85f, .52f));
            Light(direct, "Open light", 1.35f, 2.55f, 8).intensity = 1.6f;
            Paint(direct, "Beam", 2.85f, 2.82f, 6.8f, 6, -29);
            s.door = Paint(gate, "Slab", .72f, 3.17f, 1.86f, 6.48f, -75, true).transform;
            var slot = Node(gate, "Door travel", .72f, 3.17f);
            var mask = slot.gameObject.AddComponent<SpriteMask>();
            mask.sprite = Asset<Sprite>(Art + "Slab.png");
            var size = mask.sprite.bounds.size;
            slot.localScale = new Vector3(2 / size.x, 6.48f / size.y, 1);
            s.door.GetComponent<SpriteRenderer>().maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            Paint(gate, "Lintel", 1.17f, 3.55f, 2.99f, 7.35f, -65, true);
            s.lights.entrance = Light(gate, "Warm spill", 2.55f, 3.1f, 5.4f);
            var seam = Ray(s.wall, 5.21f, 6.49f, 2.45f, .76f);
            seam.transform.RotateAround(new Vector3(5.21f, 6.49f), Vector3.forward, 12);
            s.lights.warmRays = new[] {
                Ray(gate, .65f, 5.54f, 3.6f, .78f), Ray(gate, .53f, 6.64f, 2.2f, .56f),
                seam
            };
        }

        private static SpriteRenderer Ray(Transform parent, float x, float y, float width, float strength) =>
            Paint(parent, "Beam", x + width * .35f, y * .5f, width, y, -21, false, new Color(1,1,1,strength));

        private static void Effects(TombCorridorSequence s, Layout layout)
        {
            var blue = new Color(.25f, .83f, 1);
            var warm = new Color(1, .64f, .17f);
            var fx = Node(s.transform, "Cold fire and iron");
            s.lights.fires = new Light2D[layout.fires.Length];
            for (int i = 0; i < layout.fires.Length; i++)
            {
                float x = layout.fires[i];
                Vector4 span = layout.course.First(p => x < p.y);
                float y = Mathf.Lerp(span.z, span.w, Mathf.InverseLerp(span.x, span.y, x));
                var light = Light(fx, "Fire " + (i + 1), x, y + 1.28f, 4.6f);
                s.lights.fires[i] = light;
                var plume = Node(light.transform, "Plume");
                Paint(plume, "Glow", 0, 0, 1.64f, 1.8f, -12, false, blue);
                Paint(plume, "Wisp", 0, .12f, .52f, .85f, -11, false, blue);
                Paint(plume, "Wisp", .05f, .04f, .25f, .51f, -10);
                Paint(plume, "Wisp", -.12f, 0, .16f, .43f, -10, false, blue);
                for (int j = 0; j < 4; j++)
                    Paint(Node(light.transform, "Spark"), "Glow", 0, 0, .092f, .135f, -9, false, blue);
            }
            s.iron = Node(fx, "Broken cord");
            Paint(s.iron, "Assets/_Project/Art/Backgrounds/S1b_ForestPath/props/F_prop_cross_v2.png", 0, 0, .32f, .27f, 55);
            s.lights.cross = Light(s.iron, "Iron response", 0, 0, 3.2f);
            s.landing = Node(fx, "Footfall");
            Paint(s.landing, "Glow", 0, 0, 1.6f, .36f, 43, false, blue);
            s.hairpin = Paint(s.transform, "Hairpin", layout.hairpin, -.262f, .71f, .355f, 6).transform;
            s.glint = Node(s.hairpin, "Petal flash", 2.6f, .68f);
            Paint(s.glint, "Glow", 0, 0, 16, 16, 4, false, warm);
            Paint(s.glint, "Glow", 0, 0, 2, 9, 7);
            Paint(s.glint, "Glow", 0, 0, 9, 2, 7);
            s.effects = fx.gameObject.AddComponent<AudioSource>();
            s.effects.playOnAwake = false;
            const string audio = "Assets/_Project/Audio/";
            s.slam = Asset<AudioClip>(audio + "SFX/S3_Door.wav");
            s.answer = Asset<AudioClip>(audio + "SFX/S3_Answer.wav");
            s.ring = Asset<AudioClip>(audio + "SFX/S3_Stone.wav");
            s.score = Asset<AudioClip>(audio + "Music/Chapter_II/S3_TombCorridor_BGM_v1_loop.ogg");
        }

        private static RectTransform Rect(Transform parent, string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static void Overlay(TombCorridorSequence s)
        {
            var canvas = Rect(s.transform, "Corridor overlay").gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1100;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920,1080);
            scaler.matchWidthOrHeight = .5f;
            var black = Rect(canvas.transform, "Curtain");
            s.curtain = black.gameObject.AddComponent<CanvasGroup>();
            black.gameObject.AddComponent<Image>().color = Color.black;
            s.picture = Rect(black, "Memory").gameObject.AddComponent<Image>();
            s.picture.preserveAspect = true;
            s.picture.enabled = false;
            s.duo = Asset<Sprite>("Assets/_Project/Art/Storyboards/Opening_Five_Scenes/OP03_U1_duo_layout_v6.png");
            s.caption = Label(black, "Caption", 44, -378);
            s.navigation = Label(black, "Navigation", 23, -498);
            s.navigation.text = "ANY KEY — NEXT · ESC — SKIP";
            s.navigation.enabled = false;
        }

        private static TMP_Text Label(Transform parent, string name, float size, float y)
        {
            var rect = Rect(parent, name);
            rect.anchoredPosition = new Vector2(0, y);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = Asset<TMP_FontAsset>("Assets/_Project/Fonts/Fondamento SDF.asset");
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = size;
            text.color = new Color32(239,227,194,255);
            text.outlineWidth = .17f;
            text.text = "";
            return text;
        }
    }
}
