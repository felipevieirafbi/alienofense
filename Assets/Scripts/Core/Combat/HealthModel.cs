using System;

namespace ChronoCoalition.Core.Combat
{
    public sealed class HealthModel
    {
        public float MaxHp { get; private set; }
        public float CurrentHp { get; private set; }
        public bool IsDead { get; private set; }

        public float HpPercent
        {
            get { return MaxHp > 0f ? CurrentHp / MaxHp : 0f; }
        }

        public event Action<float, float> OnChanged;
        public event Action OnDied;

        public HealthModel(float maxHp)
        {
            MaxHp = SanitizeMaxHp(maxHp);
            CurrentHp = MaxHp;
            IsDead = false;
        }

        public float ApplyDamage(float amount)
        {
            if (IsDead || float.IsNaN(amount) || float.IsInfinity(amount) || amount <= 0f)
            {
                return 0f;
            }

            float previous = CurrentHp;
            float next = previous - amount;
            if (next < 0f)
            {
                next = 0f;
            }

            float effective = previous - next;
            if (effective <= 0f)
            {
                return 0f;
            }

            CurrentHp = next;
            OnChanged?.Invoke(CurrentHp, MaxHp);

            if (CurrentHp <= 0f && !IsDead)
            {
                IsDead = true;
                OnDied?.Invoke();
            }

            return effective;
        }

        public float Heal(float amount)
        {
            if (IsDead || float.IsNaN(amount) || float.IsInfinity(amount) || amount <= 0f)
            {
                return 0f;
            }

            float previous = CurrentHp;
            float next = previous + amount;
            if (next > MaxHp)
            {
                next = MaxHp;
            }

            float effective = next - previous;
            if (effective <= 0f)
            {
                return 0f;
            }

            CurrentHp = next;
            OnChanged?.Invoke(CurrentHp, MaxHp);
            return effective;
        }

        public void IncreaseMaxHp(float delta, bool healByDelta = true)
        {
            if (float.IsNaN(delta) || float.IsInfinity(delta) || delta <= 0f)
            {
                return;
            }

            MaxHp += delta;
            if (healByDelta && !IsDead)
            {
                float healed = CurrentHp + delta;
                CurrentHp = healed > MaxHp ? MaxHp : healed;
            }

            OnChanged?.Invoke(CurrentHp, MaxHp);
        }

        public void Reset(float newMaxHp = -1f)
        {
            if (!float.IsNaN(newMaxHp) && !float.IsInfinity(newMaxHp) && newMaxHp > 0f)
            {
                MaxHp = SanitizeMaxHp(newMaxHp);
            }

            CurrentHp = MaxHp;
            IsDead = false;
            OnChanged?.Invoke(CurrentHp, MaxHp);
        }

        private static float SanitizeMaxHp(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value < 1f)
            {
                return 1f;
            }

            return value;
        }
    }
}
