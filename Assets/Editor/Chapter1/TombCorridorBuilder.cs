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
        private const string StoryPath = "Assets/Scenes/" + TombCorridorSequence.StoryName + ".unity";
        private const string MemoryArt = "Assets/_Project/Art/Storyboards/S3_Hairpin_Memory/";
        private const string StoryArt = "Assets/_Project/Art/Storyboards/S3_Corridor/";
        private const string Art = "Assets/_Project/Art/Backgrounds/S3_TombCorridor/";
        private const string Materials = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/";
        [Serializable] private class Layout
        {
            public float fireHeight = 1.78f, entry = 2.7f, hairpin = 23.8f, exit = 37.6f;
            public float[] fires = null;
            public Vector4[] course = null; // left, right, left height, right height
        }

        [MenuItem("Fairy Hills/Chapter II/Rebuild Tomb Corridor from Layout")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetSceneByPath(ScenePath).isLoaded ||
                SceneManager.GetSceneByPath(StoryPath).isLoaded)
                throw new InvalidOperationException("Close the corridor and exit Play Mode before rebuilding.");
            var layout = JsonUtility.FromJson<Layout>(File.ReadAllText("Assets/_Project/Data/Layouts/S3_TombCorridor_layout_r01.json"));
            foreach (string file in Directory.GetFiles(Art, "*.png").Concat(Directory.GetFiles(StoryArt, "*.png"))
                         .Concat(Directory.GetFiles(MemoryArt, "*.png")))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(file);
                bool r08 = file.EndsWith("_R08.png");
                int maxSize = r08 ? 8192 : 4096;
                var compression = r08 ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
                bool wisp = Path.GetFileName(file).StartsWith("Wisp");
                if (!wisp && importer.spriteImportMode == SpriteImportMode.Single && importer.maxTextureSize == maxSize &&
                    importer.textureCompression == compression && !importer.mipmapEnabled) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                if (wisp) settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteGenerateFallbackPhysicsShape = false;
                importer.SetTextureSettings(settings);
                importer.maxTextureSize = maxSize;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = compression;
                importer.SaveAndReimport();
            }
            BuildStory();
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
                seq.lights.pickupDot = Asset<Material>("Assets/_Project/Art/FX/M_FX_SoftDotAdditive.mat");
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
            var story = entries.Find(item => item.path == StoryPath);
            if (story == null) entries.Add(new EditorBuildSettingsScene(StoryPath, true));
            else story.enabled = true;
            EditorBuildSettings.scenes = entries.ToArray();
        }

        private static void BuildStory()
        {
            const string assetPath = "Assets/_Project/Data/Storyboards/S3_CorridorStory.asset";
            var data = AssetDatabase.LoadAssetAtPath<OpeningSequenceData>(assetPath);
            if (!data)
            {
                data = ScriptableObject.CreateInstance<OpeningSequenceData>();
                AssetDatabase.CreateAsset(data, assetPath);
            }
            data.captionFont = Asset<TMP_FontAsset>("Assets/_Project/Fonts/Fondamento SDF.asset");
            data.fadeDuration = .4f;
            data.nextScene = "";
            data.frames = new[] {
                Page("S3_01_SealedDoor_U1_R02", "The stone sealed the way back."),
                Page("S3_corridor_01b_U3_cold_v1", ""),
                Page("S3_02_BlueFire_U4_R02", "Then the stones lit up.")
            };
            data.frames[0].captionAnchorMin = new Vector2(900f / 1920, 415f / 1080);
            data.frames[0].captionAnchorMax = new Vector2(1820f / 1920, 535f / 1080);
            var cold = data.frames[1];
            cold.duration = 2.70f;
            cold.pulse = new OpeningSequenceData.Pulse
            {
                center = new Vector2(2864f / 5824, 1 - 1656f / 3264),
                brushWidth = 320,
                arc = Asset<Sprite>(StoryArt + "01b_Arc_cyan_v1.png"),
                ring = Asset<Sprite>(StoryArt + "01b_Ring_cyan_v1.png"),
                star = Asset<Sprite>(StoryArt + "01b_Star_cyan_v1.png")
            };
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssetIfDirty(data);
            Scene previous = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            try
            {
                var root = new GameObject("Corridor pages", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
                var canvas = root.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 1200;
                var scaler = root.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.matchWidthOrHeight = .5f;
                var player = root.AddComponent<OpeningSequencePlayer>();
                player.data = data;
                player.interleavedPages = root.AddComponent<CanvasGroup>();
                player.interleavedPages.blocksRaycasts = false;
                player.picture = Rect(root.transform, "Artwork").gameObject.AddComponent<Image>();
                player.picture.sprite = data.frames[0].image;
                var overlay = Rect(player.picture.transform, "Cold response");
                var insert = overlay.gameObject.AddComponent<S3ColdPulse>();
                insert.arc = Centered(overlay, StoryArt + "01b_Arc_cyan_v1.png", 0, 0);
                insert.ring = Centered(overlay, StoryArt + "01b_Ring_cyan_v1.png", 0, 0);
                insert.star = Centered(overlay, StoryArt + "01b_Star_cyan_v1.png", 0, 0);
                insert.white = Rect(overlay, "White").gameObject.AddComponent<Image>();
                overlay.gameObject.SetActive(false);
                player.captionGroup = Rect(root.transform, "Reading").gameObject.AddComponent<CanvasGroup>();
                player.caption = Label(player.captionGroup.transform, "Caption", 42, 0);
                player.pageLabel = Label(player.captionGroup.transform, "Navigation", 20, 0);
                player.caption.fontSharedMaterial = player.pageLabel.fontSharedMaterial = data.captionFont.material;
                if (!EditorSceneManager.SaveScene(scene, StoryPath)) throw new IOException(StoryPath);
            }
            finally
            {
                SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static OpeningSequenceData.Frame Page(string id, string caption) => new OpeningSequenceData.Frame
        {
            id = id, image = Asset<Sprite>(StoryArt + id + ".png"), caption = caption,
            duration = 4, captionFontSize = 42,
            captionAnchorMin = new Vector2(850f / 1920, 812f / 1080),
            captionAnchorMax = new Vector2(1770f / 1920, 932f / 1080)
        };

        private static void Fissure(TombCorridorSequence s, Transform road, Vector4 span, float lip)
        {
            bool deep = span.z < -1;
            string file = deep ? "Deep" : "Shallow";
            float height = deep ? 2.87f : 1.05f;
            float width = deep ? 1.25f : .73f;
            if (deep)
                Paint(road, span.x < 20 ? "RecessNear" : "RecessFar", (span.x + span.y) * .5f,
                    lip - 1.38f, span.y - span.x + .26f, 2.65f, -39, true);
            // Let the fractured edges overhang the old vertical cuts without changing the jump.
            Paint(road, file + "West", span.x - width * .31f, lip - height * .475f, width, height, -37, true);
            Paint(road, file + "East", span.y + width * .32f, lip - height * .475f, width, height, -37, true);
        }

        private static Image Centered(Transform parent, string file, float width, float height)
        {
            var rect = Rect(parent, file);
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(width, height);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = Asset<Sprite>(file.StartsWith("Assets/") ? file : Art + file + ".png");
            image.raycastTarget = false;
            return image;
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
            var stones = new System.Collections.Generic.List<S3RippleStone>();
            foreach (var p in layout.course)
            {
                var slab = Node(road, "Stone " + p.x).gameObject;
                var shape = slab.AddComponent<PolygonCollider2D>();
                shape.points = new[] { new Vector2(p.x,p.z), new Vector2(p.y,p.w), new Vector2(p.y,-4), new Vector2(p.x,-4) };
                slab.AddComponent<WalkableContour2D>();
                slab.AddComponent<GroundSurface2D>().surface = GroundMaterial.Stone;
                if (p.z <= -.45f) Fissure(s, road, p, layout.course.First(a => a.y == p.x).w);
                if (p.z >= -1) continue;
                stones.Add(AddStone(slab, (p.x + p.y) * .5f, p.z, p.y - p.x, false));
            }
            s.stones = stones.ToArray();
            AddEndWall(road, layout.course.Last().y);
        }

        public static void AddEndWall(Transform road, float edge)
        {
            // Inner face overlaps the last slab by 0.08. Keep the grounded exit reachable.
            var wall = Node(road, "Corridor end boundary", edge + .17f, 3);
            wall.gameObject.AddComponent<BoxCollider2D>().size = new Vector2(.5f, 14);
        }

        public static S3RippleStone AddStone(GameObject slab, float center, float top, float width, bool forest)
        {
            var water = slab.AddComponent<S3RippleStone>();
            water.forest = forest;
            water.stone = Paint(slab.transform, "HiddenStone", center, top - width * .082f, width, width * .172f, -7);
            water.rim = Paint(slab.transform, "StoneRim", center, top - width * .082f, width, width * .172f, -5);
            water.reflection = Paint(slab.transform, "Glow", center, top - .03f, width * 1.15f, .27f, -6);
            water.foot = Paint(slab.transform, "Glow", center, top, .94f, .21f, -3);
            water.stone.enabled = water.rim.enabled = water.reflection.enabled = water.foot.enabled = false;
            var waves = water.GetComponent<MeshRenderer>();
            const string rippleMaterial = "Assets/_Project/Shaders/S3Ripple.mat";
            if (!AssetDatabase.LoadAssetAtPath<Material>(rippleMaterial))
                AssetDatabase.CreateAsset(new Material(Asset<Shader>("Assets/_Project/Shaders/S3Ripple.shader")), rippleMaterial);
            waves.sharedMaterial = Asset<Material>(rippleMaterial);
            waves.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            waves.receiveShadows = false;
            waves.sortingOrder = -2;
            return water;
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
            s.door = Paint(gate, "GateStone_R08", .72f, 3.17f, 1.86f, 6.48f, -75, true).transform;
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
                var light = Light(fx, "Fire " + (i + 1), x, y + layout.fireHeight, 4.6f);
                s.lights.fires[i] = light;
                var plume = Node(light.transform, "Plume");
                Paint(plume, "Glow", 0, 0, 1.64f, 1.8f, -12, false, blue);
                var animation = plume.gameObject.AddComponent<S3FloatingFire>();
                animation.shapes = new[] { "Wisp", "WispB", "WispC" }.Select(f => Asset<Sprite>(Art + f + ".png")).ToArray();
                animation.flame = Paint(plume, "Wisp", 0, -.29f, .49f, .86f, -11, false, blue);
                animation.next = Paint(plume, "WispB", 0, -.29f, .49f, .86f, -11, false, blue);
                Paint(plume, "Wisp", 0, -.27f, .22f, .5f, -10);
                for (int j = 0; j < 4; j++)
                    Paint(Node(light.transform, "Spark"), "Glow", 0, 0, .092f, .135f, -9, false, blue);
            }
            s.iron = Node(fx, "Broken cord");
            Paint(s.iron, "Glow", 0, 0, .59f, .59f, 54, false, blue);
            Paint(s.iron, "Assets/_Project/Art/UI/IronCross_BrokenCord.png", 0, 0, .195f, .21f, 55);
            Paint(s.iron, "Glow", 0, 0, .22f, .22f, 56);
            s.lights.cross = Light(s.iron, "Iron response", 0, 0, 3.2f);
            s.hairpin = Paint(s.transform, "Hairpin", layout.hairpin, -.223f, .99f, .495f, 6).transform;
            s.glint = Node(s.hairpin, "Petal flash", 2.69f, .64f);
            Paint(s.glint, "Glow", 0, 0, 13, 13, 4, false, warm);
            Paint(s.glint, "Glow", 0, 0, 1.35f, 12, 7, false, warm);
            Paint(s.glint, "Glow", 0, 0, 12, 1.35f, 7, false, warm);
            Paint(s.glint, "Glow", 0, 0, 2.9f, 2.9f, 8);
            s.effects = fx.gameObject.AddComponent<AudioSource>();
            s.effects.playOnAwake = false;
            const string audio = "Assets/_Project/Audio/";
            s.ignition = Asset<AudioClip>(audio + "SFX/S3_Ignition.wav");
            s.slam = Asset<AudioClip>(audio + "SFX/S3_Door.wav");
            s.pickup = Asset<AudioClip>(Chapter1SceneBuilder.CrossPickupPath);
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
            s.outgoing = Rect(black, "Outgoing Memory").gameObject.AddComponent<Image>();
            s.outgoing.preserveAspect = true;
            s.outgoing.enabled = false;
            s.picture = Rect(black, "Memory").gameObject.AddComponent<Image>();
            s.picture.preserveAspect = true;
            s.picture.enabled = false;
            s.relic = Asset<Sprite>(MemoryArt + "S3_HM_01_Relic_R08.png");
            s.painting = Asset<Sprite>(MemoryArt + "S3_HM_02_Painting_R08.png");
            s.wearing = Asset<Sprite>(MemoryArt + "S3_HM_03_Wearing_R08.png");
            s.memoryFrame = Centered(black, "Assets/_Project/Art/UI/HUD/UI_frame_thin.png", 990, 538);
            s.memoryFrame.type = Image.Type.Sliced;
            s.memoryFrame.enabled = false;
            var pulse = Rect(canvas.transform, "Chest pulse");
            pulse.anchorMin = pulse.anchorMax = new Vector2(.5f, .5f);
            pulse.sizeDelta = Vector2.zero;
            s.pulse = pulse.gameObject.AddComponent<CanvasGroup>();
            var shadow = Rect(pulse, "Dark room");
            shadow.sizeDelta = Vector2.one * 8000;
            shadow.gameObject.AddComponent<CanvasRenderer>();
            var sweep = shadow.gameObject.AddComponent<S3PulseShadow>();
            sweep.raycastTarget = false;
            sweep.material = Asset<Material>("Assets/_Project/Shaders/S3ChestSweep.mat");
            s.pulseCore = Centered(pulse, "Glow", 325, 325);
            s.pulseCore.color = new Color(.55f,.9f,1);
            s.pulseRing = Centered(pulse, StoryArt + "01b_Ring_cyan_v1.png", 465, 465);
            s.pulseStar = Centered(pulse, StoryArt + "01b_Star_cyan_v1.png", 295, 295);
            s.pulseStar.rectTransform.localRotation = Quaternion.Euler(0, 0, -7);
            pulse.gameObject.SetActive(false);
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
