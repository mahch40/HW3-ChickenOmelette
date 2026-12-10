using System.Collections.Generic;
using UnityEngine;

namespace ChickenOmelette.Core
{
    public class ParallaxBackground : MonoBehaviour
    {
        public enum Theme
        {
            PlanetOrbit,
            AsteroidBelt,
            DeepGalaxy
        }

        [Header("Theme")]
        [SerializeField] private Theme theme = Theme.PlanetOrbit;

        [Header("Stars")]
        [SerializeField, Range(2, 6)] private int layerCount = 4;
        [SerializeField] private Vector2 speedRange = new Vector2(0.25f, 1.6f);
        [SerializeField] private Vector2 densityRange = new Vector2(30f, 80f);
        [SerializeField] private Vector2 starSizeRange = new Vector2(0.05f, 0.12f);
        [SerializeField] private Color farTint = new Color(0.45f, 0.55f, 0.9f, 0.65f);
        [SerializeField] private Color nearTint = Color.white;

        [Header("Extras")]
        [SerializeField, Min(0)] private int extraCount = 3;
        [SerializeField] private Vector2 extraSpeedRange = new Vector2(0.3f, 0.9f);

        [Header("Layout")]
        [SerializeField] private int seed = 1234;
        [SerializeField, Min(1f)] private float widthPadding = 1.35f;
        [SerializeField, Min(0f)] private float verticalMargin = 1.5f;

        private const int NebulaSorting = -130;
        private const int StarSortingBase = -110;
        private const int ExtraSorting = -100;

        private sealed class Drifter
        {
            public Transform body;
            public float speed;
            public float spin;
            public float wrapMargin;
            public Transform spinner;
        }

        private readonly List<Drifter> drifters = new List<Drifter>();
        private readonly List<Texture2D> textures = new List<Texture2D>();

        private System.Random random;
        private Sprite dotSprite;
        private Sprite softSprite;
        private float left;
        private float right;
        private float bottom;
        private float top;
        private bool built;

        private void Start()
        {
            Build();
        }

        private void OnDestroy()
        {
            for (int i = 0; i < textures.Count; i++)
            {
                if (textures[i] != null)
                {
                    Destroy(textures[i]);
                }
            }

            textures.Clear();
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (!built || deltaTime <= 0f)
            {
                return;
            }

            float span = top - bottom;

            for (int i = 0; i < drifters.Count; i++)
            {
                Drifter drifter = drifters[i];
                if (drifter.body == null)
                {
                    continue;
                }

                Vector3 position = drifter.body.localPosition;
                position.y -= drifter.speed * deltaTime;

                if (position.y < bottom - drifter.wrapMargin)
                {
                    position.y += span + drifter.wrapMargin * 2f;
                }

                drifter.body.localPosition = position;

                if (drifter.spin != 0f)
                {
                    Transform spun = drifter.spinner != null ? drifter.spinner : drifter.body;
                    spun.Rotate(0f, 0f, drifter.spin * deltaTime);
                }
            }
        }

        private void Build()
        {
            if (built)
            {
                return;
            }

            built = true;
            random = new System.Random(seed);
            dotSprite = CreateDotSprite(24, 0.45f);
            softSprite = CreateDotSprite(64, 0.05f);

            Rect view = ScreenBounds.Rect;
            Vector3 origin = transform.position;
            float halfWidth = view.width * 0.5f * widthPadding;
            float halfHeight = view.height * 0.5f + verticalMargin;

            left = view.center.x - origin.x - halfWidth;
            right = view.center.x - origin.x + halfWidth;
            bottom = view.center.y - origin.y - halfHeight;
            top = view.center.y - origin.y + halfHeight;

            BuildStars();
            BuildExtras();
        }

        private void BuildStars()
        {
            for (int layer = 0; layer < layerCount; layer++)
            {
                float t = layerCount > 1 ? layer / (float)(layerCount - 1) : 1f;
                float speed = Mathf.Lerp(speedRange.x, speedRange.y, t);
                int count = Mathf.RoundToInt(Mathf.Lerp(densityRange.x, densityRange.y, t));
                float size = Mathf.Lerp(starSizeRange.x, starSizeRange.y, t);
                Color tint = Color.Lerp(farTint, nearTint, t);

                for (int i = 0; i < count; i++)
                {
                    SpriteRenderer star = NewSprite("Star_" + layer + "_" + i, dotSprite, tint, StarSortingBase + layer);
                    float scale = size * Range(0.6f, 1.5f);
                    star.transform.localScale = new Vector3(scale, scale, 1f);
                    star.transform.localPosition = new Vector3(Range(left, right), Range(bottom, top), 0f);
                    AddDrifter(star.transform, speed * Range(0.85f, 1.15f), 0f, scale);
                }
            }
        }

