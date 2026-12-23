namespace ChronoCoalition.Core.Combat
{
    public sealed class CombatModifiers
    {
        public float DamageMultiplier = 1f;
        public float TowerDamageMultiplier = 1f;
        public float FireRateMultiplier = 1f;
        public float RangeBonusMeters = 0f;
        public float ProjectileSpeedMultiplier = 1f;
        public int ExtraProjectiles = 0;
        public float KnockbackMultiplier = 1f;
        public float SlowPercent = 0.15f;
        public float MoveSpeedMultiplier = 1f;
        public float RepulseCooldownMultiplier = 1f;
        public float HealOnKill = 0f;
        public float BonusMaxHp = 0f;
        public float AnchorHealBonusPct = 0f;

        public void ResetToDefaults()
        {
            DamageMultiplier = 1f;
            TowerDamageMultiplier = 1f;
            FireRateMultiplier = 1f;
            RangeBonusMeters = 0f;
            ProjectileSpeedMultiplier = 1f;
            ExtraProjectiles = 0;
            KnockbackMultiplier = 1f;
            SlowPercent = 0.15f;
            MoveSpeedMultiplier = 1f;
            RepulseCooldownMultiplier = 1f;
            HealOnKill = 0f;
            BonusMaxHp = 0f;
            AnchorHealBonusPct = 0f;
        }
    }
}
