using System.Collections.Generic;
using ChronoCoalition.Core.Combat;
using ChronoCoalition.Core.Telemetry;
using NUnit.Framework;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class TugOfWarStateTests
    {
        [Test]
        public void Progress01_CombinesTowersDestroyedAndHeroZ()
        {
            TugOfWarState state = new TugOfWarState();
            Assert.AreEqual(3, state.TotalTowers);
            Assert.AreEqual(3, state.TowersRemaining);
            Assert.AreEqual(0f, state.Progress01, 0.001f);
            Assert.AreEqual(RunOutcome.InProgress, state.Outcome);

            state.Update(0, 80f, false, false);
            Assert.Greater(state.Progress01, 0f);
            Assert.Less(state.Progress01, 0.35f);

            float afterZOnly = state.Progress01;
            state.Update(1, 80f, false, false);
            Assert.AreEqual(2, state.TowersRemaining);
            Assert.Greater(state.Progress01, afterZOnly);

            state.Update(2, 160f, false, false);
            Assert.AreEqual(1, state.TowersRemaining);
            Assert.Less(state.Progress01, 1f);

            state.Update(3, 160f, false, false);
            Assert.AreEqual(0, state.TowersRemaining);
            Assert.AreEqual(1f, state.Progress01, 0.001f);
            Assert.AreEqual(RunOutcome.Victory, state.Outcome);
            Assert.AreEqual("victory", state.ToTelemetryEndReason());
        }

        [Test]
        public void TerminalOutcomes_AreImmutableUntilReset()
        {
            TugOfWarState state = new TugOfWarState();

            state.Update(1, 40f, true, false);
            Assert.AreEqual(RunOutcome.DefeatHero, state.Outcome);
            Assert.AreEqual("defeat_hero", state.ToTelemetryEndReason());

            state.Update(3, 160f, false, true);
            state.TriggerVoluntaryRetreat();
            Assert.AreEqual(RunOutcome.DefeatHero, state.Outcome);

            state.Reset();
            Assert.AreEqual(RunOutcome.InProgress, state.Outcome);
            Assert.AreEqual(0, state.TowersDestroyed);
            Assert.AreEqual(0f, state.Progress01, 0.001f);
            Assert.AreEqual("abandoned", state.ToTelemetryEndReason());

            state.Update(2, 120f, false, true);
            Assert.AreEqual(RunOutcome.DefeatAnchor, state.Outcome);
            Assert.AreEqual("defeat_anchor", state.ToTelemetryEndReason());

            state.Update(3, 160f, false, false);
            Assert.AreEqual(RunOutcome.DefeatAnchor, state.Outcome);

            state.Reset();
            state.TriggerVoluntaryRetreat();
            Assert.AreEqual(RunOutcome.VoluntaryRetreat, state.Outcome);
            Assert.AreEqual("voluntary_retreat", state.ToTelemetryEndReason());

            state.Update(3, 160f, false, false);
            Assert.AreEqual(RunOutcome.VoluntaryRetreat, state.Outcome);
        }

        [Test]
        public void Phase2TelemetryEventsAndKeys_AreAllowedByAllowlist()
        {
            string[] phase2Events =
            {
                "run_started",
                "wave_spawned",
                "tower_destroyed",
                "draft_offered",
                "draft_picked",
                "player_damaged",
                "anchor_damaged",
                "retreat_triggered",
                "run_ended"
            };

            for (int i = 0; i < phase2Events.Length; i++)
            {
                Assert.IsTrue(
                    TelemetryAllowlist.IsEventAllowed(phase2Events[i]),
                    "Evento fora da allowlist: " + phase2Events[i]);
            }

            string[] phase2Keys =
            {
                "run_id",
                "wave_index",
                "tower_id",
                "tower_index",
                "tower_max_hp",
                "enemy_count",
                "clubmen_count",
                "slinger_count",
                "active_combat_s",
                "tug_progress",
                "draft_index",
                "offered_ids",
                "picked_id",
                "decision_s",
                "end_reason",
                "towers_destroyed",
                "hero_hp_pct",
                "anchor_hp_pct",
                "enemies_killed",
                "repulse_wave_casts",
                "picked_power_ids"
            };

            Dictionary<string, object> sample = new Dictionary<string, object>();
            for (int i = 0; i < phase2Keys.Length; i++)
            {
                Assert.IsFalse(
                    TelemetryAllowlist.IsForbiddenKey(phase2Keys[i]),
                    "Chave proibida detectada: " + phase2Keys[i]);
                sample[phase2Keys[i]] = "ok";
            }

            IReadOnlyDictionary<string, object> sanitized = TelemetryAllowlist.SanitizePayload("run_ended", sample);
            Assert.AreEqual(phase2Keys.Length, sanitized.Count);
        }

        [Test]
        public void OutcomePrecedence_AnchorBeatsHeroBeatsVictory_AndClampsInvalidInputs()
        {
            TugOfWarState state = new TugOfWarState();

            state.Update(-5, float.NaN, false, false);
            Assert.AreEqual(0, state.TowersDestroyed);
            Assert.AreEqual(3, state.TowersRemaining);
            Assert.AreEqual(0f, state.Progress01, 0.001f);
            Assert.AreEqual(RunOutcome.InProgress, state.Outcome);

            state.Update(1, float.PositiveInfinity, false, false);
            Assert.AreEqual(1, state.TowersDestroyed);
            Assert.Greater(state.Progress01, 0.2f);
            Assert.Less(state.Progress01, 0.3f);

            state.Update(99, 999f, true, true);
            Assert.AreEqual(3, state.TowersDestroyed);
            Assert.AreEqual(1f, state.Progress01, 0.001f);
            Assert.AreEqual(RunOutcome.DefeatAnchor, state.Outcome);
            Assert.AreEqual("defeat_anchor", state.ToTelemetryEndReason());

            state.Reset();
            state.Update(3, 160f, true, false);
            Assert.AreEqual(RunOutcome.DefeatHero, state.Outcome);
            Assert.AreEqual("defeat_hero", state.ToTelemetryEndReason());

            state.Reset();
            state.Update(3, -50f, false, false);
            Assert.AreEqual(RunOutcome.Victory, state.Outcome);
            Assert.AreEqual(1f, state.Progress01, 0.001f);
            Assert.AreEqual("victory", state.ToTelemetryEndReason());
        }
    }
}
