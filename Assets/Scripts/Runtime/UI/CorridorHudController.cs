using System.Collections.Generic;
using System.Globalization;
using ChronoCoalition.Core;
using ChronoCoalition.Core.Combat;
using ChronoCoalition.Runtime.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChronoCoalition.Runtime
{
    public class CorridorHudController : MonoBehaviour
    {
        private BibleThemeAssets _theme;
        private Canvas _canvas;
        private RectTransform _safeRoot;
        private GreyTestController _player;
        private VirtualJoystickUI _joystick;
        private bool _isEra1;

        private RectTransform _topLeftRoot;
        private RectTransform _topCenterRoot;
        private RectTransform _topRightRoot;
        private RectTransform _bottomLeftRoot;
        private RectTransform _bottomRightRoot;
        private RectTransform _activeCardsStripRoot;

        private TextMeshProUGUI _zoneLabel;
        private TextMeshProUGUI _fpsLabel;
        private Button _interactButton;
        private TextMeshProUGUI _interactLabel;
        private GameObject _pauseModal;
        private Button _pauseJoyToggleBtn;
        private GameObject _stationModal;
        private TextMeshProUGUI _stationTitle;
        private TextMeshProUGUI _stationSubtitle;

        // Era 1 combat HUD widgets
        private Era1RunManager _boundRunManager;
        private DraftModalController _draftModal;
        private RunResultModalController _resultModal;

        private Image _heroHpFill;
        private TextMeshProUGUI _heroHpValueLabel;
        private Image _anchorHpFill;
        private TextMeshProUGUI _anchorHpValueLabel;

        private TextMeshProUGUI _towersRemainingLabel;
        private readonly Image[] _towerPips = new Image[3];
        private readonly TextMeshProUGUI[] _towerPipLabels = new TextMeshProUGUI[3];
        private Image _tugProgressFill;
        private TextMeshProUGUI _enemiesKilledLabel;

        private Transform _activeCardsContainer;
        private readonly List<GameObject> _activeCardBadges = new List<GameObject>(6);
        private int _lastPickedCardCount = -1;

        private Button _repulseButton;
        private RectTransform _repulseCooldownOverlay;
        private TextMeshProUGUI _repulseStatusLabel;

        // Cached values to prevent per-frame string allocations
        private int _lastHeroHp = -1;
        private int _lastHeroMaxHp = -1;
        private int _lastAnchorHp = -1;
        private int _lastAnchorMaxHp = -1;
        private int _lastTowersRemaining = -1;
        private int _lastEnemiesKilled = -1;
        private int _lastRepulseTenths = -999;
        private readonly bool[] _lastTowerDestroyed = new bool[3];
        private bool _towerPipInitialized;

        private BaseStationTrigger[] _stations = new BaseStationTrigger[0];
        private BaseStationTrigger _nearestStation;
        private BaseStationTrigger _lastZoneStation;
        private bool _zoneStationInit;
        private string _lastZoneText;
        private BaseStationTrigger _lastInteractStation;
        private bool _interactLabelInit;
        private float _fpsRefreshTimer;
        private bool _pauseOpen;
        private bool _wasRecordingVideo;

        public VirtualJoystickUI Joystick => _joystick;
        public static bool IsBottomRightLegendOccupied { get; private set; }
        public bool IsPauseOpen => _pauseOpen;
        public DraftModalController DraftModal => _draftModal;
        public RunResultModalController ResultModal => _resultModal;

        private bool IsCombatModalOpen =>
            (_draftModal != null && _draftModal.IsOpen) ||
            (_resultModal != null && _resultModal.IsOpen) ||
            (_boundRunManager != null && (_boundRunManager.IsDraftOpen || _boundRunManager.IsRunEnded));

        private void Start()
        {
            GameApp app = GameApp.Instance;
            _theme = app != null && app.Theme != null ? app.Theme : BibleThemeAssets.Load();
            _isEra1 = SceneManager.GetActiveScene().name == SceneNames.Era01Primitiva;
            IsBottomRightLegendOccupied = _isEra1;

            _player = FindFirstObjectByType<GreyTestController>();
            _stations = FindObjectsByType<BaseStationTrigger>(FindObjectsSortMode.None);

            BuildHud();
            ApplySettings();

            if (_player != null && _player.InputSource != null)
            {
                _player.InputSource.SetVirtualJoystick(_joystick);
            }

            if (app != null && app.Settings != null)
            {
                app.Settings.OnSettingsChanged += ApplySettings;
            }

            if (_isEra1)
            {
                AttachCombatModals();
                TryBindRunManager();
            }

            BaseStationTrigger.OnStationInteracted += HandleStationInteracted;
        }

        private void OnDestroy()
        {
            IsBottomRightLegendOccupied = false;
            if (GameApp.HasInstance && GameApp.Instance.Settings != null)
            {
                GameApp.Instance.Settings.OnSettingsChanged -= ApplySettings;
            }

            UnbindRunManager();
            BaseStationTrigger.OnStationInteracted -= HandleStationInteracted;
        }

        private void Update()
        {
            if (_player == null)
            {
                _player = FindFirstObjectByType<GreyTestController>();
                if (_player != null && _player.InputSource != null && _joystick != null)
                {
                    _player.InputSource.SetVirtualJoystick(_joystick);
                }
            }

            if (_isEra1)
            {
                if (_boundRunManager == null && Era1RunManager.Instance != null)
                {
                    TryBindRunManager();
                }

                if (IsCombatModalOpen && _pauseOpen)
                {
                    OpenPauseMenu(false);
                }

                UpdateCombatHud();
            }
            else
            {
                UpdateNearestStation();
            }

            UpdateZoneAndFps();
            HandleShortcuts();
            RefreshJoystickVisibility();
            if (_isEra1)
            {
                PositionActiveCardsStrip();
            }
        }

        public void SetShowcaseJoystick(Vector2 value, bool visible)
        {
            if (_joystick != null)
            {
                _joystick.SetSyntheticVisual(value, visible);
            }
        }

        public void ClearShowcaseJoystick()
        {
            if (_joystick != null)
            {
                _joystick.ClearSyntheticVisual();
            }

            RefreshJoystickVisibility();
        }

        public void TriggerReturnToBase()
        {
            OpenPauseMenu(false);

            if (_isEra1 && _boundRunManager != null)
            {
                _boundRunManager.TriggerReturnToBase();
                return;
            }

            Time.timeScale = 1f;
            GameApp app = GameApp.Instance;
            if (app != null)
            {
                if (_isEra1 && app.IsRunActive)
                {
                    app.EndEraRun("voluntary_retreat", 0, 1f, 1f);
                }

                if (app.Flow != null)
                {
                    app.Flow.LoadScene(SceneNames.CoalitionBase);
                }
            }
        }

        public void TriggerGoToMainMenu()
        {
            OpenPauseMenu(false);
            Time.timeScale = 1f;

            GameApp app = GameApp.Instance;
            if (app != null)
            {
                if (_isEra1 && app.IsRunActive)
                {
                    int towers = _boundRunManager != null && _boundRunManager.TugOfWar != null ? _boundRunManager.TugOfWar.TowersDestroyed : 0;
                    float heroPct = _boundRunManager != null && _boundRunManager.Hero != null ? _boundRunManager.Hero.HpPercent : 1f;
                    float anchorPct = _boundRunManager != null && _boundRunManager.Anchor != null ? _boundRunManager.Anchor.HpPercent : 1f;
                    app.EndEraRun("abandoned", towers, heroPct, anchorPct);
                }

                if (_isEra1 && _boundRunManager != null && _boundRunManager.Draft != null)
                {
                    _boundRunManager.Draft.ResetRunPowers();
                }

                if (app.Flow != null)
                {
                    app.Flow.LoadScene(SceneNames.MainMenu);
                }
            }
        }

        public void OpenPauseMenu(bool open)
        {
            if (open && _isEra1 && IsCombatModalOpen)
            {
                return;
            }

            _pauseOpen = open;
            if (_pauseModal != null)
            {
                _pauseModal.SetActive(open);
            }

            if (_stationModal != null && open)
            {
                _stationModal.SetActive(false);
            }

            if (_player != null)
            {
                _player.SetFrozen(open);
            }

            UpdatePauseJoystickToggleLabel();
        }

        public void CloseStationModal()
        {
            if (_stationModal != null)
            {
                _stationModal.SetActive(false);
            }

            if (_player != null && !_pauseOpen)
            {
                _player.SetFrozen(false);
            }
        }

        private void BuildHud()
        {
            _canvas = BibleUiFactory.CreateCanvas("CorridorHudCanvas", 50);
            _safeRoot = BibleUiFactory.CreateSafeAreaRoot(_canvas.transform, 18f);

            if (_isEra1)
            {
                BuildTopLeftEra1(_safeRoot);
                BuildTopCenterEra1(_safeRoot);
            }
            else
            {
                BuildTopLeftBase(_safeRoot);
                BuildTopCenterBase(_safeRoot);
            }

            BuildTopRight(_safeRoot);
            BuildBottomLeft(_safeRoot);

            if (_isEra1)
            {
                BuildActiveCardsStrip(_safeRoot);
                BuildBottomRightEra1(_safeRoot);
            }
            else
            {
                BuildBottomRightBase(_safeRoot);
            }

            BuildPauseModal(_safeRoot);
            if (!_isEra1)
            {
                BuildStationModal(_safeRoot);
            }
        }

        private void AttachCombatModals()
        {
            _draftModal = FindFirstObjectByType<DraftModalController>();
            if (_draftModal == null)
            {
                GameObject draftHost = new GameObject("DraftModalHost");
                draftHost.transform.SetParent(_safeRoot, false);
                _draftModal = draftHost.AddComponent<DraftModalController>();
            }
            _draftModal.Initialize(_safeRoot, _theme, _boundRunManager);

            _resultModal = FindFirstObjectByType<RunResultModalController>();
            if (_resultModal == null)
            {
                GameObject resultHost = new GameObject("RunResultModalHost");
                resultHost.transform.SetParent(_safeRoot, false);
                _resultModal = resultHost.AddComponent<RunResultModalController>();
            }
            _resultModal.Initialize(_safeRoot, _theme, _boundRunManager);
        }

        private void TryBindRunManager()
        {
            Era1RunManager mgr = Era1RunManager.Instance;
            if (mgr == null || mgr == _boundRunManager)
            {
                return;
            }

            UnbindRunManager();
            _boundRunManager = mgr;
            _boundRunManager.OnDraftOpened += HandleDraftOpened;
            _boundRunManager.OnDraftPicked += HandleDraftPicked;
            _boundRunManager.OnRunFinished += HandleRunFinished;

            if (_draftModal != null) _draftModal.SetRunManager(_boundRunManager);
            if (_resultModal != null) _resultModal.SetRunManager(_boundRunManager);

            _lastPickedCardCount = -1;
            _towerPipInitialized = false;
            UpdateCombatHud();

            // Sync if a modal opened before HUD completed Start()
            if (_boundRunManager.IsRunEnded && _boundRunManager.TugOfWar != null && _resultModal != null)
            {
                _resultModal.ShowResult(_boundRunManager.TugOfWar.Outcome, _boundRunManager);
            }
            else if (_boundRunManager.IsDraftOpen && _draftModal != null)
            {
                DraftPowerDefinition[] copy = CopyCurrentOffer(_boundRunManager);
                if (copy != null && copy.Length > 0)
                {
                    _draftModal.ShowOffer(copy, _boundRunManager.CurrentDraftIndex);
                }
            }
        }

        private void UnbindRunManager()
        {
            if (_boundRunManager == null)
            {
                return;
            }

            _boundRunManager.OnDraftOpened -= HandleDraftOpened;
            _boundRunManager.OnDraftPicked -= HandleDraftPicked;
            _boundRunManager.OnRunFinished -= HandleRunFinished;
            _boundRunManager = null;
        }

        private void HandleDraftOpened(DraftPowerDefinition[] offer, int draftIndex)
        {
            if (_pauseOpen)
            {
                OpenPauseMenu(false);
            }

            if (_draftModal != null)
            {
                _draftModal.ShowOffer(offer, draftIndex);
            }
        }

        private void HandleDraftPicked(DraftPowerDefinition picked)
        {
            if (_draftModal != null)
            {
                _draftModal.Hide();
            }

            _lastPickedCardCount = -1;
            RefreshActiveCardsStrip();
        }

        private void HandleRunFinished(RunOutcome outcome)
        {
            if (_pauseOpen)
            {
                OpenPauseMenu(false);
            }

            if (_draftModal != null)
            {
                _draftModal.Hide();
            }

            if (_resultModal != null)
            {
                _resultModal.ShowResult(outcome, _boundRunManager);
            }
        }

        private void ApplyPillPanel(Image panel, Color fillColor)
        {
            if (panel == null)
            {
                return;
            }

            Sprite pill = _theme != null
                ? (_theme.BadgePillSprite != null ? _theme.BadgePillSprite : _theme.PanelFrameSprite)
                : null;
            if (pill != null)
            {
                panel.sprite = pill;
                panel.type = pill.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            }

            panel.color = fillColor;
        }

        private void BuildTopLeftBase(Transform safeRoot)
        {
            Image panel = BibleUiFactory.CreatePanel(
                safeRoot,
                "TopLeftInfo",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.90f),
                BibleUiFactory.HexColor(BiblePalette.AnunakiHex, 0.65f));
            ApplyPillPanel(panel, BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.90f));
            _topLeftRoot = panel.rectTransform;
            _topLeftRoot.anchorMin = new Vector2(0f, 1f);
            _topLeftRoot.anchorMax = new Vector2(0f, 1f);
            _topLeftRoot.pivot = new Vector2(0f, 1f);
            _topLeftRoot.anchoredPosition = Vector2.zero;
            _topLeftRoot.sizeDelta = new Vector2(460f, 102f);

            TextMeshProUGUI title = BibleUiFactory.CreateLabel(_topLeftRoot, "SceneTitle", "BASE DA COALIZÃO", _theme, 24f, BibleUiFactory.HexColor(BiblePalette.GreyHex), TextAlignmentOptions.MidlineLeft, true, FontStyles.Bold);
            title.rectTransform.anchorMin = new Vector2(0f, 1f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.offsetMin = new Vector2(18f, -38f);
            title.rectTransform.offsetMax = new Vector2(-18f, -8f);

            _zoneLabel = BibleUiFactory.CreateLabel(_topLeftRoot, "ZoneLabel", "Ponte de Preparação · Âncora Temporal", _theme, 20f, BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex), TextAlignmentOptions.MidlineLeft, false, FontStyles.Bold);
            _zoneLabel.enableAutoSizing = true;
            _zoneLabel.fontSizeMin = 14f;
            _zoneLabel.fontSizeMax = 20f;
            _zoneLabel.textWrappingMode = TextWrappingModes.NoWrap;
            _zoneLabel.rectTransform.anchorMin = new Vector2(0f, 1f);
            _zoneLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            _zoneLabel.rectTransform.offsetMin = new Vector2(18f, -68f);
            _zoneLabel.rectTransform.offsetMax = new Vector2(-18f, -40f);

            TextMeshProUGUI hint = BibleUiFactory.CreateLabel(_topLeftRoot, "HintLabel", "[WASD / Setas / Mouse Dir. / Joystick]", _theme, 15f, BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex), TextAlignmentOptions.MidlineLeft, false, FontStyles.Normal);
            hint.rectTransform.anchorMin = new Vector2(0f, 1f);
            hint.rectTransform.anchorMax = new Vector2(1f, 1f);
            hint.rectTransform.offsetMin = new Vector2(18f, -94f);
            hint.rectTransform.offsetMax = new Vector2(-18f, -70f);
        }

        private void BuildTopLeftEra1(Transform safeRoot)
        {
            Image panel = BibleUiFactory.CreatePanel(
                safeRoot,
                "TopLeftCombatInfo",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.92f),
                BibleUiFactory.HexColor(BiblePalette.AnunakiHex, 0.85f));
            ApplyPillPanel(panel, BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.92f));
            _topLeftRoot = panel.rectTransform;
            _topLeftRoot.anchorMin = new Vector2(0f, 1f);
            _topLeftRoot.anchorMax = new Vector2(0f, 1f);
            _topLeftRoot.pivot = new Vector2(0f, 1f);
            _topLeftRoot.anchoredPosition = Vector2.zero;
            _topLeftRoot.sizeDelta = new Vector2(448f, 130f);

            // Grey hexagonal gem
            Sprite greyGem = _theme != null ? _theme.GetGemSprite(GemShape.Hexagon) : null;
            GameObject gemGo = new GameObject("GreyGem");
            gemGo.transform.SetParent(_topLeftRoot, false);
            RectTransform gemRt = gemGo.AddComponent<RectTransform>();
            gemRt.anchorMin = new Vector2(0f, 1f);
            gemRt.anchorMax = new Vector2(0f, 1f);
            gemRt.pivot = new Vector2(0f, 1f);
            gemRt.anchoredPosition = new Vector2(14f, -14f);
            gemRt.sizeDelta = new Vector2(44f, 44f);
            Image gemImg = gemGo.AddComponent<Image>();
            gemImg.preserveAspect = true;
            gemImg.raycastTarget = false;
            gemImg.sprite = greyGem != null ? greyGem : (_theme != null ? _theme.CircleSprite : null);
            gemImg.color = greyGem != null ? Color.white : BibleUiFactory.HexColor(BiblePalette.GreyHex);

            TextMeshProUGUI title = BibleUiFactory.CreateLabel(
                _topLeftRoot,
                "SceneTitle",
                "ERA 1  ·  PRIMITIVA",
                _theme,
                21f,
                BibleUiFactory.HexColor(BiblePalette.GoldRewardHex),
                TextAlignmentOptions.MidlineLeft,
                true,
                FontStyles.Bold);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.rectTransform.anchorMin = new Vector2(0f, 1f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.offsetMin = new Vector2(66f, -36f);
            title.rectTransform.offsetMax = new Vector2(-16f, -10f);

            _zoneLabel = BibleUiFactory.CreateLabel(
                _topLeftRoot,
                "ZoneLabel",
                "Estrada Inicial (Ponte → T1)",
                _theme,
                14f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.MidlineLeft,
                false,
                FontStyles.Normal);
            _zoneLabel.enableAutoSizing = true;
            _zoneLabel.fontSizeMin = 11f;
            _zoneLabel.fontSizeMax = 14f;
            _zoneLabel.textWrappingMode = TextWrappingModes.NoWrap;
            _zoneLabel.rectTransform.anchorMin = new Vector2(0f, 1f);
            _zoneLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            _zoneLabel.rectTransform.offsetMin = new Vector2(66f, -56f);
            _zoneLabel.rectTransform.offsetMax = new Vector2(-16f, -36f);

            BuildHudBarRow(
                _topLeftRoot,
                "HeroHpRow",
                -66f,
                "VIDA GREY",
                "150 / 150",
                BibleUiFactory.HexColor(BiblePalette.GreyHex),
                out _heroHpFill,
                out _heroHpValueLabel);

            BuildHudBarRow(
                _topLeftRoot,
                "AnchorHpRow",
                -97f,
                "ÂNCORA",
                "1000 / 1000",
                BibleUiFactory.HexColor(BiblePalette.ArcturianoHex),
                out _anchorHpFill,
                out _anchorHpValueLabel);
        }

        private void BuildHudBarRow(
            Transform parent,
            string name,
            float topOffsetY,
            string labelText,
            string initialValue,
            Color fillColor,
            out Image fillImage,
            out TextMeshProUGUI valueLabel)
        {
            GameObject row = new GameObject(name);
            row.transform.SetParent(parent, false);
            RectTransform rt = row.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.offsetMin = new Vector2(16f, topOffsetY - 24f);
            rt.offsetMax = new Vector2(-16f, topOffsetY);

            TextMeshProUGUI caption = BibleUiFactory.CreateLabel(
                rt,
                "Caption",
                labelText,
                _theme,
                12f,
                BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex, 0.90f),
                TextAlignmentOptions.MidlineLeft,
                true,
                FontStyles.Bold);
            caption.textWrappingMode = TextWrappingModes.NoWrap;
            caption.rectTransform.anchorMin = new Vector2(0f, 0f);
            caption.rectTransform.anchorMax = new Vector2(0f, 1f);
            caption.rectTransform.offsetMin = Vector2.zero;
            caption.rectTransform.offsetMax = new Vector2(90f, 0f);

            Image track = BibleUiFactory.CreatePanel(
                rt,
                "Track",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.95f),
                BibleUiFactory.HexColor(BiblePalette.BorderSlateHex, 0.85f),
                false);
            RectTransform trRt = track.rectTransform;
            trRt.anchorMin = new Vector2(0f, 0.5f);
            trRt.anchorMax = new Vector2(1f, 0.5f);
            trRt.offsetMin = new Vector2(94f, -8f);
            trRt.offsetMax = new Vector2(-88f, 8f);

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(trRt, false);
            RectTransform fillRt = fillGo.AddComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(1f, 1f);
            fillRt.offsetMin = new Vector2(2f, 2f);
            fillRt.offsetMax = new Vector2(-2f, -2f);
            fillImage = fillGo.AddComponent<Image>();
            fillImage.color = fillColor;
            fillImage.raycastTarget = false;

            valueLabel = BibleUiFactory.CreateLabel(
                rt,
                "Value",
                initialValue,
                _theme,
                12f,
                BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex),
                TextAlignmentOptions.MidlineRight,
                true,
                FontStyles.Bold);
            valueLabel.enableAutoSizing = true;
            valueLabel.fontSizeMin = 9f;
            valueLabel.fontSizeMax = 12f;
            valueLabel.textWrappingMode = TextWrappingModes.NoWrap;
            valueLabel.rectTransform.anchorMin = new Vector2(1f, 0f);
            valueLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            valueLabel.rectTransform.offsetMin = new Vector2(-84f, 0f);
            valueLabel.rectTransform.offsetMax = Vector2.zero;
        }

        private void BuildTopCenterEra1(Transform safeRoot)
        {
            Image panel = BibleUiFactory.CreatePanel(
                safeRoot,
                "TopCenterTugOfWar",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.92f),
                BibleUiFactory.HexColor(BiblePalette.AnunakiHex, 0.85f));
            ApplyPillPanel(panel, BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.92f));
            _topCenterRoot = panel.rectTransform;
            _topCenterRoot.anchorMin = new Vector2(0.5f, 1f);
            _topCenterRoot.anchorMax = new Vector2(0.5f, 1f);
            _topCenterRoot.pivot = new Vector2(0.5f, 1f);
            _topCenterRoot.anchoredPosition = Vector2.zero;
            _topCenterRoot.sizeDelta = new Vector2(382f, 96f);

            _towersRemainingLabel = BibleUiFactory.CreateLabel(
                _topCenterRoot,
                "TowersRemainingLabel",
                "TORRES RESTANTES: 3/3",
                _theme,
                17f,
                BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex),
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            _towersRemainingLabel.textWrappingMode = TextWrappingModes.NoWrap;
            _towersRemainingLabel.rectTransform.anchorMin = new Vector2(0f, 1f);
            _towersRemainingLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            _towersRemainingLabel.rectTransform.offsetMin = new Vector2(14f, -30f);
            _towersRemainingLabel.rectTransform.offsetMax = new Vector2(-14f, -7f);

            // 3 tower status pips: T1 / T2 / T3
            GameObject pipsRow = new GameObject("TowerPipsRow");
            pipsRow.transform.SetParent(_topCenterRoot, false);
            RectTransform pipsRt = pipsRow.AddComponent<RectTransform>();
            pipsRt.anchorMin = new Vector2(0.5f, 1f);
            pipsRt.anchorMax = new Vector2(0.5f, 1f);
            pipsRt.pivot = new Vector2(0.5f, 1f);
            pipsRt.anchoredPosition = new Vector2(0f, -32f);
            pipsRt.sizeDelta = new Vector2(236f, 22f);

            HorizontalLayoutGroup hlg = pipsRow.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            for (int i = 0; i < 3; i++)
            {
                Image pip = BibleUiFactory.CreatePanel(
                    pipsRow.transform,
                    "TowerPip_T" + (i + 1),
                    _theme,
                    BibleUiFactory.HexColor(BiblePalette.DangerOrangeHex, 0.96f),
                    BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.85f),
                    false);
                pip.rectTransform.sizeDelta = new Vector2(68f, 20f);

                TextMeshProUGUI pipText = BibleUiFactory.CreateLabel(
                    pip.transform,
                    "Label",
                    "T" + (i + 1),
                    _theme,
                    12f,
                    BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex),
                    TextAlignmentOptions.Center,
                    true,
                    FontStyles.Bold);
                BibleUiFactory.StretchFull(pipText.rectTransform);

                _towerPips[i] = pip;
                _towerPipLabels[i] = pipText;
            }

            // Thin advance bar (Progress01)
            Image track = BibleUiFactory.CreatePanel(
                _topCenterRoot,
                "TugProgressTrack",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.95f),
                BibleUiFactory.HexColor(BiblePalette.BorderSlateHex, 0.85f),
                false);
            RectTransform trRt = track.rectTransform;
            trRt.anchorMin = new Vector2(0f, 1f);
            trRt.anchorMax = new Vector2(1f, 1f);
            trRt.offsetMin = new Vector2(24f, -68f);
            trRt.offsetMax = new Vector2(-24f, -59f);

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(trRt, false);
            RectTransform fillRt = fillGo.AddComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(0f, 1f);
            fillRt.offsetMin = new Vector2(1f, 1f);
            fillRt.offsetMax = new Vector2(-1f, -1f);
            _tugProgressFill = fillGo.AddComponent<Image>();
            _tugProgressFill.color = BibleUiFactory.HexColor(BiblePalette.GreyHex);
            _tugProgressFill.raycastTarget = false;

            _enemiesKilledLabel = BibleUiFactory.CreateLabel(
                _topCenterRoot,
                "EnemiesKilledLabel",
                "INIMIGOS CONTIDOS: 0",
                _theme,
                12f,
                BibleUiFactory.HexColor(BiblePalette.TextSecondaryHex),
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            _enemiesKilledLabel.textWrappingMode = TextWrappingModes.NoWrap;
            _enemiesKilledLabel.rectTransform.anchorMin = new Vector2(0f, 0f);
            _enemiesKilledLabel.rectTransform.anchorMax = new Vector2(1f, 0f);
            _enemiesKilledLabel.rectTransform.offsetMin = new Vector2(16f, 6f);
            _enemiesKilledLabel.rectTransform.offsetMax = new Vector2(-16f, 25f);
        }

        private void BuildTopRight(Transform safeRoot)
        {
            GameObject group = new GameObject("TopRightControls");
            group.transform.SetParent(safeRoot, false);
            _topRightRoot = group.AddComponent<RectTransform>();
            _topRightRoot.anchorMin = new Vector2(1f, 1f);
            _topRightRoot.anchorMax = new Vector2(1f, 1f);
            _topRightRoot.pivot = new Vector2(1f, 1f);
            _topRightRoot.anchoredPosition = Vector2.zero;
            _topRightRoot.sizeDelta = new Vector2(_isEra1 ? 508f : 386f, 58f);

            HorizontalLayoutGroup hlg = group.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.UpperRight;
            hlg.childControlWidth = false;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            Image fpsPanel = BibleUiFactory.CreatePanel(
                _topRightRoot,
                "FpsPanel",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.90f),
                BibleUiFactory.HexColor(BiblePalette.AnunakiHex, 0.65f));
            ApplyPillPanel(fpsPanel, BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.90f));
            fpsPanel.rectTransform.sizeDelta = new Vector2(134f, 54f);
            _fpsLabel = BibleUiFactory.CreateLabel(fpsPanel.transform, "FpsText", "-- FPS", _theme, 19f, BibleUiFactory.HexColor(BiblePalette.ActionLimeHex), TextAlignmentOptions.Center, true, FontStyles.Bold);
            _fpsLabel.enableAutoSizing = true;
            _fpsLabel.fontSizeMin = 13f;
            _fpsLabel.fontSizeMax = 19f;
            _fpsLabel.textWrappingMode = TextWrappingModes.NoWrap;
            BibleUiFactory.StretchFull(_fpsLabel.rectTransform, 6f, 2f, 6f, 2f);

            if (_isEra1)
            {
                Button backBtn = BibleUiFactory.CreatePremiumButton(
                    _topRightRoot,
                    "BtnReturnBase",
                    "VOLTAR À BASE [B]",
                    _theme,
                    BibleButtonStyle.ObsidianGold,
                    15f,
                    TriggerReturnToBase);
                backBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(196f, 54f);
            }

            Button menuBtn = BibleUiFactory.CreatePremiumButton(
                _topRightRoot,
                "BtnConfigMenu",
                _isEra1 ? "MENU [ESC]" : "CONFIG / MENU [ESC]",
                _theme,
                BibleButtonStyle.ObsidianGold,
                _isEra1 ? 15f : 17f,
                () => OpenPauseMenu(!_pauseOpen));
            menuBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(_isEra1 ? 154f : 208f, 54f);
        }

        private void BuildBottomLeft(Transform safeRoot)
        {
            GameObject joyGo = new GameObject("VirtualJoystick");
            joyGo.transform.SetParent(safeRoot, false);
            _bottomLeftRoot = joyGo.AddComponent<RectTransform>();
            _bottomLeftRoot.anchorMin = new Vector2(0f, 0f);
            _bottomLeftRoot.anchorMax = new Vector2(0f, 0f);
            _bottomLeftRoot.pivot = new Vector2(0f, 0f);
            _bottomLeftRoot.anchoredPosition = new Vector2(14f, 14f);
            _bottomLeftRoot.sizeDelta = new Vector2(180f, 180f);

            _joystick = joyGo.AddComponent<VirtualJoystickUI>();
            _joystick.BuildVisualsIfNeeded(_theme);
        }

        private void BuildActiveCardsStrip(Transform safeRoot)
        {
            GameObject stripGo = new GameObject("ActiveCardsStrip");
            stripGo.transform.SetParent(safeRoot, false);
            _activeCardsStripRoot = stripGo.AddComponent<RectTransform>();
            _activeCardsStripRoot.anchorMin = new Vector2(0f, 0f);
            _activeCardsStripRoot.anchorMax = new Vector2(0f, 0f);
            _activeCardsStripRoot.pivot = new Vector2(0f, 0f);
            _activeCardsStripRoot.anchoredPosition = new Vector2(14f, 16f);
            _activeCardsStripRoot.sizeDelta = new Vector2(560f, 66f);

            // Obsidian/gold pill backdrop ensures crisp contrast over bright grass (Onda A5)
            GameObject captionBgGo = new GameObject("CaptionBg");
            captionBgGo.transform.SetParent(_activeCardsStripRoot, false);
            RectTransform capBgRt = captionBgGo.AddComponent<RectTransform>();
            capBgRt.anchorMin = new Vector2(0f, 1f);
            capBgRt.anchorMax = new Vector2(0f, 1f);
            capBgRt.pivot = new Vector2(0f, 1f);
            capBgRt.anchoredPosition = Vector2.zero;
            capBgRt.sizeDelta = new Vector2(132f, 20f);
            Image capBgImg = captionBgGo.AddComponent<Image>();
            capBgImg.color = new Color(0x0B / 255f, 0x10 / 255f, 0x26 / 255f, 0.90f);
            capBgImg.raycastTarget = false;
            Outline capOutline = captionBgGo.AddComponent<Outline>();
            capOutline.effectColor = BibleUiFactory.HexColor(BiblePalette.GoldRewardHex);
            capOutline.effectDistance = new Vector2(1f, -1f);

            TextMeshProUGUI caption = BibleUiFactory.CreateLabel(
                capBgRt,
                "Caption",
                "CARTAS ATIVAS",
                _theme,
                11f,
                BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex),
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            caption.rectTransform.anchorMin = Vector2.zero;
            caption.rectTransform.anchorMax = Vector2.one;
            caption.rectTransform.offsetMin = Vector2.zero;
            caption.rectTransform.offsetMax = Vector2.zero;

            GameObject rowGo = new GameObject("BadgesRow");
            rowGo.transform.SetParent(_activeCardsStripRoot, false);
            RectTransform rowRt = rowGo.AddComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0f, 0f);
            rowRt.anchorMax = new Vector2(1f, 0f);
            rowRt.offsetMin = Vector2.zero;
            rowRt.offsetMax = new Vector2(0f, 44f);

            HorizontalLayoutGroup hlg = rowGo.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            _activeCardsContainer = rowGo.transform;
            _activeCardsStripRoot.gameObject.SetActive(false);
        }

        private void BuildTopCenterBase(Transform safeRoot)
        {
            Image legend = BuildGemLegendBar(safeRoot, 44f, 26f);
            _topCenterRoot = legend.rectTransform;
            _topCenterRoot.anchorMin = new Vector2(0.5f, 1f);
            _topCenterRoot.anchorMax = new Vector2(0.5f, 1f);
            _topCenterRoot.pivot = new Vector2(0.5f, 1f);
            _topCenterRoot.anchoredPosition = Vector2.zero;
            _topCenterRoot.sizeDelta = new Vector2(276f, 44f);
        }

        private void BuildBottomRightBase(Transform safeRoot)
        {
            GameObject group = new GameObject("BottomRightPanel");
            group.transform.SetParent(safeRoot, false);
            _bottomRightRoot = group.AddComponent<RectTransform>();
            _bottomRightRoot.anchorMin = new Vector2(1f, 0f);
            _bottomRightRoot.anchorMax = new Vector2(1f, 0f);
            _bottomRightRoot.pivot = new Vector2(1f, 0f);
            _bottomRightRoot.anchoredPosition = Vector2.zero;
            _bottomRightRoot.sizeDelta = new Vector2(450f, 68f);

            VerticalLayoutGroup vlg = group.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childAlignment = TextAnchor.LowerRight;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            Sprite greyGem = _theme != null ? _theme.GetGemSprite(GemShape.Hexagon) : null;
            _interactButton = BibleUiFactory.CreatePremiumButton(
                _bottomRightRoot,
                "BtnInteract",
                "INTERAGIR [E]",
                _theme,
                BibleButtonStyle.PrimaryGold,
                19f,
                TryInteractNearest,
                greyGem);
            LayoutElement ile = _interactButton.gameObject.AddComponent<LayoutElement>();
            ile.minHeight = 58f;
            ile.preferredHeight = 58f;
            ile.flexibleHeight = 0f;
            _interactLabel = _interactButton.GetComponentInChildren<TextMeshProUGUI>();
            if (_interactLabel != null)
            {
                _interactLabel.enableAutoSizing = true;
                _interactLabel.fontSizeMin = 13f;
                _interactLabel.fontSizeMax = 19f;
                _interactLabel.textWrappingMode = TextWrappingModes.NoWrap;
            }
            _interactButton.gameObject.SetActive(false);
        }

        private void BuildBottomRightEra1(Transform safeRoot)
        {
            GameObject group = new GameObject("BottomRightCombatPanel");
            group.transform.SetParent(safeRoot, false);
            _bottomRightRoot = group.AddComponent<RectTransform>();
            _bottomRightRoot.anchorMin = new Vector2(1f, 0f);
            _bottomRightRoot.anchorMax = new Vector2(1f, 0f);
            _bottomRightRoot.pivot = new Vector2(1f, 0f);
            _bottomRightRoot.anchoredPosition = Vector2.zero;
            _bottomRightRoot.sizeDelta = new Vector2(316f, 176f);

            VerticalLayoutGroup vlg = group.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.childAlignment = TextAnchor.LowerRight;
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;

            // Active skill button: ONDA DE REPULSÃO [Q]
            Sprite greyGem = _theme != null ? _theme.GetGemSprite(GemShape.Hexagon) : null;
            _repulseButton = BibleUiFactory.CreatePremiumButton(
                _bottomRightRoot,
                "BtnRepulseWave",
                string.Empty,
                _theme,
                BibleButtonStyle.PrimaryGold,
                16f,
                TryCastRepulseWave);
            RectTransform btnRt = _repulseButton.GetComponent<RectTransform>();
            btnRt.sizeDelta = new Vector2(214f, 80f);

            // Hide default empty label created by CreatePremiumButton so custom 2-line layout stays razor sharp
            TextMeshProUGUI defaultLbl = _repulseButton.GetComponentInChildren<TextMeshProUGUI>();
            if (defaultLbl != null)
            {
                defaultLbl.gameObject.SetActive(false);
            }

            // Grey gem icon inside button
            GameObject iconGo = new GameObject("RepulseGem");
            iconGo.transform.SetParent(btnRt, false);
            RectTransform iconRt = iconGo.AddComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0f, 0.5f);
            iconRt.anchorMax = new Vector2(0f, 0.5f);
            iconRt.pivot = new Vector2(0f, 0.5f);
            iconRt.anchoredPosition = new Vector2(14f, 0f);
            iconRt.sizeDelta = new Vector2(40f, 40f);
            Image iconImg = iconGo.AddComponent<Image>();
            iconImg.preserveAspect = true;
            iconImg.raycastTarget = false;
            iconImg.sprite = greyGem != null ? greyGem : (_theme != null ? _theme.CircleSprite : null);
            iconImg.color = greyGem != null ? Color.white : BibleUiFactory.HexColor(BiblePalette.GreyHex);

            TextMeshProUGUI skillName = BibleUiFactory.CreateLabel(
                btnRt,
                "SkillTitle",
                "ONDA DE\nREPULSÃO [Q]",
                _theme,
                15f,
                BibleUiFactory.HexColor("#FFF3CE"),
                TextAlignmentOptions.MidlineLeft,
                true,
                FontStyles.Bold);
            skillName.enableAutoSizing = true;
            skillName.fontSizeMin = 12f;
            skillName.fontSizeMax = 15f;
            skillName.rectTransform.anchorMin = new Vector2(0f, 1f);
            skillName.rectTransform.anchorMax = new Vector2(1f, 1f);
            skillName.rectTransform.offsetMin = new Vector2(62f, -54f);
            skillName.rectTransform.offsetMax = new Vector2(-12f, -8f);

            _repulseStatusLabel = BibleUiFactory.CreateLabel(
                btnRt,
                "SkillStatus",
                "PRONTA",
                _theme,
                14f,
                BibleUiFactory.HexColor(BiblePalette.ActionLimeHex),
                TextAlignmentOptions.MidlineLeft,
                true,
                FontStyles.Bold);
            _repulseStatusLabel.rectTransform.anchorMin = new Vector2(0f, 0f);
            _repulseStatusLabel.rectTransform.anchorMax = new Vector2(1f, 0f);
            _repulseStatusLabel.rectTransform.offsetMin = new Vector2(62f, 8f);
            _repulseStatusLabel.rectTransform.offsetMax = new Vector2(-12f, 28f);

            // Cooldown dark curtain overlay inside padded clip wrapper (drains top-to-bottom via anchorMax.y)
            GameObject cdWrapGo = new GameObject("CooldownWrapper");
            cdWrapGo.transform.SetParent(btnRt, false);
            RectTransform cdWrapRt = cdWrapGo.AddComponent<RectTransform>();
            BibleUiFactory.StretchFull(cdWrapRt, 5f, 5f, 5f, 5f);

            GameObject cdGo = new GameObject("CooldownOverlay");
            cdGo.transform.SetParent(cdWrapRt, false);
            _repulseCooldownOverlay = cdGo.AddComponent<RectTransform>();
            _repulseCooldownOverlay.anchorMin = new Vector2(0f, 0f);
            _repulseCooldownOverlay.anchorMax = new Vector2(1f, 0f);
            _repulseCooldownOverlay.offsetMin = Vector2.zero;
            _repulseCooldownOverlay.offsetMax = Vector2.zero;
            Image cdImg = cdGo.AddComponent<Image>();
            cdImg.color = BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.72f);
            cdImg.raycastTarget = false;
            cdGo.SetActive(false);

            // Bring skill text and status label in front of cooldown curtain so both stay legible
            skillName.transform.SetAsLastSibling();
            _repulseStatusLabel.transform.SetAsLastSibling();

            // Discrete auto-attack legend inside crisp obsidian pill for readability over grass
            Image autoPill = BibleUiFactory.CreatePanel(
                _bottomRightRoot,
                "AutoAttackLegendPill",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.86f),
                BibleUiFactory.HexColor(BiblePalette.AnunakiHex, 0.55f));
            ApplyPillPanel(autoPill, BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.86f));
            autoPill.rectTransform.sizeDelta = new Vector2(246f, 24f);
            LayoutElement aple = autoPill.gameObject.AddComponent<LayoutElement>();
            aple.minHeight = 24f;
            aple.preferredHeight = 24f;
            aple.flexibleHeight = 0f;

            TextMeshProUGUI autoLegend = BibleUiFactory.CreateLabel(
                autoPill.transform,
                "AutoAttackLegend",
                "Auto-Ataque: Pulso Psíquico",
                _theme,
                12.5f,
                BibleUiFactory.HexColor("#E2F1FA", 0.96f),
                TextAlignmentOptions.Center,
                true,
                FontStyles.Bold);
            autoLegend.textWrappingMode = TextWrappingModes.NoWrap;
            BibleUiFactory.StretchFull(autoLegend.rectTransform, 8f, 8f, 1f, 1f);

            // Compact 6-gem legend bar
            Image legend = BuildGemLegendBar(_bottomRightRoot, 44f, 26f);
            legend.rectTransform.sizeDelta = new Vector2(280f, 44f);
        }

        private Image BuildGemLegendBar(Transform parent, float barHeight, float gemSize)
        {
            Image legend = BibleUiFactory.CreatePanel(
                parent,
                "GemLegend",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.88f),
                BibleUiFactory.HexColor(BiblePalette.AnunakiHex, 0.65f));
            ApplyPillPanel(legend, BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.88f));
            LayoutElement lle = legend.gameObject.AddComponent<LayoutElement>();
            lle.minHeight = barHeight;
            lle.preferredHeight = barHeight;
            lle.flexibleHeight = 0f;

            HorizontalLayoutGroup lhlg = legend.gameObject.AddComponent<HorizontalLayoutGroup>();
            lhlg.padding = new RectOffset(12, 12, 5, 5);
            lhlg.spacing = 10f;
            lhlg.childAlignment = TextAnchor.MiddleCenter;
            lhlg.childControlWidth = false;
            lhlg.childControlHeight = false;

            for (int i = 0; i < BiblePalette.Races.Length && i < 6; i++)
            {
                BibleUiFactory.CreateGemBadge(legend.transform, "LegendGem_" + i, BiblePalette.Races[i], _theme, gemSize, false);
            }

            return legend;
        }

        private void BuildPauseModal(Transform safeRoot)
        {
            Image dim = BibleUiFactory.CreatePanel(
                safeRoot,
                "PauseModalBackdrop",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.82f),
                null,
                false);
            _pauseModal = dim.gameObject;
            BibleUiFactory.StretchFull(dim.rectTransform, -40f, -40f, -40f, -40f);

            Image card = BibleUiFactory.CreatePanel(
                dim.transform,
                "PauseCard",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.98f),
                BibleUiFactory.HexColor(BiblePalette.GreyHex));
            RectTransform cRt = card.rectTransform;
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.sizeDelta = new Vector2(520f, _isEra1 ? 470f : 400f);

            VerticalLayoutGroup vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(34, 34, 30, 30);
            vlg.spacing = 16f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI title = BibleUiFactory.CreateLabel(cRt, "PauseTitle", "MENU & CONTROLES", _theme, 32f, BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex), TextAlignmentOptions.Center, true, FontStyles.Bold);
            LayoutElement titleLe = title.gameObject.AddComponent<LayoutElement>();
            titleLe.minHeight = 46f;
            titleLe.preferredHeight = 46f;
            titleLe.flexibleHeight = 0f;

            Button resumeBtn = BibleUiFactory.CreatePremiumButton(cRt, "BtnResume", "RETOMAR", _theme, BibleButtonStyle.PrimaryGold, 24f, () => OpenPauseMenu(false));
            LayoutElement resumeLe = resumeBtn.gameObject.AddComponent<LayoutElement>();
            resumeLe.minHeight = 58f;
            resumeLe.preferredHeight = 58f;
            resumeLe.flexibleHeight = 0f;

            _pauseJoyToggleBtn = BibleUiFactory.CreatePremiumButton(cRt, "BtnToggleJoystick", "MOSTRAR JOYSTICK MOBILE: OFF", _theme, BibleButtonStyle.ObsidianGold, 20f, ToggleQuickJoystick);
            LayoutElement joyLe = _pauseJoyToggleBtn.gameObject.AddComponent<LayoutElement>();
            joyLe.minHeight = 54f;
            joyLe.preferredHeight = 54f;
            joyLe.flexibleHeight = 0f;

            if (_isEra1)
            {
                Button baseBtn = BibleUiFactory.CreatePremiumButton(cRt, "BtnGoBase", "BASE DA COALIZÃO", _theme, BibleButtonStyle.ObsidianGold, 22f, TriggerReturnToBase);
                LayoutElement baseLe = baseBtn.gameObject.AddComponent<LayoutElement>();
                baseLe.minHeight = 54f;
                baseLe.preferredHeight = 54f;
                baseLe.flexibleHeight = 0f;
            }

            Button menuBtn = BibleUiFactory.CreatePremiumButton(cRt, "BtnGoMainMenu", "MENU INICIAL", _theme, BibleButtonStyle.SubtleSlate, 22f, TriggerGoToMainMenu);
            LayoutElement menuLe = menuBtn.gameObject.AddComponent<LayoutElement>();
            menuLe.minHeight = 54f;
            menuLe.preferredHeight = 54f;
            menuLe.flexibleHeight = 0f;

            _pauseModal.SetActive(false);
        }

        private void BuildStationModal(Transform safeRoot)
        {
            Image dim = BibleUiFactory.CreatePanel(
                safeRoot,
                "StationModalBackdrop",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.72f),
                null,
                false);
            _stationModal = dim.gameObject;
            BibleUiFactory.StretchFull(dim.rectTransform, -40f, -40f, -40f, -40f);

            Image card = BibleUiFactory.CreatePanel(
                dim.transform,
                "StationCard",
                _theme,
                BibleUiFactory.HexColor(BiblePalette.PanelNavyHex, 0.98f),
                BibleUiFactory.HexColor(BiblePalette.GoldRewardHex));
            RectTransform cRt = card.rectTransform;
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.sizeDelta = new Vector2(560f, 350f);

            VerticalLayoutGroup vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(32, 32, 28, 28);
            vlg.spacing = 16f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            _stationTitle = BibleUiFactory.CreateLabel(cRt, "StationTitle", "ESTAÇÃO", _theme, 32f, BibleUiFactory.HexColor(BiblePalette.GoldRewardHex), TextAlignmentOptions.Center, true, FontStyles.Bold);
            LayoutElement sTitleLe = _stationTitle.gameObject.AddComponent<LayoutElement>();
            sTitleLe.minHeight = 46f;
            sTitleLe.preferredHeight = 46f;
            sTitleLe.flexibleHeight = 0f;

            _stationSubtitle = BibleUiFactory.CreateLabel(cRt, "StationSubtitle", string.Empty, _theme, 22f, BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex), TextAlignmentOptions.Center, false, FontStyles.Normal);
            LayoutElement sSubLe = _stationSubtitle.gameObject.AddComponent<LayoutElement>();
            sSubLe.minHeight = 96f;
            sSubLe.preferredHeight = 96f;
            sSubLe.flexibleHeight = 0f;

            TextMeshProUGUI badge = BibleUiFactory.CreateLabel(cRt, "StationBadge", "Evento registrado na telemetria local (base_station_interacted).", _theme, 16f, BibleUiFactory.HexColor(BiblePalette.ArcturianoHex), TextAlignmentOptions.Center, false, FontStyles.Italic);
            LayoutElement sBadgeLe = badge.gameObject.AddComponent<LayoutElement>();
            sBadgeLe.minHeight = 28f;
            sBadgeLe.preferredHeight = 28f;
            sBadgeLe.flexibleHeight = 0f;

            Button closeBtn = BibleUiFactory.CreatePremiumButton(cRt, "BtnCloseStation", "FECHAR", _theme, BibleButtonStyle.PrimaryGold, 22f, CloseStationModal);
            LayoutElement sCloseLe = closeBtn.gameObject.AddComponent<LayoutElement>();
            sCloseLe.minHeight = 52f;
            sCloseLe.preferredHeight = 52f;
            sCloseLe.flexibleHeight = 0f;

            _stationModal.SetActive(false);
        }

        private void UpdateCombatHud()
        {
            if (_boundRunManager == null)
            {
                return;
            }

            // Hero HP bar
            if (_boundRunManager.Hero != null)
            {
                int hp = Mathf.Max(0, Mathf.CeilToInt(_boundRunManager.Hero.CurrentHp));
                int maxHp = Mathf.Max(1, Mathf.CeilToInt(_boundRunManager.Hero.MaxHp));
                float pct = Mathf.Clamp01(_boundRunManager.Hero.HpPercent);
                if (_heroHpFill != null)
                {
                    _heroHpFill.enabled = pct > 0.005f;
                    _heroHpFill.rectTransform.anchorMax = new Vector2(pct, 1f);
                    _heroHpFill.color = pct > 0.35f
                        ? BibleUiFactory.HexColor(BiblePalette.GreyHex)
                        : (pct > 0.20f
                            ? BibleUiFactory.HexColor(BiblePalette.GoldRewardHex)
                            : BibleUiFactory.HexColor(BiblePalette.DangerOrangeHex));
                }
                if (_heroHpValueLabel != null && (hp != _lastHeroHp || maxHp != _lastHeroMaxHp))
                {
                    _lastHeroHp = hp;
                    _lastHeroMaxHp = maxHp;
                    _heroHpValueLabel.text = hp + " / " + maxHp;
                }

                // Repulse Wave [Q] cooldown
                float cdRem = Mathf.Max(0f, _boundRunManager.Hero.RepulseCooldownRemaining);
                float cdTotal = Mathf.Max(0.01f, _boundRunManager.Hero.RepulseCooldownTotal);
                int tenths = Mathf.CeilToInt(cdRem * 10f);
                if (cdRem > 0.01f)
                {
                    float frac = Mathf.Clamp01(cdRem / cdTotal);
                    if (_repulseCooldownOverlay != null)
                    {
                        if (!_repulseCooldownOverlay.gameObject.activeSelf)
                        {
                            _repulseCooldownOverlay.gameObject.SetActive(true);
                        }
                        _repulseCooldownOverlay.anchorMax = new Vector2(1f, frac);
                    }
                    if (_repulseStatusLabel != null && tenths != _lastRepulseTenths)
                    {
                        _lastRepulseTenths = tenths;
                        _repulseStatusLabel.text = (tenths / 10f).ToString("0.0", CultureInfo.InvariantCulture) + "s";
                        _repulseStatusLabel.color = BibleUiFactory.HexColor(BiblePalette.GoldRewardHex);
                    }
                }
                else
                {
                    if (_repulseCooldownOverlay != null && _repulseCooldownOverlay.gameObject.activeSelf)
                    {
                        _repulseCooldownOverlay.gameObject.SetActive(false);
                    }
                    if (_repulseStatusLabel != null && _lastRepulseTenths != 0)
                    {
                        _lastRepulseTenths = 0;
                        _repulseStatusLabel.text = "PRONTA";
                        _repulseStatusLabel.color = BibleUiFactory.HexColor(BiblePalette.ActionLimeHex);
                    }
                }
            }

            // Temporal Anchor HP bar
            if (_boundRunManager.Anchor != null)
            {
                int hp = Mathf.Max(0, Mathf.CeilToInt(_boundRunManager.Anchor.CurrentHp));
                int maxHp = Mathf.Max(1, Mathf.CeilToInt(_boundRunManager.Anchor.MaxHp));
                float pct = Mathf.Clamp01(_boundRunManager.Anchor.HpPercent);
                if (_anchorHpFill != null)
                {
                    _anchorHpFill.enabled = pct > 0.005f;
                    _anchorHpFill.rectTransform.anchorMax = new Vector2(pct, 1f);
                    _anchorHpFill.color = pct > 0.30f
                        ? BibleUiFactory.HexColor(BiblePalette.ArcturianoHex)
                        : BibleUiFactory.HexColor(BiblePalette.DangerOrangeHex);
                }
                if (_anchorHpValueLabel != null && (hp != _lastAnchorHp || maxHp != _lastAnchorMaxHp))
                {
                    _lastAnchorHp = hp;
                    _lastAnchorMaxHp = maxHp;
                    _anchorHpValueLabel.text = hp + " / " + maxHp;
                }
            }

            // Top center tug-of-war + towers remaining + T1/T2/T3 pips
            if (_boundRunManager.TugOfWar != null)
            {
                int remaining = _boundRunManager.TugOfWar.TowersRemaining;
                int total = _boundRunManager.TugOfWar.TotalTowers;
                if (_towersRemainingLabel != null && remaining != _lastTowersRemaining)
                {
                    _lastTowersRemaining = remaining;
                    _towersRemainingLabel.text = "TORRES RESTANTES: " + remaining + "/" + total;
                }

                if (_tugProgressFill != null)
                {
                    float tp = Mathf.Clamp01(_boundRunManager.TugOfWar.Progress01);
                    _tugProgressFill.enabled = tp > 0.005f;
                    _tugProgressFill.rectTransform.anchorMax = new Vector2(tp, 1f);
                }
            }

            if (_boundRunManager.Towers != null)
            {
                for (int i = 0; i < 3 && i < _boundRunManager.Towers.Length; i++)
                {
                    GeneratorTowerBehaviour tower = _boundRunManager.Towers[i];
                    bool destroyed = tower != null && tower.IsDestroyed;
                    if (!_towerPipInitialized || _lastTowerDestroyed[i] != destroyed)
                    {
                        _lastTowerDestroyed[i] = destroyed;
                        if (_towerPips[i] != null)
                        {
                            _towerPips[i].color = destroyed
                                ? BibleUiFactory.HexColor(BiblePalette.ActionLimeHex, 0.96f)
                                : BibleUiFactory.HexColor(BiblePalette.DangerOrangeHex, 0.96f);
                        }
                        if (_towerPipLabels[i] != null)
                        {
                            _towerPipLabels[i].color = destroyed
                                ? BibleUiFactory.HexColor(BiblePalette.BgNightHex)
                                : BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex);
                        }
                    }
                }
                _towerPipInitialized = true;
            }

            int killed = _boundRunManager.EnemiesKilled;
            if (_enemiesKilledLabel != null && killed != _lastEnemiesKilled)
            {
                _lastEnemiesKilled = killed;
                _enemiesKilledLabel.text = "INIMIGOS CONTIDOS: " + killed;
            }

            int pickedCount = (_boundRunManager.Draft != null && _boundRunManager.Draft.PickedPowerIds != null)
                ? _boundRunManager.Draft.PickedPowerIds.Count
                : 0;
            if (pickedCount != _lastPickedCardCount)
            {
                RefreshActiveCardsStrip();
            }
        }

        private void RefreshActiveCardsStrip()
        {
            if (_activeCardsStripRoot == null || _activeCardsContainer == null)
            {
                return;
            }

            IReadOnlyList<string> ids = (_boundRunManager != null && _boundRunManager.Draft != null)
                ? _boundRunManager.Draft.PickedPowerIds
                : null;
            int count = ids != null ? ids.Count : 0;
            _lastPickedCardCount = count;

            for (int i = 0; i < _activeCardBadges.Count; i++)
            {
                if (_activeCardBadges[i] != null)
                {
                    Destroy(_activeCardBadges[i]);
                }
            }
            _activeCardBadges.Clear();

            if (count == 0)
            {
                _activeCardsStripRoot.gameObject.SetActive(false);
                return;
            }

            // Group duplicates with xN badge so active bar stays compact and never overflows
            List<string> unique = new List<string>(count);
            Dictionary<string, int> stacks = new Dictionary<string, int>(count);
            for (int i = 0; i < count; i++)
            {
                string id = ids[i];
                if (string.IsNullOrEmpty(id)) continue;
                int prev;
                if (stacks.TryGetValue(id, out prev))
                {
                    stacks[id] = prev + 1;
                }
                else
                {
                    stacks[id] = 1;
                    unique.Add(id);
                }
            }

            for (int i = 0; i < unique.Count && i < 6; i++)
            {
                string id = unique[i];
                int n = stacks[id];
                DraftPowerDefinition def;
                bool found = DraftPowerCatalog.TryFind(id, out def);
                Color accent = found ? BibleUiFactory.HexColor(def.AccentHex) : BibleUiFactory.HexColor(BiblePalette.GoldRewardHex);
                string shortName = found ? ShortenPowerName(def.Title) : id.ToUpperInvariant();
                if (n > 1) shortName = shortName + " ×" + n;
                GemShape shape = found ? def.GemShape : GemShape.Hexagon;

                Image badge = BibleUiFactory.CreatePanel(
                    _activeCardsContainer,
                    "ActiveCard_" + i,
                    _theme,
                    BibleUiFactory.HexColor(BiblePalette.BgNightHex, 0.90f),
                    accent);
                Sprite pill = _theme != null && _theme.BadgePillSprite != null ? _theme.BadgePillSprite : null;
                if (pill != null)
                {
                    badge.sprite = pill;
                    badge.type = pill.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
                }
                badge.rectTransform.sizeDelta = new Vector2(unique.Count <= 3 ? 182f : 126f, 38f);

                Sprite gem = _theme != null ? _theme.GetGemSprite(shape) : null;
                GameObject iconGo = new GameObject("Gem");
                iconGo.transform.SetParent(badge.transform, false);
                RectTransform iconRt = iconGo.AddComponent<RectTransform>();
                iconRt.anchorMin = new Vector2(0f, 0.5f);
                iconRt.anchorMax = new Vector2(0f, 0.5f);
                iconRt.pivot = new Vector2(0f, 0.5f);
                iconRt.anchoredPosition = new Vector2(8f, 0f);
                iconRt.sizeDelta = new Vector2(24f, 24f);
                Image iconImg = iconGo.AddComponent<Image>();
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;
                iconImg.sprite = gem != null ? gem : (_theme != null ? _theme.CircleSprite : null);
                iconImg.color = gem != null ? Color.white : accent;

                TextMeshProUGUI lbl = BibleUiFactory.CreateLabel(
                    badge.transform,
                    "Title",
                    shortName,
                    _theme,
                    12f,
                    BibleUiFactory.HexColor(BiblePalette.TextPrimaryHex),
                    TextAlignmentOptions.MidlineLeft,
                    true,
                    FontStyles.Bold);
                lbl.enableAutoSizing = true;
                lbl.fontSizeMin = 9f;
                lbl.fontSizeMax = 12f;
                lbl.textWrappingMode = TextWrappingModes.NoWrap;
                BibleUiFactory.StretchFull(lbl.rectTransform, 36f, 2f, 8f, 2f);

                _activeCardBadges.Add(badge.gameObject);
            }

            PositionActiveCardsStrip();
            _activeCardsStripRoot.gameObject.SetActive(true);
        }

        private void PositionActiveCardsStrip()
        {
            if (_activeCardsStripRoot == null)
            {
                return;
            }

            bool joyVisible = _joystick != null && _joystick.gameObject.activeSelf;
            Vector2 targetPos = joyVisible ? new Vector2(14f, 210f) : new Vector2(14f, 16f);
            if ((_activeCardsStripRoot.anchoredPosition - targetPos).sqrMagnitude > 0.25f)
            {
                _activeCardsStripRoot.anchoredPosition = targetPos;
            }
        }

        private static string ShortenPowerName(string title)
        {
            if (string.IsNullOrEmpty(title))
            {
                return string.Empty;
            }

            return title.Length <= 22 ? title : title.Substring(0, 21) + "…";
        }

        private void TryCastRepulseWave()
        {
            if (_boundRunManager != null && _boundRunManager.Hero != null && !IsCombatModalOpen && !_pauseOpen)
            {
                _boundRunManager.Hero.TryCastRepulseWave();
            }
        }

        private void ApplySettings()
        {
            float scale = 1f;
            if (GameApp.HasInstance && GameApp.Instance.Settings != null)
            {
                scale = Mathf.Clamp(GameApp.Instance.Settings.HudScale, 0.8f, 1.4f);
            }

            Vector3 sv = new Vector3(scale, scale, 1f);
            if (_topLeftRoot != null) _topLeftRoot.localScale = sv;
            if (_topCenterRoot != null) _topCenterRoot.localScale = sv;
            if (_topRightRoot != null) _topRightRoot.localScale = sv;
            if (_bottomLeftRoot != null) _bottomLeftRoot.localScale = sv;
            if (_bottomRightRoot != null) _bottomRightRoot.localScale = sv;
            if (_activeCardsStripRoot != null) _activeCardsStripRoot.localScale = sv;

            RefreshJoystickVisibility();
            UpdatePauseJoystickToggleLabel();
        }

        private void RefreshJoystickVisibility()
        {
            if (_joystick == null || _joystick.HasSyntheticOverride)
            {
                return;
            }

            bool show = false;
            if (GameApp.HasInstance && GameApp.Instance.Settings != null)
            {
                show = GameApp.Instance.Settings.ShouldShowVirtualJoystick();
            }

            if (_joystick.gameObject.activeSelf != show)
            {
                _joystick.gameObject.SetActive(show);
            }
        }

        private void ToggleQuickJoystick()
        {
            if (!GameApp.HasInstance || GameApp.Instance.Settings == null)
            {
                return;
            }

            SettingsStore s = GameApp.Instance.Settings;
            bool currentlyShowing = s.ShouldShowVirtualJoystick();
            s.JoystickMode = currentlyShowing ? JoystickVisibilityMode.Hidden : JoystickVisibilityMode.AlwaysShow;
            s.Save();
            ApplySettings();
        }

        private void UpdatePauseJoystickToggleLabel()
        {
            if (_pauseJoyToggleBtn == null)
            {
                return;
            }

            bool on = GameApp.HasInstance && GameApp.Instance.Settings != null && GameApp.Instance.Settings.ShouldShowVirtualJoystick();
            TextMeshProUGUI lbl = _pauseJoyToggleBtn.GetComponentInChildren<TextMeshProUGUI>();
            if (lbl != null)
            {
                lbl.text = on ? "MOSTRAR JOYSTICK MOBILE: ON" : "MOSTRAR JOYSTICK MOBILE: OFF";
            }
        }

        private void UpdateZoneAndFps()
        {
            if (_zoneLabel != null)
            {
                if (!_isEra1)
                {
                    if (!_zoneStationInit || _nearestStation != _lastZoneStation)
                    {
                        _zoneStationInit = true;
                        _lastZoneStation = _nearestStation;
                        _lastZoneText = _nearestStation != null
                            ? ("Próximo a: " + _nearestStation.StationTitle)
                            : "Ponte de Preparação · Âncora Temporal";
                        _zoneLabel.text = _lastZoneText;
                    }
                }
                else if (_player != null)
                {
                    string zoneName = _player.CurrentZoneName;
                    if (!string.Equals(zoneName, _lastZoneText, System.StringComparison.Ordinal))
                    {
                        _lastZoneText = zoneName;
                        _zoneLabel.text = zoneName;
                    }
                }
            }

            bool recP1 = Diagnostics.Phase1ShowcaseRunner.IsRecordingVideoFrames
                && Diagnostics.Phase1ShowcaseRunner.LastCleanMeasuredFps > 0.1f;
            bool recP2 = Diagnostics.Phase2ShowcaseRunner.IsRecordingVideoFrames
                && Diagnostics.Phase2ShowcaseRunner.LastCleanMeasuredFps > 0.1f;
            bool isRecording = recP1 || recP2;

            _fpsRefreshTimer += Time.unscaledDeltaTime;
            if (_fpsRefreshTimer >= 0.25f || isRecording != _wasRecordingVideo)
            {
                _fpsRefreshTimer = 0f;
                _wasRecordingVideo = isRecording;
                if (_fpsLabel != null)
                {
                    if (isRecording)
                    {
                        float recFps = recP2
                            ? Diagnostics.Phase2ShowcaseRunner.LastCleanMeasuredFps
                            : Diagnostics.Phase1ShowcaseRunner.LastCleanMeasuredFps;
                        _fpsLabel.text = "REC · " + Mathf.RoundToInt(recFps) + " FPS";
                        _fpsLabel.color = ResolveFpsColor(recFps);
                    }
                    else if (GameApp.HasInstance && GameApp.Instance.Fps != null)
                    {
                        float fps = GameApp.Instance.Fps.CurrentFps;
                        _fpsLabel.text = fps > 0.1f ? (Mathf.RoundToInt(fps) + " FPS") : "-- FPS";
                        _fpsLabel.color = ResolveFpsColor(fps);
                    }
                }
            }
        }

        private static Color ResolveFpsColor(float fps)
        {
            if (fps >= 50f)
            {
                return BibleUiFactory.HexColor(BiblePalette.ActionLimeHex);
            }
            if (fps >= 30f)
            {
                return BibleUiFactory.HexColor(BiblePalette.GoldRewardHex);
            }
            return BibleUiFactory.HexColor(BiblePalette.DangerOrangeHex);
        }

        private void UpdateNearestStation()
        {
            BaseStationTrigger found = null;
            float bestDistSq = float.MaxValue;
            Vector3 playerPos = _player != null ? _player.transform.position : Vector3.zero;

            for (int i = 0; i < _stations.Length; i++)
            {
                BaseStationTrigger st = _stations[i];
                if (st == null || !st.IsPlayerInRange) continue;

                float dSq = (st.transform.position - playerPos).sqrMagnitude;
                if (dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    found = st;
                }
            }

            _nearestStation = found;
            if (_interactButton != null)
            {
                bool show = _nearestStation != null && !_pauseOpen;
                if (_interactButton.gameObject.activeSelf != show)
                {
                    _interactButton.gameObject.SetActive(show);
                }
                if (show && _interactLabel != null && (!_interactLabelInit || _nearestStation != _lastInteractStation))
                {
                    _interactLabelInit = true;
                    _lastInteractStation = _nearestStation;
                    _interactLabel.text = "INTERAGIR [E] · " + _nearestStation.StationTitle.ToUpperInvariant();
                }
            }
        }

        private void HandleShortcuts()
        {
            if (Diagnostics.Phase1ShowcaseRunner.IsShowcaseRunning ||
                Diagnostics.Phase2ShowcaseRunner.IsShowcaseRunning ||
                Diagnostics.MobileAspectQaRunner.IsQaRunning)
            {
                return;
            }

            if (_isEra1 && IsCombatModalOpen)
            {
                return;
            }

            if (_player == null || _player.InputSource == null)
            {
                return;
            }

            if (_player.InputSource.CancelPressed)
            {
                if (_stationModal != null && _stationModal.activeSelf)
                {
                    CloseStationModal();
                }
                else
                {
                    OpenPauseMenu(!_pauseOpen);
                }
            }

            if (_pauseOpen)
            {
                return;
            }

            if (_isEra1 && _player.InputSource.ReturnPressed)
            {
                TriggerReturnToBase();
                return;
            }

            if (!_isEra1 && _nearestStation != null && _player.InputSource.InteractPressed)
            {
                _nearestStation.Interact();
            }
        }

        private void TryInteractNearest()
        {
            if (_nearestStation != null)
            {
                _nearestStation.Interact();
            }
        }

        private void HandleStationInteracted(BaseStationTrigger station)
        {
            if (station == null || _stationModal == null)
            {
                return;
            }

            if (_stationTitle != null) _stationTitle.text = station.StationTitle.ToUpperInvariant();
            if (_stationSubtitle != null) _stationSubtitle.text = station.StationSubtitle;
            _stationModal.SetActive(true);
            if (_player != null)
            {
                _player.SetFrozen(true);
            }
        }

        private static DraftPowerDefinition[] CopyCurrentOffer(Era1RunManager run)
        {
            if (run == null || run.Draft == null || run.Draft.CurrentOffer == null)
            {
                return null;
            }

            IReadOnlyList<DraftPowerDefinition> list = run.Draft.CurrentOffer;
            DraftPowerDefinition[] copy = new DraftPowerDefinition[list.Count];
            for (int i = 0; i < list.Count; i++)
            {
                copy[i] = list[i];
            }
            return copy;
        }
    }
}
