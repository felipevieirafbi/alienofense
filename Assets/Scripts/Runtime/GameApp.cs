using System;
using System.Collections.Generic;
using System.IO;
using ChronoCoalition.Core;
using ChronoCoalition.Core.Telemetry;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoCoalition.Runtime
{
    public class GameApp : MonoBehaviour
    {
        public const string BuildVersion = "0.2.0-fase2";

        private static GameApp _instance;
        private static bool _quitting;

        public static GameApp Instance
        {
            get
            {
                if (_instance == null && !_quitting)
                {
                    EnsureExists();
                }

                return _instance;
            }
        }

        public static bool HasInstance => _instance != null;

        public SettingsStore Settings { get; private set; }
        public LocalProgressStore Progress { get; private set; }
        public JsonlLocalTelemetrySink TelemetrySink { get; private set; }
        public TelemetryEmitter Telemetry { get; private set; }
        public SceneFlowController Flow { get; private set; }
        public FpsTracker Fps { get; private set; }
        public BibleThemeAssets Theme { get; private set; }

        public bool IsRunActive => _runActive;
        public string CurrentRunId => _currentRunId;
        public int RunsCompleted => _runsCompleted;

        public void OverrideProgressStoreForTest(LocalProgressStore store)
        {
            Progress = store;
        }

        private readonly NullTelemetrySink _nullSink = new NullTelemetrySink();
        private float _sessionStartRealtime;
        private float _runStartRealtime;
        private float _lastRunEndRealtime = -1f;
        private bool _runActive;
        private string _currentRunId = string.Empty;
        private int _runCounter;
        private int _runsCompleted;
        private bool _sessionEndedEmitted;
        private bool _initialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void BootstrapBeforeSceneLoad()
        {
            _quitting = false;
            EnsureExists();
        }

        public static GameApp EnsureExists()
        {
            if (_instance != null)
            {
                return _instance;
            }

            GameApp existing = FindFirstObjectByType<GameApp>();
            if (existing != null)
            {
                _instance = existing;
                _instance.InitializeIfNeeded();
                return _instance;
            }

            GameObject go = new GameObject("GameApp");
            _instance = go.AddComponent<GameApp>();
            return _instance;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeIfNeeded();
        }

        private void Start()
        {
            if (SceneManager.GetActiveScene().name == SceneNames.Boot && Flow != null)
            {
                Flow.LoadScene(SceneNames.MainMenu);
            }
        }

        private void InitializeIfNeeded()
        {
            if (_initialized)
            {
                return;
            }
            _initialized = true;

            ConfigureDisplayAndFramerate();

            Theme = BibleThemeAssets.Load();

            Settings = new SettingsStore();
            Settings.Load();
            Settings.ApplyQualityAndAudio();

            Progress = new LocalProgressStore();
            Progress.Load();

            string sessionId = Guid.NewGuid().ToString("D");
            SystemTimeProvider timeProvider = new SystemTimeProvider();

            TelemetrySink = new JsonlLocalTelemetrySink(sessionId, Settings.TelemetryOptIn);

            string platform = Application.isEditor
                ? "editor_win"
                : (Application.isMobilePlatform ? "mobile" : "windows_mono");

            ITelemetrySink initialSink = Settings.TelemetryOptIn ? (ITelemetrySink)TelemetrySink : _nullSink;
            Telemetry = new TelemetryEmitter(initialSink, timeProvider, sessionId, Settings.AnonPlayerId, BuildVersion, platform);

            if (Telemetry.ShouldAutoRotate(Settings.AnonIdCreatedUnix, 30))
            {
                Settings.RotateAnonIdNow();
                Telemetry.RotateAnonPlayerId(Settings.AnonPlayerId);
            }

            Telemetry.SetContext("hub", null, Settings.ActiveHeroId);

            Flow = GetComponent<SceneFlowController>();
            if (Flow == null)
            {
                Flow = gameObject.AddComponent<SceneFlowController>();
            }

            Fps = new FpsTracker();
            _sessionStartRealtime = Time.realtimeSinceStartup;

            SceneManager.sceneLoaded += HandleUnitySceneLoaded;
            EmitSessionStarted();
            ApplyContextForScene(SceneManager.GetActiveScene().name);

            string showcaseOutputDir = ParseArg("-showcaseCapture");
            if (!string.IsNullOrEmpty(showcaseOutputDir))
            {
                Diagnostics.Phase1ShowcaseRunner runner = GetComponent<Diagnostics.Phase1ShowcaseRunner>();
                if (runner == null)
                {
                    runner = gameObject.AddComponent<Diagnostics.Phase1ShowcaseRunner>();
                }
                runner.Configure(showcaseOutputDir);
            }

            string phase2ShowcaseOutputDir = ParseArg("-phase2Showcase");
            if (!string.IsNullOrEmpty(phase2ShowcaseOutputDir))
            {
                Diagnostics.Phase2ShowcaseRunner runner2 = GetComponent<Diagnostics.Phase2ShowcaseRunner>();
                if (runner2 == null)
                {
                    runner2 = gameObject.AddComponent<Diagnostics.Phase2ShowcaseRunner>();
                }
                runner2.Configure(phase2ShowcaseOutputDir);
            }

            string mobileQaOutputDir = ParseArg("-mobileQaCapture");
            if (!string.IsNullOrEmpty(mobileQaOutputDir))
            {
                Diagnostics.MobileAspectQaRunner qaRunner = GetComponent<Diagnostics.MobileAspectQaRunner>();
                if (qaRunner == null)
                {
                    qaRunner = gameObject.AddComponent<Diagnostics.MobileAspectQaRunner>();
                }
                qaRunner.Configure(mobileQaOutputDir);
            }

            bool isAutomatedCapture = !string.IsNullOrEmpty(showcaseOutputDir)
                || !string.IsNullOrEmpty(phase2ShowcaseOutputDir)
                || !string.IsNullOrEmpty(mobileQaOutputDir);
            if (isAutomatedCapture && Progress != null)
            {
                Progress.SetTransientMode(true);
            }
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                SceneManager.sceneLoaded -= HandleUnitySceneLoaded;
            }
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (Fps != null)
            {
                Fps.RecordFrame(dt);
            }

            if (TelemetrySink != null)
            {
                TelemetrySink.Tick(dt);
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                FlushTelemetrySafe();
            }
        }

        private void OnApplicationQuit()
        {
            _quitting = true;
            FinalizeSessionForExit("quit");
        }

        public void FinalizeSessionForExit(string exitReason)
        {
            if (_runActive)
            {
                EndEraRun("abandoned", 0, 1f, 1f);
            }

            string safeReason = string.IsNullOrEmpty(exitReason) ? "quit" : exitReason;
            EmitSessionEnded(safeReason);
            FlushTelemetrySafe();
        }

        public bool ExportTelemetryLogs(out string exportedFileName)
        {
            exportedFileName = string.Empty;
            FlushTelemetrySafe();

            if (TelemetrySink == null)
            {
                return false;
            }

            try
            {
                string src = TelemetrySink.GetCurrentLogFilePath();
                if (string.IsNullOrEmpty(src) || !File.Exists(src))
                {
                    return false;
                }

                string folder = TelemetrySink.ExportFolderPath();
                if (string.IsNullOrEmpty(folder))
                {
                    return false;
                }

                string exportDir = Path.Combine(folder, "exports");
                Directory.CreateDirectory(exportDir);

                string dest = Path.Combine(exportDir, "export-" + Path.GetFileName(src));
                File.Copy(src, dest, true);

                exportedFileName = Path.GetFileName(dest);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Telemetry] Falha ao exportar logs locais: " + ex.Message);
                exportedFileName = string.Empty;
                return false;
            }
        }

        public void ApplyTelemetryOptIn(bool enabled)
        {
            if (Settings == null)
            {
                return;
            }

            Settings.TelemetryOptIn = enabled;
            Settings.Save();

            if (TelemetrySink != null)
            {
                TelemetrySink.IsEnabled = enabled;
            }

            if (Telemetry != null)
            {
                Telemetry.SetSink(enabled ? (ITelemetrySink)TelemetrySink : _nullSink);
            }
        }

        public void RotateAnonIdNow()
        {
            if (Settings == null)
            {
                return;
            }

            Settings.RotateAnonIdNow();
            if (Telemetry != null)
            {
                Telemetry.RotateAnonPlayerId(Settings.AnonPlayerId);
            }
        }

        public void DeleteTelemetryLogs()
        {
            if (TelemetrySink != null)
            {
                TelemetrySink.DeleteAllLogs();
            }
        }

        public void BeginEraRun(string eraId)
        {
            if (string.IsNullOrEmpty(eraId))
            {
                eraId = Settings != null ? Settings.SelectedEraId : "era_01_primitiva";
            }

            if (_runActive)
            {
                EndEraRun("abandoned", 0, 1f, 1f);
            }

            if (Settings != null)
            {
                Settings.SelectedEraId = eraId;
                Settings.Save();
            }

            _runCounter++;
            _currentRunId = "r-" + _runCounter.ToString("D4");
            _runStartRealtime = Time.realtimeSinceStartup;
            _runActive = true;

            int prevGapS = _lastRunEndRealtime >= 0f
                ? Mathf.Max(0, Mathf.RoundToInt(Time.realtimeSinceStartup - _lastRunEndRealtime))
                : 0;

            if (Telemetry != null)
            {
                Telemetry.SetContext("solo", eraId, Settings != null ? Settings.ActiveHeroId : "grey");
                Dictionary<string, object> payload = new Dictionary<string, object>
                {
                    { "run_id", _currentRunId },
                    { "weapon_id", "luva_de_pulso" },
                    { "weapon_level", 1 },
                    { "fragments_start", 0 },
                    { "prev_run_gap_s", prevGapS }
                };
                Telemetry.Track("run_started", payload);
            }
        }

        public void TrackWaveSpawned(int waveIndex, string towerId, int enemyCount, int clubmenCount, int slingerCount, int towerWaveIndex = 0)
        {
            if (Telemetry == null || !_runActive)
            {
                return;
            }

            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "run_id", _currentRunId },
                { "wave_index", waveIndex },
                { "tower_wave_index", towerWaveIndex > 0 ? towerWaveIndex : waveIndex },
                { "tower_id", string.IsNullOrEmpty(towerId) ? "unknown" : towerId },
                { "enemy_count", Mathf.Max(0, enemyCount) },
                { "clubmen_count", Mathf.Max(0, clubmenCount) },
                { "slinger_count", Mathf.Max(0, slingerCount) }
            };
            Telemetry.Track("wave_spawned", payload);
        }

        public void TrackTowerDestroyed(string towerId, int towerIndex, float towerMaxHp, float activeCombatSeconds, float tugProgress)
        {
            if (Telemetry == null || !_runActive)
            {
                return;
            }

            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "run_id", _currentRunId },
                { "tower_id", string.IsNullOrEmpty(towerId) ? "unknown" : towerId },
                { "tower_index", towerIndex },
                { "tower_max_hp", Math.Round(Mathf.Max(0f, towerMaxHp), 1) },
                { "active_combat_s", Math.Round(Mathf.Max(0f, activeCombatSeconds), 2) },
                { "tug_progress", Math.Round(Mathf.Clamp01(tugProgress), 3) }
            };
            Telemetry.Track("tower_destroyed", payload);
        }

        public void TrackDraftOffered(int draftIndex, string[] offeredIds)
        {
            if (Telemetry == null || !_runActive)
            {
                return;
            }

            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "run_id", _currentRunId },
                { "draft_index", draftIndex },
                { "offered_ids", offeredIds ?? Array.Empty<string>() }
            };
            Telemetry.Track("draft_offered", payload);
        }

        public void TrackDraftPicked(int draftIndex, string pickedId, float decisionSeconds)
        {
            if (Telemetry == null || !_runActive)
            {
                return;
            }

            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "run_id", _currentRunId },
                { "draft_index", draftIndex },
                { "picked_id", string.IsNullOrEmpty(pickedId) ? "unknown" : pickedId },
                { "decision_s", Math.Round(Mathf.Max(0f, decisionSeconds), 2) }
            };
            Telemetry.Track("draft_picked", payload);
        }

        public void TrackPlayerDamaged(string sourceType, float damage, float hpAfter, bool isLethal)
        {
            if (Telemetry == null || !_runActive)
            {
                return;
            }

            Telemetry.TrackDamaged("player_damaged", "hero", sourceType, damage, hpAfter, isLethal);
        }

        public void TrackAnchorDamaged(string sourceType, float damage, float hpAfter, bool isLethal)
        {
            if (Telemetry == null || !_runActive)
            {
                return;
            }

            Telemetry.TrackDamaged("anchor_damaged", "anchor", sourceType, damage, hpAfter, isLethal);
        }

        public void EndEraRun(string endReason, int towersDestroyed, float heroHpPct, float anchorHpPct)
        {
            EndEraRun(endReason, towersDestroyed, heroHpPct, anchorHpPct, 0, 0, Array.Empty<string>());
        }

        public void EndEraRun(
            string endReason,
            int towersDestroyed,
            float heroHpPct,
            float anchorHpPct,
            int enemiesKilled,
            int repulseWaveCasts,
            string[] pickedPowerIds,
            float? activeDurationSeconds = null,
            float? progress01Override = null)
        {
            if (!_runActive)
            {
                return;
            }

            float elapsed = Mathf.Max(0f, Time.realtimeSinceStartup - _runStartRealtime);
            float durationS = activeDurationSeconds.HasValue ? Mathf.Max(0f, activeDurationSeconds.Value) : elapsed;
            string safeReason = string.IsNullOrEmpty(endReason) ? "abandoned" : endReason;
            float effectiveProgress = progress01Override.HasValue
                ? Mathf.Clamp01(progress01Override.Value)
                : (safeReason == "victory" ? 1f : Mathf.Clamp01(towersDestroyed / 3f));

            if (Progress != null)
            {
                Progress.RecordRun(
                    Settings != null ? Settings.SelectedEraId : "era_01_primitiva",
                    safeReason,
                    towersDestroyed,
                    effectiveProgress,
                    enemiesKilled,
                    durationS);
            }

            if (Telemetry != null)
            {
                if (safeReason == "voluntary_retreat")
                {
                    Dictionary<string, object> retreatPayload = new Dictionary<string, object>
                    {
                        { "run_id", _currentRunId },
                        { "towers_destroyed", towersDestroyed },
                        { "hero_hp_pct", Math.Round(Mathf.Clamp01(heroHpPct), 3) },
                        { "anchor_hp_pct", Math.Round(Mathf.Clamp01(anchorHpPct), 3) },
                        { "fragments_carried", 0 },
                        { "elapsed_s", Math.Round(elapsed, 2) }
                    };
                    Telemetry.Track("retreat_triggered", retreatPayload);
                }

                Dictionary<string, object> endPayload = new Dictionary<string, object>
                {
                    { "run_id", _currentRunId },
                    { "end_reason", safeReason },
                    { "duration_s", Math.Round(durationS, 2) },
                    { "wall_duration_s", Math.Round(elapsed, 2) },
                    { "towers_destroyed", towersDestroyed },
                    { "enemies_killed", Mathf.Max(0, enemiesKilled) },
                    { "fragments_earned", 0 },
                    { "stasis_towers_built", 0 },
                    { "stasis_towers_lost", 0 },
                    { "repulse_wave_casts", Mathf.Max(0, repulseWaveCasts) },
                    { "picked_power_ids", pickedPowerIds ?? Array.Empty<string>() },
                    { "weapon_id", "luva_de_pulso" },
                    { "weapon_level", 1 }
                };
                Telemetry.Track("run_ended", endPayload);
                Telemetry.FlushPendingDamage(true);
            }

            _runActive = false;
            _lastRunEndRealtime = Time.realtimeSinceStartup;
            _runsCompleted++;

            FlushTelemetrySafe();

            if (Telemetry != null)
            {
                Telemetry.SetContext("hub", null, Settings != null ? Settings.ActiveHeroId : "grey");
            }
        }

        public void FlushTelemetrySafe()
        {
            if (Telemetry != null)
            {
                Telemetry.Flush();
            }

            if (TelemetrySink != null)
            {
                TelemetrySink.Flush();
            }
        }

        private void EmitSessionStarted()
        {
            if (Telemetry == null)
            {
                return;
            }

            long ageSeconds = Math.Max(0L, DateTimeOffset.UtcNow.ToUnixTimeSeconds() - Settings.AnonIdCreatedUnix);
            int ageDays = (int)(ageSeconds / 86400L);
            string resBucket = Screen.width + "x" + Screen.height;

            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "telemetry_opt_in", Settings.TelemetryOptIn },
                { "is_first_session", Settings.IsFirstSession },
                { "anon_id_age_days", ageDays },
                { "res_bucket", resBucket }
            };

            Telemetry.Track("session_started", payload);
        }

        private void EmitSessionEnded(string exitReason)
        {
            if (_sessionEndedEmitted || Telemetry == null)
            {
                return;
            }

            _sessionEndedEmitted = true;
            int durationS = Mathf.Max(0, Mathf.RoundToInt(Time.realtimeSinceStartup - _sessionStartRealtime));
            int dropped = TelemetrySink != null ? TelemetrySink.DroppedCount : 0;

            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "duration_s", durationS },
                { "runs_completed", _runsCompleted },
                { "dropped_events", dropped },
                { "exit_reason", exitReason }
            };

            Telemetry.Track("session_ended", payload);
        }

        private void HandleUnitySceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (Fps != null)
            {
                Fps.ResetSceneStats();
            }

            ApplyContextForScene(scene.name);
        }

        private void ApplyContextForScene(string sceneName)
        {
            if (Telemetry == null)
            {
                return;
            }

            string heroId = Settings != null ? Settings.ActiveHeroId : "grey";
            if (sceneName == SceneNames.Era01Primitiva)
            {
                string eraId = Settings != null ? Settings.SelectedEraId : "era_01_primitiva";
                Telemetry.SetContext("solo", eraId, heroId);
            }
            else
            {
                Telemetry.SetContext("hub", null, heroId);
            }
        }

        private static void ConfigureDisplayAndFramerate()
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;

            if (Application.isMobilePlatform)
            {
                Screen.orientation = ScreenOrientation.AutoRotation;
            }

            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
        }

        private static string ParseArg(string flagName)
        {
            if (string.IsNullOrEmpty(flagName))
            {
                return null;
            }

            try
            {
                string[] args = Environment.GetCommandLineArgs();
                string prefix = flagName + "=";
                for (int i = 0; i < args.Length; i++)
                {
                    string arg = args[i];
                    if (string.Equals(arg, flagName, StringComparison.OrdinalIgnoreCase))
                    {
                        if (i + 1 < args.Length && !string.IsNullOrEmpty(args[i + 1]))
                        {
                            return args[i + 1];
                        }
                    }
                    else if (arg.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        return arg.Substring(prefix.Length);
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }

            return null;
        }
    }
}
