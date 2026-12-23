using System;
using System.Collections.Generic;
using ChronoCoalition.Core;
using ChronoCoalition.Core.Combat;
using UnityEngine;

namespace ChronoCoalition.Runtime.Combat
{
    public class PrimitiveEnemyController : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private static readonly Color HitFlashColor = new Color(1f, 0.96f, 0.85f, 1f);
        private static readonly Color SlowTintColor = new Color(0.45f, 0.82f, 1f, 1f);
        private static readonly Color TelegraphAmberColor = new Color(1f, 0.69f, 0.18f, 1f);
        private static readonly Color TelegraphOrangeColor = new Color(1f, 0.44f, 0.26f, 1f);

        private const float HeroAggroRadius = 10.5f;
        private const float HeroAggroRadiusSq = HeroAggroRadius * HeroAggroRadius;
        private const float ClubmanMaxHp = 50f;
        private const float ClubmanSpeed = 3.2f;
        private const float ClubmanRange = 1.95f;
        private const float ClubmanDamage = 10f;
        private const float ClubmanCooldown = 1.35f;
        private const float ClubmanWindupDuration = 0.38f;
        private const float ClubmanDodgeMargin = 0.55f;

        private const float SlingerMaxHp = 35f;
        private const float SlingerSpeed = 3.0f;
        private const float SlingerRange = 9.0f;
        private const float SlingerDamage = 8f;
        private const float SlingerCooldown = 2.15f;
        private const float SlingerWindupDuration = 0.42f;
        private const float SlingStoneSpeed = 15.5f;
        private const float SlingStoneMaxDist = 12.5f;

        private const float TelegraphCancelKnockbackSq = 16f;
        private const float TelegraphCancelCooldown = 0.55f;
        private const float HitPunchDuration = 0.08f;
        private const float HitPunchScale = 1.10f;
        private const float DeathPopPeakScale = 1.18f;
        private const float DeathPopDuration = 0.18f;
        private const float HitFlashDuration = 0.085f;
        private const float CorridorHalfWidthNormal = 6.2f;
        private const float CorridorHalfWidthChoke = 4.4f;
        private const float MinZ = -12.5f;
        private const float MaxZ = 180f;

        public PrimitiveEnemyKind Kind = PrimitiveEnemyKind.Clubman;
        [SerializeField] private WorldHealthBar _healthBar;

        private HealthModel _health;
        private Collider _bodyCollider;
        private Transform _visualRoot;
        private Transform _legL;
        private Transform _legR;
        private Transform _armL;
        private Transform _armR;
        private Vector3 _baseVisualScale = Vector3.one;
        private Vector3 _baseVisualLocalPos;
        private Renderer[] _bodyRenderers;
        private MaterialPropertyBlock _mpb;

        private Era1RunManager _manager;
        private Action<PrimitiveEnemyController> _returnToPool;

        private GameObject _telegraphRingGo;
        private MeshRenderer _telegraphRingRenderer;
        private GameObject _telegraphFillGo;
        private MeshRenderer _telegraphFillRenderer;
        private GameObject _telegraphLineGo;
        private MeshRenderer _telegraphLineRenderer;

        private float _moveSpeed;
        private float _attackRange;
        private float _attackDamage;
        private float _attackCooldown;
        private float _attackTimer;
        private float _attackSwingTimer;
        private float _telegraphTimer;
        private float _telegraphDuration;
        private float _telegraphLineLength;
        private Vector3 _telegraphAimDir = Vector3.forward;
        private bool _telegraphTargetingHero;
        private float _hitPunchTimer;
        private float _walkPhase;
        private float _slowPct;
        private float _slowTimer;
        private float _flashTimer;
        private float _deathTimer;
        private Vector3 _knockbackVel;
        private bool _isAlive;
        private bool _isDying;
        private bool _lastHadTint;
        private bool _initialized;

        public bool IsAlive => _isAlive && !_isDying;
        public bool IsTelegraphing => _telegraphTimer > 0f;
        public float TelegraphProgress01 => (_telegraphTimer > 0f && _telegraphDuration > 0.0001f)
            ? Mathf.Clamp01(1f - (_telegraphTimer / _telegraphDuration))
            : 0f;
        public HealthModel Health
        {
            get
            {
                EnsureInitialized();
                return _health;
            }
        }

