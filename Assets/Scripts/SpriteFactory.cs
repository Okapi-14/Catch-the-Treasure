using System.Collections;
using UnityEngine;

namespace CatchTheTreasure
{
    /// <summary>Couleurs du jeu, à un seul endroit pour les changer facilement.</summary>
    public static class Palette
    {
        public static readonly Color Sea = new Color(0.07f, 0.30f, 0.47f);
        public static readonly Color DeckA = new Color(0.58f, 0.40f, 0.24f);
        public static readonly Color DeckB = new Color(0.52f, 0.35f, 0.21f);
        public static readonly Color Wall = new Color(0.24f, 0.15f, 0.10f);
        public static readonly Color Door = new Color(0.62f, 0.22f, 0.14f);
        public static readonly Color DoorInner = new Color(0.40f, 0.13f, 0.08f);
        public static readonly Color Exit = new Color(0.30f, 0.90f, 0.45f, 0.5f);
        public static readonly Color Player = new Color(0.20f, 0.85f, 0.45f);
        public static readonly Color PlayerBoost = new Color(0.35f, 0.90f, 1.00f);
        public static readonly Color Eye = new Color(0.08f, 0.08f, 0.10f);
        public static readonly Color Patrol = new Color(0.95f, 0.50f, 0.15f);
        public static readonly Color ChaserIdle = new Color(0.65f, 0.15f, 0.25f);
        public static readonly Color ChaserAlert = new Color(0.95f, 0.15f, 0.20f);
        public static readonly Color Key = new Color(1.00f, 0.85f, 0.20f);
        public static readonly Color KeyDark = new Color(0.55f, 0.40f, 0.05f);
        public static readonly Color Treasure = new Color(1.00f, 0.75f, 0.10f);
        public static readonly Color TreasureDark = new Color(0.85f, 0.50f, 0.05f);
        public static readonly Color Potion = new Color(0.30f, 0.80f, 1.00f);
    }

    /// <summary>
    /// Génère les sprites en code (carré, cercle, anneau) : aucun asset à importer.
    /// Tu pourras remplacer par de vrais sprites plus tard.
    /// </summary>
    public static class SpriteFactory
    {
        public static Material Material;

        static Sprite square, circle, ring;

        public static Sprite Square => square ? square : (square = Make(SquareTexture(8), 8));
        public static Sprite Circle => circle ? circle : (circle = Make(CircleTexture(128, 0f), 128));
        public static Sprite Ring => ring ? ring : (ring = Make(CircleTexture(128, 0.80f), 128));

        static Sprite Make(Texture2D t, int pixelsPerUnit) =>
            Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), pixelsPerUnit);

        static Texture2D SquareTexture(int size)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
            t.SetPixels32(pixels);
            t.Apply();
            return t;
        }

        static Texture2D CircleTexture(int size, float inner)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = new Vector2(x + 0.5f - half, y + 0.5f - half).magnitude / half;
                    float a = Mathf.Clamp01((1f - d) * half);
                    if (inner > 0f) a *= Mathf.Clamp01((d - inner) * half);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            }
            t.SetPixels32(pixels);
            t.Apply();
            return t;
        }

        public static SpriteRenderer Create(string name, Sprite sprite, Color color, Vector2 localPos,
                                            float size, int order, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3(size, size, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            if (Material) sr.sharedMaterial = Material;
            return sr;
        }
    }

    public static class Effects
    {
        /// <summary>Petit « pop » (grossit puis disparaît) avant de détruire l'objet.</summary>
        public static IEnumerator PopAndDestroy(Transform t, float duration)
        {
            if (!t) yield break;
            Vector3 start = t.localScale;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (!t) yield break;
                elapsed += Time.deltaTime;
                float k = Mathf.Clamp01(elapsed / duration);
                float s = k < 0.4f ? Mathf.Lerp(1f, 1.5f, k / 0.4f) : Mathf.Lerp(1.5f, 0f, (k - 0.4f) / 0.6f);
                t.localScale = start * s;
                yield return null;
            }
            if (t) Object.Destroy(t.gameObject);
        }
    }
}
