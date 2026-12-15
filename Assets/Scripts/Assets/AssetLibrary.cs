using System.Collections.Generic;
using UnityEngine;

namespace SlotGame.Assets
{
    public enum PlaceholderShape { RoundedRect, Circle, Diamond, Star, Triangle, Heart }

    /// <summary>
    /// Loads sprites from Resources/SlotAssets with a cache. When a file is missing it generates a
    /// simple vector-like placeholder texture so the project runs even before the art is imported.
    /// </summary>
    public static class AssetLibrary
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        private static readonly HashSet<string> Placeholders = new HashSet<string>();

        public static bool IsPlaceholder(string assetName) => Placeholders.Contains(assetName);

        public static Sprite Get(string assetName, Color fallbackColor, PlaceholderShape shape = PlaceholderShape.RoundedRect)
        {
            if (Cache.TryGetValue(assetName, out var cached) && cached != null) return cached;

            Sprite sprite = Resources.Load<Sprite>(SlotAssetNames.ResourcesFolder + assetName);
            if (sprite == null)
            {
                // Texture imported with the default type: wrap it in a sprite at runtime.
                var tex = Resources.Load<Texture2D>(SlotAssetNames.ResourcesFolder + assetName);
                if (tex != null)
                    sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            }

            if (sprite == null)
            {
                sprite = CreatePlaceholder(assetName, fallbackColor, shape);
                Placeholders.Add(assetName);
            }

            Cache[assetName] = sprite;
            return sprite;
        }

        /// <summary>Draws an anti-aliased filled shape with a soft outline into a texture.</summary>
        private static Sprite CreatePlaceholder(string assetName, Color color, PlaceholderShape shape)
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = assetName + " (placeholder)" };
            var pixels = new Color[size * size];
            Color outline = Color.Lerp(color, Color.black, 0.45f);

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                // Normalised coords in [-1, 1]
                float u = (x + 0.5f) / size * 2f - 1f;
                float v = (y + 0.5f) / size * 2f - 1f;
                float d = SignedDistance(shape, u, v);               // < 0 inside
                float aa = 2f / size;
                float fill = Mathf.Clamp01(0.5f - d / aa);
                float edge = Mathf.Clamp01(0.5f - Mathf.Abs(d + 0.04f) / aa * 0.5f);
                Color c = Color.Lerp(color * (0.85f + 0.3f * (v * 0.5f + 0.5f)), outline, edge);
                c.a = fill;
                pixels[y * size + x] = c;
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                                 SpriteMeshType.FullRect, shape == PlaceholderShape.RoundedRect ? new Vector4(32, 32, 32, 32) : Vector4.zero);
        }

        private static float SignedDistance(PlaceholderShape shape, float u, float v)
        {
            switch (shape)
            {
                case PlaceholderShape.Circle:
                    return Mathf.Sqrt(u * u + v * v) - 0.8f;
                case PlaceholderShape.Diamond:
                    return (Mathf.Abs(u) + Mathf.Abs(v)) * 0.7071f - 0.62f;
                case PlaceholderShape.Triangle:
                    return Mathf.Max(Mathf.Abs(u) * 0.866f + v * 0.5f, -v) - 0.45f;
                case PlaceholderShape.Star:
                {
                    float a = Mathf.Atan2(v, u);
                    float r = Mathf.Sqrt(u * u + v * v);
                    float k = 0.55f + 0.27f * Mathf.Cos(5f * a);
                    return r - k;
                }
                case PlaceholderShape.Heart:
                {
                    float x = u * 1.1f, y = v * 1.1f + 0.25f;
                    float f = Mathf.Pow(x * x + y * y - 0.55f, 3f) - x * x * y * y * y;
                    return f > 0 ? 0.05f : -0.05f;
                }
                default:
                {
                    // rounded rectangle
                    float qx = Mathf.Abs(u) - 0.75f, qy = Mathf.Abs(v) - 0.75f;
                    float ox = Mathf.Max(qx, 0f), oy = Mathf.Max(qy, 0f);
                    return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - 0.2f;
                }
            }
        }
    }
}