        private void Awake()
        {
            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _mpb = new MaterialPropertyBlock();
            _bodyCollider = GetComponent<Collider>();

            _visualRoot = transform.Find("VisualRoot");
            if (_visualRoot != null)
            {
                _baseVisualScale = _visualRoot.localScale;
                _baseVisualLocalPos = _visualRoot.localPosition;
                _legL = _visualRoot.Find("LegL");
                _legR = _visualRoot.Find("LegR");
                _armL = _visualRoot.Find("ArmL");
                _armR = _visualRoot.Find("ArmR");
            }

            if (_healthBar == null)
            {
                _healthBar = GetComponentInChildren<WorldHealthBar>(true);
            }

            if (_healthBar != null)
            {
                _healthBar.HideWhenFull = true;
            }

            ApplyStatsForKind();
            _health = new HealthModel(Kind == PrimitiveEnemyKind.Slinger ? SlingerMaxHp : ClubmanMaxHp);
            _health.OnDied += HandleDied;

            CacheBodyRenderers();
            if (Application.isPlaying)
            {
                EnsureTelegraphVisuals();
            }
        }

        private void CacheBodyRenderers()
        {
            Renderer[] all = GetComponentsInChildren<Renderer>(true);
            List<Renderer> list = new List<Renderer>(all.Length);
            for (int i = 0; i < all.Length; i++)
            {
                Renderer r = all[i];
                if (r == null)
                {
                    continue;
                }

                if (_healthBar != null && r.transform.IsChildOf(_healthBar.transform))
                {
                    continue;
                }

                if (r.name == "GroundContactShadow" || r.name.StartsWith("Telegraph", StringComparison.Ordinal))
                {
                    continue;
                }

                list.Add(r);
            }

            _bodyRenderers = list.ToArray();
        }

        private void EnsureTelegraphVisuals()
        {
            if (_telegraphRingGo != null || _telegraphLineGo != null)
            {
                return;
            }

            CombatVfxPool pool = CombatVfxPool.EnsureInScene();
            if (pool == null)
            {
                return;
            }

            Material mat = pool.SharedTransparentMaterial;
            if (mat == null)
            {
                return;
            }

            if (Kind == PrimitiveEnemyKind.Slinger)
            {
                _telegraphLineGo = new GameObject("TelegraphAimLine");
                _telegraphLineGo.transform.SetParent(transform, false);
                MeshFilter lf = _telegraphLineGo.AddComponent<MeshFilter>();
                lf.sharedMesh = pool.SharedLineMesh;
                _telegraphLineRenderer = _telegraphLineGo.AddComponent<MeshRenderer>();
                _telegraphLineRenderer.sharedMaterial = mat;
                _telegraphLineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                _telegraphLineRenderer.receiveShadows = false;
                _telegraphLineGo.SetActive(false);
            }
            else
            {
                _telegraphRingGo = new GameObject("TelegraphRing");
                _telegraphRingGo.transform.SetParent(transform, false);
                MeshFilter rf = _telegraphRingGo.AddComponent<MeshFilter>();
                rf.sharedMesh = pool.SharedRingMesh;
                _telegraphRingRenderer = _telegraphRingGo.AddComponent<MeshRenderer>();
                _telegraphRingRenderer.sharedMaterial = mat;
                _telegraphRingRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                _telegraphRingRenderer.receiveShadows = false;
                _telegraphRingGo.SetActive(false);

                _telegraphFillGo = new GameObject("TelegraphFill");
                _telegraphFillGo.transform.SetParent(transform, false);
                MeshFilter ff = _telegraphFillGo.AddComponent<MeshFilter>();
                ff.sharedMesh = pool.SharedDiscMesh;
                _telegraphFillRenderer = _telegraphFillGo.AddComponent<MeshRenderer>();
                _telegraphFillRenderer.sharedMaterial = mat;
                _telegraphFillRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                _telegraphFillRenderer.receiveShadows = false;
                _telegraphFillGo.SetActive(false);
            }
        }

