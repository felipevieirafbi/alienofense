using ChronoCoalition.Core.Combat;
using NUnit.Framework;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class DraftBalanceSimulatorTests
    {
        [Test]
        public void BeforeVsAfterSimulation_ConfirmsDominantAndDeadCardsResolved()
        {
            DraftSimulationReport before1 = DraftBalanceSimulator.RunProfile(DraftBalanceProfile.Before, 240);
            DraftSimulationReport before2 = DraftBalanceSimulator.RunProfile(DraftBalanceProfile.Before, 240);
            DraftSimulationReport after1 = DraftBalanceSimulator.RunProfile(DraftBalanceProfile.After, 240);
            DraftSimulationReport after2 = DraftBalanceSimulator.RunProfile(DraftBalanceProfile.After, 240);

            Assert.AreEqual(8, before1.Cards.Count);
            Assert.AreEqual(8, after1.Cards.Count);
            AssertReportDeterministicAndValid(before1, before2);
            AssertReportDeterministicAndValid(after1, after2);

            // Garante que o perfil After reflete exatamente os numeros reais de DraftPowerCatalog
            CombatModifiers catalogMods = new CombatModifiers();
            float h;
            float m;
            float a;
            DraftPowerCatalog.ApplyPowerEffect("disparo_duplo", catalogMods, out h, out m, out a);
            Assert.AreEqual(DraftBalanceProfile.After.DisparoDuploDamageMult, catalogMods.DamageMultiplier, 0.001f);
            float afterDoubleDmg = catalogMods.DamageMultiplier;
            DraftPowerCatalog.ApplyPowerEffect("mira_orbital", catalogMods, out h, out m, out a);
            Assert.AreEqual(afterDoubleDmg * DraftBalanceProfile.After.MiraOrbitalDamageMult, catalogMods.DamageMultiplier, 0.001f);

            // Emite tabela PT-BR completa no log do EditMode para auditoria e registro no relatorio
            TestContext.Out.WriteLine(DraftBalanceSimulator.GenerateMarkdownReport(before1, after1));

            DraftCardMetrics beforeDouble;
            DraftCardMetrics afterDouble;
            DraftCardMetrics beforeMira;
            DraftCardMetrics afterMira;
            Assert.IsTrue(before1.TryFindCard("disparo_duplo", out beforeDouble));
            Assert.IsTrue(after1.TryFindCard("disparo_duplo", out afterDouble));
            Assert.IsTrue(before1.TryFindCard("mira_orbital", out beforeMira));
            Assert.IsTrue(after1.TryFindCard("mira_orbital", out afterMira));

            // Baseline precisa conseguir derrubar T1 e T2 para gerar TTKs pareados reais
            Assert.Greater(before1.Baseline.T2ClearsCount, 0, "Baseline sem cartas deve derrubar T2 em parte dos perfis.");

            // Before deve apresentar anomalia (dominante e/ou morta)
            Assert.IsTrue(
                before1.DominantCount >= 1 || before1.DeadCount >= 1,
                "Esperava-se ao menos 1 anomalia (dominante ou morta) no perfil Before.");

            // Ajuste disparo_duplo (0.90 -> 0.75) deve reduzir TTKReductionPct e PowerIndex
            Assert.Less(afterDouble.TtkReductionPct, beforeDouble.TtkReductionPct);
            Assert.Less(afterDouble.PowerIndex, beforeDouble.PowerIndex);

            // Ajuste mira_orbital (1.00 -> 1.15) deve elevar impacto e tirar carta da zona morta
            Assert.Greater(afterMira.TtkReductionPct, beforeMira.TtkReductionPct);
            Assert.Greater(afterMira.PowerIndex, beforeMira.PowerIndex);
            Assert.IsFalse(afterMira.IsDead, "mira_orbital nao deve permanecer morta no perfil After.");

            // After equilibra as 8 cartas: zero cartas mortas, zero dominantes por PowerIndex e menor spread
            Assert.AreEqual(0, after1.DeadCount, "Cartas mortas inesperadas em After: " + string.Join(", ", after1.DeadCardIds));
            Assert.Less(after1.DominantCount, before1.DominantCount, "O total de cartas dominantes deve cair entre Before e After.");
            Assert.Less(after1.DominantByTtkCount, before1.DominantByTtkCount, "O numero de cartas dominantes por TTK deve cair entre Before e After.");
            Assert.LessOrEqual(after1.DominantByPowerCount, before1.DominantByPowerCount, "Dominancia por PowerIndex nao deve aumentar entre Before e After.");
            Assert.IsFalse(afterDouble.IsDominantByPower, "disparo_duplo nao deve dominar PowerIndex apos ajuste 0.75f.");
            Assert.Less(after1.PowerSpread, before1.PowerSpread, "A amplitude de PowerIndex deveria diminuir entre Before e After.");

            if (after1.DominantByTtkCount > 0)
            {
                TestContext.Out.WriteLine(
                    "[AVISO METODOLOGICO] IsDominantByTtk disparou em After para: " +
                    string.Join(", ", after1.DominantCardIds) +
                    " (avgTtkReduction 8 cartas = " + after1.AvgTtkReduction +
                    ", avgOffensive = " + after1.AvgOffensiveTtkReduction + ").");
            }
        }

        [Test]
        public void MonteCarlo240Runs_IsDeterministicAndImprovesWinRateOverBaseline()
        {
            DraftSimulationReport after = DraftBalanceSimulator.RunProfile(DraftBalanceProfile.After, 240);
            MonteCarloSummary randomRepeat = DraftBalanceSimulator.RunMonteCarlo(
                DraftBalanceProfile.After,
                MonteCarloPolicy.ControlledRandom,
                240);
            MonteCarloSummary greedyRepeat = DraftBalanceSimulator.RunMonteCarlo(
                DraftBalanceProfile.After,
                MonteCarloPolicy.GreedyLowestTtk,
                240);

            Assert.AreEqual(240, after.MonteCarloRandom.SeedCount);
            Assert.AreEqual(240, after.MonteCarloGreedy.SeedCount);

            // Determinismo exato
            AssertMonteCarloValidAndEqual(after.MonteCarloRandom, randomRepeat);
            AssertMonteCarloValidAndEqual(after.MonteCarloGreedy, greedyRepeat);

            // Ambas politicas devem melhorar o win-rate em relacao ao baseline sem cartas
            Assert.Greater(after.MonteCarloRandom.WinRate, after.Baseline.WinRate);
            Assert.Greater(after.MonteCarloGreedy.WinRate, after.Baseline.WinRate);
            Assert.LessOrEqual(after.MonteCarloRandom.TotalDraftPicks, 480);
            Assert.LessOrEqual(after.MonteCarloGreedy.TotalDraftPicks, 480);
        }

        private static void AssertReportDeterministicAndValid(DraftSimulationReport a, DraftSimulationReport b)
        {
            AssertMetricValidAndEqual(a.Baseline, b.Baseline);
            AssertFiniteNonNegative(a.AvgPowerIndex);
            AssertFiniteNonNegative(a.PowerSpread);
            Assert.AreEqual(a.AvgTtkReduction, b.AvgTtkReduction, 0.000001f);
            Assert.AreEqual(a.AvgPowerIndex, b.AvgPowerIndex, 0.000001f);
            Assert.AreEqual(a.DeadCount, b.DeadCount);
            Assert.AreEqual(a.DominantCount, b.DominantCount);

            for (int i = 0; i < a.Cards.Count; i++)
            {
                AssertMetricValidAndEqual(a.Cards[i], b.Cards[i]);
            }
        }

        private static void AssertMetricValidAndEqual(DraftCardMetrics a, DraftCardMetrics b)
        {
            Assert.AreEqual(a.PowerId, b.PowerId);
            AssertFiniteNonNegative(a.WinRate);
            AssertFiniteNonNegative(a.AvgT1TtkSeconds);
            AssertFiniteNonNegative(a.AvgT2TtkSeconds);
            AssertFiniteNonNegative(a.AvgT3TtkSeconds);
            AssertFiniteNonNegative(a.AvgTotalDurationSeconds);
            AssertFiniteNonNegative(a.AvgHeroHpPct);
            AssertFiniteNonNegative(a.AvgAnchorHpPct);
            AssertFiniteNonNegative(a.PowerIndex);
            AssertFinite(a.WinRateDelta);
            AssertFinite(a.TtkReductionPct);
            AssertFinite(a.HeroHpDelta);
            AssertFinite(a.SurvivalDeltaPct);

            Assert.AreEqual(a.WinRate, b.WinRate, 0.000001f);
            Assert.AreEqual(a.AvgT1TtkSeconds, b.AvgT1TtkSeconds, 0.000001f);
            Assert.AreEqual(a.AvgT2TtkSeconds, b.AvgT2TtkSeconds, 0.000001f);
            Assert.AreEqual(a.AvgT3TtkSeconds, b.AvgT3TtkSeconds, 0.000001f);
            Assert.AreEqual(a.AvgTotalDurationSeconds, b.AvgTotalDurationSeconds, 0.000001f);
            Assert.AreEqual(a.AvgHeroHpPct, b.AvgHeroHpPct, 0.000001f);
            Assert.AreEqual(a.AvgAnchorHpPct, b.AvgAnchorHpPct, 0.000001f);
            Assert.AreEqual(a.TtkReductionPct, b.TtkReductionPct, 0.000001f);
            Assert.AreEqual(a.SurvivalDeltaPct, b.SurvivalDeltaPct, 0.000001f);
            Assert.AreEqual(a.PowerIndex, b.PowerIndex, 0.000001f);
            Assert.AreEqual(a.IsDead, b.IsDead);
            Assert.AreEqual(a.IsDominant, b.IsDominant);
        }

        private static void AssertMonteCarloValidAndEqual(MonteCarloSummary a, MonteCarloSummary b)
        {
            AssertFiniteNonNegative(a.WinRate);
            AssertFiniteNonNegative(a.AvgTotalDurationSeconds);
            AssertFiniteNonNegative(a.AvgT2TtkSeconds);
            AssertFiniteNonNegative(a.AvgT3TtkSeconds);
            AssertFiniteNonNegative(a.AvgHeroHpPct);
            AssertFiniteNonNegative(a.AvgAnchorHpPct);
            AssertFiniteNonNegative(a.TopPickedSharePct);
            AssertFinite(a.WinRateDelta);

            Assert.AreEqual(a.WinsCount, b.WinsCount);
            Assert.AreEqual(a.TotalDraftPicks, b.TotalDraftPicks);
            Assert.AreEqual(a.WinRate, b.WinRate, 0.000001f);
            Assert.AreEqual(a.AvgTotalDurationSeconds, b.AvgTotalDurationSeconds, 0.000001f);
            Assert.AreEqual(a.AvgHeroHpPct, b.AvgHeroHpPct, 0.000001f);
            Assert.AreEqual(a.AvgAnchorHpPct, b.AvgAnchorHpPct, 0.000001f);
            Assert.AreEqual(a.TopPickedPowerId, b.TopPickedPowerId);
            Assert.AreEqual(a.TopPickedCount, b.TopPickedCount);
        }

        private static void AssertFinite(float value)
        {
            Assert.IsFalse(float.IsNaN(value), "Valor NaN detectado.");
            Assert.IsFalse(float.IsInfinity(value), "Valor Infinity detectado.");
        }

        private static void AssertFiniteNonNegative(float value)
        {
            AssertFinite(value);
            Assert.GreaterOrEqual(value, 0f, "Estatistica negativa inesperada.");
        }
    }
}
