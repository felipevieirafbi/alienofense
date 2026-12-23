using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ChronoCoalition.Core.Combat
{
    public readonly struct DraftBalanceProfile
    {
        public readonly string Name;
        public readonly float DisparoDuploDamageMult;
        public readonly float MiraOrbitalDamageMult;

        public static readonly DraftBalanceProfile Before = new DraftBalanceProfile(
            "Antes (Base Fase 2)",
            0.90f,
            1.00f);

        public static readonly DraftBalanceProfile After = new DraftBalanceProfile(
            "Depois (Onda A13)",
            0.75f,
            1.15f);

        public DraftBalanceProfile(string name, float disparoDuploDamageMult, float miraOrbitalDamageMult)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Perfil" : name;
            DisparoDuploDamageMult = SanitizePositive(disparoDuploDamageMult, 1f);
            MiraOrbitalDamageMult = SanitizePositive(miraOrbitalDamageMult, 1f);
        }

        private static float SanitizePositive(float value, float fallback)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value <= 0f)
            {
                return fallback;
            }

            return value;
        }
    }

    public readonly struct PlayerSkillProfile
    {
        public readonly int Index;
        public readonly string Label;
        public readonly float KiteEfficiency;
        public readonly float KiteTriggerRatio;
        public readonly float AttackRetreatMoveFactor;
        public readonly float RepulseEfficiency;
        public readonly float DodgeFactor;
        public readonly float SpreadAimFactor;

        public PlayerSkillProfile(
            int index,
            string label,
            float kiteEfficiency,
            float kiteTriggerRatio,
            float attackRetreatMoveFactor,
            float repulseEfficiency,
            float dodgeFactor,
            float spreadAimFactor)
        {
            Index = index;
            Label = label;
            KiteEfficiency = kiteEfficiency;
            KiteTriggerRatio = kiteTriggerRatio;
            AttackRetreatMoveFactor = attackRetreatMoveFactor;
            RepulseEfficiency = repulseEfficiency;
            DodgeFactor = dodgeFactor;
            SpreadAimFactor = spreadAimFactor;
        }
    }

    public enum MonteCarloPolicy
    {
        ControlledRandom = 0,
        GreedyLowestTtk = 1
    }

    public sealed class DraftCardMetrics
    {
        public string PowerId { get; internal set; }
        public string Title { get; internal set; }
        public string RaceId { get; internal set; }
        public bool IsBaseline { get; internal set; }
        public int RunsCount { get; internal set; }
        public int WinsCount { get; internal set; }
        public int T1ClearsCount { get; internal set; }
        public int T2ClearsCount { get; internal set; }
        public int T3ClearsCount { get; internal set; }
        public float WinRate { get; internal set; }
        public float AvgT1TtkSeconds { get; internal set; }
        public float AvgT2TtkSeconds { get; internal set; }
        public float AvgT3TtkSeconds { get; internal set; }
        public float AvgTotalDurationSeconds { get; internal set; }
        public float AvgHeroHpPct { get; internal set; }
        public float AvgAnchorHpPct { get; internal set; }
        public float WinRateDelta { get; internal set; }
        public float TtkReductionPct { get; internal set; }
        public float HeroHpDelta { get; internal set; }
        public float SurvivalDeltaPct { get; internal set; }
        public float PowerIndex { get; internal set; }
        public bool IsDead { get; internal set; }
        public bool IsDominantByTtk { get; internal set; }
        public bool IsDominantByPower { get; internal set; }
        public bool IsDominant { get; internal set; }
    }

    public sealed class MonteCarloSummary
    {
        public MonteCarloPolicy Policy { get; internal set; }
        public int SeedCount { get; internal set; }
        public int WinsCount { get; internal set; }
        public int TotalDraftPicks { get; internal set; }
        public float BaselineWinRate { get; internal set; }
        public float WinRate { get; internal set; }
        public float WinRateDelta { get; internal set; }
        public float AvgTotalDurationSeconds { get; internal set; }
        public float AvgT2TtkSeconds { get; internal set; }
        public float AvgT3TtkSeconds { get; internal set; }
        public float AvgHeroHpPct { get; internal set; }
        public float AvgAnchorHpPct { get; internal set; }
        public string TopPickedPowerId { get; internal set; }
        public int TopPickedCount { get; internal set; }
        public float TopPickedSharePct { get; internal set; }
        public IReadOnlyDictionary<string, int> PickCounts { get; internal set; }
    }

    public sealed class DraftSimulationReport
    {
        public DraftBalanceProfile Profile { get; internal set; }
        public DraftCardMetrics Baseline { get; internal set; }
        public IReadOnlyList<DraftCardMetrics> Cards { get; internal set; }
        public float AvgTtkReduction { get; internal set; }
        public float AvgOffensiveTtkReduction { get; internal set; }
        public float AvgPowerIndex { get; internal set; }
        public float MinPowerIndex { get; internal set; }
        public float MaxPowerIndex { get; internal set; }
        public float PowerSpread { get; internal set; }
        public int DeadCount { get; internal set; }
        public int DominantByTtkCount { get; internal set; }
        public int DominantByPowerCount { get; internal set; }
        public int DominantCount { get; internal set; }
        public IReadOnlyList<string> DeadCardIds { get; internal set; }
        public IReadOnlyList<string> DominantCardIds { get; internal set; }
        public MonteCarloSummary MonteCarloRandom { get; internal set; }
        public MonteCarloSummary MonteCarloGreedy { get; internal set; }

        public bool TryFindCard(string powerId, out DraftCardMetrics card)
        {
            if (Cards != null && !string.IsNullOrWhiteSpace(powerId))
            {
                string trimmed = powerId.Trim();
                for (int i = 0; i < Cards.Count; i++)
                {
                    if (string.Equals(Cards[i].PowerId, trimmed, StringComparison.OrdinalIgnoreCase))
                    {
                        card = Cards[i];
                        return true;
                    }
                }
            }

            card = null;
            return false;
        }
    }

    /// <summary>
    /// Simulador deterministico e puro (zero UnityEngine) da Era 1 para calibrar o Draft 1-de-3.
    /// Espelha constantes reais de MapCatalog, WaveDirector, HeroCombatController,
    /// PrimitiveEnemyController, CombatProjectile e TemporalAnchorHealth.
    /// </summary>
    public static class DraftBalanceSimulator
    {
        // Parametros de simulacao discreta
        private const float SimDt = 0.05f;
        private const float MaxSimSeconds = 360f;
        private const float DegToRad = 0.0174532925f;

        // Constantes do Heroi (HeroCombatController + BiblePalette Grey)
        private const float HeroBaseMaxHp = 150f;
        private const float HeroBaseAutoDamage = 22f;
        private const float HeroBaseFireRate = 1.75f;
        private const float HeroBaseProjectileSpeed = 22f;
        private const float HeroBaseKnockback = 1.8f;
        private const float HeroEnemyPriorityRange = 7.5f;
        private const float MultishotSpreadDeg = 8f;
        private const float TowerSurfaceOffset = 2.5f;
        private const float HeroBaseRepulseCooldown = 5.5f;
        private const float HeroRepulseRadius = 6.5f;
        private const float HeroRepulseBaseDamage = 35f;
        private const float HeroRepulseBaseKnockback = 5.2f;
        private const float HeroRepulseSlowPct = 0.25f;
        private const float HeroRepulseSlowDuration = 1.4f;
        private const float HeroPulseSlowDuration = 1.6f;

        // Constantes da Ancora (TemporalAnchorHealth) e Ondas (WaveDirector)
        private const float AnchorBaseMaxHp = 1000f;
        private const float PostDraftGraceSeconds = 1.8f;
        private const float ClubmanTelegraphSeconds = 0.38f;
        private const float SlingerTelegraphSeconds = 0.42f;
        private const float EnemyTelegraphCancelMinTimer = 0.55f;
        private const float LocalAnchorMaxBackoff = 10.5f;
        private const float LocalKiteMaxDrop = 3.5f;
        private const float ClubmanKiteTriggerDist = 2.6f;
        private const float RepulseCloseSingleDist = 3.2f;
        private const int WaveMaxAliveEnemies = 18;
        private const float WaveInitialDelaySeconds = 1.4f;

        // Constantes dos Inimigos (PrimitiveEnemyController + CombatProjectile)
        private const float HeroAggroRadius = 10.5f;
        private const float EnemyHitRadius = 0.85f;
        private const float ClubmanMaxHp = 50f;
        private const float ClubmanSpeed = 3.2f;
        private const float ClubmanRange = 1.95f;
        private const float ClubmanDamage = 10f;
        private const float ClubmanCooldown = 1.35f;

        private const float SlingerMaxHp = 35f;
        private const float SlingerSpeed = 3.0f;
        private const float SlingerRange = 9.0f;
        private const float SlingerDamage = 8f;
        private const float SlingerCooldown = 2.15f;
        private const float SlingStoneSpeed = 15.5f;

        private const float EnemyInitialAttackTimer = 0.25f;
        private const float KnockbackImpulseScale = 4.2f;
        private const float KnockbackMaxSpeed = 18f;
        private const float KnockbackDragPerSec = 9.5f;
        private const float EnemyMinZ = -12.5f;
        private const float EnemyMaxZ = 180f;
        private const float TowerEnemyClearance = 3.25f;
        private const float GroupSplashWindowZ = 2.4f;
        private const float GroupSplashHalfSpan = 0.95f;

        // Limiares explicitos de deteccao de anomalias
        private const float DeadWinRateDeltaThreshold = 0.04f;
        private const float DeadTtkReductionThreshold = 0.04f;
        private const float DeadHeroHpDeltaThreshold = 0.05f;
        private const float DeadSurvivalDeltaThreshold = 0.12f;
        private const float DominantTtkFactor = 1.75f;
        private const float DominantPowerFactor = 1.65f;

        // Eficiencia empirica do leque de 8 graus contra Torre Geradora (diametro 6 m)
        private const float DualShotTowerEfficiency = 0.92f;
        private const float TripleShotOuterTowerEfficiency = 0.79f;

        // 12 perfis deterministicos de habilidade (casual mobile -> kiting avancado)
        public static readonly PlayerSkillProfile[] SkillProfiles = BuildSkillProfiles();

        private struct SimEnemy
        {
            public int Id;
            public PrimitiveEnemyKind Kind;
            public float Hp;
            public float Z;
            public float AttackTimer;
            public float SlowPct;
            public float SlowTimer;
            public float KnockbackVel;
            public float Speed;
            public float Range;
            public float Damage;
            public float Cooldown;
        }

        private struct SimProjectile
        {
            public int TargetEnemyId;
            public int TargetTowerIndex;
            public float Damage;
            public float Knockback;
            public float SlowPct;
            public float TowerDamageMult;
            public float ImpactTime;
        }

        private struct RunResult
        {
            public bool Won;
            public float T1Ttk;
            public float T2Ttk;
            public float T3Ttk;
            public float TotalDuration;
            public float HeroHpPct;
            public float AnchorHpPct;
        }

        private sealed class CardAccumulator
        {
            public int Runs;
            public int Wins;
            public int T1Clears;
            public int T2Clears;
            public int T3Clears;
            public float SumT1Ttk;
            public float SumT2Ttk;
            public float SumT3Ttk;
            public float SumTotalDuration;
            public float SumHeroHpPct;
            public float SumAnchorHpPct;
        }

        public static DraftSimulationReport RunProfile(DraftBalanceProfile profile, int monteCarloSeeds = 240)
        {
            int safeSeeds = monteCarloSeeds < 1 ? 1 : monteCarloSeeds;

            RunResult[] baselineRuns = new RunResult[SkillProfiles.Length];
            CardAccumulator baselineAcc = new CardAccumulator();
            for (int p = 0; p < SkillProfiles.Length; p++)
            {
                RunResult res = SimulateRun(SkillProfiles[p], profile, null);
                baselineRuns[p] = res;
                AccumulateRun(baselineAcc, res);
            }

            DraftCardMetrics baseline = BuildBaseMetrics("no_cards", "SEM CARTAS (Baseline)", "nenhuma", true, baselineAcc);

            List<DraftCardMetrics> cardMetrics = new List<DraftCardMetrics>(DraftPowerCatalog.AllPowers.Length);
            Dictionary<string, float> ttkScores = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);

            float sumTtkReduction = 0f;
            float sumOffensiveTtkReduction = 0f;
            int offensiveCount = 0;
            float sumPowerIndex = 0f;
            float minPower = float.MaxValue;
            float maxPower = 0f;

            for (int i = 0; i < DraftPowerCatalog.AllPowers.Length; i++)
            {
                DraftPowerDefinition power = DraftPowerCatalog.AllPowers[i];
                CardAccumulator acc = new CardAccumulator();
                float pairedTtkSum = 0f;
                int pairedTtkCount = 0;

                string lockedPowerId = power.Id;
                for (int p = 0; p < SkillProfiles.Length; p++)
                {
                    RunResult res = SimulateRun(
                        SkillProfiles[p],
                        profile,
                        (draft, step) => PickSpecificPower(draft, lockedPowerId, profile));

                    AccumulateRun(acc, res);
                    AddPairedTowerReduction(baselineRuns[p], res, ref pairedTtkSum, ref pairedTtkCount);
                }

                DraftCardMetrics metrics = BuildBaseMetrics(power.Id, power.Title, power.RaceId, false, acc);
                metrics.WinRateDelta = SanitizeFinite(metrics.WinRate - baseline.WinRate);
                metrics.TtkReductionPct = pairedTtkCount > 0 ? SanitizeFinite(pairedTtkSum / pairedTtkCount) : 0f;
                metrics.HeroHpDelta = SanitizeFinite(metrics.AvgHeroHpPct - baseline.AvgHeroHpPct);
                metrics.SurvivalDeltaPct = baseline.AvgTotalDurationSeconds > 0.01f
                    ? SanitizeFinite((metrics.AvgTotalDurationSeconds - baseline.AvgTotalDurationSeconds) / baseline.AvgTotalDurationSeconds)
                    : 0f;
                metrics.PowerIndex = ComputePowerIndex(metrics.WinRateDelta, metrics.TtkReductionPct, metrics.HeroHpDelta);

                sumTtkReduction += metrics.TtkReductionPct;
                if (metrics.TtkReductionPct >= DeadTtkReductionThreshold)
                {
                    sumOffensiveTtkReduction += metrics.TtkReductionPct;
                    offensiveCount += 1;
                }

                sumPowerIndex += metrics.PowerIndex;
                if (metrics.PowerIndex < minPower)
                {
                    minPower = metrics.PowerIndex;
                }
                if (metrics.PowerIndex > maxPower)
                {
                    maxPower = metrics.PowerIndex;
                }

                ttkScores[power.Id] = metrics.TtkReductionPct;
                cardMetrics.Add(metrics);
            }

            int cardCount = cardMetrics.Count;
            float avgTtkReduction = cardCount > 0 ? SanitizeFinite(sumTtkReduction / cardCount) : 0f;
            float avgOffensiveTtkReduction = offensiveCount > 0 ? SanitizeFinite(sumOffensiveTtkReduction / offensiveCount) : 0f;
            float avgPowerIndex = cardCount > 0 ? SanitizeFinite(sumPowerIndex / cardCount) : 0f;
            if (cardCount == 0)
            {
                minPower = 0f;
                maxPower = 0f;
            }

            List<string> deadIds = new List<string>();
            List<string> dominantIds = new List<string>();
            int dominantByTtkCount = 0;
            int dominantByPowerCount = 0;

            for (int i = 0; i < cardMetrics.Count; i++)
            {
                DraftCardMetrics m = cardMetrics[i];
                m.IsDead =
                    m.WinRateDelta < DeadWinRateDeltaThreshold &&
                    m.TtkReductionPct < DeadTtkReductionThreshold &&
                    m.HeroHpDelta < DeadHeroHpDeltaThreshold &&
                    m.SurvivalDeltaPct < DeadSurvivalDeltaThreshold;

                m.IsDominantByTtk = avgTtkReduction > 0.0001f && m.TtkReductionPct > DominantTtkFactor * avgTtkReduction;
                m.IsDominantByPower = avgPowerIndex > 0.0001f && m.PowerIndex > DominantPowerFactor * avgPowerIndex;
                m.IsDominant = m.IsDominantByTtk || m.IsDominantByPower;

                if (m.IsDead)
                {
                    deadIds.Add(m.PowerId);
                }
                if (m.IsDominantByTtk)
                {
                    dominantByTtkCount += 1;
                }
                if (m.IsDominantByPower)
                {
                    dominantByPowerCount += 1;
                }
                if (m.IsDominant)
                {
                    dominantIds.Add(m.PowerId);
                }
            }

            MonteCarloSummary mcRandom = RunMonteCarlo(profile, MonteCarloPolicy.ControlledRandom, safeSeeds, ttkScores, baseline.WinRate);
            MonteCarloSummary mcGreedy = RunMonteCarlo(profile, MonteCarloPolicy.GreedyLowestTtk, safeSeeds, ttkScores, baseline.WinRate);

            return new DraftSimulationReport
            {
                Profile = profile,
                Baseline = baseline,
                Cards = cardMetrics.AsReadOnly(),
                AvgTtkReduction = avgTtkReduction,
                AvgOffensiveTtkReduction = avgOffensiveTtkReduction,
                AvgPowerIndex = avgPowerIndex,
                MinPowerIndex = SanitizeNonNegative(minPower),
                MaxPowerIndex = SanitizeNonNegative(maxPower),
                PowerSpread = SanitizeNonNegative(maxPower - minPower),
                DeadCount = deadIds.Count,
                DominantByTtkCount = dominantByTtkCount,
                DominantByPowerCount = dominantByPowerCount,
                DominantCount = dominantIds.Count,
                DeadCardIds = deadIds.AsReadOnly(),
                DominantCardIds = dominantIds.AsReadOnly(),
                MonteCarloRandom = mcRandom,
                MonteCarloGreedy = mcGreedy
            };
        }

        public static MonteCarloSummary RunMonteCarlo(
            DraftBalanceProfile profile,
            MonteCarloPolicy policy,
            int seedCount = 240,
            IReadOnlyDictionary<string, float> cardTtkScores = null,
            float baselineWinRate = -1f)
        {
            int safeSeeds = seedCount < 1 ? 1 : seedCount;

            if (baselineWinRate < 0f)
            {
                CardAccumulator baseAcc = new CardAccumulator();
                for (int p = 0; p < SkillProfiles.Length; p++)
                {
                    AccumulateRun(baseAcc, SimulateRun(SkillProfiles[p], profile, null));
                }

                baselineWinRate = baseAcc.Runs > 0 ? (float)baseAcc.Wins / baseAcc.Runs : 0f;
            }

            IReadOnlyDictionary<string, float> scores = cardTtkScores;
            if (policy == MonteCarloPolicy.GreedyLowestTtk && scores == null)
            {
                scores = ComputeIsolatedTtkScores(profile);
            }

            Dictionary<string, int> pickCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < DraftPowerCatalog.AllPowers.Length; i++)
            {
                pickCounts[DraftPowerCatalog.AllPowers[i].Id] = 0;
            }

            CardAccumulator mcAcc = new CardAccumulator();
            int totalPicks = 0;

            for (int seed = 1; seed <= safeSeeds; seed++)
            {
                PlayerSkillProfile skill = SkillProfiles[(seed - 1) % SkillProfiles.Length];
                Random pickRng = new Random(seed + 5000);

                RunResult res = SimulateRun(
                    skill,
                    profile,
                    (draft, step) =>
                    {
                        int offerSeed = step == 0 ? seed : seed + 1000 * step;
                        DraftPowerDefinition[] offer = draft.OfferThree(offerSeed);
                        if (offer == null || offer.Length == 0)
                        {
                            return default(DraftPickOutcome);
                        }

                        int slotIndex = 0;
                        if (policy == MonteCarloPolicy.ControlledRandom)
                        {
                            slotIndex = pickRng.Next(offer.Length);
                        }
                        else
                        {
                            float bestScore = float.MinValue;
                            for (int i = 0; i < offer.Length; i++)
                            {
                                float sc = 0f;
                                if (scores != null)
                                {
                                    scores.TryGetValue(offer[i].Id, out sc);
                                }

                                if (sc > bestScore)
                                {
                                    bestScore = sc;
                                    slotIndex = i;
                                }
                            }
                        }

                        DraftPickOutcome pick = PickSlotWithProfile(draft, slotIndex, profile);
                        if (pick.Success && !string.IsNullOrEmpty(pick.PowerId))
                        {
                            int cur;
                            pickCounts.TryGetValue(pick.PowerId, out cur);
                            pickCounts[pick.PowerId] = cur + 1;
                            totalPicks += 1;
                        }

                        return pick;
                    });

                AccumulateRun(mcAcc, res);
            }

            DraftCardMetrics agg = BuildBaseMetrics("mc", "Monte Carlo", "todos", false, mcAcc);

            string topId = string.Empty;
            int topCount = 0;
            for (int i = 0; i < DraftPowerCatalog.AllPowers.Length; i++)
            {
                string id = DraftPowerCatalog.AllPowers[i].Id;
                int c = pickCounts[id];
                if (c > topCount)
                {
                    topCount = c;
                    topId = id;
                }
            }

            float topSharePct = totalPicks > 0 ? SanitizeNonNegative((float)topCount / totalPicks) * 100f : 0f;

            return new MonteCarloSummary
            {
                Policy = policy,
                SeedCount = safeSeeds,
                WinsCount = agg.WinsCount,
                TotalDraftPicks = totalPicks,
                BaselineWinRate = SanitizeNonNegative(baselineWinRate),
                WinRate = agg.WinRate,
                WinRateDelta = SanitizeFinite(agg.WinRate - baselineWinRate),
                AvgTotalDurationSeconds = agg.AvgTotalDurationSeconds,
                AvgT2TtkSeconds = agg.AvgT2TtkSeconds,
                AvgT3TtkSeconds = agg.AvgT3TtkSeconds,
                AvgHeroHpPct = agg.AvgHeroHpPct,
                AvgAnchorHpPct = agg.AvgAnchorHpPct,
                TopPickedPowerId = topId,
                TopPickedCount = topCount,
                TopPickedSharePct = topSharePct,
                PickCounts = pickCounts
            };
        }

        public static string GenerateMarkdownReport(DraftBalanceProfile profile)
        {
            DraftSimulationReport single = RunProfile(profile, 240);
            StringBuilder sb = new StringBuilder(2048);
            AppendProfileSection(sb, single);
            return sb.ToString();
        }

        public static string GenerateMarkdownReport(DraftSimulationReport before, DraftSimulationReport after)
        {
            StringBuilder sb = new StringBuilder(4096);
            sb.AppendLine("# Relatorio do Simulador de Balanceamento do Draft — Era 1 (Onda A13)");
            sb.AppendLine();
            sb.AppendLine("- **Constantes:** Torres `T1 450 HP / T2 750 HP / T3 1100 HP`, Ondas `WaveDirector` (`max=18`, `delay=1.4s`), Heroi `150 HP / 22 dmg / 1.75/s / 11m / 6.0 m/s / [Q] 35 dmg / 5.5s cd / 6.5m`, Ancora `1000 HP`, Clubman `50 HP / 10 dmg / 1.35s`, Slinger `35 HP / 8 dmg / 2.15s / 9.0m`.");
            sb.AppendLine("- **Perfis de habilidade:** `12` deterministicos (kiting casual -> avancado).");
            sb.AppendLine("- **Detector carta morta:** `WinRateDelta < 0.04 && TtkReductionPct < 0.04 && HeroHpDelta < 0.05 && SurvivalDeltaPct < 0.12`.");
            sb.AppendLine("- **Detector carta dominante:** `TtkReductionPct > 1.75 * avgTtkReduction || PowerIndex > 1.65 * avgPowerIndex`.");
            sb.AppendLine();

            if (before != null)
            {
                AppendProfileSection(sb, before);
                sb.AppendLine();
            }

            if (after != null)
            {
                AppendProfileSection(sb, after);
                sb.AppendLine();
            }

            if (before != null && after != null)
            {
                sb.AppendLine("## Comparativo Direto (Antes vs Depois)");
                sb.AppendLine();
                sb.AppendLine("| Metrica | Antes | Depois | Delta |");
                sb.AppendLine("|---|---:|---:|---:|");
                AppendComparisonRow(sb, "Cartas mortas", before.DeadCount, after.DeadCount);
                AppendComparisonRow(sb, "Dominantes (TTK > 1.75x media 8)", before.DominantByTtkCount, after.DominantByTtkCount);
                AppendComparisonRow(sb, "Dominantes (PowerIndex > 1.65x media)", before.DominantByPowerCount, after.DominantByPowerCount);
                AppendComparisonRow(sb, "Amplitude PowerIndex (max - min)", before.PowerSpread, after.PowerSpread);
                AppendComparisonRow(sb, "Win-rate MC Aleatorio (240 seeds)", before.MonteCarloRandom.WinRate * 100f, after.MonteCarloRandom.WinRate * 100f, "%");
                AppendComparisonRow(sb, "Win-rate MC Guloso TTK (240 seeds)", before.MonteCarloGreedy.WinRate * 100f, after.MonteCarloGreedy.WinRate * 100f, "%");
                AppendComparisonRow(sb, "Concentracao top carta (MC Guloso)", before.MonteCarloGreedy.TopPickedSharePct, after.MonteCarloGreedy.TopPickedSharePct, "%");
            }

            return sb.ToString();
        }

        private static void AppendProfileSection(StringBuilder sb, DraftSimulationReport report)
        {
            sb.Append("## ").Append(report.Profile.Name)
                .Append(" (`disparo_duplo = ").Append(Fmt(report.Profile.DisparoDuploDamageMult, "0.00"))
                .Append("`, `mira_orbital = ").Append(Fmt(report.Profile.MiraOrbitalDamageMult, "0.00"))
                .AppendLine("`)");
            sb.AppendLine();
            sb.AppendLine("| Carta | WinRate | dWR | T1 (s) | T2 (s) | T3 (s) | Total (s) | Surv% | TTK Red% | HP Heroi% | Ancora% | PowerIdx | Flag |");
            sb.AppendLine("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|");

            AppendCardRow(sb, report.Baseline);
            for (int i = 0; i < report.Cards.Count; i++)
            {
                AppendCardRow(sb, report.Cards[i]);
            }

            sb.AppendLine();
            sb.Append("- **Medias (8 cartas):** `avgTtkReduction = ")
                .Append(Fmt(report.AvgTtkReduction * 100f, "0.0")).Append("%` (ofensivas `>= 4%`: `")
                .Append(Fmt(report.AvgOffensiveTtkReduction * 100f, "0.0")).Append("%`), `avgPowerIndex = ")
                .Append(Fmt(report.AvgPowerIndex, "0.000")).Append("`, `spread = ")
                .Append(Fmt(report.PowerSpread, "0.000")).AppendLine("`.");
            sb.Append("- **Anomalias:** mortas=`").Append(report.DeadCount)
                .Append("` [").Append(JoinIds(report.DeadCardIds))
                .Append("] · dominantes=`").Append(report.DominantCount)
                .Append("` (TTK=`").Append(report.DominantByTtkCount)
                .Append("`, Power=`").Append(report.DominantByPowerCount)
                .Append("`) [").Append(JoinIds(report.DominantCardIds)).AppendLine("].");

            AppendMonteCarloLine(sb, "MC Aleatorio", report.MonteCarloRandom);
            AppendMonteCarloLine(sb, "MC Guloso (menor TTK)", report.MonteCarloGreedy);
        }

        private static void AppendCardRow(StringBuilder sb, DraftCardMetrics m)
        {
            string flag = m.IsBaseline
                ? "baseline"
                : BuildFlagLabel(m);

            sb.Append("| `").Append(m.PowerId).Append("` | ")
                .Append(Fmt(m.WinRate * 100f, "0.0")).Append("% | ")
                .Append(FmtSigned(m.WinRateDelta * 100f, "0.0")).Append("% | ")
                .Append(Fmt(m.AvgT1TtkSeconds, "0.0")).Append(" | ")
                .Append(Fmt(m.AvgT2TtkSeconds, "0.0")).Append(" | ")
                .Append(Fmt(m.AvgT3TtkSeconds, "0.0")).Append(" | ")
                .Append(Fmt(m.AvgTotalDurationSeconds, "0.0")).Append(" | ")
                .Append(FmtSigned(m.SurvivalDeltaPct * 100f, "0.0")).Append("% | ")
                .Append(FmtSigned(m.TtkReductionPct * 100f, "0.0")).Append("% | ")
                .Append(Fmt(m.AvgHeroHpPct * 100f, "0.0")).Append("% | ")
                .Append(Fmt(m.AvgAnchorHpPct * 100f, "0.0")).Append("% | ")
                .Append(Fmt(m.PowerIndex, "0.000")).Append(" | ")
                .Append(flag).AppendLine(" |");
        }

        private static void AppendMonteCarloLine(StringBuilder sb, string label, MonteCarloSummary mc)
        {
            if (mc == null)
            {
                return;
            }

            sb.Append("- **").Append(label).Append(" (`").Append(mc.SeedCount).Append("` seeds):** `WinRate = ")
                .Append(Fmt(mc.WinRate * 100f, "0.0")).Append("%` (`")
                .Append(FmtSigned(mc.WinRateDelta * 100f, "0.0")).Append("%` vs base), `Total = ")
                .Append(Fmt(mc.AvgTotalDurationSeconds, "0.0")).Append("s`, `HP Heroi = ")
                .Append(Fmt(mc.AvgHeroHpPct * 100f, "0.0")).Append("%`, `TopPick = ")
                .Append(mc.TopPickedPowerId).Append("` (`").Append(mc.TopPickedCount).Append("/")
                .Append(mc.TotalDraftPicks).Append("` = `").Append(Fmt(mc.TopPickedSharePct, "0.0")).AppendLine("%`).");
        }

        private static void AppendComparisonRow(StringBuilder sb, string label, float beforeVal, float afterVal, string suffix = "")
        {
            sb.Append("| ").Append(label).Append(" | ")
                .Append(Fmt(beforeVal, "0.00")).Append(suffix).Append(" | ")
                .Append(Fmt(afterVal, "0.00")).Append(suffix).Append(" | ")
                .Append(FmtSigned(afterVal - beforeVal, "0.00")).Append(suffix).AppendLine(" |");
        }

        private static string BuildFlagLabel(DraftCardMetrics m)
        {
            if (m.IsDead)
            {
                return "MORTA";
            }
            if (m.IsDominantByTtk && m.IsDominantByPower)
            {
                return "DOMINANTE (TTK+PWR)";
            }
            if (m.IsDominantByTtk)
            {
                return "DOMINANTE (TTK)";
            }
            if (m.IsDominantByPower)
            {
                return "DOMINANTE (PWR)";
            }

            return "OK";
        }

        private static string JoinIds(IReadOnlyList<string> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return "nenhuma";
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < ids.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }
                sb.Append(ids[i]);
            }

            return sb.ToString();
        }

        private static string Fmt(float v, string format)
        {
            return SanitizeFinite(v).ToString(format, CultureInfo.InvariantCulture);
        }

        private static string FmtSigned(float v, string format)
        {
            float s = SanitizeFinite(v);
            return (s >= 0f ? "+" : string.Empty) + s.ToString(format, CultureInfo.InvariantCulture);
        }

        private struct DraftPickOutcome
        {
            public bool Success;
            public string PowerId;
            public float HeroHeal;
            public float MaxHpDelta;
            public float AnchorHeal;
        }

        private static DraftPickOutcome PickSlotWithProfile(DraftSystem draft, int slotIndex, DraftBalanceProfile profile)
        {
            float prevDmg = draft.Modifiers.DamageMultiplier;
            DraftPowerDefinition picked;
            float heroHeal;
            float maxHpDelta;
            float anchorHeal;
            bool ok = draft.TryPick(slotIndex, out picked, out heroHeal, out maxHpDelta, out anchorHeal);
            if (!ok)
            {
                return default(DraftPickOutcome);
            }

            ApplyDamageOverrideIfNeeded(picked.Id, prevDmg, draft.Modifiers, profile);
            return new DraftPickOutcome
            {
                Success = true,
                PowerId = picked.Id,
                HeroHeal = heroHeal,
                MaxHpDelta = maxHpDelta,
                AnchorHeal = anchorHeal
            };
        }

        private static DraftPickOutcome PickSpecificPower(DraftSystem draft, string powerId, DraftBalanceProfile profile)
        {
            float prevDmg = draft.Modifiers.DamageMultiplier;
            float heroHeal;
            float maxHpDelta;
            float anchorHeal;
            DraftPowerCatalog.ApplyPowerEffect(powerId, draft.Modifiers, out heroHeal, out maxHpDelta, out anchorHeal);
            ApplyDamageOverrideIfNeeded(powerId, prevDmg, draft.Modifiers, profile);
            return new DraftPickOutcome
            {
                Success = true,
                PowerId = powerId,
                HeroHeal = heroHeal,
                MaxHpDelta = maxHpDelta,
                AnchorHeal = anchorHeal
            };
        }

        private static void ApplyDamageOverrideIfNeeded(
            string powerId,
            float prevDamageMultiplier,
            CombatModifiers mods,
            DraftBalanceProfile profile)
        {
            if (string.Equals(powerId, "disparo_duplo", StringComparison.OrdinalIgnoreCase))
            {
                mods.DamageMultiplier = prevDamageMultiplier * profile.DisparoDuploDamageMult;
            }
            else if (string.Equals(powerId, "mira_orbital", StringComparison.OrdinalIgnoreCase))
            {
                mods.DamageMultiplier = prevDamageMultiplier * profile.MiraOrbitalDamageMult;
            }
        }

        private static IReadOnlyDictionary<string, float> ComputeIsolatedTtkScores(DraftBalanceProfile profile)
        {
            RunResult[] baselineRuns = new RunResult[SkillProfiles.Length];
            for (int p = 0; p < SkillProfiles.Length; p++)
            {
                baselineRuns[p] = SimulateRun(SkillProfiles[p], profile, null);
            }

            Dictionary<string, float> scores = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < DraftPowerCatalog.AllPowers.Length; i++)
            {
                string id = DraftPowerCatalog.AllPowers[i].Id;
                float pairedSum = 0f;
                int pairedCount = 0;

                for (int p = 0; p < SkillProfiles.Length; p++)
                {
                    RunResult res = SimulateRun(SkillProfiles[p], profile, (d, s) => PickSpecificPower(d, id, profile));
                    AddPairedTowerReduction(baselineRuns[p], res, ref pairedSum, ref pairedCount);
                }

                scores[id] = pairedCount > 0 ? SanitizeFinite(pairedSum / pairedCount) : 0f;
            }

            return scores;
        }

        private static void AddPairedTowerReduction(RunResult baseline, RunResult candidate, ref float sum, ref int count)
        {
            if (baseline.T2Ttk > 0.01f && candidate.T2Ttk > 0.01f)
            {
                sum += (baseline.T2Ttk - candidate.T2Ttk) / baseline.T2Ttk;
                count += 1;
            }

            if (baseline.T3Ttk > 0.01f && candidate.T3Ttk > 0.01f)
            {
                sum += (baseline.T3Ttk - candidate.T3Ttk) / baseline.T3Ttk;
                count += 1;
            }
        }

        private static float ComputePowerIndex(float winRateDelta, float ttkReductionPct, float heroHpDelta)
        {
            float wr = winRateDelta > 0f ? winRateDelta : 0f;
            float ttk = ttkReductionPct > 0f ? ttkReductionPct : 0f;
            float hp = heroHpDelta > 0f ? heroHpDelta : 0f;
            return SanitizeNonNegative(wr * 0.45f + ttk * 0.35f + hp * 0.20f);
        }

        private static void AccumulateRun(CardAccumulator acc, RunResult res)
        {
            acc.Runs += 1;
            if (res.Won)
            {
                acc.Wins += 1;
            }

            if (res.T1Ttk >= 0f)
            {
                acc.T1Clears += 1;
                acc.SumT1Ttk += res.T1Ttk;
            }
            if (res.T2Ttk >= 0f)
            {
                acc.T2Clears += 1;
                acc.SumT2Ttk += res.T2Ttk;
            }
            if (res.T3Ttk >= 0f)
            {
                acc.T3Clears += 1;
                acc.SumT3Ttk += res.T3Ttk;
            }

            acc.SumTotalDuration += res.TotalDuration;
            acc.SumHeroHpPct += res.HeroHpPct;
            acc.SumAnchorHpPct += res.AnchorHpPct;
        }

        private static DraftCardMetrics BuildBaseMetrics(string id, string title, string raceId, bool isBaseline, CardAccumulator acc)
        {
            int runs = acc.Runs > 0 ? acc.Runs : 1;
            return new DraftCardMetrics
            {
                PowerId = id,
                Title = title,
                RaceId = raceId,
                IsBaseline = isBaseline,
                RunsCount = acc.Runs,
                WinsCount = acc.Wins,
                T1ClearsCount = acc.T1Clears,
                T2ClearsCount = acc.T2Clears,
                T3ClearsCount = acc.T3Clears,
                WinRate = SanitizeNonNegative((float)acc.Wins / runs),
                AvgT1TtkSeconds = acc.T1Clears > 0 ? SanitizeNonNegative(acc.SumT1Ttk / acc.T1Clears) : 0f,
                AvgT2TtkSeconds = acc.T2Clears > 0 ? SanitizeNonNegative(acc.SumT2Ttk / acc.T2Clears) : 0f,
                AvgT3TtkSeconds = acc.T3Clears > 0 ? SanitizeNonNegative(acc.SumT3Ttk / acc.T3Clears) : 0f,
                AvgTotalDurationSeconds = SanitizeNonNegative(acc.SumTotalDuration / runs),
                AvgHeroHpPct = SanitizeNonNegative(acc.SumHeroHpPct / runs),
                AvgAnchorHpPct = SanitizeNonNegative(acc.SumAnchorHpPct / runs)
            };
        }

        private static RunResult SimulateRun(
            PlayerSkillProfile skill,
            DraftBalanceProfile profile,
            Func<DraftSystem, int, DraftPickOutcome> draftPicker)
        {
            float greyBaseSpeed = BiblePalette.FindRace("grey").MoveSpeed;
            float anchorZ = MapCatalog.Era1Anchor.Z;
            int towerCount = MapCatalog.Era1Towers.Length;

            float[] towerHp = new float[towerCount];
            float[] towerZ = new float[towerCount];
            for (int i = 0; i < towerCount; i++)
            {
                towerHp[i] = MapCatalog.Era1Towers[i].MaxHp;
                towerZ[i] = MapCatalog.Era1Towers[i].Z;
            }

            DraftSystem draft = new DraftSystem();
            CombatModifiers mods = draft.Modifiers;
            HealthModel heroHp = new HealthModel(HeroBaseMaxHp);
            HealthModel anchorHp = new HealthModel(AnchorBaseMaxHp);
            WaveDirector waveDirector = new WaveDirector(WaveMaxAliveEnemies, WaveInitialDelaySeconds);

            List<SimEnemy> enemies = new List<SimEnemy>(WaveMaxAliveEnemies + 2);
            List<SimProjectile> projectiles = new List<SimProjectile>(24);
            List<WaveSpawnRequest> spawnRequests = new List<WaveSpawnRequest>(2);

            float heroZ = MapCatalog.Era1Spawn.Z;
            float fireTimer = 0f;
            float repulseTimer = 0f;
            int nextEnemyId = 1;
            int draftStep = 0;

            float t1Ttk = -1f;
            float t2Ttk = -1f;
            float t3Ttk = -1f;
            bool won = false;
            float simTime = 0f;
            float dragFactor = (float)Math.Exp(-KnockbackDragPerSec * SimDt);

            int maxSteps = (int)Math.Ceiling(MaxSimSeconds / SimDt);
            for (int step = 0; step < maxSteps; step++)
            {
                simTime += SimDt;

                int frontIdx = FindFrontAliveTowerIndex(towerHp);
                if (frontIdx < 0)
                {
                    won = true;
                    break;
                }

                // 1) Diretor de ondas da Era 1
                spawnRequests.Clear();
                waveDirector.Tick(SimDt, enemies.Count, spawnRequests);
                for (int r = 0; r < spawnRequests.Count; r++)
                {
                    WaveSpawnRequest req = spawnRequests[r];
                    if (req.Enemies == null)
                    {
                        continue;
                    }

                    float spawnAnchorZ = (req.TowerIndex >= 0 && req.TowerIndex < towerCount)
                        ? towerZ[req.TowerIndex]
                        : towerZ[frontIdx];

                    for (int e = 0; e < req.Enemies.Length; e++)
                    {
                        PrimitiveEnemyKind kind = req.Enemies[e];
                        float zOffset = -3.8f - (e % 2) * 1.15f;
                        enemies.Add(CreateEnemy(nextEnemyId++, kind, spawnAnchorZ + zOffset));
                    }
                }

                // 2) Resolve projeteis em voo (modela velocidade de projetil e overkill real)
                for (int i = projectiles.Count - 1; i >= 0; i--)
                {
                    SimProjectile proj = projectiles[i];
                    if (simTime < proj.ImpactTime)
                    {
                        continue;
                    }

                    projectiles.RemoveAt(i);
                    if (proj.TargetTowerIndex >= 0)
                    {
                        int ti = proj.TargetTowerIndex;
                        if (ti < towerCount && towerHp[ti] > 0f)
                        {
                            towerHp[ti] = Math.Max(0f, towerHp[ti] - proj.Damage * proj.TowerDamageMult);
                        }
                    }
                    else
                    {
                        int enemyIdx = FindEnemyIndexById(enemies, proj.TargetEnemyId);
                        if (enemyIdx >= 0)
                        {
                            SimEnemy target = enemies[enemyIdx];
                            target.Hp -= proj.Damage;
                            ApplyKnockback(ref target, proj.Knockback);
                            if (proj.SlowPct > 0f)
                            {
                                target.SlowPct = Math.Max(target.SlowPct, Math.Min(0.65f, proj.SlowPct));
                                target.SlowTimer = Math.Max(target.SlowTimer, HeroPulseSlowDuration);
                            }

                            if (target.Hp <= 0f)
                            {
                                enemies.RemoveAt(enemyIdx);
                                if (!heroHp.IsDead && mods.HealOnKill > 0f)
                                {
                                    heroHp.Heal(mods.HealOnKill);
                                }
                            }
                            else
                            {
                                enemies[enemyIdx] = target;
                            }
                        }
                    }
                }

                // 3) Movimentacao e kiting local (ancorado na torre frontal, nunca recua ate Z = -11)
                float effectiveRange = MapCatalog.GreyAutoAttackRange + mods.RangeBonusMeters;
                float heroMoveSpeed = greyBaseSpeed * Math.Max(0.25f, Math.Min(3.0f, mods.MoveSpeedMultiplier));
                float towerEngageRange = effectiveRange + TowerSurfaceOffset - 0.5f;

                float engageZ = towerZ[frontIdx] - Math.Min(towerEngageRange, LocalAnchorMaxBackoff);
                float retreatFloorZ = Math.Max(anchorZ + 1.0f, engageZ - LocalKiteMaxDrop);
                float nearestClubmanDist = FindNearestClubmanDistance(enemies, heroZ);

                if (nearestClubmanDist < ClubmanKiteTriggerDist)
                {
                    heroZ -= heroMoveSpeed * skill.AttackRetreatMoveFactor * SimDt;
                    if (heroZ < retreatFloorZ)
                    {
                        heroZ = retreatFloorZ;
                    }
                }
                else if (heroZ < engageZ)
                {
                    heroZ += heroMoveSpeed * SimDt;
                    if (heroZ > engageZ)
                    {
                        heroZ = engageZ;
                    }
                }
                else if (heroZ > engageZ + 0.25f)
                {
                    heroZ -= heroMoveSpeed * 0.5f * SimDt;
                    if (heroZ < engageZ)
                    {
                        heroZ = engageZ;
                    }
                }

                if (heroZ < anchorZ + 1.0f)
                {
                    heroZ = anchorZ + 1.0f;
                }

                // 4) Onda de Repulsao [Q]
                if (repulseTimer > 0f)
                {
                    repulseTimer = Math.Max(0f, repulseTimer - SimDt);
                }

                float effectiveRepulseRadius = HeroRepulseRadius * (0.65f + 0.35f * skill.RepulseEfficiency);
                if (repulseTimer <= 0f && ShouldCastRepulse(enemies, heroZ, effectiveRepulseRadius))
                {
                    float repulseCd = Math.Max(0.35f, HeroBaseRepulseCooldown * mods.RepulseCooldownMultiplier);
                    repulseTimer = repulseCd;

                    float repulseDmg = HeroRepulseBaseDamage * mods.DamageMultiplier;
                    float repulseKb = HeroRepulseBaseKnockback * mods.KnockbackMultiplier;

                    for (int i = enemies.Count - 1; i >= 0; i--)
                    {
                        SimEnemy e = enemies[i];
                        float d = Math.Abs(e.Z - heroZ);
                        if (d > effectiveRepulseRadius)
                        {
                            continue;
                        }

                        // Espelha HeroCombatController.cs:326 (100% do dano e repulsao em todos no raio)
                        e.Hp -= repulseDmg;
                        ApplyKnockback(ref e, repulseKb);
                        // Repulsao forte interrompe o telegraph do ataque inimigo (Onda A13)
                        e.AttackTimer = Math.Max(e.AttackTimer, EnemyTelegraphCancelMinTimer);
                        e.SlowPct = Math.Max(e.SlowPct, HeroRepulseSlowPct);
                        e.SlowTimer = Math.Max(e.SlowTimer, HeroRepulseSlowDuration);

                        if (e.Hp <= 0f)
                        {
                            enemies.RemoveAt(i);
                            if (!heroHp.IsDead && mods.HealOnKill > 0f)
                            {
                                heroHp.Heal(mods.HealOnKill);
                            }
                        }
                        else
                        {
                            enemies[i] = e;
                        }
                    }
                }

                // 5) Auto-ataque (Pulso Psiquico) com prioridade identica a HeroCombatController
                if (fireTimer > 0f)
                {
                    fireTimer -= SimDt;
                }

                if (fireTimer <= 0f)
                {
                    int targetEnemyIdx = FindNearestEnemyIndexWithin(enemies, heroZ, Math.Min(HeroEnemyPriorityRange, effectiveRange));
                    if (targetEnemyIdx < 0)
                    {
                        targetEnemyIdx = FindNearestEnemyIndexWithin(enemies, heroZ, effectiveRange);
                    }

                    int targetTowerIdx = -1;
                    if (targetEnemyIdx < 0 && towerZ[frontIdx] - heroZ <= effectiveRange + TowerSurfaceOffset)
                    {
                        targetTowerIdx = frontIdx;
                    }

                    if (targetEnemyIdx >= 0 || targetTowerIdx >= 0)
                    {
                        float fireRate = Math.Max(0.25f, HeroBaseFireRate * mods.FireRateMultiplier);
                        fireTimer += 1f / fireRate;

                        float projDmg = HeroBaseAutoDamage * mods.DamageMultiplier;
                        float projSpeed = Math.Max(0.5f, HeroBaseProjectileSpeed * mods.ProjectileSpeedMultiplier);
                        float projKb = HeroBaseKnockback * mods.KnockbackMultiplier;
                        int projCount = 1 + Math.Max(0, mods.ExtraProjectiles);

                        if (targetTowerIdx >= 0)
                        {
                            float dist = Math.Max(0.5f, Math.Abs(towerZ[targetTowerIdx] - heroZ) - TowerSurfaceOffset);
                            float impactTime = simTime + dist / projSpeed;
                            float totalTowerEff = ComputeTowerVolleyEfficiency(projCount, skill.SpreadAimFactor);
                            projectiles.Add(new SimProjectile
                            {
                                TargetEnemyId = -1,
                                TargetTowerIndex = targetTowerIdx,
                                Damage = projDmg * totalTowerEff,
                                Knockback = 0f,
                                SlowPct = 0f,
                                TowerDamageMult = mods.TowerDamageMultiplier,
                                ImpactTime = impactTime
                            });
                        }
                        else
                        {
                            SimEnemy primary = enemies[targetEnemyIdx];
                            float primaryDist = Math.Max(0.5f, Math.Abs(primary.Z - heroZ));
                            float primaryImpact = simTime + primaryDist / projSpeed;
                            float aimTightness = 0.86f + 0.14f * skill.SpreadAimFactor;

                            for (int k = 0; k < projCount; k++)
                            {
                                float angleDeg = projCount == 1 ? 0f : (k - (projCount - 1) * 0.5f) * MultishotSpreadDeg;
                                float absAngle = Math.Abs(angleDeg);
                                int chosenId = primary.Id;

                                if (absAngle > 0.1f)
                                {
                                    float lateralOffset = (float)Math.Sin(absAngle * DegToRad) * primaryDist;
                                    if (lateralOffset > EnemyHitRadius * aimTightness)
                                    {
                                        int secondaryId = FindSecondaryWaveEnemyId(enemies, primary.Id, primary.Z, lateralOffset);
                                        if (secondaryId < 0)
                                        {
                                            // Projetil paralelo errou o alvo unico sem vizinho na cone
                                            continue;
                                        }

                                        chosenId = secondaryId;
                                    }
                                }

                                projectiles.Add(new SimProjectile
                                {
                                    TargetEnemyId = chosenId,
                                    TargetTowerIndex = -1,
                                    Damage = projDmg,
                                    Knockback = projKb,
                                    SlowPct = mods.SlowPercent,
                                    TowerDamageMult = 1f,
                                    ImpactTime = primaryImpact
                                });
                            }
                        }
                    }
                }

                // 6) Atualizacao e ataques dos inimigos
                float aliveTowerWallZ = towerZ[frontIdx] - TowerEnemyClearance;
                for (int i = 0; i < enemies.Count; i++)
                {
                    SimEnemy e = enemies[i];
                    if (e.SlowTimer > 0f)
                    {
                        e.SlowTimer -= SimDt;
                        if (e.SlowTimer <= 0f)
                        {
                            e.SlowTimer = 0f;
                            e.SlowPct = 0f;
                        }
                    }

                    if (e.AttackTimer > 0f)
                    {
                        e.AttackTimer -= SimDt;
                    }

                    float distHero = Math.Abs(heroZ - e.Z);
                    bool targetingHero = !heroHp.IsDead && distHero <= HeroAggroRadius;
                    float targetZ = targetingHero ? heroZ : anchorZ;
                    float effectiveEnemyRange = targetingHero ? e.Range : (e.Range + 2.6f);
                    float distTarget = Math.Abs(targetZ - e.Z);

                    if (distTarget > effectiveEnemyRange)
                    {
                        float dir = targetZ < e.Z ? -1f : 1f;
                        float spd = e.Speed * (1f - e.SlowPct);
                        e.Z += dir * spd * SimDt;
                    }
                    else if (e.AttackTimer <= 0f)
                    {
                        e.AttackTimer = e.Cooldown;
                        if (e.Kind == PrimitiveEnemyKind.Slinger)
                        {
                            if (targetingHero)
                            {
                                // Esquiva lateral considerando tempo de voo + telegraph (0.42s)
                                float stoneFlight = Math.Max(0.1f, distTarget / SlingStoneSpeed) + SlingerTelegraphSeconds;
                                float lateralDodge = heroMoveSpeed * skill.DodgeFactor * stoneFlight;
                                float hitProb = Math.Max(0.18f, Math.Min(0.88f, 1.0f - lateralDodge / 1.9f));
                                heroHp.ApplyDamage(e.Damage * hitProb);
                            }
                            else
                            {
                                anchorHp.ApplyDamage(e.Damage);
                            }
                        }
                        else
                        {
                            if (targetingHero)
                            {
                                // Esquiva do golpe de clava durante telegraph (0.38s)
                                float clubHitProb = 0.92f - 0.55f * skill.KiteEfficiency * (heroMoveSpeed / 6.0f) - 0.25f * e.SlowPct;
                                if (clubHitProb < 0.18f) clubHitProb = 0.18f;
                                if (clubHitProb > 0.92f) clubHitProb = 0.92f;
                                heroHp.ApplyDamage(e.Damage * clubHitProb);
                            }
                            else
                            {
                                anchorHp.ApplyDamage(e.Damage);
                            }
                        }
                    }

                    if (e.KnockbackVel > 0.01f)
                    {
                        e.Z += e.KnockbackVel * SimDt;
                        e.KnockbackVel *= dragFactor;
                        if (e.KnockbackVel < 0.04f)
                        {
                            e.KnockbackVel = 0f;
                        }
                    }

                    if (e.Z < EnemyMinZ) e.Z = EnemyMinZ;
                    if (e.Z > EnemyMaxZ) e.Z = EnemyMaxZ;
                    if (e.Z > aliveTowerWallZ) e.Z = aliveTowerWallZ;

                    enemies[i] = e;
                }

                // 7) Derrota imediata
                if (heroHp.IsDead || anchorHp.IsDead)
                {
                    break;
                }

                // 8) Verifica destruicao da torre atual e dispara Draft 1-de-3
                if (towerHp[frontIdx] <= 0f)
                {
                    waveDirector.NotifyTowerDestroyed(frontIdx);

                    if (frontIdx == 0 && t1Ttk < 0f)
                    {
                        t1Ttk = simTime;
                    }
                    else if (frontIdx == 1 && t2Ttk < 0f)
                    {
                        t2Ttk = t1Ttk >= 0f ? Math.Max(0f, simTime - t1Ttk) : simTime;
                    }
                    else if (frontIdx == 2 && t3Ttk < 0f)
                    {
                        float prev = (t1Ttk >= 0f ? t1Ttk : 0f) + (t2Ttk >= 0f ? t2Ttk : 0f);
                        t3Ttk = Math.Max(0f, simTime - prev);
                    }

                    int nextIdx = FindFrontAliveTowerIndex(towerHp);
                    if (nextIdx < 0)
                    {
                        won = true;
                        break;
                    }

                    waveDirector.SetActiveFrontTower(nextIdx);
                    if (draftPicker != null)
                    {
                        DraftPickOutcome pick = draftPicker(draft, draftStep);
                        draftStep += 1;
                        if (pick.Success)
                        {
                            if (pick.MaxHpDelta > 0f)
                            {
                                heroHp.IncreaseMaxHp(pick.MaxHpDelta, false);
                            }
                            if (pick.HeroHeal > 0f)
                            {
                                heroHp.Heal(pick.HeroHeal);
                            }
                            if (pick.AnchorHeal > 0f)
                            {
                                anchorHp.Heal(pick.AnchorHeal);
                            }
                        }
                        // Graca pos-draft identica ao Era1RunManager (evita spawn imediato ao escolher carta)
                        waveDirector.ApplyPostDraftGrace(PostDraftGraceSeconds);
                    }
                }
            }

            return new RunResult
            {
                Won = won,
                T1Ttk = t1Ttk,
                T2Ttk = t2Ttk,
                T3Ttk = t3Ttk,
                TotalDuration = SanitizeNonNegative(simTime),
                HeroHpPct = SanitizeNonNegative(heroHp.HpPercent),
                AnchorHpPct = SanitizeNonNegative(anchorHp.HpPercent)
            };
        }

        private static float ComputeTowerVolleyEfficiency(int projectileCount, float spreadAimFactor)
        {
            if (projectileCount <= 1)
            {
                return 1f;
            }

            float aimMod = 0.96f + 0.04f * spreadAimFactor;
            if (projectileCount == 2)
            {
                return 2f * DualShotTowerEfficiency * aimMod;
            }

            // Para 3+ projeteis, o tiro central acerta 100% e os externos sofrem spread maior
            float sum = 1f;
            for (int i = 1; i < projectileCount; i++)
            {
                sum += TripleShotOuterTowerEfficiency * aimMod;
            }

            return sum;
        }

        private static bool ShouldCastRepulse(List<SimEnemy> enemies, float heroZ, float radius)
        {
            int withinRadius = 0;
            for (int i = 0; i < enemies.Count; i++)
            {
                float d = Math.Abs(enemies[i].Z - heroZ);
                if (d < RepulseCloseSingleDist)
                {
                    return true;
                }

                if (d <= radius)
                {
                    withinRadius += 1;
                    if (withinRadius >= 2)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static void ApplyKnockback(ref SimEnemy enemy, float knockbackValue)
        {
            if (knockbackValue <= 0f)
            {
                return;
            }

            float next = enemy.KnockbackVel + knockbackValue * KnockbackImpulseScale;
            enemy.KnockbackVel = next > KnockbackMaxSpeed ? KnockbackMaxSpeed : next;
        }

        private static SimEnemy CreateEnemy(int id, PrimitiveEnemyKind kind, float z)
        {
            if (kind == PrimitiveEnemyKind.Slinger)
            {
                return new SimEnemy
                {
                    Id = id,
                    Kind = kind,
                    Hp = SlingerMaxHp,
                    Z = z,
                    AttackTimer = EnemyInitialAttackTimer,
                    Speed = SlingerSpeed,
                    Range = SlingerRange,
                    Damage = SlingerDamage,
                    Cooldown = SlingerCooldown
                };
            }

            return new SimEnemy
            {
                Id = id,
                Kind = kind,
                Hp = ClubmanMaxHp,
                Z = z,
                AttackTimer = EnemyInitialAttackTimer,
                Speed = ClubmanSpeed,
                Range = ClubmanRange,
                Damage = ClubmanDamage,
                Cooldown = ClubmanCooldown
            };
        }

        private static int FindFrontAliveTowerIndex(float[] towerHp)
        {
            for (int i = 0; i < towerHp.Length; i++)
            {
                if (towerHp[i] > 0f)
                {
                    return i;
                }
            }

            return -1;
        }

        private static float FindNearestClubmanDistance(List<SimEnemy> enemies, float heroZ)
        {
            float best = float.MaxValue;
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].Kind != PrimitiveEnemyKind.Clubman)
                {
                    continue;
                }

                float d = Math.Abs(enemies[i].Z - heroZ);
                if (d < best)
                {
                    best = d;
                }
            }

            return best;
        }

        private static int FindNearestEnemyIndexWithin(List<SimEnemy> enemies, float heroZ, float maxRange)
        {
            float best = maxRange;
            int bestIdx = -1;
            for (int i = 0; i < enemies.Count; i++)
            {
                float d = Math.Abs(enemies[i].Z - heroZ);
                if (d <= best)
                {
                    best = d;
                    bestIdx = i;
                }
            }

            return bestIdx;
        }

        private static int FindEnemyIndexById(List<SimEnemy> enemies, int enemyId)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].Id == enemyId)
                {
                    return i;
                }
            }

            return -1;
        }

        private static int FindSecondaryWaveEnemyId(List<SimEnemy> enemies, int primaryId, float primaryZ, float lateralOffset)
        {
            if (lateralOffset > GroupSplashHalfSpan * 2.2f)
            {
                return -1;
            }

            float bestDz = GroupSplashWindowZ;
            int bestId = -1;
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].Id == primaryId)
                {
                    continue;
                }

                float dz = Math.Abs(enemies[i].Z - primaryZ);
                if (dz <= bestDz)
                {
                    bestDz = dz;
                    bestId = enemies[i].Id;
                }
            }

            return bestId;
        }

        private static PlayerSkillProfile[] BuildSkillProfiles()
        {
            PlayerSkillProfile[] profiles = new PlayerSkillProfile[12];
            for (int i = 0; i < profiles.Length; i++)
            {
                float k = 0.15f + i * 0.07f; // 0.15 .. 0.92
                profiles[i] = new PlayerSkillProfile(
                    i,
                    "P" + (i + 1).ToString("00", CultureInfo.InvariantCulture),
                    k,
                    0.18f + 0.52f * k,
                    0.25f + 0.55f * k,
                    0.55f + 0.40f * k,
                    0.10f + 0.44f * k,
                    0.20f + 0.80f * k);
            }

            return profiles;
        }

        private static float SanitizeFinite(float v)
        {
            return (float.IsNaN(v) || float.IsInfinity(v)) ? 0f : v;
        }

        private static float SanitizeNonNegative(float v)
        {
            float s = SanitizeFinite(v);
            return s < 0f ? 0f : s;
        }
    }
}
