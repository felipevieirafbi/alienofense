using System;

namespace ChronoCoalition.Core.Combat
{
    public static class DraftPowerCatalog
    {
        public static readonly DraftPowerDefinition[] AllPowers =
        {
            new DraftPowerDefinition(
                "pulso_ecoante",
                "PULSO ECOANTE",
                "grey",
                GemShape.Hexagon,
                BiblePalette.GreyHex,
                "+30% DANO",
                "+30% dano do Pulso Psíquico e lentidão reforçada (25%).",
                3),
            new DraftPowerDefinition(
                "cadencia_astral",
                "CADÊNCIA ASTRAL",
                "grey",
                GemShape.Hexagon,
                BiblePalette.GreyHex,
                "+28% CADÊNCIA",
                "+28% velocidade de disparo do Pulso Psíquico.",
                3),
            new DraftPowerDefinition(
                "disparo_duplo",
                "LANÇA DUPLA",
                "nordico",
                GemShape.Diamond,
                BiblePalette.NordicoHex,
                "+1 PROJÉTIL",
                "+1 projétil paralelo por disparo (-25% dano por projétil).",
                2),
            new DraftPowerDefinition(
                "mira_orbital",
                "MIRA ORBITAL",
                "nordico",
                GemShape.Diamond,
                BiblePalette.NordicoHex,
                "+2,5 m / +15% DANO",
                "+2,5 m de alcance, +25% velocidade dos projéteis e +15% dano.",
                3),
            new DraftPowerDefinition(
                "couraca_ambar",
                "COURAÇA DE ÂMBAR",
                "reptiliano",
                GemShape.Triangle,
                BiblePalette.ReptilianoHex,
                "+50 VIDA MÁX.",
                "+50 Vida Máxima e recupera 50 de Vida imediatamente.",
                3),
            new DraftPowerDefinition(
                "impacto_sismico",
                "IMPACTO SÍSMICO",
                "anunaki",
                GemShape.Square,
                BiblePalette.AnunakiHex,
                "+45% VS TORRES",
                "+45% dano contra Torres Geradoras e +35% empurrão.",
                3),
            new DraftPowerDefinition(
                "pulso_vital",
                "PULSO VITAL",
                "arcturiano",
                GemShape.Teardrop,
                BiblePalette.ArcturianoHex,
                "+10 CURA/ABATE",
                "Recupera +10 Vida por inimigo contido e fortalece a Âncora.",
                3),
            new DraftPowerDefinition(
                "frenesi_enxame",
                "FRENESI DO ENXAME",
                "mantis",
                GemShape.Oval,
                BiblePalette.MantisHex,
                "+18% VELOCIDADE",
                "+18% velocidade de movimento e -25% recarga da Onda de Repulsão.",
                3)
        };

        public static bool TryFind(string powerId, out DraftPowerDefinition power)
        {
            if (!string.IsNullOrWhiteSpace(powerId))
            {
                string trimmed = powerId.Trim();
                for (int i = 0; i < AllPowers.Length; i++)
                {
                    if (string.Equals(AllPowers[i].Id, trimmed, StringComparison.OrdinalIgnoreCase))
                    {
                        power = AllPowers[i];
                        return true;
                    }
                }
            }

            power = default(DraftPowerDefinition);
            return false;
        }

        public static void ApplyPowerEffect(
            string powerId,
            CombatModifiers mods,
            out float immediateHeroHeal,
            out float immediateMaxHpDelta,
            out float immediateAnchorHeal)
        {
            immediateHeroHeal = 0f;
            immediateMaxHpDelta = 0f;
            immediateAnchorHeal = 0f;

            if (mods == null || string.IsNullOrWhiteSpace(powerId))
            {
                return;
            }

            switch (powerId.Trim().ToLowerInvariant())
            {
                case "pulso_ecoante":
                    mods.DamageMultiplier *= 1.30f;
                    mods.SlowPercent = Math.Max(mods.SlowPercent, 0.25f);
                    break;

                case "cadencia_astral":
                    mods.FireRateMultiplier *= 1.28f;
                    break;

                case "disparo_duplo":
                    mods.ExtraProjectiles += 1;
                    mods.DamageMultiplier *= 0.75f;
                    break;

                case "mira_orbital":
                    mods.RangeBonusMeters += 2.5f;
                    mods.ProjectileSpeedMultiplier *= 1.25f;
                    mods.DamageMultiplier *= 1.15f;
                    break;

                case "couraca_ambar":
                    mods.BonusMaxHp += 50f;
                    immediateMaxHpDelta = 50f;
                    immediateHeroHeal = 50f;
                    break;

                case "impacto_sismico":
                    mods.TowerDamageMultiplier *= 1.45f;
                    mods.KnockbackMultiplier *= 1.35f;
                    break;

                case "pulso_vital":
                    mods.HealOnKill += 10f;
                    mods.AnchorHealBonusPct += 0.12f;
                    immediateAnchorHeal = 120f;
                    break;

                case "frenesi_enxame":
                    mods.MoveSpeedMultiplier *= 1.18f;
                    mods.RepulseCooldownMultiplier = Math.Max(0.35f, mods.RepulseCooldownMultiplier * 0.75f);
                    break;
            }
        }
    }
}