        private void BuildExtras()
        {
            switch (theme)
            {
                case Theme.PlanetOrbit:
                    BuildPlanetOrbit();
                    break;
                case Theme.AsteroidBelt:
                    BuildAsteroidBelt();
                    break;
                case Theme.DeepGalaxy:
                    BuildDeepGalaxy();
                    break;
            }
        }

        private void BuildPlanetOrbit()
        {
            const float planetSize = 6.2f;

            SpriteRenderer planet = NewSprite("Planet",
                CreatePlanetSprite(160, planetSize, new Color(0.42f, 0.72f, 0.92f), new Color(0.05f, 0.16f, 0.32f), 11f),
                Color.white, ExtraSorting);
            planet.transform.localPosition = new Vector3(Mathf.Lerp(left, right, 0.76f), Range(bottom, top), 0f);

            Transform orbit = new GameObject("MoonOrbit").transform;
            orbit.SetParent(planet.transform, false);

            SpriteRenderer moon = NewSprite("Moon",
                CreatePlanetSprite(48, 0.7f, new Color(0.82f, 0.8f, 0.74f), new Color(0.3f, 0.28f, 0.25f), 4f),
                Color.white, ExtraSorting + 1);
            moon.transform.SetParent(orbit, false);
            moon.transform.localPosition = new Vector3(planetSize * 0.62f, 0f, 0f);

            AddDrifter(planet.transform, extraSpeedRange.x, 12f, planetSize * 0.5f, orbit);

            if (extraCount > 1)
            {
                const float farSize = 2.6f;
                SpriteRenderer far = NewSprite("DistantPlanet",
                    CreatePlanetSprite(96, farSize, new Color(0.5f, 0.55f, 0.8f), new Color(0.08f, 0.1f, 0.24f), 7f),
                    new Color(1f, 1f, 1f, 0.75f), ExtraSorting - 1);
                far.transform.localPosition = new Vector3(Mathf.Lerp(left, right, 0.16f), Range(bottom, top), 0f);
                AddDrifter(far.transform, extraSpeedRange.x * 0.55f, 0f, farSize * 0.5f);
            }
        }

        private void BuildAsteroidBelt()
        {
            int count = Mathf.Max(extraCount, 1) + 4;

            for (int i = 0; i < count; i++)
            {
                float size = Range(0.5f, 1.9f);
                Color rock = Color.Lerp(new Color(0.4f, 0.34f, 0.3f), new Color(0.64f, 0.58f, 0.52f), Range(0f, 1f));

                SpriteRenderer asteroid = NewSprite("Asteroid_" + i,
                    CreateAsteroidSprite(64, size, rock, i + seed), Color.white, ExtraSorting + i % 3);
                asteroid.transform.localPosition = new Vector3(Range(left, right), Range(bottom, top), 0f);
                asteroid.transform.localRotation = Quaternion.Euler(0f, 0f, Range(0f, 360f));

                AddDrifter(asteroid.transform, Range(extraSpeedRange.x, extraSpeedRange.y), Range(-45f, 45f), size * 0.5f);
            }
        }

        private void BuildDeepGalaxy()
        {
            int clouds = Mathf.Max(extraCount, 1) + 1;

            for (int i = 0; i < clouds; i++)
            {
                float size = Range(9f, 17f);
                Color tint = Color.Lerp(new Color(0.5f, 0.25f, 0.85f, 0.18f), new Color(0.2f, 0.55f, 0.9f, 0.13f), Range(0f, 1f));

                SpriteRenderer cloud = NewSprite("Nebula_" + i, softSprite, tint, NebulaSorting + i);
                cloud.transform.localScale = new Vector3(size, size * Range(0.7f, 1f), 1f);
                cloud.transform.localPosition = new Vector3(Range(left, right), Range(bottom, top), 0f);

                AddDrifter(cloud.transform, Range(0.06f, 0.16f), 0f, size * 0.5f);
            }
        }

        private void AddDrifter(Transform body, float speed, float spin, float wrapMargin, Transform spinner = null)
        {
            drifters.Add(new Drifter
            {
                body = body,
                speed = speed,
                spin = spin,
                wrapMargin = wrapMargin,
                spinner = spinner
            });
        }