        private void ApplyStatsForKind()
        {
            if (Kind == PrimitiveEnemyKind.Slinger)
            {
                _moveSpeed = SlingerSpeed;
                _attackRange = SlingerRange;
                _attackDamage = SlingerDamage;
                _attackCooldown = SlingerCooldown;
            }
            else
            {
                _moveSpeed = ClubmanSpeed;
                _attackRange = ClubmanRange;
                _attackDamage = ClubmanDamage;
                _attackCooldown = ClubmanCooldown;
            }
        }

        public void Activate(Vector3 pos, Era1RunManager manager, Action<PrimitiveEnemyController> returnToPool)
        {
            EnsureInitialized();
            ApplyStatsForKind();

            _manager = manager;
            _returnToPool = returnToPool;

            float maxHp = Kind == PrimitiveEnemyKind.Slinger ? SlingerMaxHp : ClubmanMaxHp;
            _health.Reset(maxHp);

            _isAlive = true;
            _isDying = false;
            _attackTimer = 0.25f;
            _attackSwingTimer = 0f;
            _telegraphTimer = 0f;
            _telegraphDuration = 0f;
            _telegraphLineLength = SlingerRange;
            _telegraphAimDir = Vector3.forward;
            _telegraphTargetingHero = false;
            _hitPunchTimer = 0f;
            _slowPct = 0f;
            _slowTimer = 0f;
            _flashTimer = 0f;
            _deathTimer = 0f;
            _knockbackVel = Vector3.zero;
            _walkPhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            _lastHadTint = false;
            HideTelegraph();

            transform.position = ClampToCorridor(pos);
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            if (_visualRoot != null)
            {
                _visualRoot.localScale = _baseVisualScale;
                _visualRoot.localPosition = _baseVisualLocalPos;
            }

            if (_bodyCollider != null)
            {
                _bodyCollider.enabled = true;
            }

            ClearBodyMpb();

            if (_healthBar != null)
            {
                _healthBar.HideWhenFull = true;
                _healthBar.SetRatio(1f);
                _healthBar.SetHidden(false);
            }

            gameObject.SetActive(true);
        }

        public float ApplyDamage(float amount, Vector3 knockbackImpulse, float slowPct, float slowDuration)
        {
            EnsureInitialized();
            if (!IsAlive)
            {
                return 0f;
            }

            if (knockbackImpulse.sqrMagnitude > 0.0001f)
            {
                _knockbackVel += new Vector3(knockbackImpulse.x, 0f, knockbackImpulse.z) * 4.2f;
                float maxKb = 18f;
                if (_knockbackVel.sqrMagnitude > maxKb * maxKb)
                {
                    _knockbackVel = _knockbackVel.normalized * maxKb;
                }

                // Knockback forte (ex.: Onda de Repulsao [Q]) cancela o telegraph de ataque.
                if (knockbackImpulse.sqrMagnitude >= TelegraphCancelKnockbackSq && _telegraphTimer > 0f)
                {
                    _telegraphTimer = 0f;
                    _telegraphDuration = 0f;
                    _attackTimer = Mathf.Max(_attackTimer, TelegraphCancelCooldown);
                    HideTelegraph();
                }
            }

            if (slowPct > 0f && slowDuration > 0f)
            {
                _slowPct = Mathf.Max(_slowPct, Mathf.Clamp(slowPct, 0f, 0.65f));
                _slowTimer = Mathf.Max(_slowTimer, slowDuration);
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
                _flashTimer = HitFlashDuration;
                _hitPunchTimer = HitPunchDuration;
                if (_visualRoot != null)
                {
                    _visualRoot.localScale = _baseVisualScale * HitPunchScale;
                }

                UpdateVisualTint();
                Color sparkColor = Kind == PrimitiveEnemyKind.Slinger ? TelegraphAmberColor : TelegraphOrangeColor;
                CombatVfxPool.Instance?.SpawnHitSpark(transform.position + Vector3.up * 0.95f, sparkColor, 0.55f);
            }

            return dealt;
        }

