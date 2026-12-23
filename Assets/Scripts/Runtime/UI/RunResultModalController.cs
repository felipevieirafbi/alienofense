using System.Collections.Generic;
using ChronoCoalition.Core;
using ChronoCoalition.Core.Combat;
using ChronoCoalition.Runtime.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoCoalition.Runtime
{
    public class RunResultModalController : MonoBehaviour
    {
        private BibleThemeAssets _theme;
        private Era1RunManager _runManager;
        private Transform _safeRoot;

        private GameObject _root;
        private Image _outerFrame;
        private Image _progressFill;
        private TextMeshProUGUI _headerTitle;
        private TextMeshProUGUI _headerSubtitle;
        private TextMeshProUGUI _progressCaption;

        private TextMeshProUGUI _durationValue;
        private TextMeshProUGUI _towersValue;
        private TextMeshProUGUI _enemiesValue;
        private TextMeshProUGUI _anchorValue;

        private Transform _cardsUsedRow;
        private TextMeshProUGUI _emptyCardsLabel;
        private TextMeshProUGUI _retryButtonLabel;
        private readonly List<GameObject> _usedCardBadges = new List<GameObject>(6);

        private bool _built;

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

        public void ShowResult(RunOutcome outcome, Era1RunManager run)
        {
            if (!_built && _safeRoot != null)
            {
                BuildShell(_safeRoot);
            }

            if (_root == null)
            {
                return;
            }

            if (run != null)
            {
                _runManager = run;
            }

            bool isVictory = outcome == RunOutcome.Victory;
            Color accentColor = isVictory
                ? BibleUiFactory.HexColor(BiblePalette.GoldRewardHex)
                : BibleUiFactory.HexColor(BiblePalette.DangerOrangeHex);

            if (_outerFrame != null)
            {
                _outerFrame.color = accentColor;
            }

            if (_headerTitle != null)
            {
                switch (outcome)
                {
                    case RunOutcome.Victory:
                        _headerTitle.text = "VITÓRIA DA COALIZÃO";
                        _headerTitle.color = BibleUiFactory.HexColor(BiblePalette.GoldRewardHex);
                        break;
                    case RunOutcome.DefeatHero:
                        _headerTitle.text = "OFENSIVA RECHAÇADA";
                        _headerTitle.color = BibleUiFactory.HexColor(BiblePalette.DangerOrangeHex);
                        break;
                    case RunOutcome.DefeatAnchor:
                        _headerTitle.text = "ÂNCORA ROMPIDA";
                        _headerTitle.color = BibleUiFactory.HexColor(BiblePalette.DangerOrangeHex);
                        break;
                    default:
                        _headerTitle.text = "OFENSIVA ENCERRADA";
                        _headerTitle.color = BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex);
                        break;
                }
            }

            if (_headerSubtitle != null)
            {
                switch (outcome)
                {
                    case RunOutcome.Victory:
                        _headerSubtitle.text = "Todas as 3 Grandes Fogueiras foram contidas na Era 1!";
                        break;
                    case RunOutcome.DefeatHero:
                        _headerSubtitle.text = "O herói ficou sem energia temporal — recue e tente novamente.";
                        break;
                    case RunOutcome.DefeatAnchor:
                        _headerSubtitle.text = "A linha humana rompeu até a Âncora Temporal.";
                        break;
                    default:
                        _headerSubtitle.text = "Retorno registrado à Base da Coalizão.";
                        break;
                }
            }

            float elapsedSeconds = run != null ? run.ElapsedRunSeconds : 0f;
            int towersDestroyed = (run != null && run.TugOfWar != null) ? run.TugOfWar.TowersDestroyed : 0;
            int totalTowers = (run != null && run.TugOfWar != null) ? run.TugOfWar.TotalTowers : 3;
            float progress01 = (run != null && run.TugOfWar != null) ? Mathf.Clamp01(run.TugOfWar.Progress01) : (isVictory ? 1f : 0f);
            int enemiesKilled = run != null ? run.EnemiesKilled : 0;
            float anchorPct01 = (run != null && run.Anchor != null) ? Mathf.Clamp01(run.Anchor.HpPercent) : 0f;
            int anchorPct = Mathf.RoundToInt(anchorPct01 * 100f);

            if (_progressCaption != null)
            {
                _progressCaption.text = "FRONTEIRA: " + Mathf.RoundToInt(progress01 * 100f) + "% AVANÇO  ·  " + towersDestroyed + "/" + totalTowers + " TORRES";
            }
            if (_progressFill != null)
            {
                float p = Mathf.Clamp01(progress01);
                _progressFill.enabled = p > 0.005f;
                _progressFill.rectTransform.anchorMax = new Vector2(p, 1f);
                _progressFill.color = isVictory
                    ? BibleUiFactory.HexColor(BiblePalette.ActionLimeHex)
                    : BibleUiFactory.HexColor(BiblePalette.GreyHex);
            }

            if (_durationValue != null)
            {
                _durationValue.text = FormatDuration(elapsedSeconds);
            }
            if (_towersValue != null)
            {
                _towersValue.text = towersDestroyed + " / " + totalTowers;
                _towersValue.color = towersDestroyed >= totalTowers
                    ? BibleUiFactory.HexColor(BiblePalette.ActionLimeHex)
                    : BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex);
            }
            if (_enemiesValue != null)
            {
                _enemiesValue.text = enemiesKilled.ToString();
            }
            if (_anchorValue != null)
            {
                _anchorValue.text = anchorPct + "%";
                _anchorValue.color = anchorPct >= 50
                    ? BibleUiFactory.HexColor(BiblePalette.ActionLimeHex)
                    : (anchorPct >= 25
                        ? BibleUiFactory.HexColor(BiblePalette.GoldRewardHex)
                        : BibleUiFactory.HexColor(BiblePalette.DangerOrangeHex));
            }

            if (_retryButtonLabel != null)
            {
                _retryButtonLabel.text = isVictory ? "NOVA OFENSIVA" : "TENTAR NOVAMENTE";
            }

            RebuildCardsUsed(run != null && run.Draft != null ? run.Draft.PickedPowerIds : null);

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
                "RunResultModalBackdrop",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.86f),
                null,
                false);
            _root = dim.gameObject;
            BibleUiFactory.StretchFull(dim.rectTransform, -40f, -40f, -40f, -40f);
            dim.raycastTarget = true;

            // Nested accent frame
            _outerFrame = BibleUiFactory.CreatePanel(
                dim.transform,
                "RunResultCardFrame",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.GoldRewardHex),
                null,
                true);
            RectTransform frameRt = _outerFrame.rectTransform;
            frameRt.anchorMin = new Vector2(0.5f, 0.5f);
            frameRt.anchorMax = new Vector2(0.5f, 0.5f);
            frameRt.pivot = new Vector2(0.5f, 0.5f);
            frameRt.sizeDelta = new Vector2(1000f, 696f);

            Image cardBody = BibleUiFactory.CreatePanel(
                frameRt,
                "RunResultCardBody",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.97f),
                null,
                true);
            BibleUiFactory.StretchFull(cardBody.rectTransform, 4f, 4f, 4f, 4f);

            VerticalLayoutGroup vlg = cardBody.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(40, 40, 32, 32);
            vlg.spacing = 18f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Header row with Grey hexagonal gem + Title + Subtitle
            GameObject headerRow = new GameObject("HeaderRow");
            headerRow.transform.SetParent(cardBody.transform, false);
            LayoutElement headerLe = headerRow.AddComponent<LayoutElement>();
            headerLe.minHeight = 96f;
            headerLe.preferredHeight = 96f;
            headerLe.flexibleHeight = 0f;

            Sprite greyGem = _theme != null ? _theme.GetGemSprite(GemShape.Hexagon) : null;
            GameObject gemGo = new GameObject("HeaderGem");
            gemGo.transform.SetParent(headerRow.transform, false);
            RectTransform gemRt = gemGo.AddComponent<RectTransform>();
            gemRt.anchorMin = new Vector2(0f, 0.5f);
            gemRt.anchorMax = new Vector2(0f, 0.5f);
            gemRt.pivot = new Vector2(0f, 0.5f);
            gemRt.anchoredPosition = new Vector2(4f, 0f);
            gemRt.sizeDelta = new Vector2(68f, 68f);
            Image gemImg = gemGo.AddComponent<Image>();
            gemImg.preserveAspect = true;
            gemImg.raycastTarget = false;
            gemImg.sprite = greyGem != null ? greyGem : (_theme != null ? _theme.CircleSprite : null);
            gemImg.color = greyGem != null ? Color.white : BibleUiFactory.HexColor(BiblePalette.GreyHex);

            _headerTitle = BibleUiFactory.CreateLabel(
                headerRow.transform,
                "ResultTitle",
                "VITÓRIA DA COALIZÃO",
                _theme,
                40f,
                BibleUiFactory.HexColor(BiblePalette.GoldRewardHex),
                TextAlignmentOptions.MidlineLeft,
                true,
                FontStyles.Bold);
            _headerTitle.enableAutoSizing = true;
            _headerTitle.fontSizeMin = 24f;
            _headerTitle.fontSizeMax = 40f;
            _headerTitle.textWrappingMode = TextWrappingModes.NoWrap;
            _headerTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            _headerTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            _headerTitle.rectTransform.offsetMin = new Vector2(92f, -52f);
            _headerTitle.rectTransform.offsetMax = new Vector2(0f, -2f);

            _headerSubtitle = BibleUiFactory.CreateLabel(
                headerRow.transform,
                "ResultSubtitle",
                string.Empty,
                _theme,
                20f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.MidlineLeft,
                false,
                FontStyles.Normal);
            _headerSubtitle.enableAutoSizing = true;
            _headerSubtitle.fontSizeMin = 14f;
            _headerSubtitle.fontSizeMax = 20f;
            _headerSubtitle.rectTransform.anchorMin = new Vector2(0f, 0f);
            _headerSubtitle.rectTransform.anchorMax = new Vector2(1f, 0f);
            _headerSubtitle.rectTransform.offsetMin = new Vector2(92f, 4f);
            _headerSubtitle.rectTransform.offsetMax = new Vector2(0f, 42f);

            // Frontier progress strip
            GameObject progGroup = new GameObject("FrontierProgressGroup");
            progGroup.transform.SetParent(cardBody.transform, false);
            LayoutElement progLe = progGroup.AddComponent<LayoutElement>();
            progLe.minHeight = 46f;
            progLe.preferredHeight = 46f;
            progLe.flexibleHeight = 0f;

            _progressCaption = BibleUiFactory.CreateLabel(
                progGroup.transform,
                "FrontierCaption",
                "FRONTEIRA: 0% AVANÇO  ·  0/3 TORRES",
                _theme,
                16f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.MidlineLeft,
                true,
                FontStyles.Bold);
            _progressCaption.rectTransform.anchorMin = new Vector2(0f, 1f);
            _progressCaption.rectTransform.anchorMax = new Vector2(1f, 1f);
            _progressCaption.rectTransform.offsetMin = new Vector2(2f, -24f);
            _progressCaption.rectTransform.offsetMax = new Vector2(-2f, 0f);

            Image track = BibleUiFactory.CreatePanel(
                progGroup.transform,
                "FrontierTrack",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.94f),
                BibleUiFactory.HexColor(BiblePalette.BorderSlateHex, 0.85f),
                false);
            RectTransform trRt = track.rectTransform;
            trRt.anchorMin = new Vector2(0f, 0f);
            trRt.anchorMax = new Vector2(1f, 0f);
            trRt.offsetMin = new Vector2(0f, 2f);
            trRt.offsetMax = new Vector2(0f, 18f);

            GameObject fillGo = new GameObject("FrontierFill");
            fillGo.transform.SetParent(trRt, false);
            RectTransform fillRt = fillGo.AddComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(0f, 1f);
            fillRt.offsetMin = new Vector2(2f, 2f);
            fillRt.offsetMax = new Vector2(-2f, -2f);
            _progressFill = fillGo.AddComponent<Image>();
            _progressFill.color = BibleUiFactory.HexColor(BiblePalette.ActionLimeHex);
            _progressFill.raycastTarget = false;

            // 4 Metric cards (2x2 grid)
            GameObject gridGo = new GameObject("MetricsGrid");
            gridGo.transform.SetParent(cardBody.transform, false);
            LayoutElement gridLe = gridGo.AddComponent<LayoutElement>();
            gridLe.minHeight = 196f;
            gridLe.preferredHeight = 196f;
            gridLe.flexibleHeight = 0f;

            GridLayoutGroup grid = gridGo.AddComponent<GridLayoutGroup>();
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.cellSize = new Vector2(442f, 88f);
            grid.spacing = new Vector2(18f, 18f);
            grid.childAlignment = TextAnchor.MiddleCenter;

            _durationValue = BuildMetricCard(gridGo.transform, "MetricDuration", "DURAÇÃO", "00:00", BibleUiFactory.HexColor(BiblePalette.GreyHex));
            _towersValue = BuildMetricCard(gridGo.transform, "MetricTowers", "TORRES CONTIDAS", "0 / 3", BibleUiFactory.HexColor(BiblePalette.GoldRewardHex));
            _enemiesValue = BuildMetricCard(gridGo.transform, "MetricEnemies", "INIMIGOS CONTIDOS", "0", BibleUiFactory.HexColor(BiblePalette.DangerOrangeHex));
            _anchorValue = BuildMetricCard(gridGo.transform, "MetricAnchor", "INTEGRIDADE DA ÂNCORA", "100%", BibleUiFactory.HexColor(BiblePalette.ArcturianoHex));

            // Used draft cards strip (no economy/currency/skins)
            Image cardsBox = BibleUiFactory.CreatePanel(
                cardBody.transform,
                "CardsUsedPanel",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.86f),
                BibleUiFactory.HexColor(BiblePalette.BorderSlateHex, 0.80f));
            LayoutElement cbLe = cardsBox.gameObject.AddComponent<LayoutElement>();
            cbLe.minHeight = 114f;
            cbLe.preferredHeight = 114f;
            cbLe.flexibleHeight = 0f;

            TextMeshProUGUI cardsHeader = BibleUiFactory.CreateLabel(
                cardsBox.transform,
                "CardsUsedHeader",
                "CARTAS UTILIZADAS",
                _theme,
                15f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.MidlineLeft,
                true,
                FontStyles.Bold);
            cardsHeader.rectTransform.anchorMin = new Vector2(0f, 1f);
            cardsHeader.rectTransform.anchorMax = new Vector2(1f, 1f);
            cardsHeader.rectTransform.offsetMin = new Vector2(20f, -30f);
            cardsHeader.rectTransform.offsetMax = new Vector2(-20f, -8f);

            GameObject rowGo = new GameObject("CardsUsedRow");
            rowGo.transform.SetParent(cardsBox.transform, false);
            RectTransform rowRt = rowGo.AddComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0f, 0f);
            rowRt.anchorMax = new Vector2(1f, 1f);
            rowRt.offsetMin = new Vector2(20f, 12f);
            rowRt.offsetMax = new Vector2(-20f, -36f);
            HorizontalLayoutGroup rowHlg = rowGo.AddComponent<HorizontalLayoutGroup>();
            rowHlg.spacing = 14f;
            rowHlg.childAlignment = TextAnchor.MiddleLeft;
            rowHlg.childControlWidth = false;
            rowHlg.childControlHeight = false;
            rowHlg.childForceExpandWidth = false;
            rowHlg.childForceExpandHeight = false;
            _cardsUsedRow = rowGo.transform;

            _emptyCardsLabel = BibleUiFactory.CreateLabel(
                cardsBox.transform,
                "NoCardsLabel",
                "Nenhuma carta escolhida",
                _theme,
                18f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex, 0.85f),
                TextAlignmentOptions.MidlineLeft,
                false,
                FontStyles.Italic);
            _emptyCardsLabel.rectTransform.anchorMin = new Vector2(0f, 0f);
            _emptyCardsLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            _emptyCardsLabel.rectTransform.offsetMin = new Vector2(20f, 12f);
            _emptyCardsLabel.rectTransform.offsetMax = new Vector2(-20f, -36f);
            _emptyCardsLabel.gameObject.SetActive(false);

            // Action buttons row
            GameObject btnRow = new GameObject("ButtonsRow");
            btnRow.transform.SetParent(cardBody.transform, false);
            LayoutElement btnRowLe = btnRow.AddComponent<LayoutElement>();
            btnRowLe.minHeight = 68f;
            btnRowLe.preferredHeight = 68f;
            btnRowLe.flexibleHeight = 0f;

            HorizontalLayoutGroup btnHlg = btnRow.AddComponent<HorizontalLayoutGroup>();
            btnHlg.spacing = 24f;
            btnHlg.childAlignment = TextAnchor.MiddleCenter;
            btnHlg.childControlWidth = true;
            btnHlg.childControlHeight = true;
            btnHlg.childForceExpandWidth = true;
            btnHlg.childForceExpandHeight = true;

            BibleUiFactory.CreatePremiumButton(
                btnRow.transform,
                "BtnResultReturnBase",
                "VOLTAR À BASE",
                _theme,
                BibleButtonStyle.ObsidianGold,
                24f,
                HandleReturnToBase);

            Button retryBtn = BibleUiFactory.CreatePremiumButton(
                btnRow.transform,
                "BtnResultRetryEra1",
                "NOVA OFENSIVA",
                _theme,
                BibleButtonStyle.PrimaryGold,
                24f,
                HandleRestartEra1);
            _retryButtonLabel = retryBtn.GetComponentInChildren<TextMeshProUGUI>();

            _root.SetActive(false);
            IsOpen = false;
        }

        private TextMeshProUGUI BuildMetricCard(Transform parent, string name, string caption, string initialValue, Color accentColor)
        {
            Image panel = BibleUiFactory.CreatePanel(
                parent,
                name,
                _theme,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.90f),
                BibleUiFactory.HexColor(BiblePalette.BorderSlateHex, 0.90f));

            // Left accent bar
            GameObject barGo = new GameObject("AccentBar");
            barGo.transform.SetParent(panel.transform, false);
            RectTransform barRt = barGo.AddComponent<RectTransform>();
            barRt.anchorMin = new Vector2(0f, 0f);
            barRt.anchorMax = new Vector2(0f, 1f);
            barRt.offsetMin = new Vector2(8f, 14f);
            barRt.offsetMax = new Vector2(14f, -14f);
            Image barImg = barGo.AddComponent<Image>();
            barImg.color = accentColor;
            barImg.raycastTarget = false;

            TextMeshProUGUI capLbl = BibleUiFactory.CreateLabel(
                panel.transform,
                "Caption",
                caption,
                _theme,
                14f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.MidlineLeft,
                true,
                FontStyles.Bold);
            capLbl.rectTransform.anchorMin = new Vector2(0f, 1f);
            capLbl.rectTransform.anchorMax = new Vector2(1f, 1f);
            capLbl.rectTransform.offsetMin = new Vector2(28f, -32f);
            capLbl.rectTransform.offsetMax = new Vector2(-16f, -8f);

            TextMeshProUGUI valLbl = BibleUiFactory.CreateLabel(
                panel.transform,
                "Value",
                initialValue,
                _theme,
                32f,
                BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex),
                TextAlignmentOptions.MidlineLeft,
                true,
                FontStyles.Bold);
            valLbl.enableAutoSizing = true;
            valLbl.fontSizeMin = 20f;
            valLbl.fontSizeMax = 32f;
            valLbl.textWrappingMode = TextWrappingModes.NoWrap;
            valLbl.rectTransform.anchorMin = new Vector2(0f, 0f);
            valLbl.rectTransform.anchorMax = new Vector2(1f, 0f);
            valLbl.rectTransform.offsetMin = new Vector2(28f, 8f);
            valLbl.rectTransform.offsetMax = new Vector2(-16f, 52f);

            return valLbl;
        }

        private void RebuildCardsUsed(IReadOnlyList<string> pickedIds)
        {
            for (int i = 0; i < _usedCardBadges.Count; i++)
            {
                if (_usedCardBadges[i] != null)
                {
                    Destroy(_usedCardBadges[i]);
                }
            }
            _usedCardBadges.Clear();

            if (pickedIds == null || pickedIds.Count == 0)
            {
                if (_emptyCardsLabel != null) _emptyCardsLabel.gameObject.SetActive(true);
                return;
            }

            if (_emptyCardsLabel != null) _emptyCardsLabel.gameObject.SetActive(false);

            // Group duplicate picks cleanly so badges stay readable even if a card was stacked.
            List<string> uniqueOrder = new List<string>(pickedIds.Count);
            Dictionary<string, int> counts = new Dictionary<string, int>(pickedIds.Count);
            for (int i = 0; i < pickedIds.Count; i++)
            {
                string id = pickedIds[i];
                if (string.IsNullOrEmpty(id)) continue;
                int prev;
                if (counts.TryGetValue(id, out prev))
                {
                    counts[id] = prev + 1;
                }
                else
                {
                    counts[id] = 1;
                    uniqueOrder.Add(id);
                }
            }

            if (uniqueOrder.Count == 0)
            {
                if (_emptyCardsLabel != null) _emptyCardsLabel.gameObject.SetActive(true);
                return;
            }

            for (int i = 0; i < uniqueOrder.Count && i < 6; i++)
            {
                string id = uniqueOrder[i];
                int stackCount = counts[id];
                DraftPowerDefinition def;
                bool found = DraftPowerCatalog.TryFind(id, out def);
                Color accent = found
                    ? BibleUiFactory.HexColor(def.AccentHex)
                    : BibleUiFactory.HexColor(BiblePalette.GoldRewardHex);
                string title = found ? def.Title : id.ToUpperInvariant();
                if (stackCount > 1)
                {
                    title = title + " ×" + stackCount;
                }
                GemShape shape = found ? def.GemShape : GemShape.Hexagon;

                Image pill = BibleUiFactory.CreatePanel(
                    _cardsUsedRow,
                    "UsedCard_" + i,
                    _theme,
                    BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.96f),
                    accent);
                Sprite pillSprite = _theme != null && _theme.BadgePillSprite != null ? _theme.BadgePillSprite : null;
                if (pillSprite != null)
                {
                    pill.sprite = pillSprite;
                    pill.type = pillSprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
                }
                pill.rectTransform.sizeDelta = new Vector2(uniqueOrder.Count <= 3 ? 268f : 196f, 52f);

                Sprite gem = _theme != null ? _theme.GetGemSprite(shape) : null;
                GameObject iconGo = new GameObject("Gem");
                iconGo.transform.SetParent(pill.transform, false);
                RectTransform iconRt = iconGo.AddComponent<RectTransform>();
                iconRt.anchorMin = new Vector2(0f, 0.5f);
                iconRt.anchorMax = new Vector2(0f, 0.5f);
                iconRt.pivot = new Vector2(0f, 0.5f);
                iconRt.anchoredPosition = new Vector2(12f, 0f);
                iconRt.sizeDelta = new Vector2(32f, 32f);
                Image iconImg = iconGo.AddComponent<Image>();
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;
                iconImg.sprite = gem != null ? gem : (_theme != null ? _theme.CircleSprite : null);
                iconImg.color = gem != null ? Color.white : accent;

                TextMeshProUGUI lbl = BibleUiFactory.CreateLabel(
                    pill.transform,
                    "Title",
                    title,
                    _theme,
                    16f,
                    BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex),
                    TextAlignmentOptions.MidlineLeft,
                    true,
                    FontStyles.Bold);
                lbl.enableAutoSizing = true;
                lbl.fontSizeMin = 11f;
                lbl.fontSizeMax = 16f;
                lbl.textWrappingMode = TextWrappingModes.NoWrap;
                BibleUiFactory.StretchFull(lbl.rectTransform, 52f, 4f, 12f, 4f);

                _usedCardBadges.Add(pill.gameObject);
            }
        }

        private void HandleReturnToBase()
        {
            if (_runManager != null)
            {
                _runManager.TriggerReturnToBase();
                return;
            }

            Time.timeScale = 1f;
            if (GameApp.HasInstance && GameApp.Instance.Flow != null)
            {
                GameApp.Instance.Flow.LoadScene(SceneNames.CoalitionBase);
            }
        }

        private void HandleRestartEra1()
        {
            if (_runManager != null)
            {
                _runManager.TriggerRestartEra1();
                return;
            }

            Time.timeScale = 1f;
            if (GameApp.HasInstance && GameApp.Instance.Flow != null)
            {
                GameApp.Instance.Flow.LoadScene(SceneNames.Era01Primitiva);
            }
        }

        private static string FormatDuration(float totalSeconds)
        {
            int secs = Mathf.Max(0, Mathf.FloorToInt(totalSeconds));
            int mins = secs / 60;
            int rem = secs % 60;
            return mins.ToString("D2") + ":" + rem.ToString("D2");
        }
    }
}
