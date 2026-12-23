using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using ChronoCoalition.Core.Combat;
using ChronoCoalition.Runtime.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoCoalition.Runtime.Diagnostics
{
    public class Phase2ShowcaseRunner : MonoBehaviour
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
        private int _towersDestroyedInVictoryRun;
        private int _enemiesKilledInVictoryRun;
        private int _draftsPickedInVictoryRun;
        private bool _victoryReached;
        private bool _defeatReached;
        private bool _returnToBaseOk;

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
            Time.timeScale = 1f;
            StartCoroutine(RunShowcaseRoutine());
        }

        private void OnDestroy()
        {
            IsShowcaseRunning = false;
            SetVideoRecording(false);
            Time.timeScale = 1f;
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
                Debug.LogError("[Phase2Showcase] Falha ao criar diretorios de saida: " + ex.Message);
                Application.Quit(1);
                yield break;
            }

            // 1. MainMenu -> CoalitionBase
            yield return WaitForScene(SceneNames.MainMenu, 15f);
            yield return WaitUnscaledSeconds(0.5f);

            MainMenuController menu = FindFirstObjectByType<MainMenuController>();
            if (menu != null)
            {
                yield return WaitFrames(3);
                menu.TriggerPlayBase();
            }
            else if (GameApp.Instance != null && GameApp.Instance.Flow != null)
            {
                GameApp.Instance.Flow.LoadScene(SceneNames.CoalitionBase);
            }

            // 2. CoalitionBase clean FPS + walk naturally through Gate Zero
            yield return WaitForScene(SceneNames.CoalitionBase, 20f);
            RecordLoadTime(SceneNames.CoalitionBase);
            yield return MeasureCleanFps(SceneNames.CoalitionBase);

            GreyTestController basePlayer = FindFirstObjectByType<GreyTestController>();
            IsometricCameraRig baseRig = FindFirstObjectByType<IsometricCameraRig>();
            if (basePlayer != null && basePlayer.InputSource != null)
            {
                SetVideoRecording(true);
                basePlayer.TeleportTo(new Vector3(0f, 0f, -22.5f), 0f);
                if (baseRig != null)
                {
                    baseRig.SetTemporaryFraming(35f, 35.0f, 43f, new Vector3(0f, 2.8f, -15.0f));
                }
                yield return CaptureVideoFrames(32);
                if (baseRig != null)
                {
                    baseRig.ClearTemporaryFraming();
                }

                yield return DriveAndRecord(basePlayer, "p2_base_gate_approach", new Vector2(2.6f, -12.5f), 5.0f, 2, 1.2f);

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
                    elapsed += Time.unscaledDeltaTime;
                }

                if (basePlayer != null && basePlayer.InputSource != null)
                {
                    basePlayer.InputSource.ClearOverride();
                }

                SetVideoRecording(false);
            }

            if (!_gateTriggeredNaturally)
            {
                Debug.LogWarning("[Phase2Showcase] GatePortalTrigger nao disparou no timeout; usando fallback.");
                if (GameApp.Instance != null)
                {
                    GameApp.Instance.BeginEraRun("era_01_primitiva");
                    if (GameApp.Instance.Flow != null)
                    {
                        GameApp.Instance.Flow.LoadScene(SceneNames.Era01Primitiva);
                    }
                }
            }

            // 3. Era01_Primitiva — Run #1 (Victory flow + Combat + Draft + Victory + Return to Base)
            yield return WaitForScene(SceneNames.Era01Primitiva, 25f);
            RecordLoadTime(SceneNames.Era01Primitiva);
            yield return WaitForRunManager(6.0f);
            yield return MeasureCleanFps(SceneNames.Era01Primitiva);

            Era1RunManager run = Era1RunManager.Instance;
            GreyTestController eraPlayer = FindFirstObjectByType<GreyTestController>();
            IsometricCameraRig eraRig = FindFirstObjectByType<IsometricCameraRig>();

            if (run != null && eraPlayer != null && eraPlayer.InputSource != null)
            {
                if (eraRig != null)
                {
                    eraRig.UseMobaCloseFraming = true;
                    eraRig.ClearTemporaryFraming();
                }

                SetVideoRecording(true);

                // Bypass Era1Anchor cleanly and advance to combat range of T1 (Z=55)
                yield return DriveAndRecord(eraPlayer, "p2_bypass_anchor", new Vector2(4.4f, -12f), 8.0f, 3, 1.35f);
                yield return DriveAndRecord(eraPlayer, "p2_road_z26", new Vector2(3.6f, 26f), 14.0f, 4, 1.6f);
                run.ForceSpawnWaveForTest();
                yield return DriveAndRecord(eraPlayer, "p2_approach_t1", new Vector2(0.0f, 47.6f), 12.0f, 3, 0.75f);

                // Ensure alive enemies are visible in frame for 01-combate-era1.png
                if (run.AliveEnemyCount < 2)
                {
                    run.ForceSpawnWaveForTest();
                }

                // Wait briefly so enemies close in and auto-attack Psychic Pulse bolts travel on screen
                yield return RecordForUnscaledSeconds(0.7f);

                // Pause video capture briefly so live FPS HUD displays clean real GPU FPS
                SetVideoRecording(false);

                // Keep the automated non-kiting showcase bot healthy through T1-T3 (does not affect normal gameplay)
                if (run.Hero != null && run.Hero.CurrentHp < 105f)
                {
                    run.Hero.Heal(105f - run.Hero.CurrentHp);
                }

                // Frame Grey + cyan Repulse Wave + 3 enemies + T1 bonfire & health bar cleanly below top-center HUD
                if (eraRig != null)
                {
                    eraRig.SetTemporaryFraming(43f, 26.5f, 46f, new Vector3(0.0f, 1.0f, 50.2f));
                }

                // Settle rolling FPS buffer cleanly after pausing PNG readback (eliminates transient 43 FPS pill spike)
                yield return WaitUnscaledSeconds(0.35f);
                if (GameApp.HasInstance && GameApp.Instance.Fps != null)
                {
                    GameApp.Instance.Fps.ResetSceneStats();
                }
                yield return WaitUnscaledSeconds(0.85f);

                // Guarantee 3 visible enemies spaced laterally so T1 nameplate stays readable (Onda A5/A7)
                if (run.AliveEnemyCount < 3)
                {
                    run.SpawnEnemyAt(PrimitiveEnemyKind.Clubman, new Vector3(-2.6f, 0f, 49.3f));
                    run.SpawnEnemyAt(PrimitiveEnemyKind.Clubman, new Vector3(2.6f, 0f, 49.5f));
                    run.SpawnEnemyAt(PrimitiveEnemyKind.Slinger, new Vector3(1.6f, 0f, 51.6f));
                }

                // Nudge any enemy standing dead-center in front of the T1 · GRANDE FOGUEIRA plaque aside laterally
                IReadOnlyList<PrimitiveEnemyController> activeEnemies = run.ActiveEnemies;
                for (int ei = 0; ei < activeEnemies.Count; ei++)
                {
                    PrimitiveEnemyController enemy = activeEnemies[ei];
                    if (enemy == null || !enemy.IsAlive) continue;
                    Vector3 ep = enemy.transform.position;
                    if (Mathf.Abs(ep.x) < 2.35f && ep.z > 48.6f && ep.z < 54.5f)
                    {
                        ep.x = ep.x >= 0f ? 2.75f : -2.75f;
                        enemy.transform.position = ep;
                    }
                }

                GeneratorTowerBehaviour t1Preview = GetTower(run, 0);
                if (t1Preview != null && !t1Preview.IsDestroyed && t1Preview.CurrentHp >= t1Preview.MaxHp - 1f)
                {
                    t1Preview.ApplyDamage(65f);
                }

                // Fire Repulse Wave [Q] + 2 visible mid-flight Psychic Pulse bolts right before snapshot
                if (run.Hero != null)
                {
                    run.Hero.TryCastRepulseWave();
                    Vector3 heroPos = run.Hero.transform.position;
                    run.SpawnPsychicPulse(heroPos + Vector3.up * 0.95f + new Vector3(-1.05f, 0f, 1.45f), new Vector3(-0.22f, 0f, 0.97f).normalized, 14f, 22f, 12f, 1.8f, 0.2f, 1f);
                    run.SpawnPsychicPulse(heroPos + Vector3.up * 0.95f + new Vector3(1.10f, 0f, 1.65f), new Vector3(0.22f, 0f, 0.97f).normalized, 14f, 22f, 12f, 1.8f, 0.2f, 1f);
                }
                yield return WaitUnscaledSeconds(0.06f);
                yield return CaptureScreenshot("01-combate-era1.png");

                if (eraRig != null)
                {
                    eraRig.ClearTemporaryFraming();
                }

                // Resume video capture and destroy T1 progressively so flame damage states + Draft trigger naturally
                SetVideoRecording(true);
                yield return RecordForUnscaledSeconds(0.35f);

                GeneratorTowerBehaviour t1 = GetTower(run, 0);
                yield return DamageTowerGradually(t1, 120f, 0.25f, 6.0f);

                // Wait for Draft 1-de-3 modal (Time.timeScale == 0f!)
                yield return WaitForCondition(() => run.IsDraftOpen, 4.0f);
                if (run.IsDraftOpen)
                {
                    yield return WaitUnscaledSeconds(0.35f);
                    yield return WaitFrames(3);
                    yield return CaptureVideoFrames(6);
                    yield return CaptureScreenshot("02-draft-1-de-3.png");
                    yield return CaptureVideoFrames(4);

                    run.SelectDraftOption(0);
                    _draftsPickedInVictoryRun++;
                    yield return WaitForCondition(() => !run.IsDraftOpen && Time.timeScale > 0.5f, 3.0f);
                    if (run.Hero != null) run.Hero.Heal(999f);
                    yield return CaptureVideoFrames(8);
                }
                else
                {
                    Debug.LogWarning("[Phase2Showcase] Draft #1 nao abriu apos destruir T1.");
                }

                // Advance toward T2 (Z=115), destroy T2, pick Draft #2
                yield return DriveAndRecord(eraPlayer, "p2_past_t1", new Vector2(4.0f, 70f), 12.0f, 4, 1.8f);
                run.ForceSpawnWaveForTest();
                if (run.Hero != null && run.Hero.CurrentHp < 90f) run.Hero.Heal(999f);
                yield return DriveAndRecord(eraPlayer, "p2_approach_t2", new Vector2(2.6f, 102f), 14.0f, 4, 1.8f);

                GeneratorTowerBehaviour t2 = GetTower(run, 1);
                yield return DamageTowerGradually(t2, 200f, 0.22f, 6.0f);

                yield return WaitForCondition(() => run.IsDraftOpen, 4.0f);
                if (run.IsDraftOpen)
                {
                    yield return WaitUnscaledSeconds(0.3f);
                    yield return CaptureVideoFrames(6);
                    int secondSlot = (run.Draft != null && run.Draft.CurrentOffer != null && run.Draft.CurrentOffer.Count > 1) ? 1 : 0;
                    run.SelectDraftOption(secondSlot);
                    _draftsPickedInVictoryRun++;
                    yield return WaitForCondition(() => !run.IsDraftOpen && Time.timeScale > 0.5f, 3.0f);
                    if (run.Hero != null) run.Hero.Heal(999f);
                    yield return CaptureVideoFrames(6);
                }
                else
                {
                    Debug.LogWarning("[Phase2Showcase] Draft #2 nao abriu apos destruir T2.");
                }

                // Advance through Z3 chokepoint toward T3 (Z=160) and destroy T3 to reach Victory
                if (run.Hero != null && run.Hero.CurrentHp < 90f) run.Hero.Heal(999f);
                yield return DriveAndRecord(eraPlayer, "p2_chokepoint", new Vector2(1.8f, 132f), 14.0f, 4, 1.8f);
                if (run.Hero != null && run.Hero.CurrentHp < 90f) run.Hero.Heal(999f);
                yield return DriveAndRecord(eraPlayer, "p2_approach_t3", new Vector2(1.6f, 149f), 12.0f, 4, 1.8f);

                GeneratorTowerBehaviour t3 = GetTower(run, 2);
                yield return DamageTowerGradually(t3, 300f, 0.22f, 6.0f);

                yield return WaitForCondition(() => run.IsRunEnded && run.TugOfWar != null && run.TugOfWar.Outcome == RunOutcome.Victory, 4.0f);
                if (run.IsRunEnded && run.TugOfWar != null && run.TugOfWar.Outcome == RunOutcome.Victory)
                {
                    _victoryReached = true;
                    _towersDestroyedInVictoryRun = run.TugOfWar.TowersDestroyed;
                    _enemiesKilledInVictoryRun = run.EnemiesKilled;
                }
                else
                {
                    Debug.LogWarning("[Phase2Showcase] Vitoria nao confirmada apos destruir T3.");
                }

                yield return WaitUnscaledSeconds(0.45f);
                yield return WaitFrames(3);
                yield return CaptureVideoFrames(6);
                yield return CaptureScreenshot("03-vitoria-era1.png");
                yield return CaptureVideoFrames(6);

                // Return to CoalitionBase from Victory modal
                run.TriggerReturnToBase();
                yield return WaitForScene(SceneNames.CoalitionBase, 20f);
                _returnToBaseOk = SceneManager.GetActiveScene().name == SceneNames.CoalitionBase;
                if (_returnToBaseOk)
                {
                    yield return CaptureVideoFrames(10);
                }

                SetVideoRecording(false);
            }
            else
            {
                Debug.LogError("[Phase2Showcase] Era1RunManager ou GreyTestController ausente na Era01_Primitiva.");
            }

            // 4. Second entry into Era01_Primitiva -> Defeat screen (04-derrota-era1.png)
            SetVideoRecording(false);
            Time.timeScale = 1f;
            if (GameApp.HasInstance)
            {
                GameApp.Instance.BeginEraRun("era_01_primitiva");
                if (GameApp.Instance.Flow != null)
                {
                    GameApp.Instance.Flow.LoadScene(SceneNames.Era01Primitiva);
                }
            }

            yield return WaitForScene(SceneNames.Era01Primitiva, 25f);
            yield return WaitForRunManager(6.0f);
            yield return WaitUnscaledSeconds(0.6f);

            Era1RunManager defeatRun = Era1RunManager.Instance;
            GreyTestController defeatPlayer = FindFirstObjectByType<GreyTestController>();
            if (defeatRun != null && defeatRun.Hero != null)
            {
                if (defeatPlayer != null && defeatPlayer.InputSource != null)
                {
                    yield return DriveNoRecord(defeatPlayer, new Vector2(2.6f, 20f), 6.0f, 1.8f);
                }

                defeatRun.ForceSpawnWaveForTest();
                yield return WaitUnscaledSeconds(0.8f);

                // Apply realistic enemy damage steps until Hero HP reaches 0
                float damageElapsed = 0f;
                while (!defeatRun.Hero.IsDead && damageElapsed < 4.0f)
                {
                    defeatRun.Hero.ApplyDamage(60f, "clubman");
                    yield return WaitUnscaledSeconds(0.15f);
                    damageElapsed += 0.15f;
                }

                if (!defeatRun.Hero.IsDead)
                {
                    defeatRun.Hero.ApplyDamage(9999f, "clubman");
                }

                yield return WaitForCondition(
                    () => defeatRun.IsRunEnded && defeatRun.TugOfWar != null &&
                          (defeatRun.TugOfWar.Outcome == RunOutcome.DefeatHero ||
                           defeatRun.TugOfWar.Outcome == RunOutcome.DefeatAnchor),
                    4.0f);

                _defeatReached = defeatRun.IsRunEnded && defeatRun.TugOfWar != null &&
                                 (defeatRun.TugOfWar.Outcome == RunOutcome.DefeatHero ||
                                  defeatRun.TugOfWar.Outcome == RunOutcome.DefeatAnchor);

                yield return WaitUnscaledSeconds(0.45f);
                yield return WaitFrames(3);
                yield return CaptureScreenshot("04-derrota-era1.png");
            }
            else
            {
                Debug.LogWarning("[Phase2Showcase] Nao foi possivel testar derrota: defeatRun ou Hero nulo.");
            }

            // 5. Finalize cleanly and write metrics.json (no PII)
            SetVideoRecording(false);
            Time.timeScale = 1f;
            if (GameApp.HasInstance)
            {
                GameApp.Instance.FinalizeSessionForExit("phase2_showcase_complete");
            }

            WriteMetricsJson();
            IsShowcaseRunning = false;
            yield return WaitFrames(2);
            Application.Quit(0);
        }

        private static GeneratorTowerBehaviour GetTower(Era1RunManager run, int index)
        {
            if (run == null || run.Towers == null || index < 0 || index >= run.Towers.Length)
            {
                return null;
            }
            return run.Towers[index];
        }

        private IEnumerator DamageTowerGradually(GeneratorTowerBehaviour tower, float damagePerStep, float stepSeconds, float maxSeconds)
        {
            if (tower == null)
            {
                yield break;
            }

            float elapsed = 0f;
            while (!tower.IsDestroyed && elapsed < maxSeconds)
            {
                if (Time.timeScale <= 0.01f)
                {
                    break;
                }

                tower.ApplyDamage(damagePerStep);
                yield return RecordForUnscaledSeconds(stepSeconds);
                elapsed += stepSeconds;
            }

            if (!tower.IsDestroyed)
            {
                tower.ApplyDamage(9999f);
                yield return CaptureVideoFrames(2);
            }
        }

        private IEnumerator WaitForRunManager(float timeoutSeconds)
        {
            float elapsed = 0f;
            while (elapsed < timeoutSeconds)
            {
                if (Era1RunManager.Instance != null)
                {
                    yield break;
                }
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            Debug.LogWarning("[Phase2Showcase] Timeout aguardando Era1RunManager.Instance.");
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

            Debug.LogWarning("[Phase2Showcase] Timeout aguardando cena: " + targetScene);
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

        private IEnumerator DriveAndRecord(GreyTestController player, string wpLabel, Vector2 targetXZ, float timeoutUnscaledSeconds, int recordEveryNthFrame, float stopDistance = 1.35f)
        {
            if (player == null || player.InputSource == null)
            {
                yield break;
            }

            float elapsed = 0f;
            int tick = 0;
            bool reached = false;
            while (elapsed < timeoutUnscaledSeconds)
            {
                if (player == null || Time.timeScale <= 0.01f)
                {
                    break;
                }

                Vector3 pos = player.transform.position;
                Vector2 delta = new Vector2(targetXZ.x - pos.x, targetXZ.y - pos.z);
                if (delta.magnitude <= stopDistance)
                {
                    reached = true;
                    break;
                }

                player.InputSource.SetOverride(delta.normalized);
                tick++;
                if (recordEveryNthFrame > 0 && tick % recordEveryNthFrame == 0)
                {
                    yield return CaptureVideoFrame();
                }
                else
                {
                    yield return null;
                }

                // Use simulated deltaTime so Time.captureFramerate PNG readback never prematurely times out waypoints
                elapsed += Time.deltaTime;
            }

            if (player != null && player.InputSource != null)
            {
                player.InputSource.ClearOverride();
            }

            Vector3 finalPos = player != null ? player.transform.position : Vector3.zero;
            Debug.Log("[Phase2Showcase] WP " + wpLabel + " reached=" + reached +
                      " pos=(" + finalPos.x.ToString("0.00", CultureInfo.InvariantCulture) + "," +
                      finalPos.z.ToString("0.00", CultureInfo.InvariantCulture) + ")" +
                      " elapsed=" + elapsed.ToString("0.00", CultureInfo.InvariantCulture) + "s");
        }

        private IEnumerator DriveNoRecord(GreyTestController player, Vector2 targetXZ, float timeoutUnscaledSeconds, float stopDistance)
        {
            if (player == null || player.InputSource == null)
            {
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < timeoutUnscaledSeconds)
            {
                if (player == null || Time.timeScale <= 0.01f)
                {
                    break;
                }

                Vector3 pos = player.transform.position;
                Vector2 delta = new Vector2(targetXZ.x - pos.x, targetXZ.y - pos.z);
                if (delta.magnitude <= stopDistance)
                {
                    break;
                }

                player.InputSource.SetOverride(delta.normalized);
                yield return null;
                elapsed += Time.unscaledDeltaTime;
            }

            if (player != null && player.InputSource != null)
            {
                player.InputSource.ClearOverride();
            }
        }

        private IEnumerator RecordForUnscaledSeconds(float seconds)
        {
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                yield return CaptureVideoFrame();
                elapsed += Time.unscaledDeltaTime;
            }
        }

        private IEnumerator CaptureVideoFrames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return CaptureVideoFrame();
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
                Debug.LogWarning("[Phase2Showcase] Falha ao capturar PNG (" + fullPath + "): " + ex.Message);
                return false;
            }
        }

        private void WriteMetricsJson()
        {
            try
            {
                StringBuilder sb = new StringBuilder(1280);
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
                sb.AppendLine("  \"towers_destroyed_in_victory_run\": " + _towersDestroyedInVictoryRun + ",");
                sb.AppendLine("  \"enemies_killed_in_victory_run\": " + _enemiesKilledInVictoryRun + ",");
                sb.AppendLine("  \"drafts_picked_in_victory_run\": " + _draftsPickedInVictoryRun + ",");
                sb.AppendLine("  \"victory_reached\": " + (_victoryReached ? "true" : "false") + ",");
                sb.AppendLine("  \"defeat_reached\": " + (_defeatReached ? "true" : "false") + ",");
                sb.AppendLine("  \"return_to_base_ok\": " + (_returnToBaseOk ? "true" : "false") + ",");
                sb.AppendLine("  \"telemetry_log_file\": \"" + EscapeJson(redactedLogName) + "\",");
                sb.AppendLine("  \"telemetry_events_written\": " + eventsWritten + ",");
                sb.AppendLine("  \"telemetry_dropped_events\": " + dropped);
                sb.AppendLine("}");

                File.WriteAllText(Path.Combine(_outputDir, "metrics.json"), sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Phase2Showcase] Falha ao gravar metrics.json: " + ex.Message);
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