        public void ForceDespawn()
        {
            _isAlive = false;
            _isDying = false;
            _deathTimer = 0f;
            _telegraphTimer = 0f;
            _telegraphDuration = 0f;
            _hitPunchTimer = 0f;
            HideTelegraph();
            gameObject.SetActive(false);

            Action<PrimitiveEnemyController> cb = _returnToPool;
            _returnToPool = null;
            if (cb != null)
            {
                cb(this);
            }
        }

        private void HandleDied()
        {
            _isAlive = false;
            _isDying = true;
            _deathTimer = DeathPopDuration;
            _flashTimer = DeathPopDuration;
            _telegraphTimer = 0f;
            _telegraphDuration = 0f;
            _hitPunchTimer = 0f;
            HideTelegraph();
            UpdateVisualTint();

            CombatVfxPool.Instance?.SpawnDeathBurst(
                transform.position + Vector3.up * 0.45f,
                TelegraphOrangeColor,
                TelegraphAmberColor,
                1.0f,
                false);

            if (_bodyCollider != null)
            {
                _bodyCollider.enabled = false;
            }

            if (_healthBar != null)
            {
                _healthBar.SetRatio(0f);
                _healthBar.SetHidden(true);
            }

            if (_manager != null)
            {
                _manager.NotifyEnemyDied(this);
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            if (_isDying)
            {
                _deathTimer -= dt;
                float progress = 1f - Mathf.Clamp01(_deathTimer / DeathPopDuration);
                float popScale;
                if (progress < 0.30f)
                {
                    float u = progress / 0.30f;
                    popScale = Mathf.Lerp(1.0f, DeathPopPeakScale, Mathf.Sin(u * Mathf.PI * 0.5f));
                }
                else
                {
                    float u = (progress - 0.30f) / 0.70f;
                    popScale = Mathf.Lerp(DeathPopPeakScale, 0f, u * u);
                }

                if (_visualRoot != null)
                {
                    _visualRoot.localScale = _baseVisualScale * popScale;
                }

                if (_deathTimer <= 0f)
                {
                    _isDying = false;
                    gameObject.SetActive(false);
                    Action<PrimitiveEnemyController> cb = _returnToPool;
                    _returnToPool = null;
                    if (cb != null)
                    {
                        cb(this);
                    }
                }

                return;
            }

            if (!_isAlive)
            {
                return;
            }

            if (_slowTimer > 0f)
            {
                _slowTimer -= dt;
                if (_slowTimer <= 0f)
                {
                    _slowTimer = 0f;
                    _slowPct = 0f;
                }
            }

            if (_flashTimer > 0f)
            {
                _flashTimer = Mathf.Max(0f, _flashTimer - dt);
            }

            if (_hitPunchTimer > 0f)
            {
                _hitPunchTimer = Mathf.Max(0f, _hitPunchTimer - dt);
                if (_visualRoot != null)
                {
                    float punchT = _hitPunchTimer / HitPunchDuration;
                    _visualRoot.localScale = _baseVisualScale * Mathf.Lerp(1f, HitPunchScale, punchT);
                }
            }

            UpdateVisualTint();

            if (_attackTimer > 0f)
            {
                _attackTimer -= dt;
            }

            if (_attackSwingTimer > 0f)
            {
                _attackSwingTimer = Mathf.Max(0f, _attackSwingTimer - dt);
            }

            Vector3 pos = transform.position;
            bool moving = false;

            if (_telegraphTimer > 0f)
            {
                _telegraphTimer -= dt;
                float lockedYaw = Mathf.Atan2(_telegraphAimDir.x, _telegraphAimDir.z) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, lockedYaw, 0f);

                if (_telegraphTimer <= 0f)
                {
                    _telegraphTimer = 0f;
                    _telegraphDuration = 0f;
                    HideTelegraph();
                    CompleteTelegraphAttack();
                }
                else
                {
                    UpdateTelegraphVisuals(pos);
                }
            }
            else
            {
                Vector3 targetPos;
                bool targetingHero;
                ResolveTarget(out targetPos, out targetingHero);

                Vector3 toTarget = new Vector3(targetPos.x - pos.x, 0f, targetPos.z - pos.z);
                float dist = toTarget.magnitude;
                float effectiveRange = targetingHero ? _attackRange : (_attackRange + 2.6f);

                if (dist > 0.01f)
                {
                    Vector3 fwd = toTarget / dist;
                    float desiredYaw = Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg;
                    float yaw = Mathf.LerpAngle(transform.eulerAngles.y, desiredYaw, 1f - Mathf.Exp(-12f * dt));
                    transform.rotation = Quaternion.Euler(0f, yaw, 0f);

                    if (dist > effectiveRange)
                    {
                        float speed = _moveSpeed * (1f - _slowPct);
                        pos += fwd * (speed * dt);
                        moving = true;
                    }
                    else if (_attackTimer <= 0f)
                    {
                        StartTelegraph(fwd, dist, targetingHero);
                    }
                }
            }

            if (_knockbackVel.sqrMagnitude > 0.01f)
            {
                pos += _knockbackVel * dt;
                _knockbackVel *= Mathf.Exp(-9.5f * dt);
                if (_knockbackVel.sqrMagnitude < 0.04f)
                {
                    _knockbackVel = Vector3.zero;
                }
            }

            pos = ApplySoftSeparation(pos, dt);
            pos = PushOutOfAliveTowers(pos);
            pos = ClampToCorridor(pos);
            transform.position = pos;

            AnimateBody(dt, moving);
        }

