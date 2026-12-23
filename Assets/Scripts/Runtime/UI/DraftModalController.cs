using System.Collections.Generic;
using ChronoCoalition.Core;
using ChronoCoalition.Core.Combat;
using ChronoCoalition.Runtime.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoCoalition.Runtime
{
    public class DraftModalController : MonoBehaviour
    {
        private BibleThemeAssets _theme;
        private Era1RunManager _runManager;
        private Transform _safeRoot;

        private GameObject _root;
        private TextMeshProUGUI _subtitleLabel;
        private RectTransform _cardsContainer;
        private bool _built;

        private readonly List<GameObject> _activeCards = new List<GameObject>(3);

        public bool IsOpen { get; private set; }

        public void Initialize(Transform safeRoot, BibleThemeAssets theme, Era1RunManager runManager)
        {
            _safeRoot = safeRoot;
            _theme = theme != null ? theme : BibleThemeAssets.Load();
            _runManager = runManager;

            if (!_built && _safeRoot != null)
            {
                BuildShell(_safeRoot);
            }
        }

        public void SetRunManager(Era1RunManager runManager)
        {
            _runManager = runManager;
        }

        public void ShowOffer(DraftPowerDefinition[] offer, int draftIndex)
        {
            if (!_built && _safeRoot != null)
            {
                BuildShell(_safeRoot);
            }

            if (_root == null || offer == null || offer.Length == 0)
            {
                Hide();
                return;
            }

            if (_subtitleLabel != null)
            {
                _subtitleLabel.text = "Torre Geradora destruída  ·  Draft #" + Mathf.Max(1, draftIndex) + "  ·  Escolha 1 de " + offer.Length;
            }

            RebuildCards(offer);
            _root.transform.SetAsLastSibling();
            _root.SetActive(true);
            IsOpen = true;
        }

        public void Hide()
        {
            IsOpen = false;
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }

        private void BuildShell(Transform safeRoot)
        {
            _built = true;

            Image dim = BibleUiFactory.CreatePanel(
                safeRoot,
                "DraftModalBackdrop",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.84f),
                null,
                false);
            _root = dim.gameObject;
            // Bleed past SafeAreaFitter min padding so backdrop covers 100% of screen edges cleanly.
            BibleUiFactory.StretchFull(dim.rectTransform, -40f, -40f, -40f, -40f);
            dim.raycastTarget = true;

            // Header panel (obsidian + gold frame)
            Image headerPlate = BibleUiFactory.CreatePanel(
                dim.transform,
                "DraftHeaderPlate",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.94f),
                BibleUiFactory.HexColor(BiblePalette.GoldRewardHex, 0.90f));
            RectTransform hRt = headerPlate.rectTransform;
            hRt.anchorMin = new Vector2(0.5f, 0.5f);
            hRt.anchorMax = new Vector2(0.5f, 0.5f);
            hRt.pivot = new Vector2(0.5f, 0.5f);
            hRt.anchoredPosition = new Vector2(0f, 312f);
            hRt.sizeDelta = new Vector2(860f, 106f);

            TextMeshProUGUI title = BibleUiFactory.CreateLabel(
                hRt,
                "DraftTitle",
                "ESCOLHA UM PODER DA COALIZÃO",
                _theme,
                34f,
                BibleUiFactory.HexColor(BiblePalette.GoldRewardHex),
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            title.enableAutoSizing = true;
            title.fontSizeMin = 22f;
            title.fontSizeMax = 34f;
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.rectTransform.anchorMin = new Vector2(0f, 1f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.offsetMin = new Vector2(24f, -62f);
            title.rectTransform.offsetMax = new Vector2(-24f, -14f);

            _subtitleLabel = BibleUiFactory.CreateLabel(
                hRt,
                "DraftSubtitle",
                "Torre Geradora destruída  ·  Draft #1  ·  Escolha 1 de 3",
                _theme,
                19f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.Center,
                false,
                FontStyles.Normal);
            _subtitleLabel.enableAutoSizing = true;
            _subtitleLabel.fontSizeMin = 13f;
            _subtitleLabel.fontSizeMax = 19f;
            _subtitleLabel.textWrappingMode = TextWrappingModes.NoWrap;
            _subtitleLabel.rectTransform.anchorMin = new Vector2(0f, 0f);
            _subtitleLabel.rectTransform.anchorMax = new Vector2(1f, 0f);
            _subtitleLabel.rectTransform.offsetMin = new Vector2(24f, 14f);
            _subtitleLabel.rectTransform.offsetMax = new Vector2(-24f, 48f);

            // Cards row container
            GameObject cardsGo = new GameObject("DraftCardsRow");
            cardsGo.transform.SetParent(dim.transform, false);
            _cardsContainer = cardsGo.AddComponent<RectTransform>();
            _cardsContainer.anchorMin = new Vector2(0.5f, 0.5f);
            _cardsContainer.anchorMax = new Vector2(0.5f, 0.5f);
            _cardsContainer.pivot = new Vector2(0.5f, 0.5f);
            _cardsContainer.anchoredPosition = new Vector2(0f, -6f);
            _cardsContainer.sizeDelta = new Vector2(1240f, 500f);

            HorizontalLayoutGroup hlg = cardsGo.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 32f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            // Footer note — strictly free local draft power, zero cost
            Image footerPill = BibleUiFactory.CreatePanel(
                dim.transform,
                "DraftFooterPill",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.88f),
                BibleUiFactory.HexColor(BiblePalette.AnunakiHex, 0.55f));
            RectTransform fRt = footerPill.rectTransform;
            fRt.anchorMin = new Vector2(0.5f, 0.5f);
            fRt.anchorMax = new Vector2(0.5f, 0.5f);
            fRt.pivot = new Vector2(0.5f, 0.5f);
            fRt.anchoredPosition = new Vector2(0f, -304f);
            fRt.sizeDelta = new Vector2(580f, 46f);

            TextMeshProUGUI footer = BibleUiFactory.CreateLabel(
                fRt,
                "DraftFooterText",
                "Sem custo  ·  Efeito ativo durante esta ofensiva",
                _theme,
                17f,
                BibleUiFactory.HexColor("#CBD7EE"),
                TextAlignmentOptions.Center,
                false,
                FontStyles.Normal);
            footer.enableAutoSizing = true;
            footer.fontSizeMin = 12f;
            footer.fontSizeMax = 17f;
            footer.textWrappingMode = TextWrappingModes.NoWrap;
            BibleUiFactory.StretchFull(footer.rectTransform, 18f, 4f, 18f, 4f);

            _root.SetActive(false);
            IsOpen = false;
        }

        private void RebuildCards(DraftPowerDefinition[] offer)
        {
            for (int i = 0; i < _activeCards.Count; i++)
            {
                if (_activeCards[i] != null)
                {
                    Destroy(_activeCards[i]);
                }
            }
            _activeCards.Clear();

            for (int i = 0; i < offer.Length; i++)
            {
                GameObject card = BuildSingleCard(_cardsContainer, offer[i], i);
                _activeCards.Add(card);
            }
        }

        private GameObject BuildSingleCard(Transform parent, DraftPowerDefinition power, int slotIndex)
        {
            Color accentColor = BibleUiFactory.HexColor(
                string.IsNullOrEmpty(power.AccentHex) ? BiblePalette.GoldRewardHex : power.AccentHex);

            RaceDefinition race;
            string raceDisplay = BiblePalette.TryFindRace(power.RaceId, out race)
                ? race.DisplayName
                : (string.IsNullOrEmpty(power.RaceId) ? "COALIZÃO" : power.RaceId.ToUpperInvariant());

            // Outer colored race border frame (nested frame ensures crisp race border at 720p & 1080p)
            Image outerFrame = BibleUiFactory.CreatePanel(
                parent,
                "DraftCard_" + (slotIndex + 1),
                _theme,
                accentColor,
                null,
                true);
            RectTransform outerRt = outerFrame.rectTransform;
            outerRt.sizeDelta = new Vector2(364f, 488f);

            // Inner obsidian card body
            Image innerBody = BibleUiFactory.CreatePanel(
                outerRt,
                "InnerBody",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.97f),
                null,
                true);
            BibleUiFactory.StretchFull(innerBody.rectTransform, 4f, 4f, 4f, 4f);

            // Subtle top accent wash
            GameObject topGlowGo = new GameObject("TopAccentWash");
            topGlowGo.transform.SetParent(innerBody.transform, false);
            RectTransform tgRt = topGlowGo.AddComponent<RectTransform>();
            tgRt.anchorMin = new Vector2(0f, 1f);
            tgRt.anchorMax = new Vector2(1f, 1f);
            tgRt.pivot = new Vector2(0.5f, 1f);
            tgRt.offsetMin = new Vector2(8f, -158f);
            tgRt.offsetMax = new Vector2(-8f, -8f);
            Image tgImg = topGlowGo.AddComponent<Image>();
            tgImg.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.22f);
            tgImg.raycastTarget = false;

            VerticalLayoutGroup vlg = innerBody.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 18, 18);
            vlg.spacing = 8f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Gem medallion container (centered 86x86 glow ring + 68x68 official gem sprite)
            GameObject gemHolder = new GameObject("GemHolder");
            gemHolder.transform.SetParent(innerBody.transform, false);
            LayoutElement gemHolderLe = gemHolder.AddComponent<LayoutElement>();
            gemHolderLe.minHeight = 92f;
            gemHolderLe.preferredHeight = 92f;
            gemHolderLe.flexibleHeight = 0f;

            Sprite circle = _theme != null ? _theme.CircleSprite : null;
            GameObject glowGo = new GameObject("GemGlowRing");
            glowGo.transform.SetParent(gemHolder.transform, false);
            RectTransform glowRt = glowGo.AddComponent<RectTransform>();
            glowRt.anchorMin = new Vector2(0.5f, 0.5f);
            glowRt.anchorMax = new Vector2(0.5f, 0.5f);
            glowRt.sizeDelta = new Vector2(88f, 88f);
            Image glowImg = glowGo.AddComponent<Image>();
            glowImg.sprite = circle;
            glowImg.preserveAspect = true;
            glowImg.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.28f);
            glowImg.raycastTarget = false;

            GameObject plateGo = new GameObject("GemBackplate");
            plateGo.transform.SetParent(gemHolder.transform, false);
            RectTransform plateRt = plateGo.AddComponent<RectTransform>();
            plateRt.anchorMin = new Vector2(0.5f, 0.5f);
            plateRt.anchorMax = new Vector2(0.5f, 0.5f);
            plateRt.sizeDelta = new Vector2(76f, 76f);
            Image plateImg = plateGo.AddComponent<Image>();
            plateImg.sprite = circle;
            plateImg.preserveAspect = true;
            plateImg.color = BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.92f);
            plateImg.raycastTarget = false;

            Sprite gemSprite = _theme != null ? _theme.GetGemSprite(power.GemShape) : null;
            GameObject gemGo = new GameObject("GemSprite");
            gemGo.transform.SetParent(gemHolder.transform, false);
            RectTransform gemRt = gemGo.AddComponent<RectTransform>();
            gemRt.anchorMin = new Vector2(0.5f, 0.5f);
            gemRt.anchorMax = new Vector2(0.5f, 0.5f);
            gemRt.sizeDelta = new Vector2(68f, 68f);
            Image gemImg = gemGo.AddComponent<Image>();
            gemImg.preserveAspect = true;
            gemImg.raycastTarget = false;
            if (gemSprite != null)
            {
                gemImg.sprite = gemSprite;
                gemImg.color = Color.white;
            }
            else
            {
                gemImg.sprite = circle;
                gemImg.color = accentColor;
                TextMeshProUGUI tag = BibleUiFactory.CreateLabel(
                    gemGo.transform,
                    "GemFallbackTag",
                    BibleUiFactory.GetGemShortTag(power.GemShape),
                    _theme,
                    16f,
                    BibleUiFactory.HexColor(BiblePalette.BgNightHex),
                    TextAlignmentOptions.Center,
                    true,
                    FontStyles.Bold);
                BibleUiFactory.StretchFull(tag.rectTransform);
            }

            // Race name label
            TextMeshProUGUI raceLbl = BibleUiFactory.CreateLabel(
                innerBody.transform,
                "RaceLabel",
                raceDisplay,
                _theme,
                17f,
                Color.Lerp(accentColor, Color.white, 0.22f),
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            LayoutElement raceLe = raceLbl.gameObject.AddComponent<LayoutElement>();
            raceLe.minHeight = 24f;
            raceLe.preferredHeight = 24f;
            raceLe.flexibleHeight = 0f;

            // Power title
            TextMeshProUGUI titleLbl = BibleUiFactory.CreateLabel(
                innerBody.transform,
                "PowerTitle",
                power.Title,
                _theme,
                26f,
                BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex),
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            titleLbl.enableAutoSizing = true;
            titleLbl.fontSizeMin = 18f;
            titleLbl.fontSizeMax = 26f;
            titleLbl.textWrappingMode = TextWrappingModes.NoWrap;
            LayoutElement titleLe = titleLbl.gameObject.AddComponent<LayoutElement>();
            titleLe.minHeight = 38f;
            titleLe.preferredHeight = 38f;
            titleLe.flexibleHeight = 0f;

            // StatTag badge (gold/obsidian)
            Image statBadge = BibleUiFactory.CreatePanel(
                innerBody.transform,
                "StatBadge",
                _theme,
                BibleUiFactory.HexColor("#131A38", 0.98f),
                BibleUiFactory.HexColor(BiblePalette.GoldRewardHex, 0.95f));
            Sprite pillSprite = _theme != null && _theme.BadgePillSprite != null ? _theme.BadgePillSprite : _theme != null ? _theme.PanelFrameSprite : null;
            if (pillSprite != null)
            {
                statBadge.sprite = pillSprite;
                statBadge.type = pillSprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            }
            LayoutElement statLe = statBadge.gameObject.AddComponent<LayoutElement>();
            statLe.minHeight = 42f;
            statLe.preferredHeight = 42f;
            statLe.flexibleHeight = 0f;

            TextMeshProUGUI statLbl = BibleUiFactory.CreateLabel(
                statBadge.transform,
                "StatText",
                power.StatTag,
                _theme,
                20f,
                BibleUiFactory.HexColor(BiblePalette.GoldRewardHex),
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            statLbl.enableAutoSizing = true;
            statLbl.fontSizeMin = 14f;
            statLbl.fontSizeMax = 20f;
            statLbl.textWrappingMode = TextWrappingModes.NoWrap;
            BibleUiFactory.StretchFull(statLbl.rectTransform, 10f, 3f, 10f, 3f);

            // Description PT-BR inside subtle obsidian inset panel for sharper contrast
            Image descInset = BibleUiFactory.CreatePanel(
                innerBody.transform,
                "DescInset",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.68f),
                new Color(accentColor.r, accentColor.g, accentColor.b, 0.35f),
                true);
            LayoutElement descLe = descInset.gameObject.AddComponent<LayoutElement>();
            descLe.minHeight = 104f;
            descLe.preferredHeight = 110f;
            descLe.flexibleHeight = 1f;

            TextMeshProUGUI descLbl = BibleUiFactory.CreateLabel(
                descInset.transform,
                "Description",
                power.Description,
                _theme,
                21f,
                BibleUiFactory.HexColor("#F4F7FF", 0.98f),
                TextAlignmentOptions.Center,
                false,
                FontStyles.Normal);
            descLbl.enableAutoSizing = true;
            descLbl.fontSizeMin = 15f;
            descLbl.fontSizeMax = 21f;
            BibleUiFactory.StretchFull(descLbl.rectTransform, 14f, 8f, 14f, 8f);

            // Stack indicator (only factual level in current run)
            int currentStacks = (_runManager != null && _runManager.Draft != null)
                ? _runManager.Draft.GetStackCount(power.Id)
                : 0;
            int maxStacks = Mathf.Max(1, power.MaxStacks);
            string stackLabel = currentStacks > 0
                ? ("NÍVEL " + (currentStacks + 1) + " / " + maxStacks + "  (já ativo)")
                : ("NÍVEL 1 / " + maxStacks);
            TextMeshProUGUI stackLbl = BibleUiFactory.CreateLabel(
                innerBody.transform,
                "StackLabel",
                stackLabel,
                _theme,
                15f,
                BibleUiFactory.HexColor("#C9D8F0"),
                TextAlignmentOptions.Center,
                false,
                FontStyles.Bold);
            LayoutElement stackLe = stackLbl.gameObject.AddComponent<LayoutElement>();
            stackLe.minHeight = 22f;
            stackLe.preferredHeight = 22f;
            stackLe.flexibleHeight = 0f;

            // Pick CTA button
            int capturedSlot = slotIndex;
            Button pickBtn = BibleUiFactory.CreatePremiumButton(
                innerBody.transform,
                "BtnPick_" + (slotIndex + 1),
                "ESCOLHER [" + (slotIndex + 1) + "]",
                _theme,
                BibleButtonStyle.PrimaryGold,
                22f,
                () => HandlePickClicked(capturedSlot),
                null,
                accentColor);
            LayoutElement btnLe = pickBtn.gameObject.AddComponent<LayoutElement>();
            btnLe.minHeight = 58f;
            btnLe.preferredHeight = 58f;
            btnLe.flexibleHeight = 0f;

            return outerFrame.gameObject;
        }

        private void HandlePickClicked(int slotIndex)
        {
            if (!IsOpen)
            {
                return;
            }

            if (_runManager != null)
            {
                _runManager.SelectDraftOption(slotIndex);
                if (!_runManager.IsDraftOpen)
                {
                    Hide();
                }
            }
            else
            {
                Hide();
            }
        }
    }
}
