using ChronoCoalition.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoCoalition.Runtime
{
    public class MainMenuController : MonoBehaviour
    {
        private BibleThemeAssets _theme;
        private Canvas _canvas;
        private Texture2D _vignetteTex;
        private Sprite _vignetteSprite;

        private GameObject _homePanel;
        private GameObject _charactersPanel;
        private GameObject _settingsPanel;
        private GameObject _archivePanel;

        // Character details widgets
        private readonly Button[] _raceCardButtons = new Button[6];
        private int _selectedRaceIndex;
        private Image _detailHeroPortrait;
        private Image _detailHeroGlow;
        private Image _detailGemImage;
        private TextMeshProUGUI _detailGemGlyph;
        private TextMeshProUGUI _detailClockLabel;
        private TextMeshProUGUI _detailName;
        private TextMeshProUGUI _detailSubtitle;
        private TextMeshProUGUI _detailUnlock;
        private Image _detailUnlockPill;
        private Outline _detailUnlockOutline;
        private TextMeshProUGUI _detailMeta;
        private readonly TextMeshProUGUI[] _statLabels = new TextMeshProUGUI[6];
        private readonly Image[] _statFillImages = new Image[6];
        private readonly TextMeshProUGUI[] _statValues = new TextMeshProUGUI[6];

        // Settings widgets
        private Button _qualityMobileBtn;
        private Button _qualityPcBtn;
        private Button _joyAutoBtn;
        private Button _joyAlwaysBtn;
        private Button _joyHiddenBtn;
        private TextMeshProUGUI _masterValLabel;
        private TextMeshProUGUI _musicValLabel;
        private TextMeshProUGUI _sfxValLabel;
        private TextMeshProUGUI _hudScaleValLabel;
        private Slider _hudScaleSlider;
        private TextMeshProUGUI _anonIdLabel;
        private TextMeshProUGUI _privacyFeedbackLabel;
        private Toggle _telemetryToggle;
        private Toggle _colorblindToggle;
        private Toggle _reducedFlashToggle;

        public string ActivePanelName { get; private set; } = "home";

        private void Start()
        {
            GameApp app = GameApp.Instance;
            _theme = app != null && app.Theme != null ? app.Theme : BibleThemeAssets.Load();

            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = BibleUiFactory.HexColor(BiblePalette.BgNightHex);
            }

            BuildUi();
            ShowPanel("home");
        }

        private void OnDestroy()
        {
            if (_vignetteSprite != null)
            {
                Destroy(_vignetteSprite);
                _vignetteSprite = null;
            }
            if (_vignetteTex != null)
            {
                Destroy(_vignetteTex);
                _vignetteTex = null;
            }
        }

        public void ShowPanel(string panelName)
        {
            string key = string.IsNullOrEmpty(panelName) ? "home" : panelName.Trim().ToLowerInvariant();
            ActivePanelName = key;

            if (_homePanel != null) _homePanel.SetActive(key == "home");
            if (_charactersPanel != null) _charactersPanel.SetActive(key == "characters");
            if (_settingsPanel != null) _settingsPanel.SetActive(key == "settings");
            if (_archivePanel != null) _archivePanel.SetActive(key == "archive");

            if (key == "characters")
            {
                SelectRace(_selectedRaceIndex);
            }
            else if (key == "settings")
            {
                RefreshSettingsWidgets();
            }
        }

        public void TriggerPlayBase()
        {
            GameApp app = GameApp.Instance;
            if (app != null && app.Flow != null)
            {
                app.Flow.LoadScene(SceneNames.CoalitionBase);
            }
        }

        public void TriggerPlayEra1()
        {
            GameApp app = GameApp.Instance;
            if (app != null)
            {
                app.BeginEraRun("era_01_primitiva");
                if (app.Flow != null)
                {
                    app.Flow.LoadScene(SceneNames.Era01Primitiva);
                }
            }
        }

        public void SelectRace(int index)
        {
            if (BiblePalette.Races == null || BiblePalette.Races.Length == 0)
            {
                return;
            }

            _selectedRaceIndex = Mathf.Clamp(index, 0, BiblePalette.Races.Length - 1);
            RaceDefinition race = BiblePalette.Races[_selectedRaceIndex];
            Color raceColor = BibleUiFactory.HexColor(race.HexColor);

            for (int i = 0; i < _raceCardButtons.Length && i < BiblePalette.Races.Length; i++)
            {
                Button btn = _raceCardButtons[i];
                if (btn == null) continue;
                Image bg = btn.GetComponent<Image>();
                Outline outline = btn.GetComponent<Outline>();
                bool selected = (i == _selectedRaceIndex);
                if (bg != null)
                {
                    bg.color = selected
                        ? Color.white
                        : new Color(0.84f, 0.87f, 0.96f, 0.94f);
                }
                if (outline != null)
                {
                    outline.effectColor = selected
                        ? BibleUiFactory.HexColor(BiblePalette.Races[i].HexColor, 0.98f)
                        : BibleUiFactory.HexColor("#2E3E75", 0.55f);
                    outline.effectDistance = selected ? new Vector2(3f, -3f) : new Vector2(1.5f, -1.5f);
                }
            }

            if (_detailHeroPortrait != null)
            {
                Sprite portrait = _theme != null ? _theme.GetHeroPortrait(_selectedRaceIndex) : null;
                if (portrait != null)
                {
                    _detailHeroPortrait.sprite = portrait;
                    _detailHeroPortrait.color = Color.white;
                    _detailHeroPortrait.enabled = true;
                }
                else
                {
                    _detailHeroPortrait.sprite = _theme != null ? _theme.GetGemSprite(race.GemShape) : null;
                    _detailHeroPortrait.color = _detailHeroPortrait.sprite != null ? Color.white : raceColor;
                    _detailHeroPortrait.enabled = (_detailHeroPortrait.sprite != null);
                }
            }

            if (_detailHeroGlow != null)
            {
                _detailHeroGlow.color = new Color(raceColor.r, raceColor.g, raceColor.b, 0.30f);
            }

            if (_detailGemImage != null)
            {
                Sprite gemSprite = _theme != null ? _theme.GetGemSprite(race.GemShape) : null;
                if (gemSprite != null)
                {
                    _detailGemImage.sprite = gemSprite;
                    _detailGemImage.color = Color.white;
                    if (_detailGemGlyph != null) _detailGemGlyph.text = string.Empty;
                }
                else
                {
                    _detailGemImage.sprite = _theme != null ? _theme.CircleSprite : null;
                    _detailGemImage.color = raceColor;
                    if (_detailGemGlyph != null) _detailGemGlyph.text = BibleUiFactory.GetGemShortTag(race.GemShape);
                }
            }

            if (_detailClockLabel != null)
            {
                _detailClockLabel.text = race.ClockPosition + " · " + race.GemName;
                _detailClockLabel.color = raceColor;
            }

            if (_detailName != null) _detailName.text = race.DisplayName;
            if (_detailSubtitle != null)
            {
                _detailSubtitle.text = race.Role + "  ·  Verbo: " + race.Verb;
                _detailSubtitle.color = raceColor;
            }

            Color unlockColor = ResolveUnlockColor(race);
            if (_detailUnlock != null)
            {
                _detailUnlock.text = "Status: " + FormatUnlockBadge(race) + "   |   Gema: " + race.GemName;
                _detailUnlock.color = unlockColor;
            }
            if (_detailUnlockPill != null)
            {
                _detailUnlockPill.color = Color.white;
            }
            if (_detailUnlockOutline != null)
            {
                _detailUnlockOutline.effectColor = new Color(unlockColor.r, unlockColor.g, unlockColor.b, 0.85f);
            }

            if (_detailMeta != null)
            {
                string loco = race.Floats ? "Flutua" : "Solo firme";
                _detailMeta.text = "Vel. " + race.MoveSpeed.ToString("0.0") + " m/s  ·  Alt. " +
                                   race.HeightMeters.ToString("0.00") + " m  ·  " + loco;
            }

            string[] baseStatNames = new string[]
            {
                "VIDA",
                "DANO",
                "VEL.",
                "ALCANCE",
                string.IsNullOrEmpty(race.SpecialStatLabel) ? "ESPECIAL" : race.SpecialStatLabel.ToUpperInvariant(),
                "CONSTRUÇÃO"
            };

            for (int i = 0; i < 6; i++)
            {
                int val = (race.Stats0To10 != null && i < race.Stats0To10.Length) ? Mathf.Clamp(race.Stats0To10[i], 0, 10) : 0;
                if (_statLabels[i] != null) _statLabels[i].text = baseStatNames[i];
                if (_statValues[i] != null) _statValues[i].text = val + "/10";
                if (_statFillImages[i] != null)
                {
                    RectTransform rt = _statFillImages[i].rectTransform;
                    rt.anchorMin = Vector2.zero;
                    rt.anchorMax = new Vector2(val / 10f, 1f);
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                    _statFillImages[i].color = raceColor;
                }
            }
        }

        private void BuildUi()
        {
            _canvas = BibleUiFactory.CreateCanvas("MainMenuCanvas", 10);

            BuildBackdrop(_canvas.transform);

            RectTransform safeRoot = BibleUiFactory.CreateSafeAreaRoot(_canvas.transform, 28f);
            BuildHomePanel(safeRoot);
            BuildCharactersPanel(safeRoot);
            BuildSettingsPanel(safeRoot);
            BuildArchivePanel(safeRoot);
        }

        private void BuildBackdrop(Transform canvasTransform)
        {
            GameObject bgFillGo = new GameObject("BgNight");
            bgFillGo.transform.SetParent(canvasTransform, false);
            RectTransform bgRt = bgFillGo.AddComponent<RectTransform>();
            BibleUiFactory.StretchFull(bgRt);
            Image bgImg = bgFillGo.AddComponent<Image>();
            bgImg.color = BibleUiFactory.HexColor(BiblePalette.BgNightHex);
            bgImg.raycastTarget = false;

            if (_theme != null && _theme.KeyArtNoLogo != null)
            {
                GameObject artGo = new GameObject("KeyArtBackdrop");
                artGo.transform.SetParent(canvasTransform, false);
                RectTransform artRt = artGo.AddComponent<RectTransform>();
                BibleUiFactory.StretchFull(artRt);

                Image artImg = artGo.AddComponent<Image>();
                artImg.sprite = _theme.KeyArtNoLogo;
                artImg.color = Color.white;
                artImg.raycastTarget = false;

                Rect rect = _theme.KeyArtNoLogo.rect;
                if (rect.height > 1f)
                {
                    AspectRatioFitter fitter = artGo.AddComponent<AspectRatioFitter>();
                    fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                    fitter.aspectRatio = rect.width / rect.height;
                }
            }

            _vignetteTex = BuildVignetteTexture();
            _vignetteSprite = Sprite.Create(
                _vignetteTex,
                new Rect(0f, 0f, _vignetteTex.width, _vignetteTex.height),
                new Vector2(0.5f, 0.5f));

            GameObject vigGo = new GameObject("NightVignette");
            vigGo.transform.SetParent(canvasTransform, false);
            RectTransform vigRt = vigGo.AddComponent<RectTransform>();
            BibleUiFactory.StretchFull(vigRt);
            Image vigImg = vigGo.AddComponent<Image>();
            vigImg.sprite = _vignetteSprite;
            vigImg.color = Color.white;
            vigImg.raycastTarget = false;
        }

        private void BuildHomePanel(Transform safeRoot)
        {
            _homePanel = new GameObject("HomePanel");
            _homePanel.transform.SetParent(safeRoot, false);
            RectTransform homeRt = _homePanel.AddComponent<RectTransform>();
            BibleUiFactory.StretchFull(homeRt);

            // Official logo centered in open upper sky below Earth horizon (clear of all 6 heroes, 6 ships, and Grey's halo)
            if (_theme != null && _theme.LogoOfficial != null)
            {
                GameObject logoGo = new GameObject("OfficialLogo");
                logoGo.transform.SetParent(homeRt, false);
                RectTransform logoRt = logoGo.AddComponent<RectTransform>();
                logoRt.anchorMin = new Vector2(0.5f, 1f);
                logoRt.anchorMax = new Vector2(0.5f, 1f);
                logoRt.pivot = new Vector2(0.5f, 1f);
                logoRt.anchoredPosition = new Vector2(24f, -8f);
                logoRt.sizeDelta = new Vector2(360f, 340f);

                Image logoImg = logoGo.AddComponent<Image>();
                logoImg.sprite = _theme.LogoOfficial;
                logoImg.preserveAspect = true;
                logoImg.raycastTarget = false;
            }
            else
            {
                TextMeshProUGUI fallbackTitle = BibleUiFactory.CreateLabel(
                    homeRt,
                    "FallbackLogoTitle",
                    "CHRONO\nCOALITION",
                    _theme,
                    58f,
                    BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex),
                    TextAlignmentOptions.Center,
                    true,
                    FontStyles.Bold);
                RectTransform ftRt = fallbackTitle.rectTransform;
                ftRt.anchorMin = new Vector2(0.5f, 1f);
                ftRt.anchorMax = new Vector2(0.5f, 1f);
                ftRt.pivot = new Vector2(0.5f, 1f);
                ftRt.anchoredPosition = new Vector2(24f, -20f);
                ftRt.sizeDelta = new Vector2(460f, 170f);
            }

            // Bottom MOBA command dock
            GameObject dockGo = new GameObject("BottomCommandDock");
            dockGo.transform.SetParent(homeRt, false);
            RectTransform dockRt = dockGo.AddComponent<RectTransform>();
            dockRt.anchorMin = new Vector2(0.5f, 0f);
            dockRt.anchorMax = new Vector2(0.5f, 0f);
            dockRt.pivot = new Vector2(0.5f, 0f);
            dockRt.anchoredPosition = new Vector2(0f, 18f);
            dockRt.sizeDelta = new Vector2(1420f, 132f);

            Image dockImg = dockGo.AddComponent<Image>();
            Sprite dockSprite = _theme != null
                ? (_theme.BadgePillSprite != null ? _theme.BadgePillSprite : _theme.PanelFrameSprite)
                : null;
            if (dockSprite != null)
            {
                dockImg.sprite = dockSprite;
                dockImg.type = dockSprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
                dockImg.color = new Color(1f, 1f, 1f, 0.94f);
            }
            else
            {
                dockImg.color = BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.92f);
            }

            Outline dockOutline = dockGo.AddComponent<Outline>();
            dockOutline.effectColor = BibleUiFactory.HexColor("#D9A441", 0.55f);
            dockOutline.effectDistance = new Vector2(1.5f, -1.5f);

            // Top internal tagline band (height 30 px) with lateral gold hairlines
            GameObject taglineRow = new GameObject("TaglineRow");
            taglineRow.transform.SetParent(dockRt, false);
            RectTransform tagRowRt = taglineRow.AddComponent<RectTransform>();
            tagRowRt.anchorMin = new Vector2(0f, 1f);
            tagRowRt.anchorMax = new Vector2(1f, 1f);
            tagRowRt.pivot = new Vector2(0.5f, 1f);
            tagRowRt.offsetMin = new Vector2(56f, -38f);
            tagRowRt.offsetMax = new Vector2(-56f, -8f);

            Image leftRule = CreateHairline(tagRowRt, "LeftGoldRule", BibleUiFactory.HexColor("#D9A441", 0.72f));
            RectTransform lrRt = leftRule.rectTransform;
            lrRt.anchorMin = new Vector2(0f, 0.5f);
            lrRt.anchorMax = new Vector2(0.32f, 0.5f);
            lrRt.pivot = new Vector2(0.5f, 0.5f);
            lrRt.sizeDelta = new Vector2(0f, 1.5f);

            Image rightRule = CreateHairline(tagRowRt, "RightGoldRule", BibleUiFactory.HexColor("#D9A441", 0.72f));
            RectTransform rrRt = rightRule.rectTransform;
            rrRt.anchorMin = new Vector2(0.68f, 0.5f);
            rrRt.anchorMax = new Vector2(1f, 0.5f);
            rrRt.pivot = new Vector2(0.5f, 0.5f);
            rrRt.sizeDelta = new Vector2(0f, 1.5f);

            TextMeshProUGUI tagline = BibleUiFactory.CreateLabel(
                tagRowRt,
                "Tagline",
                "SAVE EARTH FROM HUMANS",
                _theme,
                19f,
                BibleUiFactory.HexColor("#FFC94D"),
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            tagline.characterSpacing = 12f;
            tagline.textWrappingMode = TextWrappingModes.NoWrap;
            BibleUiFactory.StretchFull(tagline.rectTransform);
            Shadow tagShadow = tagline.gameObject.AddComponent<Shadow>();
            tagShadow.effectColor = new Color(0f, 0f, 0f, 0.78f);
            tagShadow.effectDistance = new Vector2(0f, -1.5f);

            // Bottom button row (height 76 px, spacing 14 px)
            GameObject btnRow = new GameObject("CommandButtonsRow");
            btnRow.transform.SetParent(dockRt, false);
            RectTransform brRt = btnRow.AddComponent<RectTransform>();
            brRt.anchorMin = new Vector2(0f, 0f);
            brRt.anchorMax = new Vector2(1f, 0f);
            brRt.pivot = new Vector2(0.5f, 0f);
            brRt.anchoredPosition = new Vector2(0f, 12f);
            brRt.sizeDelta = new Vector2(-48f, 76f);

            HorizontalLayoutGroup hlg = btnRow.AddComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 14f;
            hlg.childControlWidth = false;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            Sprite greyGem = GetRaceGemSprite(0);
            Sprite reptGem = GetRaceGemSprite(1);
            Sprite arctGem = GetRaceGemSprite(2);
            Sprite nordGem = GetRaceGemSprite(5);

            Button btnChars = BibleUiFactory.CreatePremiumButton(
                btnRow.transform, "BtnCharacters", "PERSONAGENS", _theme,
                BibleButtonStyle.ObsidianGold, 21f, () => ShowPanel("characters"), reptGem);
            SetPreferredWidth(btnChars.gameObject, 240f, 76f);

            Button btnEra1 = BibleUiFactory.CreatePremiumButton(
                btnRow.transform, "BtnPlayEra1", "ERA 1 DIRETO", _theme,
                BibleButtonStyle.ObsidianGold, 21f, TriggerPlayEra1, greyGem);
            SetPreferredWidth(btnEra1.gameObject, 235f, 76f);

            Button btnPlayBase = BibleUiFactory.CreatePremiumButton(
                btnRow.transform, "BtnPlayBase", "JOGAR · BASE", _theme,
                BibleButtonStyle.PrimaryGold, 30f, TriggerPlayBase, greyGem);
            SetPreferredWidth(btnPlayBase.gameObject, 340f, 76f);

            Button btnSettings = BibleUiFactory.CreatePremiumButton(
                btnRow.transform, "BtnSettings", "CONFIGURAÇÕES", _theme,
                BibleButtonStyle.ObsidianGold, 20f, () => ShowPanel("settings"), arctGem);
            SetPreferredWidth(btnSettings.gameObject, 245f, 76f);

            Button btnArchive = BibleUiFactory.CreatePremiumButton(
                btnRow.transform, "BtnArchive", "ARQUIVO", _theme,
                BibleButtonStyle.SubtleSlate, 20f, () => ShowPanel("archive"), nordGem);
            SetPreferredWidth(btnArchive.gameObject, 185f, 76f);

            // Discrete bottom-right version pill placed cleanly below dock line (zero corner overlap)
            Image metaPill = CreateBadgePlate(homeRt, "VersionPill");
            RectTransform metaRt = metaPill.rectTransform;
            metaRt.anchorMin = new Vector2(1f, 0f);
            metaRt.anchorMax = new Vector2(1f, 0f);
            metaRt.pivot = new Vector2(1f, 0f);
            metaRt.anchoredPosition = new Vector2(-14f, -18f);
            metaRt.sizeDelta = new Vector2(230f, 30f);

            TextMeshProUGUI metaLbl = BibleUiFactory.CreateLabel(
                metaRt,
                "MetaLabel",
                "v" + GameApp.BuildVersion + " · SOLO",
                _theme,
                15f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            metaLbl.textWrappingMode = TextWrappingModes.NoWrap;
            BibleUiFactory.StretchFull(metaLbl.rectTransform, 8f, 2f, 8f, 2f);
        }

        private void BuildCharactersPanel(Transform safeRoot)
        {
            Image overlay = CreateScreenBackdrop(safeRoot, "CharactersPanel", 0.95f);
            _charactersPanel = overlay.gameObject;

            BuildModalHeader(
                overlay.transform,
                "PERSONAGENS DA COALIZÃO",
                "Ordem horária 12h → 10h · 6 raças da Coalizão",
                () => ShowPanel("home"));

            GameObject body = new GameObject("Body");
            body.transform.SetParent(overlay.transform, false);
            RectTransform bodyRt = body.AddComponent<RectTransform>();
            BibleUiFactory.StretchFull(bodyRt, 32f, 28f, 32f, 108f);

            // Left 2x3 race grid (58% width)
            GameObject gridGo = new GameObject("RaceGrid");
            gridGo.transform.SetParent(bodyRt, false);
            RectTransform gridRt = gridGo.AddComponent<RectTransform>();
            gridRt.anchorMin = new Vector2(0f, 0f);
            gridRt.anchorMax = new Vector2(0.58f, 1f);
            gridRt.offsetMin = Vector2.zero;
            gridRt.offsetMax = new Vector2(-14f, 0f);

            GridLayoutGroup glg = gridGo.AddComponent<GridLayoutGroup>();
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 2;
            glg.cellSize = new Vector2(495f, 266f);
            glg.spacing = new Vector2(18f, 18f);
            glg.childAlignment = TextAnchor.MiddleCenter;

            for (int i = 0; i < BiblePalette.Races.Length && i < 6; i++)
            {
                int idx = i;
                RaceDefinition race = BiblePalette.Races[i];
                Color raceColor = BibleUiFactory.HexColor(race.HexColor);

                GameObject cardGo = new GameObject("RaceCard_" + race.Id);
                cardGo.transform.SetParent(gridRt, false);
                Image cardImg = cardGo.AddComponent<Image>();
                if (_theme != null && _theme.PanelFrameSprite != null)
                {
                    cardImg.sprite = _theme.PanelFrameSprite;
                    cardImg.type = _theme.PanelFrameSprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
                    cardImg.color = Color.white;
                }
                else
                {
                    cardImg.color = BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.95f);
                }

                Outline outline = cardGo.AddComponent<Outline>();
                outline.effectColor = BibleUiFactory.HexColor(BiblePalette.BorderSlateHex, 0.7f);
                outline.effectDistance = new Vector2(2f, -2f);

                Button btn = cardGo.AddComponent<Button>();
                btn.targetGraphic = cardImg;
                ColorBlock cb = btn.colors;
                cb.normalColor = Color.white;
                cb.highlightedColor = new Color(1.06f, 1.06f, 1.08f, 1f);
                cb.pressedColor = new Color(0.86f, 0.86f, 0.90f, 1f);
                cb.selectedColor = Color.white;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
                btn.onClick.AddListener(() => SelectRace(idx));
                _raceCardButtons[i] = btn;

                // Subtle left color accent stripe
                GameObject accent = new GameObject("AccentBar");
                accent.transform.SetParent(cardGo.transform, false);
                RectTransform accentRt = accent.AddComponent<RectTransform>();
                accentRt.anchorMin = new Vector2(0f, 0f);
                accentRt.anchorMax = new Vector2(0f, 1f);
                accentRt.pivot = new Vector2(0f, 0.5f);
                accentRt.offsetMin = new Vector2(4f, 18f);
                accentRt.offsetMax = new Vector2(9f, -18f);
                Image accentImg = accent.AddComponent<Image>();
                accentImg.color = raceColor;
                accentImg.raycastTarget = false;

                // Left hero showcase (138 px wide)
                GameObject showcaseGo = new GameObject("HeroShowcase");
                showcaseGo.transform.SetParent(cardGo.transform, false);
                RectTransform scRt = showcaseGo.AddComponent<RectTransform>();
                scRt.anchorMin = new Vector2(0f, 0f);
                scRt.anchorMax = new Vector2(0f, 1f);
                scRt.pivot = new Vector2(0f, 0.5f);
                scRt.offsetMin = new Vector2(14f, 12f);
                scRt.offsetMax = new Vector2(152f, -12f);

                // Subtle radial race glow backdrop
                GameObject glowGo = new GameObject("RaceGlow");
                glowGo.transform.SetParent(scRt, false);
                RectTransform glowRt = glowGo.AddComponent<RectTransform>();
                glowRt.anchorMin = new Vector2(0.5f, 0.5f);
                glowRt.anchorMax = new Vector2(0.5f, 0.5f);
                glowRt.pivot = new Vector2(0.5f, 0.5f);
                glowRt.sizeDelta = new Vector2(144f, 190f);
                Image glowImg = glowGo.AddComponent<Image>();
                glowImg.sprite = _theme != null ? _theme.CircleSprite : null;
                glowImg.color = new Color(raceColor.r, raceColor.g, raceColor.b, 0.24f);
                glowImg.raycastTarget = false;

                // Contact shadow ellipse at hero feet
                GameObject shadowGo = new GameObject("ContactShadow");
                shadowGo.transform.SetParent(scRt, false);
                RectTransform shRt = shadowGo.AddComponent<RectTransform>();
                shRt.anchorMin = new Vector2(0.5f, 0f);
                shRt.anchorMax = new Vector2(0.5f, 0f);
                shRt.pivot = new Vector2(0.5f, 0.5f);
                shRt.anchoredPosition = new Vector2(0f, 18f);
                shRt.sizeDelta = new Vector2(98f, 20f);
                Image shImg = shadowGo.AddComponent<Image>();
                shImg.sprite = _theme != null ? _theme.CircleSprite : null;
                shImg.color = new Color(0f, 0f, 0f, 0.55f);
                shImg.raycastTarget = false;

                // Real RGBA hero cutout
                GameObject portraitGo = new GameObject("HeroPortrait");
                portraitGo.transform.SetParent(scRt, false);
                RectTransform pRt = portraitGo.AddComponent<RectTransform>();
                BibleUiFactory.StretchFull(pRt, 4f, 10f, 4f, 14f);
                Image pImg = portraitGo.AddComponent<Image>();
                Sprite heroSpr = _theme != null ? _theme.GetHeroPortrait(i) : null;
                pImg.sprite = heroSpr != null ? heroSpr : (_theme != null ? _theme.GetGemSprite(race.GemShape) : null);
                pImg.preserveAspect = true;
                pImg.color = Color.white;
                pImg.raycastTarget = false;

                // Official gem badge (46x46) in top-left corner of showcase (clear of face)
                RectTransform gemRt = BibleUiFactory.CreateGemBadge(scRt, "Gem", race, _theme, 46f, false);
                gemRt.anchorMin = new Vector2(0f, 1f);
                gemRt.anchorMax = new Vector2(0f, 1f);
                gemRt.pivot = new Vector2(0f, 1f);
                gemRt.anchoredPosition = new Vector2(2f, -2f);

                // Clock position label
                TextMeshProUGUI clockLbl = BibleUiFactory.CreateLabel(
                    cardGo.transform,
                    "Clock",
                    race.ClockPosition,
                    _theme,
                    18f,
                    raceColor,
                    TextAlignmentOptions.TopRight,
                    true,
                    FontStyles.Bold);
                clockLbl.rectTransform.anchorMin = new Vector2(1f, 1f);
                clockLbl.rectTransform.anchorMax = new Vector2(1f, 1f);
                clockLbl.rectTransform.pivot = new Vector2(1f, 1f);
                clockLbl.rectTransform.anchoredPosition = new Vector2(-18f, -16f);
                clockLbl.rectTransform.sizeDelta = new Vector2(70f, 28f);

                // Race name
                TextMeshProUGUI nameLbl = BibleUiFactory.CreateLabel(
                    cardGo.transform,
                    "Name",
                    race.DisplayName,
                    _theme,
                    29f,
                    BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex),
                    TextAlignmentOptions.MidlineLeft,
                    true,
                    FontStyles.Bold);
                nameLbl.textWrappingMode = TextWrappingModes.NoWrap;
                nameLbl.enableAutoSizing = true;
                nameLbl.fontSizeMin = 20f;
                nameLbl.fontSizeMax = 29f;
                nameLbl.rectTransform.anchorMin = new Vector2(0f, 1f);
                nameLbl.rectTransform.anchorMax = new Vector2(1f, 1f);
                nameLbl.rectTransform.offsetMin = new Vector2(166f, -74f);
                nameLbl.rectTransform.offsetMax = new Vector2(-78f, -24f);

                // Role + Verb
                TextMeshProUGUI roleLbl = BibleUiFactory.CreateLabel(
                    cardGo.transform,
                    "RoleVerb",
                    race.Role + "  ·  " + race.Verb,
                    _theme,
                    18f,
                    raceColor,
                    TextAlignmentOptions.MidlineLeft,
                    false,
                    FontStyles.Bold);
                roleLbl.enableAutoSizing = true;
                roleLbl.fontSizeMin = 13f;
                roleLbl.fontSizeMax = 18f;
                roleLbl.textWrappingMode = TextWrappingModes.NoWrap;
                roleLbl.rectTransform.anchorMin = new Vector2(0f, 1f);
                roleLbl.rectTransform.anchorMax = new Vector2(1f, 1f);
                roleLbl.rectTransform.offsetMin = new Vector2(166f, -116f);
                roleLbl.rectTransform.offsetMax = new Vector2(-18f, -78f);

                // Speed & Gem
                TextMeshProUGUI speedLbl = BibleUiFactory.CreateLabel(
                    cardGo.transform,
                    "Speed",
                    "Vel. " + race.MoveSpeed.ToString("0.0") + " m/s  ·  " + race.GemName,
                    _theme,
                    17f,
                    BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                    TextAlignmentOptions.MidlineLeft,
                    false,
                    FontStyles.Normal);
                speedLbl.enableAutoSizing = true;
                speedLbl.fontSizeMin = 13f;
                speedLbl.fontSizeMax = 17f;
                speedLbl.textWrappingMode = TextWrappingModes.NoWrap;
                speedLbl.rectTransform.anchorMin = new Vector2(0f, 1f);
                speedLbl.rectTransform.anchorMax = new Vector2(1f, 1f);
                speedLbl.rectTransform.offsetMin = new Vector2(166f, -158f);
                speedLbl.rectTransform.offsetMax = new Vector2(-18f, -120f);

                // Obsidian + gold unlock pill (no flat garish fill)
                Color unlockColor = ResolveUnlockColor(race);
                Image pill = CreateBadgePlate(cardGo.transform, "UnlockPill");
                Outline pillOut = pill.gameObject.AddComponent<Outline>();
                pillOut.effectColor = new Color(unlockColor.r, unlockColor.g, unlockColor.b, 0.85f);
                pillOut.effectDistance = new Vector2(1.5f, -1.5f);
                RectTransform pillRt = pill.rectTransform;
                pillRt.anchorMin = new Vector2(0f, 0f);
                pillRt.anchorMax = new Vector2(0f, 0f);
                pillRt.pivot = new Vector2(0f, 0f);
                pillRt.anchoredPosition = new Vector2(166f, 26f);
                pillRt.sizeDelta = new Vector2(280f, 40f);
                TextMeshProUGUI pillTxt = BibleUiFactory.CreateLabel(
                    pillRt,
                    "UnlockText",
                    FormatUnlockBadge(race),
                    _theme,
                    17f,
                    unlockColor,
                    TextAlignmentOptions.Center,
                    true,
                    FontStyles.Bold);
                pillTxt.textWrappingMode = TextWrappingModes.NoWrap;
                BibleUiFactory.StretchFull(pillTxt.rectTransform, 10f, 2f, 10f, 2f);
            }

            // Right detail panel (42% width)
            Image detailPanel = BibleUiFactory.CreatePanel(
                bodyRt,
                "RaceDetailPanel",
                _theme,
                Color.white,
                BibleUiFactory.HexColor("#D9A441", 0.45f));
            RectTransform dRt = detailPanel.rectTransform;
            dRt.anchorMin = new Vector2(0.58f, 0f);
            dRt.anchorMax = new Vector2(1f, 1f);
            dRt.offsetMin = new Vector2(14f, 0f);
            dRt.offsetMax = Vector2.zero;

            // Hero Showcase banner at top of detail panel (height 340 px)
            GameObject dShowGo = new GameObject("DetailHeroShowcase");
            dShowGo.transform.SetParent(dRt, false);
            RectTransform dShowRt = dShowGo.AddComponent<RectTransform>();
            dShowRt.anchorMin = new Vector2(0f, 1f);
            dShowRt.anchorMax = new Vector2(1f, 1f);
            dShowRt.pivot = new Vector2(0.5f, 1f);
            dShowRt.offsetMin = new Vector2(20f, -358f);
            dShowRt.offsetMax = new Vector2(-20f, -18f);

            Image dShowBg = dShowGo.AddComponent<Image>();
            if (_theme != null && _theme.BadgePillSprite != null)
            {
                dShowBg.sprite = _theme.BadgePillSprite;
                dShowBg.type = _theme.BadgePillSprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
                dShowBg.color = Color.white;
            }
            else
            {
                dShowBg.color = BibleUiFactory.HexColor("#090F26", 0.94f);
            }

            // Cosmic radial glow behind full-body portrait
            GameObject dGlowGo = new GameObject("DetailHeroGlow");
            dGlowGo.transform.SetParent(dShowRt, false);
            RectTransform dGlowRt = dGlowGo.AddComponent<RectTransform>();
            dGlowRt.anchorMin = new Vector2(0f, 0.5f);
            dGlowRt.anchorMax = new Vector2(0f, 0.5f);
            dGlowRt.pivot = new Vector2(0.5f, 0.5f);
            dGlowRt.anchoredPosition = new Vector2(148f, -6f);
            dGlowRt.sizeDelta = new Vector2(268f, 296f);
            _detailHeroGlow = dGlowGo.AddComponent<Image>();
            _detailHeroGlow.sprite = _theme != null ? _theme.CircleSprite : null;
            _detailHeroGlow.color = new Color(0.22f, 0.71f, 1f, 0.28f);
            _detailHeroGlow.raycastTarget = false;

            // Holographic pedestal ring below hero feet
            GameObject dPedGo = new GameObject("HologramPedestal");
            dPedGo.transform.SetParent(dShowRt, false);
            RectTransform dPedRt = dPedGo.AddComponent<RectTransform>();
            dPedRt.anchorMin = new Vector2(0f, 0f);
            dPedRt.anchorMax = new Vector2(0f, 0f);
            dPedRt.pivot = new Vector2(0.5f, 0.5f);
            dPedRt.anchoredPosition = new Vector2(148f, 24f);
            dPedRt.sizeDelta = new Vector2(210f, 34f);
            Image dPedImg = dPedGo.AddComponent<Image>();
            dPedImg.sprite = _theme != null ? _theme.CircleSprite : null;
            dPedImg.color = BibleUiFactory.HexColor("#38B6FF", 0.26f);
            dPedImg.raycastTarget = false;

            GameObject dPedCore = new GameObject("HologramPedestalCore");
            dPedCore.transform.SetParent(dPedRt, false);
            RectTransform dPedCoreRt = dPedCore.AddComponent<RectTransform>();
            BibleUiFactory.StretchFull(dPedCoreRt, 22f, 6f, 22f, 6f);
            Image dPedCoreImg = dPedCore.AddComponent<Image>();
            dPedCoreImg.sprite = _theme != null ? _theme.CircleSprite : null;
            dPedCoreImg.color = BibleUiFactory.HexColor("#0B1026", 0.78f);
            dPedCoreImg.raycastTarget = false;

            // Large full-body portrait (260x320)
            GameObject dPortGo = new GameObject("DetailHeroPortrait");
            dPortGo.transform.SetParent(dShowRt, false);
            RectTransform dPortRt = dPortGo.AddComponent<RectTransform>();
            dPortRt.anchorMin = new Vector2(0f, 0.5f);
            dPortRt.anchorMax = new Vector2(0f, 0.5f);
            dPortRt.pivot = new Vector2(0.5f, 0.5f);
            dPortRt.anchoredPosition = new Vector2(148f, 2f);
            dPortRt.sizeDelta = new Vector2(260f, 320f);
            _detailHeroPortrait = dPortGo.AddComponent<Image>();
            _detailHeroPortrait.preserveAspect = true;
            _detailHeroPortrait.raycastTarget = false;

            // Right side of showcase: Gem (74x74), Clock, Name (42pt), Role/Verb, Unlock Pill, Meta
            GameObject dGemGo = new GameObject("DetailGem");
            dGemGo.transform.SetParent(dShowRt, false);
            RectTransform dGemRt = dGemGo.AddComponent<RectTransform>();
            dGemRt.anchorMin = new Vector2(0f, 1f);
            dGemRt.anchorMax = new Vector2(0f, 1f);
            dGemRt.pivot = new Vector2(0f, 1f);
            dGemRt.anchoredPosition = new Vector2(292f, -24f);
            dGemRt.sizeDelta = new Vector2(74f, 74f);
            _detailGemImage = dGemGo.AddComponent<Image>();
            _detailGemImage.preserveAspect = true;
            _detailGemImage.raycastTarget = false;
            _detailGemGlyph = BibleUiFactory.CreateLabel(
                dGemRt, "Glyph", string.Empty, _theme, 20f,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex), TextAlignmentOptions.Center, true, FontStyles.Bold);
            BibleUiFactory.StretchFull(_detailGemGlyph.rectTransform);

            _detailClockLabel = BibleUiFactory.CreateLabel(
                dShowRt, "DetailClock", "12h", _theme, 18f,
                BibleUiFactory.HexColor(BiblePalette.GreyHex), TextAlignmentOptions.MidlineLeft, true, FontStyles.Bold);
            _detailClockLabel.textWrappingMode = TextWrappingModes.NoWrap;
            _detailClockLabel.enableAutoSizing = true;
            _detailClockLabel.fontSizeMin = 13f;
            _detailClockLabel.fontSizeMax = 18f;
            _detailClockLabel.rectTransform.anchorMin = new Vector2(0f, 1f);
            _detailClockLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            _detailClockLabel.rectTransform.offsetMin = new Vector2(378f, -78f);
            _detailClockLabel.rectTransform.offsetMax = new Vector2(-18f, -40f);

            _detailName = BibleUiFactory.CreateLabel(
                dShowRt, "DetailName", "GREY", _theme, 42f,
                BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex), TextAlignmentOptions.MidlineLeft, true, FontStyles.Bold);
            _detailName.textWrappingMode = TextWrappingModes.NoWrap;
            _detailName.enableAutoSizing = true;
            _detailName.fontSizeMin = 26f;
            _detailName.fontSizeMax = 42f;
            _detailName.rectTransform.anchorMin = new Vector2(0f, 1f);
            _detailName.rectTransform.anchorMax = new Vector2(1f, 1f);
            _detailName.rectTransform.offsetMin = new Vector2(292f, -158f);
            _detailName.rectTransform.offsetMax = new Vector2(-18f, -104f);

            _detailSubtitle = BibleUiFactory.CreateLabel(
                dShowRt, "DetailSubtitle", string.Empty, _theme, 20f,
                BibleUiFactory.HexColor(BiblePalette.GreyHex), TextAlignmentOptions.MidlineLeft, false, FontStyles.Bold);
            _detailSubtitle.enableAutoSizing = true;
            _detailSubtitle.fontSizeMin = 14f;
            _detailSubtitle.fontSizeMax = 20f;
            _detailSubtitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            _detailSubtitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            _detailSubtitle.rectTransform.offsetMin = new Vector2(292f, -206f);
            _detailSubtitle.rectTransform.offsetMax = new Vector2(-18f, -158f);

            _detailUnlockPill = CreateBadgePlate(dShowRt, "DetailUnlockPill");
            _detailUnlockOutline = _detailUnlockPill.gameObject.AddComponent<Outline>();
            _detailUnlockOutline.effectColor = BibleUiFactory.HexColor(BiblePalette.ActionLimeHex, 0.85f);
            _detailUnlockOutline.effectDistance = new Vector2(1.5f, -1.5f);
            RectTransform duPillRt = _detailUnlockPill.rectTransform;
            duPillRt.anchorMin = new Vector2(0f, 1f);
            duPillRt.anchorMax = new Vector2(1f, 1f);
            duPillRt.pivot = new Vector2(0.5f, 1f);
            duPillRt.offsetMin = new Vector2(292f, -256f);
            duPillRt.offsetMax = new Vector2(-18f, -218f);

            _detailUnlock = BibleUiFactory.CreateLabel(
                duPillRt, "DetailUnlock", string.Empty, _theme, 15f,
                BibleUiFactory.HexColor(BiblePalette.ActionLimeHex), TextAlignmentOptions.Center, true, FontStyles.Bold);
            _detailUnlock.enableAutoSizing = true;
            _detailUnlock.fontSizeMin = 11f;
            _detailUnlock.fontSizeMax = 15f;
            _detailUnlock.textWrappingMode = TextWrappingModes.NoWrap;
            BibleUiFactory.StretchFull(_detailUnlock.rectTransform, 10f, 2f, 10f, 2f);

            _detailMeta = BibleUiFactory.CreateLabel(
                dShowRt, "DetailMeta", string.Empty, _theme, 18f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex), TextAlignmentOptions.MidlineLeft, false, FontStyles.Normal);
            _detailMeta.enableAutoSizing = true;
            _detailMeta.fontSizeMin = 14f;
            _detailMeta.fontSizeMax = 18f;
            _detailMeta.rectTransform.anchorMin = new Vector2(0f, 1f);
            _detailMeta.rectTransform.anchorMax = new Vector2(1f, 1f);
            _detailMeta.rectTransform.offsetMin = new Vector2(292f, -316f);
            _detailMeta.rectTransform.offsetMax = new Vector2(-18f, -264f);

            // Section label above stat bars
            TextMeshProUGUI statsTitle = BibleUiFactory.CreateLabel(
                dRt, "StatsTitle", "ATRIBUTOS OFICIAIS  ·  ESCALA 0–10", _theme, 16f,
                BibleUiFactory.HexColor("#FFC94D"), TextAlignmentOptions.MidlineLeft, true, FontStyles.Bold);
            statsTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            statsTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            statsTitle.rectTransform.offsetMin = new Vector2(28f, -402f);
            statsTitle.rectTransform.offsetMax = new Vector2(-28f, -372f);

            // 6 proportional stat bars (38 px each, clean spacing, zero clipping)
            GameObject statsContainer = new GameObject("StatBars");
            statsContainer.transform.SetParent(dRt, false);
            RectTransform scStatsRt = statsContainer.AddComponent<RectTransform>();
            BibleUiFactory.StretchFull(scStatsRt, 28f, 94f, 28f, 408f);

            VerticalLayoutGroup svlg = statsContainer.AddComponent<VerticalLayoutGroup>();
            svlg.spacing = 12f;
            svlg.childControlWidth = true;
            svlg.childControlHeight = true;
            svlg.childForceExpandWidth = true;
            svlg.childForceExpandHeight = false;

            for (int i = 0; i < 6; i++)
            {
                GameObject row = new GameObject("StatRow_" + i);
                row.transform.SetParent(scStatsRt, false);
                SetPreferredHeight(row, 38f);

                _statLabels[i] = BibleUiFactory.CreateLabel(
                    row.transform, "Name", "STAT", _theme, 18f,
                    BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex), TextAlignmentOptions.MidlineLeft, true, FontStyles.Bold);
                _statLabels[i].textWrappingMode = TextWrappingModes.NoWrap;
                _statLabels[i].rectTransform.anchorMin = new Vector2(0f, 0f);
                _statLabels[i].rectTransform.anchorMax = new Vector2(0.30f, 1f);
                _statLabels[i].rectTransform.offsetMin = Vector2.zero;
                _statLabels[i].rectTransform.offsetMax = Vector2.zero;

                GameObject barBg = new GameObject("BarBg");
                barBg.transform.SetParent(row.transform, false);
                RectTransform bgBarRt = barBg.AddComponent<RectTransform>();
                bgBarRt.anchorMin = new Vector2(0.31f, 0.22f);
                bgBarRt.anchorMax = new Vector2(0.84f, 0.78f);
                bgBarRt.offsetMin = Vector2.zero;
                bgBarRt.offsetMax = Vector2.zero;
                Image bgBarImg = barBg.AddComponent<Image>();
                bgBarImg.color = BibleUiFactory.HexColor("#070C1F", 0.96f);
                Outline barOut = barBg.AddComponent<Outline>();
                barOut.effectColor = BibleUiFactory.HexColor(BiblePalette.BorderSlateHex, 0.9f);
                barOut.effectDistance = new Vector2(1.5f, -1.5f);

                GameObject fillGo = new GameObject("Fill");
                fillGo.transform.SetParent(barBg.transform, false);
                RectTransform fRt = fillGo.AddComponent<RectTransform>();
                fRt.anchorMin = Vector2.zero;
                fRt.anchorMax = Vector2.one;
                fRt.offsetMin = Vector2.zero;
                fRt.offsetMax = Vector2.zero;
                _statFillImages[i] = fillGo.AddComponent<Image>();
                _statFillImages[i].color = BibleUiFactory.HexColor(BiblePalette.GreyHex);

                // Subtle top highlight sheen on bar fill
                GameObject sheenGo = new GameObject("Sheen");
                sheenGo.transform.SetParent(fillGo.transform, false);
                RectTransform sheenRt = sheenGo.AddComponent<RectTransform>();
                sheenRt.anchorMin = new Vector2(0f, 0.65f);
                sheenRt.anchorMax = new Vector2(1f, 1f);
                sheenRt.offsetMin = Vector2.zero;
                sheenRt.offsetMax = Vector2.zero;
                Image sheenImg = sheenGo.AddComponent<Image>();
                sheenImg.color = new Color(1f, 1f, 1f, 0.24f);
                sheenImg.raycastTarget = false;

                _statValues[i] = BibleUiFactory.CreateLabel(
                    row.transform, "Val", "0/10", _theme, 18f,
                    BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex), TextAlignmentOptions.MidlineRight, true, FontStyles.Bold);
                _statValues[i].textWrappingMode = TextWrappingModes.NoWrap;
                _statValues[i].rectTransform.anchorMin = new Vector2(0.85f, 0f);
                _statValues[i].rectTransform.anchorMax = new Vector2(1f, 1f);
                _statValues[i].rectTransform.offsetMin = Vector2.zero;
                _statValues[i].rectTransform.offsetMax = Vector2.zero;
            }

            // Clean bottom note (no internal code symbols)
            TextMeshProUGUI note = BibleUiFactory.CreateLabel(
                dRt,
                "RosterNote",
                "Prévia jogável com Grey. Demais raças entram nas próximas etapas do desenvolvimento.",
                _theme,
                17f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.MidlineLeft,
                false,
                FontStyles.Italic);
            note.rectTransform.anchorMin = new Vector2(0f, 0f);
            note.rectTransform.anchorMax = new Vector2(1f, 0f);
            note.rectTransform.offsetMin = new Vector2(28f, 18f);
            note.rectTransform.offsetMax = new Vector2(-28f, 78f);

            SelectRace(0);
        }

        private void BuildSettingsPanel(Transform safeRoot)
        {
            SettingsStore settings = GameApp.Instance != null ? GameApp.Instance.Settings : new SettingsStore();

            Image overlay = CreateScreenBackdrop(safeRoot, "SettingsPanel", 0.95f);
            _settingsPanel = overlay.gameObject;

            BuildModalHeader(
                overlay.transform,
                "CONFIGURAÇÕES",
                "Áudio · Qualidade URP · Joystick Mobile · Acessibilidade · Privacidade Local",
                () => ShowPanel("home"));

            GameObject body = new GameObject("SettingsBody");
            body.transform.SetParent(overlay.transform, false);
            RectTransform bodyRt = body.AddComponent<RectTransform>();
            BibleUiFactory.StretchFull(bodyRt, 32f, 28f, 32f, 108f);

            // Left column: audio/quality/controls
            Image leftCard = BibleUiFactory.CreatePanel(
                bodyRt,
                "LeftSettingsCard",
                _theme,
                Color.white,
                BibleUiFactory.HexColor("#D9A441", 0.42f));
            RectTransform leftRt = leftCard.rectTransform;
            leftRt.anchorMin = new Vector2(0f, 0f);
            leftRt.anchorMax = new Vector2(0.50f, 1f);
            leftRt.offsetMin = Vector2.zero;
            leftRt.offsetMax = new Vector2(-14f, 0f);

            VerticalLayoutGroup lvlg = leftCard.gameObject.AddComponent<VerticalLayoutGroup>();
            lvlg.padding = new RectOffset(28, 28, 22, 22);
            lvlg.spacing = 12f;
            lvlg.childControlWidth = true;
            lvlg.childControlHeight = true;
            lvlg.childForceExpandWidth = true;
            lvlg.childForceExpandHeight = false;

            AddSectionTitle(leftRt, "QUALIDADE GRÁFICA (URP)");
            GameObject qRow = CreateHorizontalRow(leftRt, "QualityRow", 54f, 12f);
            _qualityMobileBtn = BibleUiFactory.CreatePremiumButton(
                qRow.transform, "BtnQualityMobile", "MOBILE (ECO)", _theme,
                BibleButtonStyle.ObsidianGold, 19f, () =>
                {
                    if (GameApp.Instance == null) return;
                    GameApp.Instance.Settings.QualityIndex = 0;
                    GameApp.Instance.Settings.Save();
                    GameApp.Instance.Settings.ApplyQualityAndAudio();
                    RefreshSettingsWidgets();
                }, null, BibleUiFactory.HexColor(BiblePalette.ActionLimeHex));
            _qualityPcBtn = BibleUiFactory.CreatePremiumButton(
                qRow.transform, "BtnQualityPC", "PC (ALTO)", _theme,
                BibleButtonStyle.ObsidianGold, 19f, () =>
                {
                    if (GameApp.Instance == null) return;
                    GameApp.Instance.Settings.QualityIndex = 1;
                    GameApp.Instance.Settings.Save();
                    GameApp.Instance.Settings.ApplyQualityAndAudio();
                    RefreshSettingsWidgets();
                }, null, BibleUiFactory.HexColor(BiblePalette.ActionLimeHex));

            AddSectionTitle(leftRt, "ÁUDIO");
            BuildSliderRow(leftRt, "Volume Mestre", 0f, 1f, settings.MasterVolume, BibleUiFactory.HexColor(BiblePalette.GreyHex), out _masterValLabel, val =>
            {
                if (GameApp.Instance == null) return;
                GameApp.Instance.Settings.MasterVolume = val;
                GameApp.Instance.Settings.Save();
                GameApp.Instance.Settings.ApplyQualityAndAudio();
                if (_masterValLabel != null) _masterValLabel.text = Mathf.RoundToInt(val * 100f) + "%";
            });
            BuildSliderRow(leftRt, "Música", 0f, 1f, settings.MusicVolume, BibleUiFactory.HexColor(BiblePalette.TemporalVioletHex), out _musicValLabel, val =>
            {
                if (GameApp.Instance == null) return;
                GameApp.Instance.Settings.MusicVolume = val;
                GameApp.Instance.Settings.Save();
                if (_musicValLabel != null) _musicValLabel.text = Mathf.RoundToInt(val * 100f) + "%";
            });
            BuildSliderRow(leftRt, "Efeitos (SFX)", 0f, 1f, settings.SfxVolume, BibleUiFactory.HexColor(BiblePalette.GoldRewardHex), out _sfxValLabel, val =>
            {
                if (GameApp.Instance == null) return;
                GameApp.Instance.Settings.SfxVolume = val;
                GameApp.Instance.Settings.Save();
                if (_sfxValLabel != null) _sfxValLabel.text = Mathf.RoundToInt(val * 100f) + "%";
            });

            AddSectionTitle(leftRt, "JOYSTICK VIRTUAL MOBILE");
            GameObject jRow = CreateHorizontalRow(leftRt, "JoystickRow", 50f, 10f);
            _joyAutoBtn = BibleUiFactory.CreatePremiumButton(
                jRow.transform, "BtnJoyAuto", "AUTO", _theme,
                BibleButtonStyle.ObsidianGold, 18f, () => SetJoystickMode(JoystickVisibilityMode.Auto),
                null, BibleUiFactory.HexColor(BiblePalette.GreyHex));
            _joyAlwaysBtn = BibleUiFactory.CreatePremiumButton(
                jRow.transform, "BtnJoyAlways", "SEMPRE VISÍVEL", _theme,
                BibleButtonStyle.ObsidianGold, 17f, () => SetJoystickMode(JoystickVisibilityMode.AlwaysShow),
                null, BibleUiFactory.HexColor(BiblePalette.GreyHex));
            _joyHiddenBtn = BibleUiFactory.CreatePremiumButton(
                jRow.transform, "BtnJoyHidden", "OCULTO", _theme,
                BibleButtonStyle.ObsidianGold, 18f, () => SetJoystickMode(JoystickVisibilityMode.Hidden),
                null, BibleUiFactory.HexColor(BiblePalette.GreyHex));

            AddSectionTitle(leftRt, "ACESSIBILIDADE & ESCALA HUD");
            _hudScaleSlider = BuildSliderRow(leftRt, "Escala da HUD", 0.8f, 1.4f, settings.HudScale, BibleUiFactory.HexColor(BiblePalette.ActionLimeHex), out _hudScaleValLabel, val =>
            {
                if (GameApp.Instance == null) return;
                float clamped = Mathf.Clamp(val, 0.8f, 1.4f);
                GameApp.Instance.Settings.HudScale = clamped;
                GameApp.Instance.Settings.Save();
                if (_hudScaleValLabel != null) _hudScaleValLabel.text = Mathf.RoundToInt(clamped * 100f) + "%";
            });

            _colorblindToggle = BibleUiFactory.CreateStyledToggle(leftRt, "ToggleColorblind", "Reforço para Daltonismo (Forma + Cor)", _theme, settings.ColorblindReinforcement, val =>
            {
                if (GameApp.Instance == null) return;
                GameApp.Instance.Settings.ColorblindReinforcement = val;
                GameApp.Instance.Settings.Save();
            });
            SetPreferredHeight(_colorblindToggle.gameObject, 40f);

            _reducedFlashToggle = BibleUiFactory.CreateStyledToggle(leftRt, "ToggleReducedFlash", "Flash Reduzido em Efeitos", _theme, settings.ReducedFlash, val =>
            {
                if (GameApp.Instance == null) return;
                GameApp.Instance.Settings.ReducedFlash = val;
                GameApp.Instance.Settings.Save();
            });
            SetPreferredHeight(_reducedFlashToggle.gameObject, 40f);

            // Right column: Privacy/Telemetry + Gem P&B vs Color preview
            GameObject rightCol = new GameObject("RightSettingsCol");
            rightCol.transform.SetParent(bodyRt, false);
            RectTransform rightRt = rightCol.AddComponent<RectTransform>();
            rightRt.anchorMin = new Vector2(0.50f, 0f);
            rightRt.anchorMax = new Vector2(1f, 1f);
            rightRt.offsetMin = new Vector2(14f, 0f);
            rightRt.offsetMax = Vector2.zero;

            VerticalLayoutGroup rvlg = rightCol.AddComponent<VerticalLayoutGroup>();
            rvlg.spacing = 18f;
            rvlg.childControlWidth = true;
            rvlg.childControlHeight = true;
            rvlg.childForceExpandWidth = true;
            rvlg.childForceExpandHeight = false;

            // Telemetry card
            Image privacyCard = BibleUiFactory.CreatePanel(
                rightRt,
                "PrivacyCard",
                _theme,
                Color.white,
                BibleUiFactory.HexColor("#D9A441", 0.42f));
            SetPreferredHeight(privacyCard.gameObject, 424f);
            VerticalLayoutGroup pvlg = privacyCard.gameObject.AddComponent<VerticalLayoutGroup>();
            pvlg.padding = new RectOffset(26, 26, 22, 22);
            pvlg.spacing = 13f;
            pvlg.childControlWidth = true;
            pvlg.childControlHeight = true;
            pvlg.childForceExpandWidth = true;
            pvlg.childForceExpandHeight = false;

            AddSectionTitle(privacyCard.rectTransform, "PRIVACIDADE / DADOS (TELEMETRIA LOCAL)");

            TextMeshProUGUI privDesc = BibleUiFactory.CreateLabel(
                privacyCard.rectTransform,
                "PrivacyDesc",
                "Coleta 100% offline em arquivo .jsonl local (zero rede, zero PII, sem nomes/IPs). Desativar interrompe imediatamente a gravação.",
                _theme,
                19f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.TopLeft,
                false,
                FontStyles.Normal);
            SetPreferredHeight(privDesc.gameObject, 78f);

            _telemetryToggle = BibleUiFactory.CreateStyledToggle(
                privacyCard.rectTransform,
                "ToggleTelemetryOptIn",
                "Telemetria Local Ativa (opt-out imediato)",
                _theme,
                settings.TelemetryOptIn,
                val =>
                {
                    if (GameApp.Instance == null) return;
                    GameApp.Instance.ApplyTelemetryOptIn(val);
                    if (_privacyFeedbackLabel != null)
                    {
                        _privacyFeedbackLabel.text = val ? "Telemetria local ativada." : "Opt-out ativo: gravação interrompida.";
                    }
                });
            SetPreferredHeight(_telemetryToggle.gameObject, 42f);

            _anonIdLabel = BibleUiFactory.CreateLabel(
                privacyCard.rectTransform,
                "AnonIdLabel",
                "ID Anônimo (rotação 30 dias): --",
                _theme,
                19f,
                BibleUiFactory.HexColor(BiblePalette.ArcturianoHex),
                TextAlignmentOptions.MidlineLeft,
                false,
                FontStyles.Bold);
            SetPreferredHeight(_anonIdLabel.gameObject, 32f);

            // 3 well-sized privacy buttons: ROTACIONAR ID, EXPORTAR LOGS (.JSONL), APAGAR LOGS
            GameObject privBtnRow = CreateHorizontalRow(privacyCard.rectTransform, "PrivacyButtonsRow", 54f, 10f);
            BibleUiFactory.CreatePremiumButton(
                privBtnRow.transform,
                "BtnRotateAnonId",
                "ROTACIONAR ID",
                _theme,
                BibleButtonStyle.ObsidianGold,
                16f,
                () =>
                {
                    if (GameApp.Instance == null) return;
                    GameApp.Instance.RotateAnonIdNow();
                    RefreshSettingsWidgets();
                    if (_privacyFeedbackLabel != null)
                    {
                        _privacyFeedbackLabel.text = "Novo UUIDv4 anônimo gerado com sucesso.";
                    }
                });
            BibleUiFactory.CreatePremiumButton(
                privBtnRow.transform,
                "BtnExportLogs",
                "EXPORTAR LOGS (.JSONL)",
                _theme,
                BibleButtonStyle.ObsidianGold,
                15f,
                () =>
                {
                    if (GameApp.Instance == null) return;
                    string exportedName;
                    bool ok = GameApp.Instance.ExportTelemetryLogs(out exportedName);
                    if (_privacyFeedbackLabel != null)
                    {
                        _privacyFeedbackLabel.text = ok
                            ? "Log exportado: " + exportedName
                            : "Nenhum log local disponível para exportar.";
                    }
                },
                null,
                BibleUiFactory.HexColor(BiblePalette.GreyHex));
            BibleUiFactory.CreatePremiumButton(
                privBtnRow.transform,
                "BtnDeleteLogs",
                "APAGAR LOGS",
                _theme,
                BibleButtonStyle.DangerGold,
                16f,
                () =>
                {
                    if (GameApp.Instance == null) return;
                    GameApp.Instance.DeleteTelemetryLogs();
                    if (_privacyFeedbackLabel != null)
                    {
                        _privacyFeedbackLabel.text = "Arquivos .jsonl locais removidos.";
                    }
                });

            _privacyFeedbackLabel = BibleUiFactory.CreateLabel(
                privacyCard.rectTransform,
                "PrivacyFeedback",
                "Sem envio externo. Controle total do jogador.",
                _theme,
                18f,
                BibleUiFactory.HexColor(BiblePalette.ActionLimeHex),
                TextAlignmentOptions.MidlineLeft,
                false,
                FontStyles.Italic);
            SetPreferredHeight(_privacyFeedbackLabel.gameObject, 34f);

            // Gem preview card (Color vs P&B)
            Image gemCard = BibleUiFactory.CreatePanel(
                rightRt,
                "GemPreviewCard",
                _theme,
                Color.white,
                BibleUiFactory.HexColor("#D9A441", 0.42f));
            SetPreferredHeight(gemCard.gameObject, 424f);
            VerticalLayoutGroup gvlg = gemCard.gameObject.AddComponent<VerticalLayoutGroup>();
            gvlg.padding = new RectOffset(26, 26, 22, 22);
            gvlg.spacing = 12f;
            gvlg.childControlWidth = true;
            gvlg.childControlHeight = true;
            gvlg.childForceExpandWidth = true;
            gvlg.childForceExpandHeight = false;

            AddSectionTitle(gemCard.rectTransform, "PRÉVIA DAS 6 GEMAS · COR vs P&B (DALTONISMO)");

            TextMeshProUGUI colorLbl = BibleUiFactory.CreateLabel(
                gemCard.rectTransform, "ColorRowTitle", "COR + FORMA (12h → 10h)", _theme, 17f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex), TextAlignmentOptions.MidlineLeft, true, FontStyles.Bold);
            SetPreferredHeight(colorLbl.gameObject, 26f);
            BuildGemPreviewRow(gemCard.rectTransform, "GemRowColor", false);

            TextMeshProUGUI bwLbl = BibleUiFactory.CreateLabel(
                gemCard.rectTransform, "BwRowTitle", "SIMULAÇÃO P&B (SILHUETA PURA)", _theme, 17f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex), TextAlignmentOptions.MidlineLeft, true, FontStyles.Bold);
            SetPreferredHeight(bwLbl.gameObject, 26f);
            BuildGemPreviewRow(gemCard.rectTransform, "GemRowGrayscale", true);

            RefreshSettingsWidgets();
        }

        private void BuildGemPreviewRow(Transform parent, string name, bool grayscale)
        {
            GameObject row = new GameObject(name);
            row.transform.SetParent(parent, false);
            SetPreferredHeight(row, 116f);

            HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            for (int i = 0; i < BiblePalette.Races.Length && i < 6; i++)
            {
                RaceDefinition race = BiblePalette.Races[i];
                GameObject slot = new GameObject("Slot_" + race.Id);
                slot.transform.SetParent(row.transform, false);

                VerticalLayoutGroup svlg = slot.AddComponent<VerticalLayoutGroup>();
                svlg.childAlignment = TextAnchor.MiddleCenter;
                svlg.spacing = 4f;
                svlg.childControlWidth = false;
                svlg.childControlHeight = false;
                svlg.childForceExpandWidth = false;
                svlg.childForceExpandHeight = false;

                BibleUiFactory.CreateGemBadge(slot.transform, "Badge", race, _theme, 72f, grayscale);

                TextMeshProUGUI tag = BibleUiFactory.CreateLabel(
                    slot.transform,
                    "Tag",
                    race.ClockPosition + " " + BibleUiFactory.GetGemShortTag(race.GemShape),
                    _theme,
                    14f,
                    grayscale ? BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex) : BibleUiFactory.HexColor(race.HexColor),
                    TextAlignmentOptions.Center,
                    true,
                    FontStyles.Bold);
                tag.textWrappingMode = TextWrappingModes.NoWrap;
                tag.rectTransform.sizeDelta = new Vector2(96f, 24f);
            }
        }

        private void BuildArchivePanel(Transform safeRoot)
        {
            Image overlay = CreateScreenBackdrop(safeRoot, "ArchivePanel", 0.95f);
            _archivePanel = overlay.gameObject;

            BuildModalHeader(
                overlay.transform,
                "ARQUIVO  ·  TRÊS ATOS",
                "Lore opcional dos Três Atos — fora da dorsal inicial",
                () => ShowPanel("home"));

            GameObject row = new GameObject("ActsRow");
            row.transform.SetParent(overlay.transform, false);
            RectTransform rowRt = row.AddComponent<RectTransform>();
            BibleUiFactory.StretchFull(rowRt, 48f, 120f, 48f, 146f);

            HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 24f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            BuildActCard(rowRt, "ATO I", "COALIZÃO EM QUEDA", BiblePalette.GreyHex,
                "Seis civilizações alienígenas chegam tarde para salvar um planeta à beira do colapso. Sem alternativa, erguem a Âncora Temporal na Base da Coalizão.");
            BuildActCard(rowRt, "ATO II", "CORREDOR DAS 10 ERAS", BiblePalette.GoldRewardHex,
                "Cada ofensiva avança pelo Portão Zero contra uma Era histórica — começando pela Era 1 Primitiva: rio à esquerda, estrada central, flanco elevado +1,5 m e 3 Grandes Fogueiras.");
            BuildActCard(rowRt, "ATO III", "VERDADE DA ÂNCORA", BiblePalette.TemporalVioletHex,
                "Recuar com Fragmentos fortalece o arsenal permanente entre incursões até que a Coalizão alcance o veredito final sobre o destino da Terra.");

            TextMeshProUGUI footnote = BibleUiFactory.CreateLabel(
                overlay.transform,
                "ArchiveFootnote",
                "Nota: conteúdo resumido em 1 tela para não interromper o loop Base -> Era 1 -> Retorno.",
                _theme,
                20f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.Center,
                false,
                FontStyles.Italic);
            footnote.rectTransform.anchorMin = new Vector2(0f, 0f);
            footnote.rectTransform.anchorMax = new Vector2(1f, 0f);
            footnote.rectTransform.offsetMin = new Vector2(40f, 34f);
            footnote.rectTransform.offsetMax = new Vector2(-40f, 84f);
        }

        private void BuildActCard(Transform parent, string numeral, string title, string accentHex, string body)
        {
            Color accent = BibleUiFactory.HexColor(accentHex);
            Image card = BibleUiFactory.CreatePanel(
                parent,
                "Card_" + numeral,
                _theme,
                Color.white,
                accent);

            VerticalLayoutGroup vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(32, 32, 36, 36);
            vlg.spacing = 22f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI numLbl = BibleUiFactory.CreateLabel(card.rectTransform, "Numeral", numeral, _theme, 52f, accent, TextAlignmentOptions.MidlineLeft, true, FontStyles.Bold);
            SetPreferredHeight(numLbl.gameObject, 70f);

            TextMeshProUGUI titleLbl = BibleUiFactory.CreateLabel(card.rectTransform, "Title", title, _theme, 28f, BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex), TextAlignmentOptions.MidlineLeft, true, FontStyles.Bold);
            SetPreferredHeight(titleLbl.gameObject, 64f);

            TextMeshProUGUI bodyLbl = BibleUiFactory.CreateLabel(card.rectTransform, "Body", body, _theme, 23f, BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex), TextAlignmentOptions.TopLeft, false, FontStyles.Normal);
            SetPreferredHeight(bodyLbl.gameObject, 340f);
        }

        private void BuildModalHeader(Transform parent, string title, string subtitle, UnityEngine.Events.UnityAction onBack)
        {
            GameObject header = new GameObject("Header");
            header.transform.SetParent(parent, false);
            RectTransform hRt = header.AddComponent<RectTransform>();
            hRt.anchorMin = new Vector2(0f, 1f);
            hRt.anchorMax = new Vector2(1f, 1f);
            hRt.pivot = new Vector2(0.5f, 1f);
            hRt.anchoredPosition = Vector2.zero;
            hRt.sizeDelta = new Vector2(0f, 94f);

            TextMeshProUGUI titleLbl = BibleUiFactory.CreateLabel(
                hRt, "Title", title, _theme, 38f,
                BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex), TextAlignmentOptions.MidlineLeft, true, FontStyles.Bold);
            titleLbl.rectTransform.anchorMin = new Vector2(0f, 0.42f);
            titleLbl.rectTransform.anchorMax = new Vector2(0.8f, 1f);
            titleLbl.rectTransform.offsetMin = new Vector2(36f, 0f);
            titleLbl.rectTransform.offsetMax = new Vector2(0f, -10f);

            TextMeshProUGUI subLbl = BibleUiFactory.CreateLabel(
                hRt, "Subtitle", subtitle, _theme, 19f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex), TextAlignmentOptions.MidlineLeft, false, FontStyles.Normal);
            subLbl.rectTransform.anchorMin = new Vector2(0f, 0f);
            subLbl.rectTransform.anchorMax = new Vector2(0.8f, 0.46f);
            subLbl.rectTransform.offsetMin = new Vector2(36f, 8f);
            subLbl.rectTransform.offsetMax = Vector2.zero;

            // Subtle gold divider rule under header
            Image rule = CreateHairline(hRt, "HeaderGoldRule", BibleUiFactory.HexColor("#D9A441", 0.45f));
            RectTransform rRt = rule.rectTransform;
            rRt.anchorMin = new Vector2(0f, 0f);
            rRt.anchorMax = new Vector2(1f, 0f);
            rRt.pivot = new Vector2(0.5f, 0f);
            rRt.offsetMin = new Vector2(32f, 0f);
            rRt.offsetMax = new Vector2(-32f, 1.5f);

            Button backBtn = BibleUiFactory.CreatePremiumButton(
                hRt, "BtnBack", "VOLTAR", _theme, BibleButtonStyle.ObsidianGold, 22f, onBack);
            RectTransform bRt = backBtn.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(1f, 0.5f);
            bRt.anchorMax = new Vector2(1f, 0.5f);
            bRt.pivot = new Vector2(1f, 0.5f);
            bRt.anchoredPosition = new Vector2(-36f, -2f);
            bRt.sizeDelta = new Vector2(180f, 54f);
        }

        private Slider BuildSliderRow(
            Transform parent,
            string title,
            float min,
            float max,
            float initial,
            Color fillColor,
            out TextMeshProUGUI valueLabel,
            UnityEngine.Events.UnityAction<float> onChanged)
        {
            GameObject row = new GameObject("SliderRow_" + title);
            row.transform.SetParent(parent, false);
            SetPreferredHeight(row, 48f);

            TextMeshProUGUI lbl = BibleUiFactory.CreateLabel(row.transform, "Title", title, _theme, 20f, BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex), TextAlignmentOptions.MidlineLeft, false, FontStyles.Normal);
            lbl.rectTransform.anchorMin = new Vector2(0f, 0f);
            lbl.rectTransform.anchorMax = new Vector2(0.32f, 1f);
            lbl.rectTransform.offsetMin = Vector2.zero;
            lbl.rectTransform.offsetMax = Vector2.zero;

            Slider slider = BibleUiFactory.CreateStyledSlider(row.transform, "Slider", _theme, min, max, initial, fillColor, onChanged);
            RectTransform sRt = slider.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.33f, 0f);
            sRt.anchorMax = new Vector2(0.84f, 1f);
            sRt.offsetMin = Vector2.zero;
            sRt.offsetMax = Vector2.zero;

            valueLabel = BibleUiFactory.CreateLabel(row.transform, "Value", Mathf.RoundToInt(initial * 100f) + "%", _theme, 20f, fillColor, TextAlignmentOptions.MidlineRight, true, FontStyles.Bold);
            valueLabel.rectTransform.anchorMin = new Vector2(0.85f, 0f);
            valueLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            valueLabel.rectTransform.offsetMin = Vector2.zero;
            valueLabel.rectTransform.offsetMax = Vector2.zero;
            return slider;
        }

        private void AddSectionTitle(Transform parent, string title)
        {
            TextMeshProUGUI lbl = BibleUiFactory.CreateLabel(
                parent,
                "Section_" + title,
                title,
                _theme,
                18f,
                BibleUiFactory.HexColor("#FFC94D"),
                TextAlignmentOptions.MidlineLeft,
                true,
                FontStyles.Bold);
            SetPreferredHeight(lbl.gameObject, 28f);
        }

        private void SetJoystickMode(JoystickVisibilityMode mode)
        {
            if (GameApp.Instance == null)
            {
                return;
            }

            GameApp.Instance.Settings.JoystickMode = mode;
            GameApp.Instance.Settings.Save();
            RefreshSettingsWidgets();
        }

        private void RefreshSettingsWidgets()
        {
            if (GameApp.Instance == null || GameApp.Instance.Settings == null)
            {
                return;
            }

            SettingsStore s = GameApp.Instance.Settings;
            Color lime = BibleUiFactory.HexColor(BiblePalette.ActionLimeHex);
            Color grey = BibleUiFactory.HexColor(BiblePalette.GreyHex);

            BibleUiFactory.ApplyPremiumButtonActiveState(_qualityMobileBtn, s.QualityIndex == 0, _theme, lime);
            BibleUiFactory.ApplyPremiumButtonActiveState(_qualityPcBtn, s.QualityIndex != 0, _theme, lime);

            BibleUiFactory.ApplyPremiumButtonActiveState(_joyAutoBtn, s.JoystickMode == JoystickVisibilityMode.Auto, _theme, grey);
            BibleUiFactory.ApplyPremiumButtonActiveState(_joyAlwaysBtn, s.JoystickMode == JoystickVisibilityMode.AlwaysShow, _theme, grey);
            BibleUiFactory.ApplyPremiumButtonActiveState(_joyHiddenBtn, s.JoystickMode == JoystickVisibilityMode.Hidden, _theme, grey);

            if (_masterValLabel != null) _masterValLabel.text = Mathf.RoundToInt(s.MasterVolume * 100f) + "%";
            if (_musicValLabel != null) _musicValLabel.text = Mathf.RoundToInt(s.MusicVolume * 100f) + "%";
            if (_sfxValLabel != null) _sfxValLabel.text = Mathf.RoundToInt(s.SfxVolume * 100f) + "%";

            if (_hudScaleSlider != null) _hudScaleSlider.SetValueWithoutNotify(s.HudScale);
            if (_hudScaleValLabel != null) _hudScaleValLabel.text = Mathf.RoundToInt(s.HudScale * 100f) + "%";

            if (_telemetryToggle != null) _telemetryToggle.SetIsOnWithoutNotify(s.TelemetryOptIn);
            if (_colorblindToggle != null) _colorblindToggle.SetIsOnWithoutNotify(s.ColorblindReinforcement);
            if (_reducedFlashToggle != null) _reducedFlashToggle.SetIsOnWithoutNotify(s.ReducedFlash);

            if (_anonIdLabel != null)
            {
                string shortId = !string.IsNullOrEmpty(s.AnonPlayerId) && s.AnonPlayerId.Length >= 8
                    ? s.AnonPlayerId.Substring(0, 8) + "..."
                    : s.AnonPlayerId;
                _anonIdLabel.text = "ID Anônimo (rotação 30d): " + shortId;
            }
        }

        private Image CreateScreenBackdrop(Transform parent, string name, float alpha)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            BibleUiFactory.StretchFull(rt);
            Image img = go.AddComponent<Image>();
            img.color = BibleUiFactory.HexColor(BiblePalette.BgNightHex, alpha);
            return img;
        }

        private Image CreateBadgePlate(Transform parent, string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            Image img = go.AddComponent<Image>();
            Sprite sprite = _theme != null
                ? (_theme.BadgePillSprite != null ? _theme.BadgePillSprite : _theme.PanelFrameSprite)
                : null;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
                img.color = Color.white;
            }
            else
            {
                img.color = BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.92f);
            }
            img.raycastTarget = false;
            return img;
        }

        private static Image CreateHairline(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            Image img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private Sprite GetRaceGemSprite(int raceIndex)
        {
            if (_theme == null || BiblePalette.Races == null || raceIndex < 0 || raceIndex >= BiblePalette.Races.Length)
            {
                return null;
            }

            return _theme.GetGemSprite(BiblePalette.Races[raceIndex].GemShape);
        }

        private static GameObject CreateHorizontalRow(Transform parent, string name, float height, float spacing)
        {
            GameObject row = new GameObject(name);
            row.transform.SetParent(parent, false);
            SetPreferredHeight(row, height);
            HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = spacing;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
            return row;
        }

        private static void SetPreferredHeight(GameObject go, float height)
        {
            LayoutElement le = go.GetComponent<LayoutElement>();
            if (le == null)
            {
                le = go.AddComponent<LayoutElement>();
            }
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleHeight = 0f;
        }

        private static void SetPreferredWidth(GameObject go, float width, float height)
        {
            RectTransform rt = go.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.sizeDelta = new Vector2(width, height);
            }
            LayoutElement le = go.GetComponent<LayoutElement>();
            if (le == null)
            {
                le = go.AddComponent<LayoutElement>();
            }
            le.preferredWidth = width;
            le.minWidth = width;
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleWidth = 0f;
            le.flexibleHeight = 0f;
        }

        private static string FormatUnlockBadge(RaceDefinition race)
        {
            bool unlocked = (GameApp.HasInstance && GameApp.Instance.Progress != null && GameApp.Instance.Progress.Data != null)
                ? GameApp.Instance.Progress.Data.IsHeroUnlocked(race.Id)
                : (race.Id == "grey");
            return unlocked ? "JOGÁVEL · SOLO" : "EM BREVE";
        }

        private static Color ResolveUnlockColor(RaceDefinition race)
        {
            return race.Id == "grey"
                ? BibleUiFactory.HexColor(BiblePalette.ActionLimeHex)
                : BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex);
        }

        private static Texture2D BuildVignetteTexture()
        {
            const int w = 128;
            const int h = 72;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;

            Color night = BibleUiFactory.HexColor(BiblePalette.BgNightHex);
            Color[] pixels = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                float ny = y / (float)(h - 1);
                float bottomAlpha = Mathf.SmoothStep(0.86f, 0f, Mathf.Clamp01(ny / 0.18f));
                for (int x = 0; x < w; x++)
                {
                    float nx = x / (float)(w - 1);
                    float edgeX = Mathf.Min(nx, 1f - nx);
                    float edgeAlpha = Mathf.SmoothStep(0.16f, 0f, Mathf.Clamp01(edgeX / 0.10f));

                    float dx = (nx - 0.512f) / 0.16f;
                    float dy = (ny - 0.80f) / 0.18f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float logoHaloAlpha = Mathf.SmoothStep(0.26f, 0f, Mathf.Clamp01(dist));

                    float a = Mathf.Clamp01(Mathf.Max(bottomAlpha, Mathf.Max(edgeAlpha, logoHaloAlpha)));
                    pixels[y * w + x] = new Color(night.r, night.g, night.b, a);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            return tex;
        }
    }
}
