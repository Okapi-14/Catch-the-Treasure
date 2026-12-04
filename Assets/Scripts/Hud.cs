using UnityEngine;
using UnityEngine.UI;

namespace CatchTheTreasure
{
    /// <summary>
    /// Interface construite en code (uGUI) : niveau, chrono, objectifs, messages,
    /// écran de début/fin avec pièces (étoiles), flash et joystick. Respecte la safe area (encoche).
    /// </summary>
    public class Hud : MonoBehaviour
    {
        Canvas canvas;
        RectTransform safeArea;
        Font font;
        Text levelText, timerText, toastText, titleText, subtitleText;
        Image keyIcon, treasureIcon, flash, overlay, joyBase, joyKnob;
        readonly Image[] stars = new Image[3];
        RectTransform timerRect;
        float toastTimer, flashAlpha;
        Color flashColor;
        Rect lastSafe;

        public static Hud Create()
        {
            var go = new GameObject("HUD");
            var hud = go.AddComponent<Hud>();
            hud.Build();
            return hud;
        }

        void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            // Zone sûre (évite l'encoche et les coins arrondis des téléphones).
            safeArea = NewRect("SafeArea", transform);
            Stretch(safeArea);

            var topBar = MakeImage("TopBar", safeArea, null, new Color(0f, 0f, 0f, 0.35f));
            var tb = topBar.rectTransform;
            tb.anchorMin = new Vector2(0f, 1f);
            tb.anchorMax = new Vector2(1f, 1f);
            tb.pivot = new Vector2(0.5f, 1f);
            tb.sizeDelta = new Vector2(0f, 150f);
            tb.anchoredPosition = Vector2.zero;

            levelText = MakeText("Level", tb, 44, FontStyle.Bold, new Vector2(0f, 0.5f), new Vector2(40f, 0f), new Vector2(420f, 120f));
            levelText.alignment = TextAnchor.MiddleLeft;
            levelText.rectTransform.pivot = new Vector2(0f, 0.5f);

            timerText = MakeText("Timer", tb, 80, FontStyle.Bold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300f, 130f));
            timerRect = timerText.rectTransform;

            keyIcon = MakeImage("KeyIcon", tb, null, Palette.Key);
            Place(keyIcon.rectTransform, new Vector2(1f, 0.5f), new Vector2(-180f, 0f), new Vector2(56f, 56f));
            keyIcon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            treasureIcon = MakeImage("TreasureIcon", tb, SpriteFactory.Circle, Palette.Treasure);
            Place(treasureIcon.rectTransform, new Vector2(1f, 0.5f), new Vector2(-75f, 0f), new Vector2(80f, 80f));

            toastText = MakeText("Toast", safeArea, 46, FontStyle.Bold, new Vector2(0.5f, 1f), new Vector2(0f, -230f), new Vector2(1000f, 80f));

