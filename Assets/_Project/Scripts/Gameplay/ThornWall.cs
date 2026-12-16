using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;

namespace TheFairyHills.Gameplay
{
    /// <summary>Runs the IronPulse burn sequence, effects, and barrier removal.</summary>
    public sealed class ThornWall : MonoBehaviour
    {
        private const float GlowFadeSeconds = 0.3f;
        private const float DissolveSeconds = 1.6f;
        public static float BanishPresentationSeconds => GlowFadeSeconds + DissolveSeconds;
        private static readonly int GlowBaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int BurnId = Shader.PropertyToID("_Burn");
        private static readonly Color GlowTint = new Color(176f / 255f, 32f / 255f, 42f / 255f, 1f);
        [SerializeField] private SpriteRenderer wallRenderer;
        [SerializeField] private Material firstStrikeBeamMaterial;
        [SerializeField] private Collider2D blockingCollider;
        [SerializeField] private ParticleSystem smoke;
        [SerializeField] private SpriteRenderer glowRenderer;
        [SerializeField] private Light2D redLight;
        [SerializeField] private Light2D flashLight;
        [SerializeField] private ParticleSystem sparks;
        [SerializeField] private ParticleSystem glowSmoke;
        [SerializeField] private float redLightIntensityMultiplier = 1.2f;
        [SerializeField] private Light2D exitLight;
        [SerializeField] private float exitLightTargetIntensity = 0.7f;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip banishClip;
        [SerializeField] private bool firstForestEncounter;
        public bool FirstForestEncounter { get => firstForestEncounter; set => firstForestEncounter = value; }
        public bool IsPresenting { get; private set; }
        private OpeningSequencePlayer firstStrikeStory;
        private Coroutine firstStrikeRoutine;
        private Sprite beamSprite;
        private Texture2D beamTexture;
        private MaterialPropertyBlock glowProperties;
        private MaterialPropertyBlock burnProperties;
        private float currentGlowAlpha = 0.5f;
        private float nextFlashTime;
        private float flashEndTime;
        public bool IsDispersed { get; private set; }

        public void Configure(SpriteRenderer renderer, Collider2D collider, ParticleSystem smokeEffect,
            SpriteRenderer glowEffect, Light2D pointLight, float lightIntensityMultiplier = 1.2f)
        {
            Configure(renderer, collider, smokeEffect, glowEffect, pointLight, null, null, null,
                lightIntensityMultiplier);
        }

        public void Configure(SpriteRenderer renderer, Collider2D collider, ParticleSystem smokeEffect,
            SpriteRenderer glowEffect, Light2D pointLight, Light2D orangeFlashLight, ParticleSystem sparkEffect,
            ParticleSystem glowSmokeEffect, float lightIntensityMultiplier = 1.2f,
            Material burnMaterial = null, AudioSource audioSource = null, AudioClip banishSfx = null)
        {
            wallRenderer = renderer;
            blockingCollider = collider;
            smoke = smokeEffect;
            glowRenderer = glowEffect;
            redLight = pointLight;
            flashLight = orangeFlashLight;
            sparks = sparkEffect;
            glowSmoke = glowSmokeEffect;
            redLightIntensityMultiplier = lightIntensityMultiplier;
            sfxSource = audioSource;
            banishClip = banishSfx;
            if (wallRenderer != null && burnMaterial != null)
                wallRenderer.sharedMaterial = burnMaterial;
            burnProperties ??= new MaterialPropertyBlock();
            SetBurn(-0.1f);
            if (glowRenderer != null)
            {
                glowRenderer.color = Color.white;
                currentGlowAlpha = glowRenderer.sharedMaterial != null && glowRenderer.sharedMaterial.HasProperty(GlowBaseColorId)
                    ? glowRenderer.sharedMaterial.GetColor(GlowBaseColorId).a
                    : 0.5f;
            }
            nextFlashTime = Time.time + Random.Range(3f, 6f);
            flashEndTime = 0f;
        }

        public void ConfigureExitLight(Light2D light, float targetIntensity)
        {
            exitLight = light;
            exitLightTargetIntensity = targetIntensity;
            if (exitLight != null)
            {
                exitLight.enabled = false;
                exitLight.intensity = targetIntensity;
            }
        }

