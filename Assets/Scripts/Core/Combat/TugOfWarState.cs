using System;

namespace ChronoCoalition.Core.Combat
{
    public enum RunOutcome
    {
        InProgress = 0,
        Victory = 1,
        DefeatHero = 2,
        DefeatAnchor = 3,
        VoluntaryRetreat = 4
    }

    public sealed class TugOfWarState
    {
        private const float MaxHeroProgressZ = 160f;
        private const float TowerProgressWeight = 0.70f;
        private const float HeroZProgressWeight = 0.30f;

        public int TotalTowers
        {
            get { return MapCatalog.Era1Towers.Length; }
        }

        public int TowersDestroyed { get; private set; }

        public int TowersRemaining
        {
            get { return TotalTowers - TowersDestroyed; }
        }

        public float Progress01 { get; private set; }
        public RunOutcome Outcome { get; private set; }

        public void Update(int towersDestroyed, float heroZ, bool heroDead, bool anchorDead)
        {
            if (Outcome != RunOutcome.InProgress)
            {
                return;
            }

            int clampedTowers = Math.Max(0, Math.Min(TotalTowers, towersDestroyed));
            TowersDestroyed = clampedTowers;

            float safeZ = float.IsNaN(heroZ) || float.IsInfinity(heroZ) ? 0f : heroZ;
            if (safeZ < 0f)
            {
                safeZ = 0f;
            }
            else if (safeZ > MaxHeroProgressZ)
            {
                safeZ = MaxHeroProgressZ;
            }

            float towerRatio = TotalTowers > 0 ? (float)clampedTowers / TotalTowers : 0f;
            float zRatio = safeZ / MaxHeroProgressZ;
            float combined = TowerProgressWeight * towerRatio + HeroZProgressWeight * zRatio;
            Progress01 = Math.Max(0f, Math.Min(1f, combined));

            if (anchorDead)
            {
                Outcome = RunOutcome.DefeatAnchor;
                return;
            }

            if (heroDead)
            {
                Outcome = RunOutcome.DefeatHero;
                return;
            }

            if (clampedTowers >= TotalTowers)
            {
                Progress01 = 1f;
                Outcome = RunOutcome.Victory;
            }
        }

        public void TriggerVoluntaryRetreat()
        {
            if (Outcome == RunOutcome.InProgress)
            {
                Outcome = RunOutcome.VoluntaryRetreat;
            }
        }

        public void Reset()
        {
            TowersDestroyed = 0;
            Progress01 = 0f;
            Outcome = RunOutcome.InProgress;
        }

        public string ToTelemetryEndReason()
        {
            switch (Outcome)
            {
                case RunOutcome.Victory:
                    return "victory";
                case RunOutcome.DefeatHero:
                    return "defeat_hero";
                case RunOutcome.DefeatAnchor:
                    return "defeat_anchor";
                case RunOutcome.VoluntaryRetreat:
                    return "voluntary_retreat";
                default:
                    return "abandoned";
            }
        }
    }
}
