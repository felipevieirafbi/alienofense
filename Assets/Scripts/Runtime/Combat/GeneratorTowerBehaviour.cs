using System;
using System.Collections.Generic;
using ChronoCoalition.Core.Combat;
using UnityEngine;

namespace ChronoCoalition.Runtime.Combat
{
    public class GeneratorTowerBehaviour : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly Color HitFlashColor = new Color(1f, 0.94f, 0.78f, 1f);
        private static readonly Color CharredLogColor = new Color(0.14f, 0.11f, 0.10f, 1f);
        private static readonly Color CharredAshColor = new Color(0.12f, 0.10f, 0.09f, 1f);
        private static readonly Color TowerAmberColor = new Color(1f, 0.69f, 0.18f, 1f);
        private static readonly Color TowerOrangeColor = new Color(1f, 0.44f, 0.26f, 1f);

        private const float HitPunchDuration = 0.09f;
        private const float HitPunchScale = 1.04f;
        private const float HitSparkThrottleSeconds = 0.08f;

        private enum TowerDamageState
        {
            Intact = 0,
            Damaged = 1,
            Destroyed = 2
        }

        public string TowerId = "T1";
        public int TowerIndex = 0;
        public float MaxHp = 450f;
        [SerializeField] private WorldHealthBar _healthBar;

        private HealthModel _health;
        private CapsuleCollider _capsuleCollider;
        private Transform _flameRoot;
        private Vector3 _baseFlameScale = Vector3.one;
        private GameObject _embersGo;
        private ParticleSystem _embersPs;
        private ParticleSystem _smokePs;
        private Light _bonfireLight;
        private float _baseLightIntensity = 4.8f;
        private GameObject _fireGlowPool;
        private GameObject _dangerRing;

        private Transform[] _tiltingProps;
        private Quaternion[] _baseTiltingRots;
        private Transform[] _pyreLogs;
        private Vector3[] _basePyreScales;
        private Renderer[] _pyreRenderers;
        private Renderer _emberBedRenderer;
        private Renderer[] _flashRenderers;

        private MaterialPropertyBlock _mpb;
        private Vector3 _baseLocalPos;
        private Vector3 _baseLocalScale = Vector3.one;
        private float _shakeTimer;
        private float _flashTimer;
        private float _hitPunchTimer;
        private float _lastHitSparkTime = -10f;
        private bool _isCharred;
        private TowerDamageState _visualState = TowerDamageState.Intact;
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
        public float HpPercent => Health.HpPercent;
        public bool IsDestroyed => Health.IsDead;
        public float ActiveCombatSeconds { get; private set; }

        public event Action<GeneratorTowerBehaviour> OnTowerDestroyed;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void Update()
        {
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                if (_shakeTimer <= 0f)
                {
                    _shakeTimer = 0f;
                    transform.localPosition = _baseLocalPos;
                }
                else
                {
                    float mag = 0.085f * (_shakeTimer / 0.14f);
                    float ox = Mathf.Sin(Time.time * 72f) * mag;
                    float oz = Mathf.Cos(Time.time * 64f) * mag;
                    transform.localPosition = new Vector3(_baseLocalPos.x + ox, _baseLocalPos.y, _baseLocalPos.z + oz);
                }
            }

            if (_flashTimer > 0f)
            {
                _flashTimer -= Time.deltaTime;
                if (_flashTimer <= 0f)
                {
                    _flashTimer = 0f;
                    RestoreRenderersAfterFlash();
                }
            }