        private void Start()
        {
            if (!firstForestEncounter || GameState.Instance == null || !GameState.Instance.ForestWallCleared) return;
            IsDispersed = true;
            SetGlow(0);
            SetBurn(1);
            wallRenderer.enabled = false;
            blockingCollider.enabled = false;
            if (exitLight != null) { exitLight.enabled = true; exitLight.intensity = exitLightTargetIntensity; }
        }

        public void SetFirstStrikeBeamMaterial(Material material) => firstStrikeBeamMaterial = material;

        public void Illuminate(NiamhMotionV8Presentation rig, Vector3 fallbackOrigin)
        {
            if (IsDispersed || IsPresenting) return;
            IsPresenting = true;
            firstStrikeRoutine = StartCoroutine(PlayFirstStrike(rig, fallbackOrigin));
        }

        private const string MemoryScene = "Ch1_S1b_IronPulseMemory";

        private IEnumerator PlayFirstStrike(NiamhMotionV8Presentation rig, Vector3 fallbackOrigin)
        {
            if (firstForestEncounter && Application.CanStreamedLevelBeLoaded(MemoryScene))
            {
                GameState.Instance.UnlockIronMemory();
                var load = SceneManager.LoadSceneAsync(MemoryScene, LoadSceneMode.Additive);
                load.completed += _ =>
                {
                    var scene = SceneManager.GetSceneByName(MemoryScene);
                    if (!scene.isLoaded) return;
                    if (!this || !isActiveAndEnabled)
                        SceneManager.UnloadSceneAsync(scene);
                };
                yield return load;
                var memory = SceneManager.GetSceneByName(MemoryScene);
                foreach (var root in memory.GetRootGameObjects())
                {
                    firstStrikeStory = root.GetComponentInChildren<OpeningSequencePlayer>();
                    if (firstStrikeStory != null) break;
                }
                while (firstStrikeStory != null) yield return null;
            }
            Vector3 origin = rig != null && rig.TryShowRaisedCross(float.PositiveInfinity)
                ? rig.CrossPosition : fallbackOrigin;
            yield return FirstStrike(origin);
        }

        private static readonly int PulseAgeId = Shader.PropertyToID("_PulseAge");
        private const float InitialBeamWidth = 0.22f;
        private const float FullBeamWidth = 2.4f;

