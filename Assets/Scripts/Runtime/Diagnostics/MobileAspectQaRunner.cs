using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using ChronoCoalition.Runtime.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoCoalition.Runtime.Diagnostics
{
    public class MobileAspectQaRunner : MonoBehaviour
    {
        private const float CleanFpsMeasureSeconds = 1.5f;

        public static bool IsQaRunning { get; private set; }

        private string _outputDir;
        private bool _started;
        private Texture2D _readbackTex;

        private readonly List<string> _screenshots = new List<string>();
        private readonly Dictionary<string, FpsStatsSnapshot> _fpsByScene = new Dictionary<string, FpsStatsSnapshot>();
        private readonly Dictionary<string, MemoryProfileSnapshot> _memoryByScene = new Dictionary<string, MemoryProfileSnapshot>();
        private readonly Dictionary<string, float> _loadTimesMs = new Dictionary<string, float>();

        public void Configure(string outputDir)
        {
            if (_started || string.IsNullOrEmpty(outputDir))
            {
                return;
            }

            _outputDir = outputDir;
            _started = true;
            IsQaRunning = true;
            Application.runInBackground = true;
            Time.timeScale = 1f;
            StartCoroutine(RunQaRoutine());
        }

        private void OnDestroy()
        {
            IsQaRunning = false;
            Time.timeScale = 1f;
            if (_readbackTex != null)
            {
                Destroy(_readbackTex);
                _readbackTex = null;
            }
        }

        private IEnumerator RunQaRoutine()
        {
            try
            {
                Directory.CreateDirectory(_outputDir);
            }
            catch (Exception ex)
            {
                Debug.LogError("[MobileQa] Falha ao criar diretorio: " + ex.Message);
                Application.Quit(1);
                yield break;
            }

            // 1. MainMenu -> CoalitionBase
            yield return WaitForScene(SceneNames.MainMenu, 15f);
            yield return WaitUnscaledSeconds(0.45f);

            MainMenuController menu = FindFirstObjectByType<MainMenuController>();
            if (menu != null)
            {
                menu.TriggerPlayBase();
            }
            else if (GameApp.Instance != null && GameApp.Instance.Flow != null)
            {
                GameApp.Instance.Flow.LoadScene(SceneNames.CoalitionBase);
            }

            yield return WaitForScene(SceneNames.CoalitionBase, 20f);
            RecordLoadTime(SceneNames.CoalitionBase);
            yield return MeasureCleanFps(SceneNames.CoalitionBase);

            GreyTestController basePlayer = FindFirstObjectByType<GreyTestController>();
            CorridorHudController baseHud = FindFirstObjectByType<CorridorHudController>();
            if (basePlayer != null)
            {
                basePlayer.TeleportTo(new Vector3(2.2f, 0f, -15.6f), 0f);
                basePlayer.SetFrozen(true);
            }
            if (baseHud != null)
            {
                baseHud.SetShowcaseJoystick(new Vector2(0.70f, 0.58f), true);
            }
            yield return WaitUnscaledSeconds(0.5f);
            yield return CaptureScreenshot("01-base-mobile-hud.png");
            if (baseHud != null)
            {
                baseHud.ClearShowcaseJoystick();
            }
            if (basePlayer != null)
            {
                basePlayer.SetFrozen(false);
            }

            // 2. Era01_Primitiva -> Draft #1
            if (GameApp.Instance != null)
            {
                GameApp.Instance.BeginEraRun("era_01_primitiva");
                if (GameApp.Instance.Flow != null)
                {
                    GameApp.Instance.Flow.LoadScene(SceneNames.Era01Primitiva);
                }
            }

            yield return WaitForScene(SceneNames.Era01Primitiva, 25f);
            RecordLoadTime(SceneNames.Era01Primitiva);
            yield return WaitForCondition(() => Era1RunManager.Instance != null, 6.0f);
            yield return MeasureCleanFps(SceneNames.Era01Primitiva);

            Era1RunManager run = Era1RunManager.Instance;
            GreyTestController eraPlayer = FindFirstObjectByType<GreyTestController>();
            CorridorHudController eraHud = FindFirstObjectByType<CorridorHudController>();

            if (run != null && eraPlayer != null)
            {
                eraPlayer.TeleportTo(new Vector3(0f, 0f, 47.6f), 0f);
                yield return WaitUnscaledSeconds(0.3f);

                // Destroy T1 to trigger Draft #1
                GeneratorTowerBehaviour t1 = GetTower(run, 0);
                if (t1 != null)
                {
                    t1.ApplyDamage(9999f);
                }
                yield return WaitForCondition(() => run.IsDraftOpen, 4.0f);
                yield return SettleLiveFpsPill();
                yield return CaptureScreenshot("03-era1-draft-mobile.png");

                // 3. Pick Draft #1 -> Destroy T2 -> Pick Draft #2 -> Combat HUD with 2 active cards + joystick
                run.SelectDraftOption(0);
                yield return WaitForCondition(() => !run.IsDraftOpen && Time.timeScale > 0.5f, 3.0f);

                GeneratorTowerBehaviour t2 = GetTower(run, 1);
                if (t2 != null)
                {
                    t2.ApplyDamage(9999f);
                }
                yield return WaitForCondition(() => run.IsDraftOpen, 4.0f);
                run.SelectDraftOption(0);
                yield return WaitForCondition(() => !run.IsDraftOpen && Time.timeScale > 0.5f, 3.0f);

                eraPlayer.SetFrozen(true);
                if (eraHud != null)
                {
                    eraHud.SetShowcaseJoystick(new Vector2(0.72f, 0.55f), true);
                }
                yield return SettleLiveFpsPill();
                yield return CaptureScreenshot("02-era1-combate-mobile-hud.png");

                if (eraHud != null)
                {
                    eraHud.ClearShowcaseJoystick();
                }

                // 4. Destroy T3 -> Victory modal
                GeneratorTowerBehaviour t3 = GetTower(run, 2);
                if (t3 != null)
                {
                    t3.ApplyDamage(9999f);
                }
                yield return WaitForCondition(() => run.IsRunEnded, 4.0f);
                yield return SettleLiveFpsPill();
                yield return CaptureScreenshot("04-era1-vitoria-mobile.png");
            }
            else
            {
                Debug.LogError("[MobileQa] Era1RunManager ou GreyTestController ausente na Era01_Primitiva.");
            }

            Time.timeScale = 1f;
            if (GameApp.HasInstance)
            {
                GameApp.Instance.FinalizeSessionForExit("mobile_qa_complete");
            }

            WriteMetricsJson();
            IsQaRunning = false;
            yield return null;
            yield return null;
            Application.Quit(0);
        }

        private IEnumerator SettleLiveFpsPill()
        {
            yield return WaitUnscaledSeconds(0.15f);
            if (GameApp.HasInstance && GameApp.Instance.Fps != null)
            {
                GameApp.Instance.Fps.ResetSceneStats();
            }
            yield return WaitUnscaledSeconds(0.55f);
        }

        private IEnumerator MeasureCleanFps(string sceneName)
        {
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

            _fpsByScene[sceneName] = GameApp.Instance.Fps.GetSnapshot();
            _memoryByScene[sceneName] = RuntimeMemoryProfiler.Capture(startGc0);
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

        private void WriteMetricsJson()
        {
            try
            {
                StringBuilder sb = new StringBuilder(1024);
                CultureInfo inv = CultureInfo.InvariantCulture;
                int w = Screen.width;
                int h = Screen.height;
                float ratio = h > 0 ? (w / (float)h) : 0f;

                sb.AppendLine("{");
                sb.AppendLine("  \"unity_version\": \"" + EscapeJson(Application.unityVersion) + "\",");
                sb.AppendLine("  \"resolution\": \"" + w + "x" + h + "\",");
                sb.AppendLine("  \"aspect_ratio\": " + ratio.ToString("0.00", inv) + ",");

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
                sb.AppendLine("]");
                sb.AppendLine("}");

                File.WriteAllText(Path.Combine(_outputDir, "metrics.json"), sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[MobileQa] Falha ao gravar metrics.json: " + ex.Message);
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

        private static GeneratorTowerBehaviour GetTower(Era1RunManager run, int index)
        {
            if (run == null || run.Towers == null || index < 0 || index >= run.Towers.Length)
            {
                return null;
            }
            return run.Towers[index];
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
            Debug.LogWarning("[MobileQa] Timeout aguardando cena: " + targetScene);
        }

        private IEnumerator WaitForCondition(Func<bool> predicate, float timeoutUnscaledSeconds)
        {
            float elapsed = 0f;
            while (elapsed < timeoutUnscaledSeconds)
            {
                if (predicate != null && predicate())
                {
                    yield break;
                }
                elapsed += Time.unscaledDeltaTime;
                yield return null;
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

        private IEnumerator CaptureScreenshot(string filename)
        {
            yield return new WaitForEndOfFrame();
            string fullPath = Path.Combine(_outputDir, filename);
            try
            {
                int w = Screen.width;
                int h = Screen.height;
                if (w <= 0 || h <= 0)
                {
                    yield break;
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
                File.WriteAllBytes(fullPath, _readbackTex.EncodeToPNG());
                _screenshots.Add(filename);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[MobileQa] Falha ao capturar PNG (" + fullPath + "): " + ex.Message);
            }
        }
    }
}