            if (_hitPunchTimer > 0f)
            {
                _hitPunchTimer = Mathf.Max(0f, _hitPunchTimer - Time.deltaTime);
                float p = _hitPunchTimer / HitPunchDuration;
                transform.localScale = _baseLocalScale * Mathf.Lerp(1f, HitPunchScale, p);
            }
        }

        public void Configure(string towerId, int towerIndex, float maxHp, WorldHealthBar healthBar)
        {
            TowerId = towerId;
            TowerIndex = towerIndex;
            MaxHp = Mathf.Max(1f, maxHp);
            if (healthBar != null)
            {
                _healthBar = healthBar;
            }

            if (_initialized)
            {
                _health.Reset(MaxHp);
                if (_healthBar != null)
                {
                    _healthBar.HideWhenFull = false;
                    _healthBar.SetRatio(1f);
                    _healthBar.SetHidden(false);
                }
            }
        }

        public void AddActiveCombatTime(float dt)
        {
            if (dt > 0f && !IsDestroyed)
            {
                ActiveCombatSeconds += dt;
            }
        }

        public float ApplyDamage(float amount)
        {
            EnsureInitialized();
            if (_health.IsDead || amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount))
            {
                return 0f;
            }

            float dealt = _health.ApplyDamage(amount);
            if (dealt <= 0f)
            {
                return 0f;
            }

            if (_healthBar != null)
            {
                _healthBar.SetRatio(_health.HpPercent);
            }

            if (!_health.IsDead)
            {
                _shakeTimer = 0.14f;
                _hitPunchTimer = HitPunchDuration;
                transform.localScale = _baseLocalScale * HitPunchScale;
                TriggerHitFlash();
                UpdateDamageStateVisuals();

                if (Time.time - _lastHitSparkTime >= HitSparkThrottleSeconds)
                {
                    _lastHitSparkTime = Time.time;
                    CombatVfxPool.Instance?.SpawnHitSpark(transform.position + Vector3.up * 2.1f, TowerAmberColor, 0.9f);
                }
            }

            return dealt;
        }

        public void ResetTower()
        {
            EnsureInitialized();

            _health.Reset(MaxHp);
            ActiveCombatSeconds = 0f;
            _shakeTimer = 0f;
            _flashTimer = 0f;
            _hitPunchTimer = 0f;
            _lastHitSparkTime = -10f;
            _isCharred = false;
            transform.localPosition = _baseLocalPos;
            transform.localScale = _baseLocalScale;

            if (_capsuleCollider != null)
            {
                _capsuleCollider.enabled = true;
            }

            if (_flameRoot != null)
            {
                _flameRoot.gameObject.SetActive(true);
                _flameRoot.localScale = _baseFlameScale;
            }

            if (_embersGo != null)
            {
                _embersGo.SetActive(true);
                if (_embersPs != null)
                {
                    _embersPs.Clear(true);
                    _embersPs.Play(true);
                }
            }

            if (_smokePs != null)
            {
                _smokePs.gameObject.SetActive(true);
                _smokePs.Clear(true);
                _smokePs.Play(true);
            }

            if (_bonfireLight != null)
            {
                _bonfireLight.gameObject.SetActive(true);
                _bonfireLight.enabled = true;
                _bonfireLight.intensity = _baseLightIntensity;
            }

            if (_fireGlowPool != null)
            {
                _fireGlowPool.SetActive(true);
            }

            if (_dangerRing != null)
            {
                _dangerRing.SetActive(true);
            }

            if (_tiltingProps != null && _baseTiltingRots != null)
            {
                for (int i = 0; i < _tiltingProps.Length; i++)
                {
                    if (_tiltingProps[i] != null)
                    {
                        _tiltingProps[i].localRotation = _baseTiltingRots[i];
                    }
                }
            }

            if (_pyreLogs != null && _basePyreScales != null)
            {
                for (int i = 0; i < _pyreLogs.Length; i++)
                {
                    if (_pyreLogs[i] != null)
                    {
                        _pyreLogs[i].localScale = _basePyreScales[i];
                    }
                }
            }

            ClearAllMpb();
            _visualState = TowerDamageState.Intact;

            if (_healthBar != null)
            {
                _healthBar.HideWhenFull = false;
                _healthBar.SetRatio(1f);
                _healthBar.SetHidden(false);
            }
        }

        private void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _baseLocalPos = transform.localPosition;
            _baseLocalScale = transform.localScale;
            _mpb = new MaterialPropertyBlock();
            _capsuleCollider = GetComponent<CapsuleCollider>();

            if (Application.isPlaying)
            {
                CombatVfxPool.EnsureInScene();
            }

            if (_healthBar == null)
            {
                _healthBar = GetComponentInChildren<WorldHealthBar>(true);
            }

            if (_healthBar != null)
            {
                _healthBar.HideWhenFull = false;
            }

            _health = new HealthModel(Mathf.Max(1f, MaxHp));
            _health.OnDied += HandleTowerDied;

            CacheVisualParts();

            if (_healthBar != null)
            {
                _healthBar.SetRatio(_health.HpPercent);
                _healthBar.SetHidden(false);
            }
        }

        private void CacheVisualParts()
        {
            _flameRoot = transform.Find("FlameRoot");
            if (_flameRoot != null)
            {
                _baseFlameScale = _flameRoot.localScale;
            }

            Transform embersT = transform.Find("BonfireEmbers");
            if (embersT != null)
            {
                _embersGo = embersT.gameObject;
                _embersPs = embersT.GetComponent<ParticleSystem>();
            }

            Transform smokeT = transform.Find("BonfireSmoke");
            if (smokeT != null)
            {
                _smokePs = smokeT.GetComponent<ParticleSystem>();
            }

            Transform lightT = transform.Find("BonfireLight");
            if (lightT != null)
            {
                _bonfireLight = lightT.GetComponent<Light>();
                if (_bonfireLight != null)
                {
                    _baseLightIntensity = _bonfireLight.intensity;
                }
            }

            Transform glowT = transform.Find("FireGlowPool");
            if (glowT != null)
            {
                _fireGlowPool = glowT.gameObject;
            }

            Transform ringT = transform.Find("DangerRing");
            if (ringT != null)
            {
                _dangerRing = ringT.gameObject;
            }

            Transform bedT = transform.Find("EmberBed");
            if (bedT != null)
            {
                _emberBedRenderer = bedT.GetComponent<Renderer>();
            }

            List<Transform> tilts = new List<Transform>();
            List<Quaternion> tiltRots = new List<Quaternion>();
            List<Transform> logs = new List<Transform>();
            List<Vector3> logScales = new List<Vector3>();
            List<Renderer> logRenderers = new List<Renderer>();

            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                string n = child.name;
                if (n.StartsWith("TribalTotem_", StringComparison.Ordinal) ||
                    n.StartsWith("StandingStone_", StringComparison.Ordinal))
                {
                    tilts.Add(child);
                    tiltRots.Add(child.localRotation);
                }

                if (n.StartsWith("PyreLog_", StringComparison.Ordinal) ||
                    n.StartsWith("LeanLog_", StringComparison.Ordinal))
                {
                    logs.Add(child);
                    logScales.Add(child.localScale);
                    Renderer lr = child.GetComponent<Renderer>();
                    if (lr != null)
                    {
                        logRenderers.Add(lr);
                    }
                }
            }

            _tiltingProps = tilts.ToArray();
            _baseTiltingRots = tiltRots.ToArray();
            _pyreLogs = logs.ToArray();
            _basePyreScales = logScales.ToArray();
            _pyreRenderers = logRenderers.ToArray();

            Renderer[] all = GetComponentsInChildren<Renderer>(true);
            List<Renderer> flashList = new List<Renderer>(all.Length);
            for (int i = 0; i < all.Length; i++)
            {
                Renderer r = all[i];
                if (r == null || r is ParticleSystemRenderer)
                {
                    continue;
                }

                if (_healthBar != null && r.transform.IsChildOf(_healthBar.transform))
                {
                    continue;
                }

                if (r.GetComponentInParent<WorldLabelFade>() != null)
                {
                    continue;
                }

                if (_fireGlowPool != null && r.gameObject == _fireGlowPool)
                {
                    continue;
                }

                flashList.Add(r);
            }

            _flashRenderers = flashList.ToArray();
        }

        private void HandleTowerDied()
        {
            _shakeTimer = 0f;
            _flashTimer = 0f;
            _hitPunchTimer = 0f;
            transform.localPosition = _baseLocalPos;
            transform.localScale = _baseLocalScale;
            ApplyDestroyedVisuals();

            CombatVfxPool.Instance?.SpawnDeathBurst(
                transform.position + Vector3.up * 0.6f,
                TowerAmberColor,
                TowerOrangeColor,
                1.35f,
                true);
            IsometricCameraRig.ActiveInstance?.AddShake(0.32f, 0.34f);

            if (_healthBar != null)
            {
                _healthBar.SetRatio(0f);
                _healthBar.SetHidden(true);
            }

            OnTowerDestroyed?.Invoke(this);
        }

        private void UpdateDamageStateVisuals()
        {
            if (_health.IsDead)
            {
                ApplyDestroyedVisuals();
                return;
            }

            TowerDamageState next = _health.HpPercent <= 0.5f
                ? TowerDamageState.Damaged
                : TowerDamageState.Intact;

            if (next == _visualState)
            {
                return;
            }

            _visualState = next;
            if (next == TowerDamageState.Damaged)
            {
                if (_flameRoot != null)
                {
                    _flameRoot.localScale = _baseFlameScale * 0.62f;
                }

                if (_bonfireLight != null)
                {
                    _bonfireLight.intensity = _baseLightIntensity * 0.55f;
                }

                if (_tiltingProps != null && _baseTiltingRots != null)
                {
                    for (int i = 0; i < _tiltingProps.Length; i++)
                    {
                        Transform t = _tiltingProps[i];
                        if (t != null)
                        {
                            float sign = (i % 2 == 0) ? 1f : -1f;
                            t.localRotation = _baseTiltingRots[i] * Quaternion.Euler(sign * 7f, 0f, sign * 9f);
                        }
                    }
                }
            }
        }

        private void ApplyDestroyedVisuals()
        {
            _visualState = TowerDamageState.Destroyed;
            _isCharred = true;

            if (_flameRoot != null)
            {
                _flameRoot.gameObject.SetActive(false);
            }

            if (_embersPs != null)
            {
                _embersPs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            if (_embersGo != null)
            {
                _embersGo.SetActive(false);
            }

            if (_smokePs != null)
            {
                _smokePs.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }

            if (_bonfireLight != null)
            {
                _bonfireLight.enabled = false;
                _bonfireLight.gameObject.SetActive(false);
            }

            if (_fireGlowPool != null)
            {
                _fireGlowPool.SetActive(false);
            }

            if (_dangerRing != null)
            {
                _dangerRing.SetActive(false);
            }

            if (_capsuleCollider != null)
            {
                _capsuleCollider.enabled = false;
            }

            if (_pyreLogs != null && _basePyreScales != null)
            {
                for (int i = 0; i < _pyreLogs.Length; i++)
                {
                    Transform t = _pyreLogs[i];
                    if (t != null)
                    {
                        Vector3 bs = _basePyreScales[i];
                        t.localScale = new Vector3(bs.x, bs.y * 0.45f, bs.z);
                    }
                }
            }

            if (_tiltingProps != null && _baseTiltingRots != null)
            {
                for (int i = 0; i < _tiltingProps.Length; i++)
                {
                    Transform t = _tiltingProps[i];
                    if (t != null)
                    {
                        float sign = (i % 2 == 0) ? 1f : -1f;
                        t.localRotation = _baseTiltingRots[i] * Quaternion.Euler(sign * 14f, 0f, sign * 12f);
                    }
                }
            }

            ClearAllMpb();
            ApplyCharredLogColors();
        }

        private void TriggerHitFlash()
        {
            _flashTimer = 0.09f;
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

                r.GetPropertyBlock(_mpb);
                if (r.sharedMaterial.HasProperty(BaseColorId))
                {
                    _mpb.SetColor(BaseColorId, HitFlashColor);
                }
                if (r.sharedMaterial.HasProperty(ColorId))
                {
                    _mpb.SetColor(ColorId, HitFlashColor);
                }
                if (r.sharedMaterial.HasProperty(EmissionColorId))
                {
                    _mpb.SetColor(EmissionColorId, HitFlashColor * 0.85f);
                }
                r.SetPropertyBlock(_mpb);
            }
        }

        private void RestoreRenderersAfterFlash()
        {
            ClearAllMpb();
            if (_isCharred)
            {
                ApplyCharredLogColors();
            }
        }

        private void ApplyCharredLogColors()
        {
            if (_pyreRenderers != null)
            {
                for (int i = 0; i < _pyreRenderers.Length; i++)
                {
                    Renderer r = _pyreRenderers[i];
                    if (r == null || r.sharedMaterial == null)
                    {
                        continue;
                    }

                    _mpb.Clear();
                    if (r.sharedMaterial.HasProperty(BaseColorId))
                    {
                        _mpb.SetColor(BaseColorId, CharredLogColor);
                    }
                    if (r.sharedMaterial.HasProperty(ColorId))
                    {
                        _mpb.SetColor(ColorId, CharredLogColor);
                    }
                    if (r.sharedMaterial.HasProperty(EmissionColorId))
                    {
                        _mpb.SetColor(EmissionColorId, Color.black);
                    }
                    r.SetPropertyBlock(_mpb);
                }
            }

            if (_emberBedRenderer != null && _emberBedRenderer.sharedMaterial != null)
            {
                _mpb.Clear();
                if (_emberBedRenderer.sharedMaterial.HasProperty(BaseColorId))
                {
                    _mpb.SetColor(BaseColorId, CharredAshColor);
                }
                if (_emberBedRenderer.sharedMaterial.HasProperty(EmissionColorId))
                {
                    _mpb.SetColor(EmissionColorId, Color.black);
                }
                _emberBedRenderer.SetPropertyBlock(_mpb);
            }
        }

        private void ClearAllMpb()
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