        private SpriteRenderer NewSprite(string objectName, Sprite sprite, Color color, int sortingOrder)
        {
            GameObject go = new GameObject(objectName);
            go.transform.SetParent(transform, false);

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private float Range(float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }

        private Texture2D NewTexture(int resolution)
        {
            Texture2D texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            textures.Add(texture);
            return texture;
        }

        private static Sprite CreateDotSprite(int resolution, float hardness)
        {
            Texture2D texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;

            Color32[] pixels = new Color32[resolution * resolution];
            float half = resolution * 0.5f;
            float core = Mathf.Clamp01(hardness);

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float falloff = Mathf.Clamp01((1f - distance) / Mathf.Max(0.001f, 1f - core));
                    float alpha = falloff * falloff * (3f - 2f * falloff);

                    pixels[y * resolution + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, resolution, resolution), new Vector2(0.5f, 0.5f), resolution);
        }

        private Sprite CreatePlanetSprite(int resolution, float worldSize, Color light, Color dark, float bands)
        {
            Texture2D texture = NewTexture(resolution);
            Color32[] pixels = new Color32[resolution * resolution];
            float half = resolution * 0.5f;

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    if (distance > 1.02f)
                    {
                        pixels[y * resolution + x] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    float alpha = Mathf.Clamp01((1.02f - distance) * resolution * 0.35f);
                    float lightAmount = Mathf.Clamp01(0.5f - dx * 0.55f + dy * 0.45f);
                    float band = 0.5f + 0.5f * Mathf.Sin(dy * bands + dx * 1.7f);

                    Color surface = Color.Lerp(dark, light, Mathf.Clamp01(lightAmount * (0.72f + 0.28f * band)));
                    pixels[y * resolution + x] = new Color32(
                        (byte)(Mathf.Clamp01(surface.r) * 255f),
                        (byte)(Mathf.Clamp01(surface.g) * 255f),
                        (byte)(Mathf.Clamp01(surface.b) * 255f),
                        (byte)(alpha * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            float pixelsPerUnit = resolution / Mathf.Max(0.01f, worldSize);
            return Sprite.Create(texture, new Rect(0f, 0f, resolution, resolution), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }

        private Sprite CreateAsteroidSprite(int resolution, float worldSize, Color rock, int variant)
        {
            System.Random rng = new System.Random(variant * 7919 + 13);
            float phaseA = (float)rng.NextDouble() * 6.283f;
            float phaseB = (float)rng.NextDouble() * 6.283f;
            float craterX = (float)rng.NextDouble() * 0.8f - 0.4f;
            float craterY = (float)rng.NextDouble() * 0.8f - 0.4f;
            float craterSize = 0.18f + (float)rng.NextDouble() * 0.14f;

            Texture2D texture = NewTexture(resolution);
            Color32[] pixels = new Color32[resolution * resolution];
            float half = resolution * 0.5f;

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float angle = Mathf.Atan2(dy, dx);

                    float edge = 0.72f
                               + 0.14f * Mathf.Sin(angle * 3f + phaseA)
                               + 0.08f * Mathf.Sin(angle * 5f + phaseB)
                               + 0.05f * Mathf.Sin(angle * 2f - phaseA);

                    if (distance > edge + 0.02f)
                    {
                        pixels[y * resolution + x] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    float alpha = Mathf.Clamp01((edge + 0.02f - distance) * resolution * 0.35f);
                    float lightAmount = Mathf.Clamp01(0.55f - dx * 0.5f + dy * 0.4f);
                    Color surface = Color.Lerp(rock * 0.35f, rock, lightAmount);

                    float craterDistance = Mathf.Sqrt((dx - craterX) * (dx - craterX) + (dy - craterY) * (dy - craterY));
                    if (craterDistance < craterSize)
                    {
                        surface = Color.Lerp(surface, rock * 0.45f, 0.75f);
                    }

                    pixels[y * resolution + x] = new Color32(
                        (byte)(Mathf.Clamp01(surface.r) * 255f),
                        (byte)(Mathf.Clamp01(surface.g) * 255f),
                        (byte)(Mathf.Clamp01(surface.b) * 255f),
                        (byte)(alpha * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            float pixelsPerUnit = resolution / Mathf.Max(0.01f, worldSize);
            return Sprite.Create(texture, new Rect(0f, 0f, resolution, resolution), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }
    }
}