            // Écran de début / fin.
            overlay = MakeImage("Overlay", transform, null, new Color(0f, 0f, 0f, 0.6f));
            Stretch(overlay.rectTransform);
            titleText = MakeText("Title", overlay.rectTransform, 96, FontStyle.Bold, new Vector2(0.5f, 0.5f), new Vector2(0f, 260f), new Vector2(1000f, 140f));
            subtitleText = MakeText("Subtitle", overlay.rectTransform, 46, FontStyle.Normal, new Vector2(0.5f, 0.5f), new Vector2(0f, -60f), new Vector2(1000f, 400f));
            for (int i = 0; i < 3; i++)
            {
                stars[i] = MakeImage("Coin" + i, overlay.rectTransform, SpriteFactory.Circle, Palette.Treasure);
                Place(stars[i].rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - 1) * 150f, 110f), new Vector2(110f, 110f));
            }

            flash = MakeImage("Flash", transform, null, Color.clear);
            Stretch(flash.rectTransform);

            joyBase = MakeImage("JoystickBase", transform, SpriteFactory.Ring, new Color(1f, 1f, 1f, 0.35f));
            joyKnob = MakeImage("JoystickKnob", transform, SpriteFactory.Circle, new Color(1f, 1f, 1f, 0.6f));
            foreach (var img in new[] { joyBase, joyKnob })
            {
                img.rectTransform.anchorMin = img.rectTransform.anchorMax = Vector2.zero;
                img.enabled = false;
            }
        }

        void Update()
        {
            Rect sa = Screen.safeArea;
            if (sa != lastSafe && Screen.width > 0 && Screen.height > 0)
            {
                lastSafe = sa;
                safeArea.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
                safeArea.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
                safeArea.offsetMin = safeArea.offsetMax = Vector2.zero;
            }

            if (toastTimer > 0f)
            {
                toastTimer -= Time.deltaTime;
                var c = toastText.color;
                c.a = Mathf.Clamp01(toastTimer / 0.4f);
                toastText.color = c;
            }

            if (flashAlpha > 0f)
            {
                flashAlpha = Mathf.MoveTowards(flashAlpha, 0f, Time.deltaTime * 2.5f);
                flash.color = new Color(flashColor.r, flashColor.g, flashColor.b, flashAlpha);
            }
        }

        // ------------------------------------------------------------ API
        public void SetLevel(int number) => levelText.text = "Niveau " + number;

        public void SetTimer(float seconds, bool warning)
        {
            timerText.text = Mathf.CeilToInt(Mathf.Max(0f, seconds)).ToString();
            timerText.color = warning ? new Color(1f, 0.35f, 0.3f) : Color.white;
            float pulse = warning ? 1f + Mathf.Abs(Mathf.Sin(Time.time * 6f)) * 0.15f : 1f;
            timerRect.localScale = Vector3.one * pulse;
        }

        public void SetObjectives(bool hasKey, bool hasTreasure)
        {
            keyIcon.color = WithAlpha(Palette.Key, hasKey ? 1f : 0.25f);
            treasureIcon.color = WithAlpha(Palette.Treasure, hasTreasure ? 1f : 0.25f);
        }

        public void Toast(string message)
        {
            toastText.text = message;
            toastText.color = Color.white;
            toastTimer = 2f;
        }

        public void Flash(Color color)
        {
            flashColor = color;
            flashAlpha = color.a;
        }

        /// <param name="starCount">-1 pour cacher les pièces.</param>
        public void ShowOverlay(string title, string subtitle, int starCount)
        {
            overlay.gameObject.SetActive(true);
            titleText.text = title;
            subtitleText.text = subtitle;
            for (int i = 0; i < 3; i++)
            {
                stars[i].gameObject.SetActive(starCount >= 0);
                stars[i].color = i < starCount ? Palette.Treasure : new Color(1f, 1f, 1f, 0.15f);
            }
        }

        public void HideOverlay() => overlay.gameObject.SetActive(false);

        public void SetJoystick(bool visible, Vector2 originPx, Vector2 knobPx, float radiusPx)
        {
            joyBase.enabled = joyKnob.enabled = visible;
            if (!visible) return;
            float k = canvas.scaleFactor > 0f ? canvas.scaleFactor : 1f;
            joyBase.rectTransform.anchoredPosition = originPx / k;
            joyBase.rectTransform.sizeDelta = Vector2.one * radiusPx * 2f / k;
            joyKnob.rectTransform.anchoredPosition = knobPx / k;
            joyKnob.rectTransform.sizeDelta = Vector2.one * radiusPx * 0.9f / k;
        }

        // ------------------------------------------------------------ Helpers
        static Color WithAlpha(Color c, float a) => new Color(c.r, c.g, c.b, a);

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        static Image MakeImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var rt = NewRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        Text MakeText(string name, Transform parent, int size, FontStyle style, Vector2 anchor, Vector2 pos, Vector2 box)
        {
            var rt = NewRect(name, parent);
            Place(rt, anchor, pos, box);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var outline = rt.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.6f);
            outline.effectDistance = new Vector2(3f, -3f);
            return t;
        }
    }
}
