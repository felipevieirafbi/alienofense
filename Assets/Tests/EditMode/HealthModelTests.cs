using ChronoCoalition.Core.Combat;
using NUnit.Framework;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class HealthModelTests
    {
        [Test]
        public void Constructor_ClampsInvalidOrSmallMaxHpToOne()
        {
            HealthModel zero = new HealthModel(0f);
            Assert.AreEqual(1f, zero.MaxHp, 0.001f);
            Assert.AreEqual(1f, zero.CurrentHp, 0.001f);
            Assert.AreEqual(1f, zero.HpPercent, 0.001f);
            Assert.IsFalse(zero.IsDead);

            HealthModel nan = new HealthModel(float.NaN);
            Assert.AreEqual(1f, nan.MaxHp, 0.001f);

            HealthModel inf = new HealthModel(float.PositiveInfinity);
            Assert.AreEqual(1f, inf.MaxHp, 0.001f);
        }

        [Test]
        public void ApplyDamage_IgnoresInvalidValuesAndFiresOnDiedOnce()
        {
            HealthModel health = new HealthModel(100f);
            int changedCount = 0;
            int diedCount = 0;
            float lastCurrent = -1f;
            float lastMax = -1f;

            health.OnChanged += (cur, max) =>
            {
                changedCount += 1;
                lastCurrent = cur;
                lastMax = max;
            };
            health.OnDied += () => diedCount += 1;

            Assert.AreEqual(0f, health.ApplyDamage(float.NaN), 0.001f);
            Assert.AreEqual(0f, health.ApplyDamage(float.PositiveInfinity), 0.001f);
            Assert.AreEqual(0f, health.ApplyDamage(float.NegativeInfinity), 0.001f);
            Assert.AreEqual(0f, health.ApplyDamage(0f), 0.001f);
            Assert.AreEqual(0f, health.ApplyDamage(-25f), 0.001f);
            Assert.AreEqual(0, changedCount);

            float dealt = health.ApplyDamage(40f);
            Assert.AreEqual(40f, dealt, 0.001f);
            Assert.AreEqual(60f, health.CurrentHp, 0.001f);
            Assert.AreEqual(0.6f, health.HpPercent, 0.001f);
            Assert.AreEqual(60f, lastCurrent, 0.001f);
            Assert.AreEqual(100f, lastMax, 0.001f);
            Assert.IsFalse(health.IsDead);
            Assert.AreEqual(0, diedCount);

            float lethal = health.ApplyDamage(999f);
            Assert.AreEqual(60f, lethal, 0.001f);
            Assert.AreEqual(0f, health.CurrentHp, 0.001f);
            Assert.AreEqual(0f, health.HpPercent, 0.001f);
            Assert.IsTrue(health.IsDead);
            Assert.AreEqual(1, diedCount);

            Assert.AreEqual(0f, health.ApplyDamage(10f), 0.001f);
            Assert.AreEqual(1, diedCount);
            Assert.AreEqual(2, changedCount);
        }

        [Test]
        public void Heal_ClampsToMaxAndIgnoresInvalidOrDead()
        {
            HealthModel health = new HealthModel(100f);
            health.ApplyDamage(30f);

            Assert.AreEqual(0f, health.Heal(float.NaN), 0.001f);
            Assert.AreEqual(0f, health.Heal(float.PositiveInfinity), 0.001f);
            Assert.AreEqual(0f, health.Heal(0f), 0.001f);
            Assert.AreEqual(0f, health.Heal(-10f), 0.001f);

            float healed = health.Heal(50f);
            Assert.AreEqual(30f, healed, 0.001f);
            Assert.AreEqual(100f, health.CurrentHp, 0.001f);
            Assert.AreEqual(0f, health.Heal(10f), 0.001f);

            health.ApplyDamage(200f);
            Assert.IsTrue(health.IsDead);
            Assert.AreEqual(0f, health.Heal(50f), 0.001f);
            Assert.AreEqual(0f, health.CurrentHp, 0.001f);
        }

        [Test]
        public void IncreaseMaxHpAndReset_WorkProperly()
        {
            HealthModel health = new HealthModel(150f);
            health.ApplyDamage(50f);

            health.IncreaseMaxHp(50f, true);
            Assert.AreEqual(200f, health.MaxHp, 0.001f);
            Assert.AreEqual(150f, health.CurrentHp, 0.001f);

            health.IncreaseMaxHp(25f, false);
            Assert.AreEqual(225f, health.MaxHp, 0.001f);
            Assert.AreEqual(150f, health.CurrentHp, 0.001f);

            health.IncreaseMaxHp(float.NaN, true);
            health.IncreaseMaxHp(-10f, true);
            Assert.AreEqual(225f, health.MaxHp, 0.001f);

            health.ApplyDamage(999f);
            Assert.IsTrue(health.IsDead);

            health.Reset(300f);
            Assert.IsFalse(health.IsDead);
            Assert.AreEqual(300f, health.MaxHp, 0.001f);
            Assert.AreEqual(300f, health.CurrentHp, 0.001f);

            health.ApplyDamage(100f);
            health.Reset();
            Assert.AreEqual(300f, health.MaxHp, 0.001f);
            Assert.AreEqual(300f, health.CurrentHp, 0.001f);
        }
    }
}
