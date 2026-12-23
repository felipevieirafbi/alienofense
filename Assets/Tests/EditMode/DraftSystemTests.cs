using System.Collections.Generic;
using ChronoCoalition.Core;
using ChronoCoalition.Core.Combat;
using NUnit.Framework;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class DraftSystemTests
    {
        [Test]
        public void Catalog_HasEightCanonicalPowersLinkedToSixRaces()
        {
            Assert.AreEqual(8, DraftPowerCatalog.AllPowers.Length);

            HashSet<string> ids = new HashSet<string>();
            HashSet<string> races = new HashSet<string>();
            for (int i = 0; i < DraftPowerCatalog.AllPowers.Length; i++)
            {
                DraftPowerDefinition power = DraftPowerCatalog.AllPowers[i];
                Assert.IsTrue(ids.Add(power.Id), "ID duplicado no catalogo: " + power.Id);
                RaceDefinition race;
                Assert.IsTrue(BiblePalette.TryFindRace(power.RaceId, out race), "Raca invalida: " + power.RaceId);
                Assert.AreEqual(race.GemShape, power.GemShape);
                races.Add(power.RaceId);
            }

            Assert.AreEqual(6, races.Count);

            DraftPowerDefinition doubleShot;
            Assert.IsTrue(DraftPowerCatalog.TryFind("DISPARO_DUPLO", out doubleShot));
            Assert.AreEqual(2, doubleShot.MaxStacks);
        }

        [Test]
        public void OfferThree_AlwaysReturnsDistinctEligibleCards()
        {
            DraftSystem draft = new DraftSystem();

            for (int seed = 1; seed <= 40; seed++)
            {
                DraftPowerDefinition[] offer = draft.OfferThree(seed);
                Assert.AreEqual(3, offer.Length);
                Assert.IsTrue(draft.IsOfferOpen);
                Assert.AreEqual(3, draft.CurrentOffer.Count);

                HashSet<string> seen = new HashSet<string>();
                for (int i = 0; i < offer.Length; i++)
                {
                    Assert.IsTrue(seen.Add(offer[i].Id), "Oferta retornou carta repetida na seed " + seed);
                }
            }
        }

        [Test]
        public void TryPick_RespectsMaxStacksAndAppliesModifiersAndImmediateEffects()
        {
            CombatModifiers mods = new CombatModifiers();
            float heroHeal;
            float maxHpDelta;
            float anchorHeal;

            DraftPowerCatalog.ApplyPowerEffect("pulso_ecoante", mods, out heroHeal, out maxHpDelta, out anchorHeal);
            Assert.AreEqual(1.30f, mods.DamageMultiplier, 0.001f);
            Assert.AreEqual(0.25f, mods.SlowPercent, 0.001f);

            DraftPowerCatalog.ApplyPowerEffect("cadencia_astral", mods, out heroHeal, out maxHpDelta, out anchorHeal);
            Assert.AreEqual(1.28f, mods.FireRateMultiplier, 0.001f);

            DraftPowerCatalog.ApplyPowerEffect("disparo_duplo", mods, out heroHeal, out maxHpDelta, out anchorHeal);
            Assert.AreEqual(1, mods.ExtraProjectiles);
            Assert.AreEqual(1.30f * 0.75f, mods.DamageMultiplier, 0.001f);

            DraftPowerCatalog.ApplyPowerEffect("mira_orbital", mods, out heroHeal, out maxHpDelta, out anchorHeal);
            Assert.AreEqual(2.5f, mods.RangeBonusMeters, 0.001f);
            Assert.AreEqual(1.25f, mods.ProjectileSpeedMultiplier, 0.001f);
            Assert.AreEqual(1.30f * 0.75f * 1.15f, mods.DamageMultiplier, 0.001f);

            DraftPowerCatalog.ApplyPowerEffect("couraca_ambar", mods, out heroHeal, out maxHpDelta, out anchorHeal);
            Assert.AreEqual(50f, mods.BonusMaxHp, 0.001f);
            Assert.AreEqual(50f, maxHpDelta, 0.001f);
            Assert.AreEqual(50f, heroHeal, 0.001f);

            DraftPowerCatalog.ApplyPowerEffect("impacto_sismico", mods, out heroHeal, out maxHpDelta, out anchorHeal);
            Assert.AreEqual(1.45f, mods.TowerDamageMultiplier, 0.001f);
            Assert.AreEqual(1.35f, mods.KnockbackMultiplier, 0.001f);

            DraftPowerCatalog.ApplyPowerEffect("pulso_vital", mods, out heroHeal, out maxHpDelta, out anchorHeal);
            Assert.AreEqual(10f, mods.HealOnKill, 0.001f);
            Assert.AreEqual(0.12f, mods.AnchorHealBonusPct, 0.001f);
            Assert.AreEqual(120f, anchorHeal, 0.001f);

            // Clampa recarga minima em 0.35f mesmo com varios stacks
            for (int i = 0; i < 6; i++)
            {
                DraftPowerCatalog.ApplyPowerEffect("frenesi_enxame", mods, out heroHeal, out maxHpDelta, out anchorHeal);
            }
            Assert.GreaterOrEqual(mods.RepulseCooldownMultiplier, 0.35f);
            Assert.AreEqual(0.35f, mods.RepulseCooldownMultiplier, 0.001f);

            // Exaure todas as cartas respeitando MaxStacks (7*3 + 1*2 = 23 escolhas)
            DraftSystem draft = new DraftSystem();
            int expectedTotalPicks = 0;
            for (int i = 0; i < DraftPowerCatalog.AllPowers.Length; i++)
            {
                expectedTotalPicks += DraftPowerCatalog.AllPowers[i].MaxStacks;
            }
            Assert.AreEqual(23, expectedTotalPicks);

            for (int step = 0; step < expectedTotalPicks; step++)
            {
                DraftPowerDefinition[] offer = draft.OfferThree(100 + step);
                int remainingExpected = 0;
                for (int i = 0; i < DraftPowerCatalog.AllPowers.Length; i++)
                {
                    if (draft.GetStackCount(DraftPowerCatalog.AllPowers[i].Id) < DraftPowerCatalog.AllPowers[i].MaxStacks)
                    {
                        remainingExpected += 1;
                    }
                }

                Assert.AreEqual(remainingExpected >= 3 ? 3 : remainingExpected, offer.Length);
                DraftPowerDefinition picked;
                Assert.IsTrue(draft.TryPick(0, out picked, out heroHeal, out maxHpDelta, out anchorHeal));
                Assert.LessOrEqual(draft.GetStackCount(picked.Id), picked.MaxStacks);
                Assert.IsFalse(draft.IsOfferOpen);
            }

            DraftPowerDefinition[] emptyOffer = draft.OfferThree(999);
            Assert.AreEqual(0, emptyOffer.Length);
            Assert.IsFalse(draft.IsOfferOpen);
            Assert.AreEqual(23, draft.DraftsCompleted);
            Assert.AreEqual(23, draft.PickedPowerIds.Count);
        }

        [Test]
        public void TryPick_RejectsInvalidSlotAndResetClearsAllState()
        {
            DraftSystem draft = new DraftSystem();
            DraftPowerDefinition picked;
            float heroHeal;
            float maxHpDelta;
            float anchorHeal;

            Assert.IsFalse(draft.TryPick(0, out picked, out heroHeal, out maxHpDelta, out anchorHeal));

            draft.OfferThree(7);
            Assert.IsFalse(draft.TryPick(-1, out picked, out heroHeal, out maxHpDelta, out anchorHeal));
            Assert.IsFalse(draft.TryPick(3, out picked, out heroHeal, out maxHpDelta, out anchorHeal));
            Assert.IsTrue(draft.IsOfferOpen);

            Assert.IsTrue(draft.TryPick(1, out picked, out heroHeal, out maxHpDelta, out anchorHeal));
            Assert.AreEqual(1, draft.DraftsCompleted);
            Assert.AreEqual(1, draft.PickedPowerIds.Count);
            Assert.AreEqual(1, draft.GetStackCount(picked.Id));

            draft.OfferThree(8);
            draft.ResetRunPowers();

            Assert.AreEqual(0, draft.DraftsCompleted);
            Assert.AreEqual(0, draft.PickedPowerIds.Count);
            Assert.AreEqual(0, draft.CurrentOffer.Count);
            Assert.IsFalse(draft.IsOfferOpen);
            Assert.AreEqual(0, draft.GetStackCount(picked.Id));
            Assert.AreEqual(1f, draft.Modifiers.DamageMultiplier, 0.001f);
            Assert.AreEqual(0, draft.Modifiers.ExtraProjectiles);
            Assert.AreEqual(0.15f, draft.Modifiers.SlowPercent, 0.001f);
            Assert.AreEqual(1f, draft.Modifiers.RepulseCooldownMultiplier, 0.001f);
        }
    }
}