        private IEnumerator FirstStrike(Vector3 origin)
        {
            Bounds bounds = blockingCollider.bounds;
            float side = origin.x <= bounds.center.x ? 1f : -1f;
            float face = side > 0 ? bounds.min.x : bounds.max.x;
            // Reach into the visible branches beyond the wisps on the collision face.
            Vector3 impact = new Vector3(face + side * bounds.size.x * 0.66f,
                Mathf.Clamp(origin.y + bounds.size.y * 0.46f, bounds.min.y, bounds.max.y), origin.z);
            var beam = new GameObject("Light from the raised cross").AddComponent<SpriteRenderer>();
            beam.transform.SetParent(transform, true);
            beam.transform.position = origin;
            beam.transform.right = (impact - origin).normalized;
            beam.sprite = MakeBeam();
            if (firstStrikeBeamMaterial != null) beam.sharedMaterial = firstStrikeBeamMaterial;
            beam.sortingLayerID = wallRenderer.sortingLayerID;
            beam.sortingOrder = wallRenderer.sortingOrder + 8;
            float length = Vector3.Distance(origin, impact);
            var sourceGlow = CreatePulseHalo("Iron Pulse source glow", origin, beam);
            var contact = CreatePulseHalo("Iron Pulse contact", impact, beam);
            SizeHalo(contact, impact, 2.05f);
            var impactProperties = new MaterialPropertyBlock();
            contact.GetPropertyBlock(impactProperties);
            impactProperties.SetFloat("_PulseHalo", 2f);
            contact.enabled = false;
            beam.enabled = false;
            float raisedAt = Time.time;
            while (Time.time - raisedAt < 1f)
            {
                float age = Time.time - raisedAt;
                float flash = Mathf.Sin(Mathf.PI * Mathf.Clamp01((age - 0.80f) / 0.20f));
                SizeHalo(sourceGlow, origin, 0.46f + 1.38f * flash);
                sourceGlow.color = new Color(1f, 1f, 1f, 0.28f + 0.72f * flash);
                yield return null;
            }
            beam.enabled = true;
            SizeHalo(sourceGlow, origin, 1.12f);
            sourceGlow.color = new Color(1, 1, 1, 0.86f);
            const float reachTime = 0.085f;
            var flowProperties = new MaterialPropertyBlock();
            beam.GetPropertyBlock(flowProperties);
            float start = Time.time;
            do
            {
                float reach = Mathf.Lerp(0.04f, 1f, Mathf.Clamp01((Time.time - start) / reachTime));
                flowProperties.SetVector("_RayTravel", new Vector4(reach, Time.time - start, 0f, 0f));
                beam.SetPropertyBlock(flowProperties);
                beam.transform.localScale = new Vector3(length * reach, InitialBeamWidth, 1);
                yield return null;
            } while (Time.time - start < reachTime);
            beam.transform.localScale = new Vector3(length, InitialBeamWidth, 1);
            contact.enabled = true;
            float hit = Time.time;
            while (Time.time - hit < 3f)
            {
                float t = Time.time - hit;
                flowProperties.SetVector("_RayTravel", new Vector4(1f, Time.time - start, 0f, 0f));
                flowProperties.SetFloat(PulseAgeId, t);
                impactProperties.SetFloat(PulseAgeId, t);
                contact.SetPropertyBlock(impactProperties);
                beam.SetPropertyBlock(flowProperties);
                float strength = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / 0.48f));
                beam.color = new Color(1, 1, 1, Mathf.Lerp(0.78f, 1f, strength));
                float beat = 0.5f + 0.5f * Mathf.Cos((t - 0.48f) * Mathf.PI * 2f / 0.84f);
                float width = Mathf.Lerp(InitialBeamWidth, FullBeamWidth, strength);
                width *= Mathf.Lerp(1f, Mathf.Lerp(0.67f, 1.12f, beat), strength);
                beam.transform.localScale = new Vector3(length, width * Mathf.Lerp(1f, 1.8f, strength), 1);
                contact.color = new Color(1f, 0.97f, 0.83f, Mathf.Lerp(0.58f, 1f, strength));
                yield return null;
            }
            PrepareImpactParticles(impact, bounds, side);
            IsDispersed = true;
            StartCoroutine(FadeRoutine());
            float fade = Time.time;
            while (Time.time - fade < 0.5f)
            {
                flowProperties.SetVector("_RayTravel", new Vector4(1f, Time.time - start, 0f, 0f));
                impactProperties.SetFloat(PulseAgeId, Time.time - hit);
                contact.SetPropertyBlock(impactProperties);
                flowProperties.SetFloat(PulseAgeId, Time.time - hit);
                beam.SetPropertyBlock(flowProperties);
                float alpha = 1f - (Time.time - fade) / 0.5f;
                beam.color = new Color(1, 1, 1, alpha);
                contact.color = new Color(1f, 0.97f, 0.83f, alpha);
                sourceGlow.color = new Color(1, 1, 1, 0.86f * alpha);
                yield return null;
            }
            Destroy(beam.gameObject);
            Destroy(contact.gameObject);
            Destroy(sourceGlow.gameObject);
        }

        private SpriteRenderer CreatePulseHalo(string label, Vector3 center, SpriteRenderer beam)
        {
            var halo = new GameObject(label).AddComponent<SpriteRenderer>();
            halo.transform.SetParent(transform, true);
            halo.sprite = beam.sprite;
            halo.sharedMaterial = beam.sharedMaterial;
            halo.sortingLayerID = beam.sortingLayerID;
            halo.sortingOrder = beam.sortingOrder + 1;
            ConfigurePulseHalo(halo);
            SizeHalo(halo, center, 1f);
            return halo;
        }

        private static void ConfigurePulseHalo(SpriteRenderer halo)
        {
            var properties = new MaterialPropertyBlock();
            properties.SetFloat("_PulseHalo", 1f);
            halo.SetPropertyBlock(properties);
        }

        private static void SizeHalo(SpriteRenderer halo, Vector3 center, float diameter)
        {
            // The shared sprite is left-pivoted. Keep the luminous core on the world-space anchor.
            Vector2 size = halo.sprite.bounds.size;
            halo.transform.localScale = new Vector3(diameter / size.x, diameter / size.y, 1f);
            halo.transform.position = center - halo.transform.right * (diameter * 0.5f);
        }

        private Sprite MakeBeam()
        {
            const int width = 256, height = 144;
            beamTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            beamTexture.wrapMode = TextureWrapMode.Clamp;
            beamTexture.filterMode = FilterMode.Bilinear;
            var pixels = new Color32[width * height];
            Color ivory = new Color32(255, 228, 164, 255);
            Color yellowGreen = new Color32(216, 224, 168, 255);
            Color blue = new Color32(134, 186, 255, 255);
            for (int x = 0; x < width; x++)
            {
                float axis = (x + 0.5f) / width;
                float radius = Mathf.Sqrt(4f * axis * (1f - axis));
                for (int y = 0; y < height; y++)
                {
                    float d = Mathf.Abs(2f * (y + 0.5f) / height - 1f) / radius;
                    Color c = Color.Lerp(Color.white, ivory, Mathf.SmoothStep(0, 1, (d - 0.14f) / 0.22f));
                    float greenBand = Mathf.Clamp01(1f - Mathf.Abs(d - 0.48f) / 0.13f);
                    c = Color.Lerp(c, yellowGreen, greenBand * 0.7f);
                    c = Color.Lerp(c, blue, Mathf.SmoothStep(0, 1, (d - 0.56f) / 0.27f));
                    c.a = 1f - Mathf.SmoothStep(0, 1, (d - 0.44f) / 0.56f);
                    pixels[y * width + x] = c;
                }
            }
            beamTexture.SetPixels32(pixels);
            beamTexture.Apply(false, true);
            beamSprite = Sprite.Create(beamTexture, new Rect(0, 0, width, height), new Vector2(0, 0.5f),
                width, 0, SpriteMeshType.FullRect);
            return beamSprite;
        }

        private void PrepareImpactParticles(Vector3 impact, Bounds b, float side)
        {
            // Seed the pale plume at the struck branches, with warm clouds and sparks spreading inward.
            PlaceEmitter(smoke, impact + new Vector3(side * 0.7f, 0.8f), new Vector2(3.1f, 3.8f));
            PlaceEmitter(glowSmoke, impact + new Vector3(side * b.size.x * 0.21f, 1.5f),
                new Vector2(b.size.x * 0.65f, b.size.y * 0.58f));
            PlaceEmitter(sparks, impact + new Vector3(side * b.size.x * 0.24f, 0.8f),
                new Vector2(b.size.x * 0.78f, b.size.y * 0.50f));
            if (smoke != null)
            {
                var main = smoke.main;
                main.startColor = new Color(0.94f, 0.93f, 0.88f, 0.32f);
                var life = smoke.colorOverLifetime;
                var gradient = new Gradient();
                gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                    new[] { new GradientAlphaKey(0.15f, 0), new GradientAlphaKey(0.56f, 0.24f), new GradientAlphaKey(0, 1) });
                life.color = gradient;
            }
            if (flashLight != null) flashLight.transform.position = impact;
        }

        private static void PlaceEmitter(ParticleSystem system, Vector3 position, Vector2 area)
        {
            if (system == null) return;
            system.transform.position = position;
            var shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(area.x, area.y, 0.1f);
        }

        private void OnDisable()
        {
            if (firstStrikeRoutine == null) return;
            StopCoroutine(firstStrikeRoutine);
            if (firstStrikeStory != null && firstStrikeStory.gameObject.scene.isLoaded)
                SceneManager.UnloadSceneAsync(firstStrikeStory.gameObject.scene);
            firstStrikeStory = null;
            IsPresenting = false;
        }

        private void OnDestroy()
        {
            if (beamSprite != null) Destroy(beamSprite);
            if (beamTexture != null) Destroy(beamTexture);
        }

        private void Update()
        {
            if (IsDispersed || glowRenderer == null) return;

            if (Time.time >= nextFlashTime)
            {
                flashEndTime = Time.time + Random.Range(0.1f, 1f);
                nextFlashTime = Time.time + Random.Range(3f, 6f);
            }

            float pulse = (Mathf.Sin(Time.time * (Mathf.PI * 2f / 2.5f)) + 1f) * 0.5f;
            float alpha = Mathf.Lerp(0.35f, 0.7f, pulse);
            if (Time.time < flashEndTime) alpha = 1f;
            SetGlow(alpha);
        }

        public void Disperse()
        {
            if (IsDispersed) return;
            IsDispersed = true;
            StartCoroutine(FadeRoutine());
        }

        private IEnumerator FadeRoutine()
        {
            float initialGlowAlpha = glowRenderer != null ? currentGlowAlpha : 0f;
            float initialLightIntensity = redLight != null ? redLight.intensity : 0f;
            const float glowDuration = GlowFadeSeconds;
            float elapsed = 0f;
            while (elapsed < glowDuration)
            {
                elapsed += Time.deltaTime;
                float remaining = 1f - Mathf.Clamp01(elapsed / glowDuration);
                SetGlowColor(initialGlowAlpha * remaining);
                if (redLight != null) redLight.intensity = initialLightIntensity * remaining;
                yield return null;
            }

            SetGlow(0f);
            if (smoke != null) smoke.Play(true);
            if (sfxSource != null && banishClip != null) sfxSource.PlayOneShot(banishClip);
            Coroutine flash = flashLight != null ? StartCoroutine(FadePulseLight()) : null;

            const float dissolveDuration = DissolveSeconds;
            elapsed = 0f;
            while (elapsed < dissolveDuration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / dissolveDuration);
                float easeOut = 1f - (1f - progress) * (1f - progress);
                SetBurn(Mathf.Lerp(-0.1f, 1f, easeOut));
                yield return null;
            }
            SetBurn(1f);
            if (wallRenderer != null) wallRenderer.enabled = false;
            if (flash != null) yield return flash;
            if (blockingCollider != null) blockingCollider.enabled = false;
            if (firstForestEncounter && GameState.Instance != null) GameState.Instance.ClearForestWall();
            IsPresenting = false;
            if (exitLight != null) StartCoroutine(FadeInExitLight());
        }

        private IEnumerator FadePulseLight()
        {
            const float peakIntensity = 3f;
            const float riseDuration = 0.1f;
            const float fadeDuration = 1.2f;
            flashLight.enabled = true;
            flashLight.intensity = 0f;
            float elapsed = 0f;
            while (elapsed < riseDuration)
            {
                elapsed += Time.deltaTime;
                flashLight.intensity = peakIntensity * Mathf.Clamp01(elapsed / riseDuration);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                flashLight.intensity = peakIntensity * (1f - Mathf.Clamp01(elapsed / fadeDuration));
                yield return null;
            }
            flashLight.intensity = 0f;
            flashLight.enabled = false;
        }

        private void SetGlow(float alpha)
        {
            SetGlowColor(alpha);
            if (redLight != null) redLight.intensity = redLightIntensityMultiplier * alpha;
        }

        private IEnumerator FadeInExitLight()
        {
            const float duration = 1f;
            exitLight.enabled = true;
            exitLight.intensity = 0f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                exitLight.intensity = exitLightTargetIntensity * Mathf.Clamp01(elapsed / duration);
                yield return null;
            }
            exitLight.intensity = exitLightTargetIntensity;
        }

        private void SetGlowColor(float alpha)
        {
            if (glowRenderer == null) return;
            if (glowProperties == null) glowProperties = new MaterialPropertyBlock();
            glowRenderer.GetPropertyBlock(glowProperties);
            Color color = GlowTint;
            color.a = alpha;
            glowProperties.SetColor(GlowBaseColorId, color);
            glowRenderer.SetPropertyBlock(glowProperties);
            glowRenderer.color = Color.white;
            currentGlowAlpha = alpha;
        }

        private void SetBurn(float amount)
        {
            if (wallRenderer == null) return;
            burnProperties ??= new MaterialPropertyBlock();
            wallRenderer.GetPropertyBlock(burnProperties);
            burnProperties.SetFloat(BurnId, amount);
            wallRenderer.SetPropertyBlock(burnProperties);
            wallRenderer.color = Color.white;
        }
    }
}