        private void ResolveTarget(out Vector3 targetPos, out bool targetingHero)
        {
            targetPos = new Vector3(MapCatalog.Era1Anchor.X, 0f, MapCatalog.Era1Anchor.Z);
            targetingHero = false;

            if (_manager == null)
            {
                return;
            }

            if (_manager.Anchor != null && !_manager.Anchor.IsDead)
            {
                targetPos = _manager.Anchor.transform.position;
            }

            HeroCombatController hero = _manager.Hero;
            if (hero != null && !hero.IsDead)
            {
                Vector3 hp = hero.transform.position;
                Vector3 p = transform.position;
                float dx = hp.x - p.x;
                float dz = hp.z - p.z;
                if ((dx * dx + dz * dz) <= HeroAggroRadiusSq)
                {
                    targetPos = hp;
                    targetingHero = true;
                }
            }
        }

        private void StartTelegraph(Vector3 aimDir, float distToTarget, bool targetingHero)
        {
            _telegraphAimDir = aimDir.sqrMagnitude > 0.0001f ? aimDir.normalized : transform.forward;
            _telegraphTargetingHero = targetingHero;
            _telegraphDuration = Kind == PrimitiveEnemyKind.Slinger ? SlingerWindupDuration : ClubmanWindupDuration;
            _telegraphTimer = _telegraphDuration;
            _telegraphLineLength = Mathf.Clamp(distToTarget + 0.8f, 3.0f, SlingStoneMaxDist);

            EnsureTelegraphVisuals();
            UpdateTelegraphVisuals(transform.position);
        }

        private void CompleteTelegraphAttack()
        {
            if (Kind == PrimitiveEnemyKind.Slinger)
            {
                PerformAttack(_telegraphAimDir, _telegraphTargetingHero);
                return;
            }

            _attackTimer = _attackCooldown;
            _attackSwingTimer = 0.28f;

            if (_manager == null)
            {
                return;
            }

            // Esquiva tatica: Clubman so acerta se o alvo ainda estiver no alcance com margem de 0.55 m.
            Vector3 myPos = transform.position;
            if (_telegraphTargetingHero)
            {
                if (_manager.Hero != null && !_manager.Hero.IsDead)
                {
                    Vector3 hp = _manager.Hero.transform.position;
                    float dx = hp.x - myPos.x;
                    float dz = hp.z - myPos.z;
                    float maxHitRange = ClubmanRange + ClubmanDodgeMargin;
                    if ((dx * dx + dz * dz) <= maxHitRange * maxHitRange)
                    {
                        _manager.Hero.ApplyDamage(_attackDamage, "clubman");
                    }
                }
            }
            else
            {
                if (_manager.Anchor != null && !_manager.Anchor.IsDead)
                {
                    Vector3 ap = _manager.Anchor.transform.position;
                    float dx = ap.x - myPos.x;
                    float dz = ap.z - myPos.z;
                    float maxHitRange = ClubmanRange + 2.6f + ClubmanDodgeMargin;
                    if ((dx * dx + dz * dz) <= maxHitRange * maxHitRange)
                    {
                        _manager.Anchor.ApplyDamage(_attackDamage, "clubman");
                    }
                }
            }
        }

