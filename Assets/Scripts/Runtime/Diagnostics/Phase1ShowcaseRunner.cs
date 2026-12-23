using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoCoalition.Runtime.Diagnostics
{
    public class Phase1ShowcaseRunner : MonoBehaviour
    {
        private const int CaptureFps = 30;
        private const float CleanFpsMeasureSeconds = 2.0f;

        public static bool IsShowcaseRunning { get; private set; }
        public static bool IsRecordingVideoFrames { get; private set; }
        public static float LastCleanMeasuredFps { get; private set; }

        private string _outputDir;
        private string _framesDir;
        private bool _started;
        private Texture2D _readbackTex;
        private int _frameCounter;

        private readonly List<string> _screenshots = new List<string>();
        private readonly Dictionary<string, FpsStatsSnapshot> _fpsByScene = new Dictionary<string, FpsStatsSnapshot>();
        private readonly Dictionary<string, MemoryProfileSnapshot> _memoryByScene = new Dictionary<string, MemoryProfileSnapshot>();
        private readonly Dictionary<string, float> _loadTimesMs = new Dictionary<string, float>();
        private bool _gateTriggeredNaturally;
        private bool _returnToBaseOk;
        private float _era1MaxY;

        public void Configure(string outputDir)
        {
            if (_started || string.IsNullOrEmpty(outputDir))
            {
                return;
            }

            _outputDir = outputDir;
            _framesDir = Path.Combine(_outputDir, "_frames");
            _started = true;
            IsShowcaseRunning = true;
            IsRecordingVideoFrames = false;
            LastCleanMeasuredFps = 0f;
            Application.runInBackground = true;
            StartCoroutine(RunShowcaseRoutine());
        }

        private void OnDestroy()
        {
            IsShowcaseRunning = false;
            SetVideoRecording(false);
            if (_readbackTex != null)
            {
                Destroy(_readbackTex);
                _readbackTex = null;
            }
        }

        private static void SetVideoRecording(bool recording)
        {
            IsRecordingVideoFrames = recording;
            Time.captureFramerate = recording ? CaptureFps : 0;
        }

        private IEnumerator RunShowcaseRoutine()
        {
            try
            {
                Directory.CreateDirectory(_outputDir);
                Directory.CreateDirectory(_framesDir);
            }
            catch (Exception ex)
            {
                Debug.LogError("[Showcase] Falha ao criar diretorios de saida: " + ex.Message);
                Application.Quit(1);
                yield break;
            }

            // 1. MainMenu flow
            yield return WaitForScene(SceneNames.MainMenu, 15f);
            yield return WaitUnscaledSeconds(0.6f);

            MainMenuController menu = FindFirstObjectByType<MainMenuController>();
            if (menu != null)
            {
                yield return WaitFrames(4);
                yield return CaptureScreenshot("01-menu-inicial.png");

                menu.ShowPanel("characters");
                yield return WaitFrames(6);
                yield return CaptureScreenshot("02-menu-personagens.png");

                menu.ShowPanel("settings");
                yield return WaitFrames(6);
                yield return CaptureScreenshot("03-menu-configuracoes.png");

                menu.ShowPanel("home");
                yield return WaitFrames(4);
                menu.TriggerPlayBase();
            }
            else
            {
                Debug.LogWarning("[Showcase] MainMenuController nao encontrado; indo direto para CoalitionBase.");
                if (GameApp.Instance != null && GameApp.Instance.Flow != null)
                {
                    GameApp.Instance.Flow.LoadScene(SceneNames.CoalitionBase);
                }
            }

            // 2. CoalitionBase flow
            yield return WaitForScene(SceneNames.CoalitionBase, 20f);
            RecordLoadTime(SceneNames.CoalitionBase);

            // IMPORTANT: measure clean real GPU FPS BEFORE starting ReadPixels / _frames capture!
            yield return MeasureCleanFps(SceneNames.CoalitionBase);

            CorridorHudController baseHud = FindFirstObjectByType<CorridorHudController>();
            GreyTestController basePlayer = FindFirstObjectByType<GreyTestController>();
            IsometricCameraRig baseRig = FindFirstObjectByType<IsometricCameraRig>();

            if (basePlayer != null && basePlayer.InputSource != null)
            {
                // Place Grey cleanly on south spine in front of the outer ring so ÂNCORA TEMPORAL label never overlaps Grey or the 6 gems
                basePlayer.TeleportTo(new Vector3(0f, 0f, -23.5f), 0f);
                if (GameApp.HasInstance && GameApp.Instance.Fps != null)
                {
                    GameApp.Instance.Fps.ResetSceneStats();
                }
                if (baseRig != null)
                {
                    baseRig.SetTemporaryFraming(36f, 47.5f, 43f, new Vector3(-0.8f, 1.5f, -14.8f), 36f);
                }
                yield return WaitUnscaledSeconds(0.95f);
                yield return CaptureScreenshot("04-base-coalizao-visao-geral.png");

                // Restore real MOBA gameplay framing (47 deg / 13.5 m / FOV 38 deg)
                if (baseRig != null)
                {
                    baseRig.ClearTemporaryFraming();
                }

                // Enable deterministic 30fps capture for video frames
                SetVideoRecording(true);

                // Walk near Temporal Anchor (2.2, -15.6) — dist to (0, -14) is 2.72 m <= 5.0 m, so INTERAGIR [E] activates!
                yield return DriveAndRecord(basePlayer, "base_anchor", new Vector2(2.2f, -15.6f), 6.0f, 1, 0.55f);

                // Pause video capture briefly so live FPS HUD reports true GPU FPS (~60 FPS)
                // Freeze Grey so synthetic showcase joystick tilt does NOT walk him outside Âncora Temporal's 5.0 m radius!
                SetVideoRecording(false);
                basePlayer.SetFrozen(true);
                if (GameApp.HasInstance && GameApp.Instance.Fps != null)
                {
                    GameApp.Instance.Fps.ResetSceneStats();
                }
                if (baseHud != null)
                {
                    baseHud.SetShowcaseJoystick(new Vector2(0.72f, 0.68f), true);
                }
                yield return WaitUnscaledSeconds(1.05f);
                yield return CaptureScreenshot("05-base-com-joystick-mobile.png");

                if (baseHud != null)
                {
                    baseHud.ClearShowcaseJoystick();
                }
                basePlayer.SetFrozen(false);

                SetVideoRecording(true);

                // Walk forward to Portão Zero (0, 0) until real GatePortalTrigger fires!
                float gateTimeout = 12.0f;
                float elapsed = 0f;
                basePlayer.InputSource.SetOverride(Vector2.up);
                while (elapsed < gateTimeout)
                {
                    if (SceneManager.GetActiveScene().name == SceneNames.Era01Primitiva ||
                        (GameApp.HasInstance && GameApp.Instance.Flow != null && GameApp.Instance.Flow.IsTransitioning))
                    {
                        _gateTriggeredNaturally = true;
                        break;
                    }

                    yield return CaptureVideoFrame();

                    elapsed += Time.deltaTime;
                }

                if (basePlayer != null && basePlayer.InputSource != null)
                {
                    basePlayer.InputSource.ClearOverride();
                }

                // Disable captureFramerate during scene transition/load
                SetVideoRecording(false);

                if (!_gateTriggeredNaturally)
                {
                    Debug.LogWarning("[Showcase] GatePortalTrigger nao disparou no timeout; usando fallback.");
                    if (GameApp.Instance != null)
                    {
                        GameApp.Instance.BeginEraRun("era_01_primitiva");
                        if (GameApp.Instance.Flow != null)
                        {
                            GameApp.Instance.Flow.LoadScene(SceneNames.Era01Primitiva);
                        }
                    }
                }
            }

            // 3. Era01_Primitiva flow
            yield return WaitForScene(SceneNames.Era01Primitiva, 25f);
            RecordLoadTime(SceneNames.Era01Primitiva);

            // IMPORTANT: measure clean real GPU FPS BEFORE ReadPixels / _frames capture!
            yield return MeasureCleanFps(SceneNames.Era01Primitiva);

            CorridorHudController eraHud = FindFirstObjectByType<CorridorHudController>();
            GreyTestController eraPlayer = FindFirstObjectByType<GreyTestController>();
            IsometricCameraRig eraRig = FindFirstObjectByType<IsometricCameraRig>();

            if (eraPlayer != null && eraPlayer.InputSource != null)
            {
                SetVideoRecording(true);

                // Bypass Era1Anchor at (0,0,-12), walk cleanly to Ramp RP1 mouth (Z=30), climb straight east onto +1.5m flank!
                yield return DriveAndRecord(eraPlayer, "era1_bypass_anchor", new Vector2(4.6f, -12f), 4.5f, 2);
                yield return DriveAndRecord(eraPlayer, "era1_z22", new Vector2(4.6f, 22f), 12.0f, 1);
                yield return DriveAndRecord(eraPlayer, "era1_rp1_mouth", new Vector2(4.8f, 30f), 5.0f, 1);
                yield return DriveAndRecord(eraPlayer, "era1_rp1_top", new Vector2(12.2f, 30f), 5.5f, 1);
                yield return DriveAndRecord(eraPlayer, "era1_flank_walk", new Vector2(12.2f, 35.5f), 4.5f, 1, 0.65f);

                // 06: Entrada — Grey on elevated south flank Z~35 + log bridge + stepping stones + crystal river + C1/C2 + RP1 + cliff + T1
                SetVideoRecording(false);
                if (eraRig != null)
                {
                    eraRig.SetTemporaryFraming(35f, 34f, 44f, new Vector3(1.0f, 1.0f, 33.5f));
                }
                yield return WaitUnscaledSeconds(0.45f);
                if (GameApp.HasInstance && GameApp.Instance.Fps != null)
                {
                    GameApp.Instance.Fps.ResetSceneStats();
                }
                yield return WaitUnscaledSeconds(1.10f);
                yield return CaptureScreenshot("06-era-01-entrada-corredor.png");

                if (eraRig != null)
                {
                    eraRig.ClearTemporaryFraming();
                }

                // Resume video capture, return cleanly down RP1, advance through T1 into Event Zone (Z=65..105)
                SetVideoRecording(true);
                yield return DriveAndRecord(eraPlayer, "era1_rp1_return_top", new Vector2(12.0f, 30f), 4.5f, 1);
                yield return DriveAndRecord(eraPlayer, "era1_rp1_return_road", new Vector2(4.5f, 30f), 5.5f, 1);
                yield return DriveAndRecord(eraPlayer, "era1_past_t1", new Vector2(4.5f, 68f), 14.0f, 2);
                yield return DriveAndRecord(eraPlayer, "era1_mid_event_t2", new Vector2(3.5f, 96f), 12.0f, 1);

                // 07: Meio — Event Zone Z=65..105, RP2, C4 elevated, C5, T2 · GRANDE FOGUEIRA, Z3 palisade entrance + Grey
                SetVideoRecording(false);
                if (GameApp.HasInstance && GameApp.Instance.Fps != null)
                {
                    GameApp.Instance.Fps.ResetSceneStats();
                }
                if (eraRig != null)
                {
                    eraRig.SetTemporaryFraming(37f, 32f, 43f, new Vector3(1.0f, 1.2f, 102.0f));
                }
                yield return WaitUnscaledSeconds(0.95f);
                yield return CaptureScreenshot("07-era-01-meio-evento-t2.png");

                if (eraRig != null)
                {
                    eraRig.ClearTemporaryFraming();
                }

                // Resume video capture, thread cleanly past T2 (radius 2.95 vs east wall 5.0) into Z3 chokepoint (1.5, 134)
                SetVideoRecording(true);
                yield return DriveAndRecord(eraPlayer, "era1_bypass_t2", new Vector2(4.0f, 118f), 10.0f, 1);
                yield return DriveAndRecord(eraPlayer, "era1_chokepoint", new Vector2(1.5f, 139f), 10.0f, 1, 0.65f);

                if (SceneManager.GetActiveScene().name != SceneNames.Era01Primitiva)
                {
                    Debug.LogError("[Showcase] ERRO: cena inesperada antes de 08: " + SceneManager.GetActiveScene().name);
                }

                // 08: Gargalo & Arena — 10 m palisade chokepoint Z3, T3 with banners, Uga stone arena, cave arch, curved river + Grey
                SetVideoRecording(false);
                if (eraRig != null)
                {
                    eraRig.SetTemporaryFraming(34f, 36f, 46f, new Vector3(0.5f, 1.2f, 156.5f));
                }
                yield return WaitUnscaledSeconds(0.45f);
                if (GameApp.HasInstance && GameApp.Instance.Fps != null)
                {
                    GameApp.Instance.Fps.ResetSceneStats();
                }
                yield return WaitUnscaledSeconds(1.05f);
                yield return CaptureScreenshot("08-era-01-gargalo-arena.png");

                if (eraRig != null)
                {
                    eraRig.ClearTemporaryFraming();
                }

                // Stop captureFramerate before returning to base
                SetVideoRecording(false);

                if (eraHud != null)
                {
                    eraHud.TriggerReturnToBase();
                }
                else if (GameApp.Instance != null && GameApp.Instance.Flow != null)
                {
                    GameApp.Instance.EndEraRun("voluntary_retreat", 0, 1f, 1f);
                    GameApp.Instance.Flow.LoadScene(SceneNames.CoalitionBase);
                }

                yield return WaitForScene(SceneNames.CoalitionBase, 20f);
                _returnToBaseOk = SceneManager.GetActiveScene().name == SceneNames.CoalitionBase;
            }

            // 4. Flush telemetry and write metrics.json
            SetVideoRecording(false);
            if (GameApp.HasInstance)
            {
                GameApp.Instance.FinalizeSessionForExit("showcase_complete");
            }

            WriteMetricsJson();
            IsShowcaseRunning = false;
            yield return WaitFrames(2);
            Application.Quit(0);
        }

        private IEnumerator WaitForScene(string targetScene, float timeoutSeconds)
        {
            float elapsed = 0f;
            while (elapsed < timeoutSeconds)
            {
                bool activeMatch = SceneManager.GetActiveScene().name == targetScene;
                bool transitioning = GameApp.HasInstance && GameApp.Instance.Flow != null && GameApp.Instance.Flow.IsTransitioning;
                if (activeMatch && !transitioning)
                {
                    yield break;
                }

                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            Debug.LogWarning("[Showcase] Timeout aguardando cena: " + targetScene);
        }

        private IEnumerator MeasureCleanFps(string sceneName)
        {
            SetVideoRecording(false);
            if (!GameApp.HasInstance || GameApp.Instance.Fps == null)
            {
                yield break;
            }

            GameApp.Instance.Fps.ResetSceneStats();
            int startGc0 = RuntimeMemoryProfiler.BeginGcGen0Marker();
            float elapsed = 0f;
            while (elapsed < CleanFpsMeasureSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            FpsStatsSnapshot snap = GameApp.Instance.Fps.GetSnapshot();
            _fpsByScene[sceneName] = snap;
            _memoryByScene[sceneName] = RuntimeMemoryProfiler.Capture(startGc0);
            LastCleanMeasuredFps = snap.AvgFps;
        }

        private void RecordLoadTime(string sceneName)
        {
            if (GameApp.HasInstance && GameApp.Instance.Flow != null)
            {
                float ms;
                if (GameApp.Instance.Flow.LoadTimesMsByScene.TryGetValue(sceneName, out ms))
                {
                    _loadTimesMs[sceneName] = ms;
                }
                else
                {
                    _loadTimesMs[sceneName] = GameApp.Instance.Flow.LastLoadTimeMs;
                }
            }
        }

        private IEnumerator DriveAndRecord(GreyTestController player, string wpLabel, Vector2 targetXZ, float timeoutSimSeconds, int recordEveryNthFrame, float stopDistance = 1.25f)
        {
            if (player == null)
            {
                Debug.LogWarning("[Showcase] WP " + wpLabel + " abortado: player == null (cena=" + SceneManager.GetActiveScene().name + ")");
                yield break;
            }

            if (player.InputSource == null)
            {
                Debug.LogWarning("[Showcase] WP " + wpLabel + " abortado: InputSource == null");
                yield break;
            }

            float elapsed = 0f;
            int tick = 0;
            bool reached = false;
            while (elapsed < timeoutSimSeconds)
            {
                if (player == null)
                {
                    yield break;
                }

                Vector3 pos = player.transform.position;
                if (SceneManager.GetActiveScene().name == SceneNames.Era01Primitiva && pos.y > _era1MaxY)
                {
                    _era1MaxY = pos.y;
                }

                Vector2 delta = new Vector2(targetXZ.x - pos.x, targetXZ.y - pos.z);
                if (delta.magnitude <= stopDistance)
                {
                    reached = true;
                    break;
                }

                player.InputSource.SetOverride(delta.normalized);
                tick++;
                bool capturedThisTick = false;
                if (recordEveryNthFrame > 0 && tick % recordEveryNthFrame == 0)
                {
                    yield return CaptureVideoFrame();
                    capturedThisTick = true;
                }

                if (!capturedThisTick || recordEveryNthFrame > 1)
                {
                    yield return null;
                }

                elapsed += Time.deltaTime;
            }

            if (player != null)
            {
                Vector3 endPos = player.transform.position;
                if (SceneManager.GetActiveScene().name == SceneNames.Era01Primitiva && endPos.y > _era1MaxY)
                {
                    _era1MaxY = endPos.y;
                }
                Debug.Log("[Showcase] WP " + wpLabel + " reached=" + reached +
                          " elapsed=" + elapsed.ToString("0.00", CultureInfo.InvariantCulture) + "s" +
                          " pos=(" + endPos.x.ToString("0.00", CultureInfo.InvariantCulture) + ", " +
                          endPos.y.ToString("0.00", CultureInfo.InvariantCulture) + ", " +
                          endPos.z.ToString("0.00", CultureInfo.InvariantCulture) + ")");

                if (player.InputSource != null)
                {
                    player.InputSource.ClearOverride();
                }
            }
        }

        private IEnumerator WaitUnscaledSeconds(float seconds)
        {
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        private IEnumerator WaitFrames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return null;
            }
        }

        private IEnumerator CaptureScreenshot(string filename)
        {
            yield return new WaitForEndOfFrame();
            string fullPath = Path.Combine(_outputDir, filename);
            if (SaveScreenToPng(fullPath))
            {
                _screenshots.Add(filename);
            }
        }

        private IEnumerator CaptureVideoFrame()
        {
            yield return new WaitForEndOfFrame();
            string filename = "frame_" + _frameCounter.ToString("D4") + ".png";
            string fullPath = Path.Combine(_framesDir, filename);
            if (SaveScreenToPng(fullPath))
            {
                _frameCounter++;
            }
        }

        private bool SaveScreenToPng(string fullPath)
        {
            try
            {
                int w = Screen.width;
                int h = Screen.height;
                if (w <= 0 || h <= 0)
                {
                    return false;
                }

                if (_readbackTex == null || _readbackTex.width != w || _readbackTex.height != h)
                {
                    if (_readbackTex != null)
                    {
                        Destroy(_readbackTex);
                    }
                    _readbackTex = new Texture2D(w, h, TextureFormat.RGB24, false);
                }

                _readbackTex.ReadPixels(new Rect(0f, 0f, w, h), 0, 0, false);
                _readbackTex.Apply(false, false);

                byte[] png = _readbackTex.EncodeToPNG();
                File.WriteAllBytes(fullPath, png);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Showcase] Falha ao capturar PNG (" + fullPath + "): " + ex.Message);
                return false;
            }
        }

        private void WriteMetricsJson()
        {
            try
            {
                StringBuilder sb = new StringBuilder(1024);
                CultureInfo inv = CultureInfo.InvariantCulture;

                sb.AppendLine("{");
                sb.AppendLine("  \"unity_version\": \"" + EscapeJson(Application.unityVersion) + "\",");
                sb.AppendLine("  \"resolution\": \"" + Screen.width + "x" + Screen.height + "\",");

                sb.AppendLine("  \"load_times_ms\": {");
                int li = 0;
                foreach (KeyValuePair<string, float> kv in _loadTimesMs)
                {
                    string comma = (li < _loadTimesMs.Count - 1) ? "," : "";
                    sb.AppendLine("    \"" + EscapeJson(kv.Key) + "\": " + kv.Value.ToString("0.00", inv) + comma);
                    li++;
                }
                sb.AppendLine("  },");

                sb.AppendLine("  \"fps_stats_per_scene\": {");
                int fi = 0;
                foreach (KeyValuePair<string, FpsStatsSnapshot> kv in _fpsByScene)
                {
                    FpsStatsSnapshot s = kv.Value;
                    string comma = (fi < _fpsByScene.Count - 1) ? "," : "";
                    sb.AppendLine("    \"" + EscapeJson(kv.Key) + "\": {");
                    sb.AppendLine("      \"avg_fps\": " + s.AvgFps.ToString("0.00", inv) + ",");
                    sb.AppendLine("      \"min_fps\": " + s.MinFps.ToString("0.00", inv) + ",");
                    sb.AppendLine("      \"p95_frame_ms\": " + s.P95FrameMs.ToString("0.00", inv) + ",");
                    sb.AppendLine("      \"max_frame_ms\": " + s.MaxFrameMs.ToString("0.00", inv) + ",");
                    sb.AppendLine("      \"sample_count\": " + s.SampleCount);
                    sb.AppendLine("    }" + comma);
                    fi++;
                }
                sb.AppendLine("  },");

                sb.AppendLine("  \"memory_profile_per_scene\": {");
                int mi = 0;
                foreach (KeyValuePair<string, MemoryProfileSnapshot> kv in _memoryByScene)
                {
                    MemoryProfileSnapshot m = kv.Value;
                    string comma = (mi < _memoryByScene.Count - 1) ? "," : "";
                    sb.AppendLine("    \"" + EscapeJson(kv.Key) + "\": {");
                    sb.AppendLine("      \"total_allocated_mb\": " + m.TotalAllocatedMb.ToString("0.00", inv) + ",");
                    sb.AppendLine("      \"total_reserved_mb\": " + m.TotalReservedMb.ToString("0.00", inv) + ",");
                    sb.AppendLine("      \"mono_used_mb\": " + m.MonoUsedMb.ToString("0.00", inv) + ",");
                    sb.AppendLine("      \"gc_managed_mb\": " + m.GcManagedMb.ToString("0.00", inv) + ",");
                    sb.AppendLine("      \"gc_gen0_delta\": " + m.GcGen0Delta);
                    sb.AppendLine("    }" + comma);
                    mi++;
                }
                sb.AppendLine("  },");

                sb.Append("  \"screenshots\": [");
                for (int i = 0; i < _screenshots.Count; i++)
                {
                    if (i > 0) sb.Append(", ");
                    sb.Append("\"" + EscapeJson(_screenshots[i]) + "\"");
                }
                sb.AppendLine("],");

                string logPath = GameApp.HasInstance && GameApp.Instance.TelemetrySink != null
                    ? GameApp.Instance.TelemetrySink.GetCurrentLogFilePath()
                    : string.Empty;
                string redactedLogName = string.IsNullOrEmpty(logPath) ? string.Empty : Path.GetFileName(logPath);
                int eventsWritten = GameApp.HasInstance && GameApp.Instance.TelemetrySink != null
                    ? GameApp.Instance.TelemetrySink.WrittenCount
                    : 0;
                int dropped = GameApp.HasInstance && GameApp.Instance.TelemetrySink != null
                    ? GameApp.Instance.TelemetrySink.DroppedCount
                    : 0;

                sb.AppendLine("  \"frame_count\": " + _frameCounter + ",");
                sb.AppendLine("  \"gate_triggered_naturally\": " + (_gateTriggeredNaturally ? "true" : "false") + ",");
                sb.AppendLine("  \"return_to_base_ok\": " + (_returnToBaseOk ? "true" : "false") + ",");
                sb.AppendLine("  \"era1_max_y\": " + _era1MaxY.ToString("0.00", inv) + ",");
                sb.AppendLine("  \"telemetry_log_file\": \"" + EscapeJson(redactedLogName) + "\",");
                sb.AppendLine("  \"telemetry_events_written\": " + eventsWritten + ",");
                sb.AppendLine("  \"telemetry_dropped_events\": " + dropped);
                sb.AppendLine("}");

                File.WriteAllText(Path.Combine(_outputDir, "metrics.json"), sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Showcase] Falha ao gravar metrics.json: " + ex.Message);
            }
        }

        private static string EscapeJson(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder(input.Length + 8);
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                switch (c)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '"': sb.Append("\\\""); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\t': sb.Append("\\t"); break;
                    default: sb.Append(c); break;
                }
            }
            return sb.ToString();
        }
    }
}
