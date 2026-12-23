using System.Collections;
using ChronoCoalition.Core.Combat;
using ChronoCoalition.Runtime;
using ChronoCoalition.Runtime.Combat;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ChronoCoalition.Tests.PlayMode
{
    public sealed class Phase2CombatLoopPlayModeTests
    {
        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
        }

        private static IEnumerator LoadEra1AndWaitReady()
        {
            Time.timeScale = 1f;
            float waitFade = 0f;
            while (GameApp.HasInstance && GameApp.Instance.Flow != null && GameApp.Instance.Flow.IsTransitioning && waitFade < 2.0f)
            {
                waitFade += Time.unscaledDeltaTime;
                yield return null;
            }

            AsyncOperation load = SceneManager.LoadSceneAsync(SceneNames.Era01Primitiva, LoadSceneMode.Single);
            while (load != null && !load.isDone)
            {
                yield return null;
            }

            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator InitialState_HasRunManagerThreeAliveTowersHeroAnchorAndHud()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run, "Era1RunManager.Instance nao encontrado em Era01_Primitiva.");
            Assert.IsNotNull(run.Towers);
            Assert.AreEqual(3, run.Towers.Length);

            string[] expectedIds = { "T1", "T2", "T3" };
            for (int i = 0; i < 3; i++)
            {
                Assert.IsNotNull(run.Towers[i], "Torre ausente no indice " + i);
                Assert.AreEqual(expectedIds[i], run.Towers[i].TowerId);
                Assert.IsFalse(run.Towers[i].IsDestroyed);
            }

            Assert.IsNotNull(run.Hero, "HeroCombatController ausente.");
            Assert.IsNotNull(run.Anchor, "TemporalAnchorHealth ausente.");
            Assert.AreEqual(1000f, run.Anchor.MaxHp, 0.01f);

            CorridorHudController hud = Object.FindFirstObjectByType<CorridorHudController>();
            Assert.IsNotNull(hud, "CorridorHudController ausente em Era01_Primitiva.");
        }

        [UnityTest]
        public IEnumerator DestroyingT1_DisablesColliderStopsTowerWavesAndOpensDraft()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);
            GeneratorTowerBehaviour t1 = run.Towers[0];

            t1.ApplyDamage(9999f);
            yield return null;

            Assert.IsTrue(t1.IsDestroyed);
            CapsuleCollider col = t1.GetComponent<CapsuleCollider>();
            Assert.IsNotNull(col);
            Assert.IsFalse(col.enabled);
            Assert.IsFalse(run.WaveDirector.IsTowerActive(0));
            Assert.IsTrue(run.IsDraftOpen);
            Assert.AreEqual(0f, Time.timeScale, 0.001f);
        }

        [UnityTest]
        public IEnumerator SelectingDraftOption_AddsPowerClosesModalAndResumesTime()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            run.Towers[0].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(run.IsDraftOpen);

            run.SelectDraftOption(0);
            yield return null;

            Assert.AreEqual(1, run.Draft.PickedPowerIds.Count);
            Assert.IsFalse(run.IsDraftOpen);
            Assert.AreEqual(1f, Time.timeScale, 0.001f);
        }

        [UnityTest]
        public IEnumerator DestroyingAllTowers_ReachesVictoryAndOpensResultModal()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            run.Towers[0].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(run.IsDraftOpen);
            run.SelectDraftOption(0);
            yield return null;

            run.Towers[1].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(run.IsDraftOpen);
            run.SelectDraftOption(0);
            yield return null;

            run.Towers[2].ApplyDamage(9999f);
            yield return null;

            Assert.AreEqual(RunOutcome.Victory, run.TugOfWar.Outcome);
            RunResultModalController modal = Object.FindFirstObjectByType<RunResultModalController>(FindObjectsInactive.Include);
            Assert.IsNotNull(modal, "RunResultModalController ausente.");
            Assert.IsTrue(modal.IsOpen);
        }

        [UnityTest]
        public IEnumerator HeroLethalDamage_ReachesDefeatHeroAndPausesTime()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            run.Hero.ApplyDamage(9999f, "clubman");
            yield return null;

            Assert.AreEqual(RunOutcome.DefeatHero, run.TugOfWar.Outcome);
            Assert.AreEqual(0f, Time.timeScale, 0.001f);
        }

        [UnityTest]
        public IEnumerator AnchorDestroyed_ReachesDefeatAnchorAndOpensResultModal()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            run.Anchor.ApplyDamage(9999f, "clubman");
            yield return null;

            Assert.IsTrue(run.Anchor.IsDead);
            Assert.IsTrue(run.IsRunEnded);
            Assert.AreEqual(RunOutcome.DefeatAnchor, run.TugOfWar.Outcome);
            Assert.AreEqual(0f, Time.timeScale, 0.001f);
            RunResultModalController modal = Object.FindFirstObjectByType<RunResultModalController>(FindObjectsInactive.Include);
            Assert.IsNotNull(modal, "RunResultModalController ausente.");
            Assert.IsTrue(modal.IsOpen);
        }

        [UnityTest]
        public IEnumerator Victory_ReturnToBase_UnpausesTimeAndLoadsCoalitionBase()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            run.Towers[0].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(run.IsDraftOpen);
            run.SelectDraftOption(0);
            yield return null;

            run.Towers[1].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(run.IsDraftOpen);
            run.SelectDraftOption(0);
            yield return null;

            run.Towers[2].ApplyDamage(9999f);
            yield return null;
            Assert.AreEqual(RunOutcome.Victory, run.TugOfWar.Outcome);

            run.TriggerReturnToBase();

            float elapsed = 0f;
            while (SceneManager.GetActiveScene().name != SceneNames.CoalitionBase && elapsed < 5.0f)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            Assert.AreEqual(SceneNames.CoalitionBase, SceneManager.GetActiveScene().name);
            Assert.AreEqual(1f, Time.timeScale, 0.001f);
            Assert.IsNull(Era1RunManager.Instance);
            Assert.IsTrue(!GameApp.HasInstance || !GameApp.Instance.IsRunActive);
        }

        [UnityTest]
        public IEnumerator MultiDraftStacking_AppliesCumulativeModifiersAndResumesCleanly()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            run.Towers[0].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(run.IsDraftOpen);
            Assert.IsTrue(run.SelectDraftOption(0));
            yield return null;

            run.Towers[1].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(run.IsDraftOpen);
            Assert.IsTrue(run.SelectDraftOption(0));
            yield return null;

            Assert.AreEqual(2, run.Draft.PickedPowerIds.Count);
            Assert.IsFalse(run.IsDraftOpen);
            Assert.AreEqual(1f, Time.timeScale, 0.001f);

            CombatModifiers m = run.Draft.Modifiers;
            bool anyModifierChanged =
                m.DamageMultiplier > 1f ||
                m.TowerDamageMultiplier > 1f ||
                m.FireRateMultiplier > 1f ||
                m.RangeBonusMeters > 0f ||
                m.ProjectileSpeedMultiplier > 1f ||
                m.ExtraProjectiles > 0 ||
                m.KnockbackMultiplier > 1f ||
                m.SlowPercent > 0.15f ||
                m.MoveSpeedMultiplier > 1f ||
                m.RepulseCooldownMultiplier < 1f ||
                m.HealOnKill > 0f ||
                m.BonusMaxHp > 0f ||
                m.AnchorHealBonusPct > 0f;
            Assert.IsTrue(anyModifierChanged, "Dois poderes de draft devem aplicar efeito real em CombatModifiers.");
        }

        [UnityTest]
        public IEnumerator VoluntaryRetreat_TriggerReturnToBase_EndsRunAndLoadsCoalitionBase()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            run.Towers[0].ApplyDamage(120f);
            yield return null;
            Assert.IsFalse(run.Towers[0].IsDestroyed);

            run.TriggerReturnToBase();

            float elapsed = 0f;
            while (SceneManager.GetActiveScene().name != SceneNames.CoalitionBase && elapsed < 5.0f)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            Assert.AreEqual(SceneNames.CoalitionBase, SceneManager.GetActiveScene().name);
            Assert.AreEqual(1f, Time.timeScale, 0.001f);
            Assert.IsNull(Era1RunManager.Instance);
            Assert.IsTrue(!GameApp.HasInstance || !GameApp.Instance.IsRunActive);
        }

        [UnityTest]
        public IEnumerator RestartEra1_AfterDraftAndDamage_ResetsTowersDraftHeroAnchorAndTimeScale()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager oldRun = Era1RunManager.Instance;
            Assert.IsNotNull(oldRun);

            oldRun.Towers[0].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(oldRun.IsDraftOpen);
            Assert.IsTrue(oldRun.SelectDraftOption(0));
            yield return null;
            Assert.AreEqual(1, oldRun.Draft.PickedPowerIds.Count);

            oldRun.Hero.ApplyDamage(40f, "clubman");
            yield return null;
            Assert.Less(oldRun.Hero.CurrentHp, oldRun.Hero.MaxHp);

            oldRun.TriggerRestartEra1();

            float elapsed = 0f;
            while ((Era1RunManager.Instance == null || Era1RunManager.Instance == oldRun) && elapsed < 5.0f)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            yield return null;
            yield return null;

            Era1RunManager newRun = Era1RunManager.Instance;
            Assert.IsNotNull(newRun);
            Assert.AreNotEqual(oldRun, newRun);
            Assert.AreEqual(3, newRun.Towers.Length);
            for (int i = 0; i < 3; i++)
            {
                Assert.IsFalse(newRun.Towers[i].IsDestroyed);
            }

            Assert.AreEqual(0, newRun.Draft.PickedPowerIds.Count);
            Assert.IsFalse(newRun.IsDraftOpen);
            Assert.AreEqual(newRun.Hero.MaxHp, newRun.Hero.CurrentHp, 0.01f);
            Assert.AreEqual(newRun.Anchor.MaxHp, newRun.Anchor.CurrentHp, 0.01f);
            Assert.AreEqual(1f, Time.timeScale, 0.001f);
        }

        [UnityTest]
        public IEnumerator TowerDamageProgression_And_WaveEscalation_T1ToT2ToT3()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            GeneratorTowerBehaviour t1 = run.Towers[0];
            Transform flameRoot = t1.transform.Find("FlameRoot");
            Vector3 initialFlameScale = flameRoot != null ? flameRoot.localScale : Vector3.one;

            // Dano parcial levando T1 para 40% HP (estado Damaged)
            t1.ApplyDamage(t1.MaxHp * 0.6f);
            yield return null;

            Assert.IsFalse(t1.IsDestroyed);
            Assert.IsTrue(t1.GetComponent<CapsuleCollider>().enabled);
            if (flameRoot != null)
            {
                Assert.Less(flameRoot.localScale.y, initialFlameScale.y * 0.70f);
            }

            Assert.Greater(run.ForceSpawnWaveForTest(), 0);
            Assert.AreEqual(0, run.WaveDirector.ActiveFrontTowerIndex);

            t1.ApplyDamage(9999f);
            yield return null;
            Assert.AreEqual(1, run.WaveDirector.ActiveFrontTowerIndex);
            Assert.IsTrue(run.SelectDraftOption(0));
            yield return null;

            run.Towers[1].ApplyDamage(9999f);
            yield return null;
            Assert.AreEqual(2, run.WaveDirector.ActiveFrontTowerIndex);
            Assert.IsTrue(run.SelectDraftOption(0));
            yield return null;

            run.Towers[2].ApplyDamage(9999f);
            yield return null;

            Assert.AreEqual(RunOutcome.Victory, run.TugOfWar.Outcome);
            if (run.BossUgaRoot != null)
            {
                Assert.IsFalse(run.BossUgaRoot.activeSelf);
            }
        }

        [UnityTest]
        public IEnumerator SimultaneousTowerDestruction_QueuesSecondDraftAndResumesAfterBothPicks()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            run.Towers[0].ApplyDamage(9999f);
            run.Towers[1].ApplyDamage(9999f);
            yield return null;

            Assert.IsTrue(run.IsDraftOpen);
            Assert.AreEqual(1, run.PendingDrafts);
            Assert.AreEqual(0f, Time.timeScale, 0.001f);

            Assert.IsTrue(run.SelectDraftOption(0));
            yield return null;

            Assert.IsTrue(run.IsDraftOpen);
            Assert.AreEqual(0, run.PendingDrafts);
            Assert.AreEqual(1, run.Draft.PickedPowerIds.Count);
            Assert.AreEqual(0f, Time.timeScale, 0.001f);

            Assert.IsTrue(run.SelectDraftOption(0));
            yield return null;

            Assert.IsFalse(run.IsDraftOpen);
            Assert.AreEqual(0, run.PendingDrafts);
            Assert.AreEqual(2, run.Draft.PickedPowerIds.Count);
            Assert.AreEqual(1f, Time.timeScale, 0.001f);
        }

        [UnityTest]
        public IEnumerator CombatIntegration_PsychicPulseAndRepulseWave_DamageKillEnemiesAndDamageTower()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            Vector3 heroPos = run.Hero.transform.position;
            PrimitiveEnemyController club = run.SpawnEnemyAt(PrimitiveEnemyKind.Clubman, heroPos + new Vector3(1.5f, 0f, 1.5f));
            PrimitiveEnemyController sling = run.SpawnEnemyAt(PrimitiveEnemyKind.Slinger, heroPos + new Vector3(-1.5f, 0f, 1.5f));
            Assert.IsNotNull(club);
            Assert.IsNotNull(sling);

            float clubHpBefore = club.Health.CurrentHp;
            Assert.IsTrue(run.Hero.TryCastRepulseWave());
            Assert.AreEqual(1, run.RepulseWaveCasts);
            Assert.Greater(run.Hero.RepulseCooldownRemaining, 0f);
            Assert.Less(club.Health.CurrentHp, clubHpBefore);
            yield return null;

            // Slinger (35 HP) e abatido pela Onda de Repulsao (35 dano)
            Assert.GreaterOrEqual(run.EnemiesKilled, 1);

            // Pulso Psiquico atinge e reduz HP da T1
            GeneratorTowerBehaviour t1 = run.Towers[0];
            float t1HpBefore = t1.CurrentHp;
            Vector3 t1Pos = t1.transform.position;
            run.SpawnPsychicPulse(new Vector3(t1Pos.x, 0.95f, t1Pos.z - 5.0f), Vector3.forward, 30f, 40f, 12f, 0f, 0f, 1f);

            for (int f = 0; f < 60 && t1.CurrentHp >= t1HpBefore; f++)
            {
                yield return null;
            }
            Assert.Less(t1.CurrentHp, t1HpBefore);

            // Pulso Psiquico letal abate novo Slinger e soma em EnemiesKilled
            int killsBefore = run.EnemiesKilled;
            PrimitiveEnemyController targetSling = run.SpawnEnemyAt(PrimitiveEnemyKind.Slinger, new Vector3(0f, 0f, 22f));
            Assert.IsNotNull(targetSling);
            run.SpawnPsychicPulse(new Vector3(0f, 0.95f, 19.5f), Vector3.forward, 30f, 100f, 10f, 0f, 0f, 1f);

            for (int f = 0; f < 60 && run.EnemiesKilled <= killsBefore; f++)
            {
                yield return null;
            }
            Assert.Greater(run.EnemiesKilled, killsBefore);
        }

        [UnityTest]
        public IEnumerator DraftInvalidSlots_And_DefeatDuringOpenDraft_ClosesDraftAndShowsResult()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            run.Towers[0].ApplyDamage(9999f);
            yield return null;

            Assert.IsTrue(run.IsDraftOpen);
            Assert.IsFalse(run.SelectDraftOption(-1));
            Assert.IsFalse(run.SelectDraftOption(3));
            Assert.IsTrue(run.IsDraftOpen);
            Assert.AreEqual(0f, Time.timeScale, 0.001f);

            run.Hero.ApplyDamage(9999f, "clubman");
            yield return null;

            Assert.IsFalse(run.IsDraftOpen);
            Assert.AreEqual(RunOutcome.DefeatHero, run.TugOfWar.Outcome);

            DraftModalController draftModal = Object.FindFirstObjectByType<DraftModalController>(FindObjectsInactive.Include);
            if (draftModal != null)
            {
                Assert.IsFalse(draftModal.IsOpen);
            }

            RunResultModalController resultModal = Object.FindFirstObjectByType<RunResultModalController>(FindObjectsInactive.Include);
            Assert.IsNotNull(resultModal);
            Assert.IsTrue(resultModal.IsOpen);
        }

        [UnityTest]
        public IEnumerator EnemyAttackTelegraph_ShowsWindupBeforeDamage_AndStrongRepulseCancelsIt()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            // Move Grey para o corredor aberto (Z=10 m, dentro de [-12.5, 180] pois Era1Spawn=-18 m sofre clamp de MinZ=-12.5 m)
            run.Hero.GreyController.TeleportTo(new Vector3(0f, 0f, 10f), 0f);
            yield return null;

            // Pausa auto-ataque do heroi enquanto valida o wind-up puro (senao o knockback do pulso afasta/mata o Clubman antes do telegraph)
            Vector3 heroPos = run.Hero.transform.position;
            float heroHpStart = run.Hero.CurrentHp;
            run.Hero.enabled = false;
            try
            {
                PrimitiveEnemyController club = run.SpawnEnemyAt(PrimitiveEnemyKind.Clubman, heroPos + new Vector3(0.9f, 0f, 0.6f));
                Assert.IsNotNull(club);

                bool sawTelegraph = false;
                float elapsed = 0f;
                while (elapsed < 1.2f)
                {
                    if (club.IsTelegraphing)
                    {
                        sawTelegraph = true;
                        break;
                    }
                    elapsed += Time.deltaTime;
                    yield return null;
                }

                Assert.IsTrue(sawTelegraph, "Clubman deve iniciar telegraph visivel antes de causar dano.");
                Assert.AreEqual(heroHpStart, run.Hero.CurrentHp, 0.01f, "Nenhum dano deve ocorrer durante o inicio do wind-up.");

                // Repulsao forte cancela o telegraph sem causar dano imediato
                Assert.IsTrue(run.Hero.TryCastRepulseWave());
                yield return null;
                Assert.IsFalse(club.IsTelegraphing, "Onda de Repulsao deve cancelar o telegraph ativo.");
                Assert.AreEqual(heroHpStart, run.Hero.CurrentHp, 0.01f);
            }
            finally
            {
                if (run != null && run.Hero != null)
                {
                    run.Hero.enabled = true;
                }
            }
        }

        [UnityTest]
        public IEnumerator CameraInChokepointAndArena_KeepsGreyVisibleInsideSafeViewport()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            IsometricCameraRig rig = Object.FindFirstObjectByType<IsometricCameraRig>();
            Assert.IsNotNull(run);
            Assert.IsNotNull(rig);
            Camera cam = rig.GetComponent<Camera>();
            Assert.IsNotNull(cam);

            rig.UseMobaCloseFraming = true;
            rig.ClearTemporaryFraming();

            float[] checkZs = { 20f, 115f, 135f, 155f, 172f, 180f };
            float openPitch = 0f;
            float chokePitch = 0f;

            for (int i = 0; i < checkZs.Length; i++)
            {
                float z = checkZs[i];
                run.Hero.GreyController.TeleportTo(new Vector3(0f, 0f, z), 0f);
                rig.SnapToTarget();
                yield return null;
                yield return null;

                if (i == 0)
                {
                    openPitch = rig.CurrentEffectivePitchDeg;
                }
                else if (z >= 120f && z <= 156f)
                {
                    chokePitch = Mathf.Max(chokePitch, rig.CurrentEffectivePitchDeg);
                }

                Vector3 vp = cam.WorldToViewportPoint(run.Hero.transform.position + Vector3.up * 0.7f);
                Assert.Greater(vp.z, 0f, "Grey deve estar a frente da camera em Z=" + z);
                Assert.IsTrue(vp.x >= 0.15f && vp.x <= 0.85f, "Grey fora do viewport X seguro em Z=" + z + " (vp.x=" + vp.x + ")");
                Assert.IsTrue(vp.y >= 0.15f && vp.y <= 0.85f, "Grey fora do viewport Y seguro em Z=" + z + " (vp.y=" + vp.y + ")");
            }

            Assert.Greater(chokePitch, openPitch + 2.0f, "Camera deve elevar o pitch suavemente dentro do gargalo.");
        }

        [UnityTest]
        public IEnumerator PostDraftGrace_PreventsInstantWaveSpawnRightAfterPickingDraft()
        {
            yield return LoadEra1AndWaitReady();

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run);

            run.Towers[0].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(run.IsDraftOpen);

            Assert.IsTrue(run.SelectDraftOption(0));
            yield return null;

            Assert.IsFalse(run.IsDraftOpen);
            Assert.AreEqual(1f, Time.timeScale, 0.001f);
            Assert.GreaterOrEqual(run.WaveDirector.GetActiveTowerTimerForTest(), 1.5f, "Grace pos-draft deve impedir onda instantanea apos escolher carta.");
        }
    }
}
