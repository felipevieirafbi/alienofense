using System.Collections.Generic;
using ChronoCoalition.Core.Combat;
using UnityEngine;

namespace ChronoCoalition.Runtime.Combat
{
    public class TemporalAnchorHealth : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly Color DamageFlashColor = new Color(1f, 0.56f, 0.28f, 1f);

        [SerializeField] private float _maxHp = 1000f;

        private HealthModel _health;
        private Renderer[] _flashRenderers;
        private MaterialPropertyBlock _mpb;
        private float _flashTimer;
        private bool _initialized;

        public HealthModel Health
        {
            get
            {
                EnsureInitialized();
                return _health;
            }
        }

        public float CurrentHp => Health.CurrentHp;
        public float MaxHp => Health.MaxHp;
        public float HpPercent => Health.HpPercent;
        public bool IsDead => Health.IsDead;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void Update()
        {
            if (_flashTimer > 0f)
            {
                _flashTimer -= Time.deltaTime;
                if (_flashTimer <= 0f)
                {
                    _flashTimer = 0f;
                    ClearFlash();
                }
            }
        }

        public float ApplyDamage(float damage, string sourceType)
        {
            EnsureInitialized();
            if (_health.IsDead || damage <= 0f || float.IsNaN(damage) || float.IsInfinity(damage))
            {
                return 0f;
            }

            // Record telemetry BEFORE _health.ApplyDamage() so lethal hits flush while _runActive is still true
            float expectedApplied = Mathf.Min(_health.CurrentHp, damage);
            float expectedAfter = Mathf.Max(0f, _health.CurrentHp - expectedApplied);
            bool expectedLethal = expectedAfter <= 0.0001f;
            if (expectedApplied > 0f && GameApp.HasInstance)
            {
                GameApp.Instance.TrackAnchorDamaged(
                    string.IsNullOrEmpty(sourceType) ? "enemy" : sourceType,
                    expectedApplied,
                    expectedAfter,
                    expectedLethal);
            }

            float applied = _health.ApplyDamage(damage);
            if (applied <= 0f)
            {
                return 0f;
            }

            TriggerFlash();
            return applied;
        }

        public float Heal(float amount)
        {
            EnsureInitialized();
            return _health.Heal(amount);
        }

        public void ResetAnchor()
        {
            EnsureInitialized();
            _health.Reset(_maxHp);
            _flashTimer = 0f;
            ClearFlash();
        }

        private void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _maxHp = Mathf.Max(1f, _maxHp);
            _health = new HealthModel(_maxHp);
            _mpb = new MaterialPropertyBlock();

            Renderer[] all = GetComponentsInChildren<Renderer>(true);
            List<Renderer> list = new List<Renderer>(all.Length);
            for (int i = 0; i < all.Length; i++)
            {
                Renderer r = all[i];
                if (r == null || r is ParticleSystemRenderer)
                {
                    continue;
                }

                if (r.GetComponentInParent<WorldLabelFade>() != null)
                {
                    continue;
                }

                list.Add(r);
            }

            _flashRenderers = list.ToArray();
        }

        private void TriggerFlash()
        {
            _flashTimer = 0.12f;
            if (_flashRenderers == null)
            {
                return;
            }

            for (int i = 0; i < _flashRenderers.Length; i++)
            {
                Renderer r = _flashRenderers[i];
                if (r == null || r.sharedMaterial == null)
                {
                    continue;
                }

                _mpb.Clear();
                if (r.sharedMaterial.HasProperty(BaseColorId))
                {
                    _mpb.SetColor(BaseColorId, DamageFlashColor);
                }
                if (r.sharedMaterial.HasProperty(ColorId))
                {
                    _mpb.SetColor(ColorId, DamageFlashColor);
                }
                if (r.sharedMaterial.HasProperty(EmissionColorId))
                {
                    _mpb.SetColor(EmissionColorId, DamageFlashColor * 0.9f);
                }
                r.SetPropertyBlock(_mpb);
            }
        }

        private void ClearFlash()
        {
            if (_flashRenderers == null)
            {
                return;
            }

            for (int i = 0; i < _flashRenderers.Length; i++)
            {
                Renderer r = _flashRenderers[i];
                if (r != null)
                {
                    r.SetPropertyBlock(null);
                }
            }
        }
    }
}