        private void UpdateTelegraphVisuals(Vector3 worldPos)
        {
            float progress = TelegraphProgress01;
            float flashMult = (GameApp.HasInstance && GameApp.Instance.Settings != null && GameApp.Instance.Settings.ReducedFlash)
                ? 0.5f
                : 1.0f;
            Color tint = Color.Lerp(TelegraphAmberColor, TelegraphOrangeColor, progress);

            if (Kind == PrimitiveEnemyKind.Slinger)
            {
                if (_telegraphLineGo == null || _telegraphLineRenderer == null)
                {
                    return;
                }

                if (!_telegraphLineGo.activeSelf)
                {
                    _telegraphLineGo.SetActive(true);
                }

                _telegraphLineGo.transform.position = new Vector3(worldPos.x, 0.09f, worldPos.z);
                _telegraphLineGo.transform.rotation = Quaternion.LookRotation(_telegraphAimDir, Vector3.up);
                float width = Mathf.Lerp(0.18f, 0.28f, progress);
                _telegraphLineGo.transform.localScale = new Vector3(width, 1f, _telegraphLineLength);

                Color lineCol = tint;
                lineCol.a = Mathf.Lerp(0.38f, 0.85f, progress) * flashMult;
                SetRendererColor(_telegraphLineRenderer, lineCol);
                return;
            }

            if (_telegraphRingGo != null && _telegraphRingRenderer != null)
            {
                if (!_telegraphRingGo.activeSelf)
                {
                    _telegraphRingGo.SetActive(true);
                }

                _telegraphRingGo.transform.position = new Vector3(worldPos.x, 0.08f, worldPos.z);
                _telegraphRingGo.transform.rotation = Quaternion.identity;
                _telegraphRingGo.transform.localScale = new Vector3(ClubmanRange, 1f, ClubmanRange);

                Color ringCol = tint;
                ringCol.a = Mathf.Lerp(0.45f, 0.85f, progress) * flashMult;
                SetRendererColor(_telegraphRingRenderer, ringCol);
            }

            if (_telegraphFillGo != null && _telegraphFillRenderer != null)
            {
                if (!_telegraphFillGo.activeSelf)
                {
                    _telegraphFillGo.SetActive(true);
                }

                float fillRadius = ClubmanRange * Mathf.Lerp(0.35f, 1.0f, progress);
                _telegraphFillGo.transform.position = new Vector3(worldPos.x, 0.085f, worldPos.z);
                _telegraphFillGo.transform.rotation = Quaternion.identity;
                _telegraphFillGo.transform.localScale = new Vector3(fillRadius, 1f, fillRadius);

                Color fillCol = tint;
                fillCol.a = Mathf.Lerp(0.18f, 0.44f, progress) * flashMult;
                SetRendererColor(_telegraphFillRenderer, fillCol);
            }
        }

        private void HideTelegraph()
        {
            if (_telegraphRingGo != null)
            {
                _telegraphRingGo.SetActive(false);
            }

            if (_telegraphFillGo != null)
            {
                _telegraphFillGo.SetActive(false);
            }

            if (_telegraphLineGo != null)
            {
                _telegraphLineGo.SetActive(false);
            }
        }

        private void SetRendererColor(Renderer r, Color color)
        {
            if (r == null)
            {
                return;
            }

            _mpb.Clear();
            _mpb.SetColor(BaseColorId, color);
            _mpb.SetColor(ColorId, color);
            r.SetPropertyBlock(_mpb);
        }

