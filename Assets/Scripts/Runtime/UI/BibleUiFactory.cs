using ChronoCoalition.Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace ChronoCoalition.Runtime
{
    public enum BibleButtonStyle
    {
        PrimaryGold,
        ObsidianGold,
        DangerGold,
        SubtleSlate
    }

    public static class BibleUiFactory
    {
        public static Color HexColor(string hex, float alpha = 1f)
        {
            float r;
            float g;
            float b;
            BiblePalette.HexToRgb(hex, out r, out g, out b);
            return new Color(r, g, b, alpha);
        }

        public static void EnsureEventSystem()
        {
            EventSystem es = EventSystem.current;
            if (es == null)
            {
                es = Object.FindFirstObjectByType<EventSystem>();
            }

            if (es == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                es = esGo.AddComponent<EventSystem>();
                esGo.AddComponent<InputSystemUIInputModule>();
                return;
            }

            if (es.GetComponent<InputSystemUIInputModule>() == null)
            {
                es.gameObject.AddComponent<InputSystemUIInputModule>();
            }
        }

        public static Canvas CreateCanvas(string name, int sortingOrder = 0)
        {
            EnsureEventSystem();

            GameObject go = new GameObject(name);
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform CreateSafeAreaRoot(Transform parent, float padding = 16f)
        {
            GameObject go = new GameObject("SafeAreaRoot");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            StretchFull(rt);

            SafeAreaFitter fitter = go.AddComponent<SafeAreaFitter>();
            fitter.MinPaddingPx = padding;
            fitter.Apply();
            return rt;
        }

        public static void StretchFull(RectTransform rt, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        public static Image CreatePanel(
            Transform parent,
            string name,
            BibleThemeAssets theme,
            Color fillColor,
            Color? borderColor = null,
            bool sliced = true)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();

            Image img = go.AddComponent<Image>();
            Sprite sprite = theme != null ? theme.PanelFrameSprite : null;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = (sliced && sprite.border != Vector4.zero) ? Image.Type.Sliced : Image.Type.Simple;
            }
            img.color = fillColor;

            if (borderColor.HasValue)
            {
                Outline outline = go.AddComponent<Outline>();
                outline.effectColor = borderColor.Value;
                outline.effectDistance = new Vector2(2f, -2f);
                outline.useGraphicAlpha = true;
            }

            return img;
        }

        public static TextMeshProUGUI CreateLabel(
            Transform parent,
            string name,
            string text,
            BibleThemeAssets theme,
            float fontSize = 24f,
            Color? color = null,
            TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft,
            bool useDisplayFont = false,
            FontStyles style = FontStyles.Normal)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();

            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            TMP_FontAsset font = null;
            if (theme != null)
            {
                font = useDisplayFont ? (theme.DisplayFont != null ? theme.DisplayFont : theme.BodyFont)
                                      : (theme.BodyFont != null ? theme.BodyFont : theme.DisplayFont);
            }
            if (font != null)
            {
                tmp.font = font;
            }

            tmp.text = text ?? string.Empty;
            tmp.fontSize = fontSize;
            tmp.color = color.HasValue ? color.Value : HexColor(BiblePalette.TextPrimaryHex);
            tmp.alignment = align;
            tmp.fontStyle = style;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.raycastTarget = false;
            return tmp;
        }

        public static Button CreateButton(
            Transform parent,
            string name,
            string text,
            BibleThemeAssets theme,
            Color bgColor,
            Color textColor,
            float fontSize = 26f,
            UnityAction onClick = null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();

            Image img = go.AddComponent<Image>();
            Sprite sprite = theme != null ? (theme.ButtonSprite != null ? theme.ButtonSprite : theme.PanelFrameSprite) : null;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            }
            img.color = bgColor;

            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(
                Mathf.Clamp01(bgColor.r + 0.16f),
                Mathf.Clamp01(bgColor.g + 0.16f),
                Mathf.Clamp01(bgColor.b + 0.16f),
                0.7f);
            outline.effectDistance = new Vector2(2f, -2f);

            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            cb.selectedColor = Color.white;
            cb.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.6f);
            cb.fadeDuration = 0.08f;
            btn.colors = cb;

            if (onClick != null)
            {
                btn.onClick.AddListener(onClick);
            }

            TextMeshProUGUI label = CreateLabel(
                go.transform,
                "Label",
                text,
                theme,
                fontSize,
                textColor,
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            StretchFull(label.rectTransform, 14f, 6f, 14f, 6f);
            label.enableAutoSizing = true;
            label.fontSizeMin = 14f;
            label.fontSizeMax = fontSize;
            return btn;
        }

        public static Button CreatePremiumButton(
            Transform parent,
            string name,
            string text,
            BibleThemeAssets theme,
            BibleButtonStyle style,
            float fontSize = 24f,
            UnityAction onClick = null,
            Sprite optionalGemSprite = null,
            Color? accentStripeColor = null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();

            Image img = go.AddComponent<Image>();
            Sprite sprite = null;
            Color tint = Color.white;
            Color textColor = HexColor("#F4F7FF");

            switch (style)
            {
                case BibleButtonStyle.PrimaryGold:
                    sprite = theme != null
                        ? (theme.ButtonPrimaryGoldSprite != null
                            ? theme.ButtonPrimaryGoldSprite
                            : (theme.ButtonObsidianGoldSprite != null ? theme.ButtonObsidianGoldSprite : theme.ButtonSprite))
                        : null;
                    tint = sprite != null && theme != null && sprite == theme.ButtonPrimaryGoldSprite
                        ? Color.white
                        : HexColor("#1B3F31");
                    textColor = HexColor("#FFF3CE");
                    break;
                case BibleButtonStyle.ObsidianGold:
                    sprite = theme != null
                        ? (theme.ButtonObsidianGoldSprite != null
                            ? theme.ButtonObsidianGoldSprite
                            : (theme.ButtonSprite != null ? theme.ButtonSprite : theme.PanelFrameSprite))
                        : null;
                    tint = sprite != null && theme != null && sprite == theme.ButtonObsidianGoldSprite
                        ? Color.white
                        : HexColor("#162351");
                    textColor = HexColor("#F4F7FF");
                    break;
                case BibleButtonStyle.DangerGold:
                    sprite = theme != null
                        ? (theme.ButtonObsidianGoldSprite != null
                            ? theme.ButtonObsidianGoldSprite
                            : (theme.ButtonSprite != null ? theme.ButtonSprite : theme.PanelFrameSprite))
                        : null;
                    tint = new Color(1.00f, 0.72f, 0.62f, 1f);
                    textColor = HexColor("#FFE8D6");
                    break;
                case BibleButtonStyle.SubtleSlate:
                    sprite = theme != null
                        ? (theme.BadgePillSprite != null
                            ? theme.BadgePillSprite
                            : (theme.ButtonObsidianGoldSprite != null ? theme.ButtonObsidianGoldSprite : theme.ButtonSprite))
                        : null;
                    tint = new Color(0.92f, 0.95f, 1.00f, 0.96f);
                    textColor = HexColor("#D8E1F5");
                    break;
            }

            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            }
            img.color = tint;

            if (accentStripeColor.HasValue)
            {
                GameObject stripeGo = new GameObject("AccentStripe");
                stripeGo.transform.SetParent(go.transform, false);
                RectTransform sRt = stripeGo.AddComponent<RectTransform>();
                sRt.anchorMin = new Vector2(0f, 0f);
                sRt.anchorMax = new Vector2(1f, 0f);
                sRt.pivot = new Vector2(0.5f, 0f);
                sRt.offsetMin = new Vector2(16f, 5f);
                sRt.offsetMax = new Vector2(-16f, 8f);
                Image sImg = stripeGo.AddComponent<Image>();
                sImg.color = accentStripeColor.Value;
                sImg.raycastTarget = false;
            }

            float leftPad = 14f;
            if (optionalGemSprite != null)
            {
                float iconSize = Mathf.Clamp(fontSize * 1.45f, 26f, 40f);
                GameObject iconGo = new GameObject("GemIcon");
                iconGo.transform.SetParent(go.transform, false);
                RectTransform iconRt = iconGo.AddComponent<RectTransform>();
                iconRt.anchorMin = new Vector2(0f, 0.5f);
                iconRt.anchorMax = new Vector2(0f, 0.5f);
                iconRt.pivot = new Vector2(0f, 0.5f);
                iconRt.anchoredPosition = new Vector2(14f, 0f);
                iconRt.sizeDelta = new Vector2(iconSize, iconSize);

                Image iconImg = iconGo.AddComponent<Image>();
                iconImg.sprite = optionalGemSprite;
                iconImg.preserveAspect = true;
                iconImg.color = Color.white;
                iconImg.raycastTarget = false;

                leftPad = 14f + iconSize + 8f;
            }

            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.10f, 1.08f, 1.04f, 1f);
            cb.pressedColor = new Color(0.82f, 0.82f, 0.86f, 1f);
            cb.selectedColor = Color.white;
            cb.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.6f);
            cb.fadeDuration = 0.08f;
            btn.colors = cb;

            if (onClick != null)
            {
                btn.onClick.AddListener(onClick);
            }

            TextMeshProUGUI label = CreateLabel(
                go.transform,
                "Label",
                text,
                theme,
                fontSize,
                textColor,
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            StretchFull(label.rectTransform, leftPad, 6f, 14f, 6f);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.enableAutoSizing = true;
            label.fontSizeMin = 12f;
            label.fontSizeMax = fontSize;

            Shadow shadow = label.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
            shadow.effectDistance = new Vector2(0f, -1.5f);

            return btn;
        }

        public static RectTransform CreateGemBadge(
            Transform parent,
            string name,
            RaceDefinition race,
            BibleThemeAssets theme,
            float size,
            bool grayscale = false)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(size, size);

            Sprite gemSprite = theme != null ? theme.GetGemSprite(race.GemShape) : null;
            Image img = go.AddComponent<Image>();
            img.preserveAspect = true;
            img.raycastTarget = false;

            if (gemSprite != null)
            {
                if (grayscale)
                {
                    Sprite graySprite = GetOrCreateGrayscaleSprite(gemSprite);
                    img.sprite = graySprite != null ? graySprite : gemSprite;
                    img.color = graySprite != null ? Color.white : ComputeGrayscaleTint(race.HexColor);
                }
                else
                {
                    img.sprite = gemSprite;
                    img.color = Color.white;
                }
            }
            else
            {
                Sprite circle = theme != null ? theme.CircleSprite : null;
                img.sprite = circle;
                img.color = grayscale ? ComputeGrayscaleTint(race.HexColor) : HexColor(race.HexColor);

                TextMeshProUGUI glyph = CreateLabel(
                    go.transform,
                    "ShapeGlyph",
                    GetGemShortTag(race.GemShape),
                    theme,
                    Mathf.Max(10f, size * 0.28f),
                    HexColor(BiblePalette.BgNightHex),
                    TextAlignmentOptions.Center,
                    true,
                    FontStyles.Bold);
                StretchFull(glyph.rectTransform);
            }

            return rt;
        }

        public static Slider CreateStyledSlider(
            Transform parent,
            string name,
            BibleThemeAssets theme,
            float min,
            float max,
            float initial,
            Color fillColor,
            UnityAction<float> onValueChanged)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rootRt = go.AddComponent<RectTransform>();
            rootRt.sizeDelta = new Vector2(0f, 34f);

            Slider slider = go.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.wholeNumbers = false;

            // Track background
            GameObject bgGo = new GameObject("Background");
            bgGo.transform.SetParent(go.transform, false);
            RectTransform bgRt = bgGo.AddComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0f, 0.30f);
            bgRt.anchorMax = new Vector2(1f, 0.70f);
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.color = HexColor(BiblePalette.BorderSlateHex, 0.9f);

            // Fill area
            GameObject fillArea = new GameObject("FillArea");
            fillArea.transform.SetParent(go.transform, false);
            RectTransform fillAreaRt = fillArea.AddComponent<RectTransform>();
            fillAreaRt.anchorMin = new Vector2(0f, 0.30f);
            fillAreaRt.anchorMax = new Vector2(1f, 0.70f);
            fillAreaRt.offsetMin = Vector2.zero;
            fillAreaRt.offsetMax = new Vector2(-10f, 0f);

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(fillArea.transform, false);
            RectTransform fillRt = fillGo.AddComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            Image fillImg = fillGo.AddComponent<Image>();
            fillImg.color = fillColor;

            // Handle slide area
            GameObject handleArea = new GameObject("HandleSlideArea");
            handleArea.transform.SetParent(go.transform, false);
            RectTransform handleAreaRt = handleArea.AddComponent<RectTransform>();
            StretchFull(handleAreaRt, 12f, 0f, 12f, 0f);

            GameObject handleGo = new GameObject("Handle");
            handleGo.transform.SetParent(handleArea.transform, false);
            RectTransform handleRt = handleGo.AddComponent<RectTransform>();
            handleRt.anchorMin = new Vector2(0.5f, 0.5f);
            handleRt.anchorMax = new Vector2(0.5f, 0.5f);
            handleRt.pivot = new Vector2(0.5f, 0.5f);
            handleRt.sizeDelta = new Vector2(28f, 28f);
            Image handleImg = handleGo.AddComponent<Image>();
            handleImg.sprite = theme != null ? theme.CircleSprite : null;
            handleImg.preserveAspect = true;
            handleImg.color = HexColor(BiblePalette.TextPrimaryHex);

            slider.fillRect = fillRt;
            slider.handleRect = handleRt;
            slider.targetGraphic = handleImg;
            slider.direction = Slider.Direction.LeftToRight;
            slider.SetValueWithoutNotify(Mathf.Clamp(initial, min, max));

            if (onValueChanged != null)
            {
                slider.onValueChanged.AddListener(onValueChanged);
            }

            return slider;
        }

        public static Toggle CreateStyledToggle(
            Transform parent,
            string name,
            string labelText,
            BibleThemeAssets theme,
            bool initial,
            UnityAction<bool> onValueChanged)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0f, 38f);

            Toggle toggle = go.AddComponent<Toggle>();

            GameObject boxGo = new GameObject("Checkbox");
            boxGo.transform.SetParent(go.transform, false);
            RectTransform boxRt = boxGo.AddComponent<RectTransform>();
            boxRt.anchorMin = new Vector2(0f, 0.5f);
            boxRt.anchorMax = new Vector2(0f, 0.5f);
            boxRt.pivot = new Vector2(0f, 0.5f);
            boxRt.anchoredPosition = Vector2.zero;
            boxRt.sizeDelta = new Vector2(30f, 30f);
            Image boxImg = boxGo.AddComponent<Image>();
            boxImg.color = HexColor(BiblePalette.PanelNavyHex);
            Outline boxOutline = boxGo.AddComponent<Outline>();
            boxOutline.effectColor = HexColor(BiblePalette.BorderSlateHex);
            boxOutline.effectDistance = new Vector2(2f, -2f);

            GameObject checkGo = new GameObject("Checkmark");
            checkGo.transform.SetParent(boxGo.transform, false);
            RectTransform checkRt = checkGo.AddComponent<RectTransform>();
            StretchFull(checkRt, 5f, 5f, 5f, 5f);
            Image checkImg = checkGo.AddComponent<Image>();
            checkImg.color = HexColor(BiblePalette.ActionLimeHex);

            TextMeshProUGUI label = CreateLabel(
                go.transform,
                "Label",
                labelText,
                theme,
                20f,
                HexColor(BiblePalette.TextPrimaryHex),
                TextAlignmentOptions.MidlineLeft,
                false,
                FontStyles.Normal);
            StretchFull(label.rectTransform, 44f, 0f, 0f, 0f);

            toggle.targetGraphic = boxImg;
            toggle.graphic = checkImg;
            toggle.SetIsOnWithoutNotify(initial);

            if (onValueChanged != null)
            {
                toggle.onValueChanged.AddListener(onValueChanged);
            }

            return toggle;
        }

        public static string GetGemShortTag(GemShape shape)
        {
            switch (shape)
            {
                case GemShape.Hexagon:
                    return "HEX";
                case GemShape.Triangle:
                    return "TRI";
                case GemShape.Teardrop:
                    return "GOT";
                case GemShape.Square:
                    return "QUA";
                case GemShape.Oval:
                    return "OVA";
                case GemShape.Diamond:
                    return "LOS";
                default:
                    return "GEM";
            }
        }

        public static void ApplyButtonActiveState(Button button, bool active, Color activeBg, Color inactiveBg, Color activeText, Color inactiveText)
        {
            if (button == null)
            {
                return;
            }

            Image img = button.GetComponent<Image>();
            if (img != null)
            {
                img.color = active ? activeBg : inactiveBg;
            }

            TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.color = active ? activeText : inactiveText;
            }
        }

        public static void ApplyPremiumButtonActiveState(Button button, bool active, BibleThemeAssets theme, Color? activeAccentColor = null)
        {
            if (button == null)
            {
                return;
            }

            Image img = button.GetComponent<Image>();
            if (img != null)
            {
                if (theme != null)
                {
                    Sprite targetSprite = active
                        ? (theme.ButtonObsidianGoldSprite != null ? theme.ButtonObsidianGoldSprite : theme.ButtonSprite)
                        : (theme.BadgePillSprite != null ? theme.BadgePillSprite : theme.ButtonObsidianGoldSprite);
                    if (targetSprite != null)
                    {
                        img.sprite = targetSprite;
                        img.type = targetSprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
                    }
                }
                img.color = active ? Color.white : new Color(0.76f, 0.80f, 0.90f, 0.88f);
            }

            Transform stripe = button.transform.Find("AccentStripe");
            if (stripe != null)
            {
                Image sImg = stripe.GetComponent<Image>();
                if (sImg != null)
                {
                    sImg.enabled = active;
                    if (active && activeAccentColor.HasValue)
                    {
                        sImg.color = activeAccentColor.Value;
                    }
                }
            }

            Outline outline = button.GetComponent<Outline>();
            if (outline != null)
            {
                outline.effectColor = active
                    ? (activeAccentColor.HasValue ? activeAccentColor.Value : HexColor("#FFC94D"))
                    : HexColor(BiblePalette.BorderSlateHex, 0.65f);
                outline.effectDistance = active ? new Vector2(2f, -2f) : new Vector2(1f, -1f);
            }

            TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.color = active ? HexColor("#FFF3CE") : HexColor("#9FB0D6");
            }
        }

        private static readonly System.Collections.Generic.Dictionary<Sprite, Sprite> GrayscaleSpriteCache =
            new System.Collections.Generic.Dictionary<Sprite, Sprite>();

        private static Sprite GetOrCreateGrayscaleSprite(Sprite source)
        {
            if (source == null || source.texture == null)
            {
                return null;
            }

            Sprite cached;
            if (GrayscaleSpriteCache.TryGetValue(source, out cached) && cached != null)
            {
                return cached;
            }

            Texture2D srcTex = source.texture;
            if (!srcTex.isReadable)
            {
                return null;
            }

            int w = srcTex.width;
            int h = srcTex.height;
            Color32[] pixels = srcTex.GetPixels32();
            Color32[] gray = new Color32[pixels.Length];
            for (int i = 0; i < pixels.Length; i++)
            {
                Color32 p = pixels[i];
                byte lum = (byte)Mathf.Clamp(Mathf.RoundToInt(0.299f * p.r + 0.587f * p.g + 0.114f * p.b), 0, 255);
                gray[i] = new Color32(lum, lum, lum, p.a);
            }

            Texture2D grayTex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            grayTex.wrapMode = srcTex.wrapMode;
            grayTex.filterMode = srcTex.filterMode;
            grayTex.SetPixels32(gray);
            grayTex.Apply(false, true);

            Sprite graySprite = Sprite.Create(grayTex, source.rect, new Vector2(0.5f, 0.5f), source.pixelsPerUnit);
            GrayscaleSpriteCache[source] = graySprite;
            return graySprite;
        }

        private static Color ComputeGrayscaleTint(string hex)
        {
            float r;
            float g;
            float b;
            BiblePalette.HexToRgb(hex, out r, out g, out b);
            float lum = Mathf.Clamp(0.299f * r + 0.587f * g + 0.114f * b, 0.35f, 0.85f);
            return new Color(lum, lum, lum, 1f);
        }
    }
}