        private void PerformAttack(Vector3 dir, bool targetingHero)
        {
            _attackTimer = _attackCooldown;
            _attackSwingTimer = 0.28f;

            if (_manager == null)
            {
                return;
            }

            if (Kind == PrimitiveEnemyKind.Slinger)
            {
                Vector3 origin = transform.position + Vector3.up * 1.15f + dir * 0.45f;
                _manager.SpawnSlingStone(origin, dir, SlingStoneSpeed, _attackDamage, SlingStoneMaxDist);
                return;
            }

            if (targetingHero)
            {
                if (_manager.Hero != null && !_manager.Hero.IsDead)
                {
                    _manager.Hero.ApplyDamage(_attackDamage, "clubman");
                }
            }
            else
            {
                if (_manager.Anchor != null && !_manager.Anchor.IsDead)
                {
                    _manager.Anchor.ApplyDamage(_attackDamage, "clubman");
                }
            }
        }

        private Vector3 ApplySoftSeparation(Vector3 pos, float dt)
        {
            if (_manager == null || _manager.ActiveEnemies == null)
            {
                return pos;
            }

            IReadOnlyList<PrimitiveEnemyController> list = _manager.ActiveEnemies;
            const float minSep = 1.15f;
            const float minSepSq = minSep * minSep;
            Vector3 push = Vector3.zero;
            int count = list.Count;

            for (int i = 0; i < count; i++)
            {
                PrimitiveEnemyController other = list[i];
                if (other == null || other == this || !other.IsAlive)
                {
                    continue;
                }

                Vector3 op = other.transform.position;
                float dx = pos.x - op.x;
                float dz = pos.z - op.z;
                float dSq = dx * dx + dz * dz;
                if (dSq > 0.0001f && dSq < minSepSq)
                {
                    float d = Mathf.Sqrt(dSq);
                    float w = (minSep - d) / minSep;
                    push.x += (dx / d) * w;
                    push.z += (dz / d) * w;
                }
            }

            pos += push * (2.6f * dt);
            return pos;
        }

        private Vector3 PushOutOfAliveTowers(Vector3 pos)
        {
            if (_manager == null || _manager.Towers == null)
            {
                return pos;
            }

            const float clearance = 3.25f;
            const float clearanceSq = clearance * clearance;
            GeneratorTowerBehaviour[] towers = _manager.Towers;
            for (int i = 0; i < towers.Length; i++)
            {
                GeneratorTowerBehaviour t = towers[i];
                if (t == null || t.IsDestroyed)
                {
                    continue;
                }

                Vector3 tp = t.transform.position;
                float dx = pos.x - tp.x;
                float dz = pos.z - tp.z;
                float dSq = dx * dx + dz * dz;
                if (dSq < clearanceSq)
                {
                    float d = Mathf.Sqrt(Mathf.Max(0.0001f, dSq));
                    float push = clearance - d;
                    if (d < 0.01f)
                    {
                        pos.x += clearance;
                    }
                    else
                    {
                        pos.x += (dx / d) * push;
                        pos.z += (dz / d) * push;
                    }
                }
            }

            return pos;
        }

        private static Vector3 ClampToCorridor(Vector3 pos)
        {
            float halfW = (pos.z >= MapCatalog.ChokepointStartZ && pos.z <= MapCatalog.ChokepointEndZ)
                ? CorridorHalfWidthChoke
                : CorridorHalfWidthNormal;

            pos.x = Mathf.Clamp(pos.x, -halfW, halfW);
            pos.z = Mathf.Clamp(pos.z, MinZ, MaxZ);
            pos.y = 0f;
            return pos;
        }

        private void AnimateBody(float dt, bool moving)
        {
            if (_visualRoot == null)
            {
                return;
            }

            if (moving)
            {
                _walkPhase += dt * (Kind == PrimitiveEnemyKind.Slinger ? 9.5f : 10.5f);
            }

            float swing = moving ? Mathf.Sin(_walkPhase) : 0f;
            float bob = moving ? Mathf.Abs(Mathf.Sin(_walkPhase)) * 0.06f : Mathf.Sin(Time.time * 2.5f) * 0.02f;
            _visualRoot.localPosition = new Vector3(_baseVisualLocalPos.x, _baseVisualLocalPos.y + bob, _baseVisualLocalPos.z);

            if (_legL != null) _legL.localRotation = Quaternion.Euler(swing * 26f, 0f, 0f);
            if (_legR != null) _legR.localRotation = Quaternion.Euler(-swing * 26f, 0f, 0f);

            if (_telegraphTimer > 0f)
            {
                float p = TelegraphProgress01;
                if (_legL != null) _legL.localRotation = Quaternion.identity;
                if (_legR != null) _legR.localRotation = Quaternion.identity;

                if (Kind == PrimitiveEnemyKind.Clubman)
                {
                    float raiseR = Mathf.Lerp(0f, -95f, Mathf.Clamp01(p * 1.6f));
                    if (_armL != null) _armL.localRotation = Quaternion.Euler(raiseR * 0.25f, 0f, 22f);
                    if (_armR != null) _armR.localRotation = Quaternion.Euler(raiseR, 0f, -12f);
                }
                else
                {
                    float raise = Mathf.Lerp(0f, -72f, Mathf.Clamp01(p * 1.5f));
                    if (_armL != null) _armL.localRotation = Quaternion.Euler(raise, 0f, 18f);
                    if (_armR != null) _armR.localRotation = Quaternion.Euler(raise, 0f, -18f);
                }

                return;
            }

            float attackPitch = 0f;
            if (_attackSwingTimer > 0f)
            {
                float norm = 1f - (_attackSwingTimer / 0.28f);
                attackPitch = Mathf.Sin(norm * Mathf.PI) * (Kind == PrimitiveEnemyKind.Clubman ? 72f : 42f);
            }

            if (_armL != null) _armL.localRotation = Quaternion.Euler(-swing * 20f, 0f, 16f);
            if (_armR != null) _armR.localRotation = Quaternion.Euler(swing * 18f - attackPitch, 0f, -16f);
        }

        private void UpdateVisualTint()
        {
            bool flashing = _flashTimer > 0f;
            bool slowed = _slowTimer > 0f;
            bool hasTint = flashing || slowed;

            if (!hasTint)
            {
                if (_lastHadTint)
                {
                    ClearBodyMpb();
                    _lastHadTint = false;
                }
                return;
            }

            _lastHadTint = true;
            if (_bodyRenderers == null)
            {
                return;
            }

            for (int i = 0; i < _bodyRenderers.Length; i++)
            {
                Renderer r = _bodyRenderers[i];
                if (r == null || r.sharedMaterial == null)
                {
                    continue;
                }

                Color baseCol = Color.white;
                if (r.sharedMaterial.HasProperty(BaseColorId))
                {
                    baseCol = r.sharedMaterial.GetColor(BaseColorId);
                }
                else if (r.sharedMaterial.HasProperty(ColorId))
                {
                    baseCol = r.sharedMaterial.GetColor(ColorId);
                }

                Color blended = flashing
                    ? Color.Lerp(baseCol, HitFlashColor, 0.55f)
                    : Color.Lerp(baseCol, SlowTintColor, 0.38f);
                Color em = flashing ? HitFlashColor * 0.28f : SlowTintColor * 0.22f;

                _mpb.Clear();
                if (r.sharedMaterial.HasProperty(BaseColorId))
                {
                    _mpb.SetColor(BaseColorId, blended);
                }
                if (r.sharedMaterial.HasProperty(ColorId))
                {
                    _mpb.SetColor(ColorId, blended);
                }
                if (r.sharedMaterial.HasProperty(EmissionColorId))
                {
                    _mpb.SetColor(EmissionColorId, em);
                }
                r.SetPropertyBlock(_mpb);
            }
        }

        private void ClearBodyMpb()
        {
            if (_bodyRenderers == null)
            {
                return;
            }

            for (int i = 0; i < _bodyRenderers.Length; i++)
            {
                Renderer r = _bodyRenderers[i];
                if (r != null)
                {
                    r.SetPropertyBlock(null);
                }
            }
        }
    }
}
