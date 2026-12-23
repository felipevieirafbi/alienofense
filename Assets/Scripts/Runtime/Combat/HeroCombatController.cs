using System.Collections.Generic;
using ChronoCoalition.Core;
using ChronoCoalition.Core.Combat;
using UnityEngine;

namespace ChronoCoalition.Runtime.Combat
{
    public class HeroCombatController : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private static readonly Color HitFlashColor = new Color(1f, 0.56f, 0.36f, 1f);
        private static readonly Color RepulseCyanColor = new Color(0.22f, 0.72f, 1f, 0.85f);

        private const float BaseMaxHp = 150f;
        private const float BaseAutoDamage = 22f;
        private const float BaseFireRate = 1.75f;
        private const float BaseProjectileSpeed = 22f;
        private const float BaseKnockback = 1.8f;
        private const float EnemyPriorityRange = 7.5f;
        private const float MultishotSpreadDeg = 8f;
        private const float TowerSurfaceOffset = 2.5f;

        private const float BaseRepulseCooldown = 5.5f;
        private const float RepulseRadius = 6.5f;
        private const float RepulseBaseDamage = 35f;
        private const float RepulseBaseKnockback = 5.2f;
        private const float RepulseAnimDuration = 0.38f;
        private const float RepulseSlowPct = 0.25f;
        private const float RepulseSlowDuration = 1.4f;

        private static readonly CombatModifiers DefaultModifiers = new CombatModifiers();

        private HealthModel _health;
        private GreyTestController _greyController;
        private Renderer[] _flashRenderers;
        private MaterialPropertyBlock _mpb;

        private GameObject _repulseRingGo;
        private Renderer _repulseRingRenderer;
        private Mesh _repulseRingMesh;
        private float _repulseAnimTimer;

        private float _fireTimer;
        private float _repulseCooldownRemaining;
        private float _flashTimer;
        private float _aimHoldTimer;
        private bool _initialized;

        public HealthModel Health
        {
            get
            {
                EnsureInitialized();
                return _health;
            }
        }

        public GreyTestController GreyController
        {
            get
            {
                EnsureInitialized();
                return _greyController;
            }
        }

        public float CurrentHp => Health.CurrentHp;
        public float MaxHp => Health.MaxHp;
        public float HpPercent => Health.HpPercent;
        public bool IsDead => Health.IsDead;

        public float RepulseCooldownRemaining => _repulseCooldownRemaining;
        public float RepulseCooldownTotal => Mathf.Max(0.35f, BaseRepulseCooldown * GetModifiers().RepulseCooldownMultiplier);
        public float RepulseReady01 => _repulseCooldownRemaining <= 0f
            ? 1f
            : 1f - Mathf.Clamp01(_repulseCooldownRemaining / Mathf.Max(0.1f, RepulseCooldownTotal));

        public float AutoAttackRange
        {
            get
            {
                float elevBonus = transform.position.y >= 1.1f ? MapCatalog.ElevatedFlankRangeBonus : 0f;
                return MapCatalog.GreyAutoAttackRange + elevBonus + GetModifiers().RangeBonusMeters;
            }
        }

        public Transform ActiveTargetTransform { get; private set; }
        public float LastShotTime { get; private set; } = -10f;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void OnDestroy()
        {
            if (_repulseRingMesh != null)
            {
                Destroy(_repulseRingMesh);
                _repulseRingMesh = null;
            }
        }

        private void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _health = new HealthModel(BaseMaxHp);
            _greyController = GetComponent<GreyTestController>();
            _mpb = new MaterialPropertyBlock();

            CacheFlashRenderers();
            BuildReusableRepulseRing();
            if (Application.isPlaying)
            {
                CombatVfxPool.EnsureInScene();
            }
        }

        private void CacheFlashRenderers()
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

                string n = r.name;
                if (n == "HoverRing" || n == "GroundContactShadow" || n == "RepulseWaveRing")
                {
                    continue;
                }

                list.Add(r);
            }

            _flashRenderers = list.ToArray();
        }

        private void BuildReusableRepulseRing()
        {
            Material sharedRingMat = null;
            Transform hoverRing = transform.Find("HoverRing");
            if (hoverRing != null)
            {
                Renderer hr = hoverRing.GetComponent<Renderer>();
                if (hr != null)
                {
                    sharedRingMat = hr.sharedMaterial;
                }
            }

            if (sharedRingMat == null)
            {
                Shader s = Shader.Find("Universal Render Pipeline/Unlit");
                if (s == null)
                {
                    return;
                }
            }

            _repulseRingMesh = CreateFlatRingMesh(0.72f, 1.0f, 36);
            _repulseRingGo = new GameObject("RepulseWaveRing");
            _repulseRingGo.transform.SetParent(transform, false);
            _repulseRingGo.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            _repulseRingGo.transform.localRotation = Quaternion.identity;
            _repulseRingGo.transform.localScale = Vector3.one;

            MeshFilter mf = _repulseRingGo.AddComponent<MeshFilter>();
            mf.sharedMesh = _repulseRingMesh;

            _repulseRingRenderer = _repulseRingGo.AddComponent<MeshRenderer>();
            if (sharedRingMat != null)
            {
                _repulseRingRenderer.sharedMaterial = sharedRingMat;
            }

            _repulseRingRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _repulseRingRenderer.receiveShadows = false;
            _repulseRingGo.SetActive(false);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            UpdateRepulseRingAnim(dt);

            if (_flashTimer > 0f)
            {
                _flashTimer -= dt;
                if (_flashTimer <= 0f)
                {
                    _flashTimer = 0f;
                    ClearFlash();
                }
            }

            Era1RunManager run = Era1RunManager.Instance;
            if (run != null && (run.IsDraftOpen || run.IsRunEnded))
            {
                return;
            }

            if (IsDead)
            {
                ActiveTargetTransform = null;
                if (_greyController != null)
                {
                    _greyController.SetAimOverrideYaw(null);
                }
                return;
            }

            if (_repulseCooldownRemaining > 0f)
            {
                _repulseCooldownRemaining = Mathf.Max(0f, _repulseCooldownRemaining - dt);
            }

            if (_greyController != null && _greyController.InputSource != null && _greyController.InputSource.SkillQPressed)
            {
                TryCastRepulseWave();
            }

            if (_fireTimer > 0f)
            {
                _fireTimer -= dt;
            }

            Transform target = AcquireBestTarget(run);
            ActiveTargetTransform = target;

            if (target != null)
            {
                Vector3 toTarget = target.position - transform.position;
                toTarget.y = 0f;
                if (toTarget.sqrMagnitude > 0.0001f)
                {
                    Vector3 aimDir = toTarget.normalized;
                    float aimYaw = Mathf.Atan2(aimDir.x, aimDir.z) * Mathf.Rad2Deg;
                    _aimHoldTimer = 0.45f;
                    if (_greyController != null)
                    {
                        _greyController.SetAimOverrideYaw(aimYaw);
                    }

                    if (_fireTimer <= 0f && run != null)
                    {
                        FirePsychicPulseVolley(run, aimDir);
                    }
                }
            }
            else if (_aimHoldTimer > 0f)
            {
                _aimHoldTimer -= dt;
                if (_aimHoldTimer <= 0f && _greyController != null)
                {
                    _greyController.SetAimOverrideYaw(null);
                }
            }
        }

        public bool TryCastRepulseWave()
        {
            EnsureInitialized();
            if (IsDead || _repulseCooldownRemaining > 0f)
            {
                return false;
            }

            Era1RunManager run = Era1RunManager.Instance;
            if (run != null && (run.IsDraftOpen || run.IsRunEnded))
            {
                return false;
            }

            CombatModifiers mods = GetModifiers();
            _repulseCooldownRemaining = RepulseCooldownTotal;
            _repulseAnimTimer = RepulseAnimDuration;
            IsometricCameraRig.ActiveInstance?.AddShake(0.14f, 0.16f);

            if (_repulseRingGo != null)
            {
                _repulseRingGo.SetActive(true);
                _repulseRingGo.transform.localScale = new Vector3(0.6f, 1f, 0.6f);
                ApplyRepulseRingColor(1f);
            }

            if (run != null)
            {
                run.RegisterRepulseCast();

                IReadOnlyList<PrimitiveEnemyController> enemies = run.ActiveEnemies;
                if (enemies != null)
                {
                    float damage = RepulseBaseDamage * mods.DamageMultiplier;
                    float knockback = RepulseBaseKnockback * mods.KnockbackMultiplier;
                    float radiusSq = RepulseRadius * RepulseRadius;
                    Vector3 myPos = transform.position;

                    // Copy count backward or snapshot-safe because ApplyDamage can remove dead enemies from ActiveEnemies!
                    for (int i = enemies.Count - 1; i >= 0; i--)
                    {
                        if (i >= enemies.Count)
                        {
                            continue;
                        }

                        PrimitiveEnemyController enemy = enemies[i];
                        if (enemy == null || !enemy.IsAlive)
                        {
                            continue;
                        }

                        Vector3 delta = enemy.transform.position - myPos;
                        delta.y = 0f;
                        float dSq = delta.sqrMagnitude;
                        if (dSq <= radiusSq)
                        {
                            Vector3 pushDir = dSq > 0.0001f ? delta.normalized : transform.forward;
                            enemy.ApplyDamage(damage, pushDir * knockback, RepulseSlowPct, RepulseSlowDuration);
                        }
                    }
                }
            }

            return true;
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
                GameApp.Instance.TrackPlayerDamaged(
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
            IsometricCameraRig.ActiveInstance?.AddShake(0.06f, 0.08f);
            CombatVfxPool.Instance?.SpawnHitSpark(transform.position + Vector3.up * 0.9f, new Color(1f, 0.44f, 0.26f, 1f), 0.65f);
            return applied;
        }

        public float Heal(float amount)
        {
            EnsureInitialized();
            return _health.Heal(amount);
        }

        public void ApplyMaxHpIncrease(float delta, bool healByDelta = true)
        {
            EnsureInitialized();
            _health.IncreaseMaxHp(delta, healByDelta);
        }

        public void ResetHero()
        {
            EnsureInitialized();
            _health.Reset(BaseMaxHp);
            _fireTimer = 0f;
            _repulseCooldownRemaining = 0f;
            _repulseAnimTimer = 0f;
            _flashTimer = 0f;
            _aimHoldTimer = 0f;
            ActiveTargetTransform = null;
            LastShotTime = -10f;

            if (_repulseRingGo != null)
            {
                _repulseRingGo.SetActive(false);
            }

            if (_greyController != null)
            {
                _greyController.SetMoveSpeedMultiplier(1f);
                _greyController.SetAimOverrideYaw(null);
            }

            ClearFlash();
        }

        private Transform AcquireBestTarget(Era1RunManager run)
        {
            if (run == null)
            {
                return null;
            }

            Vector3 pos = transform.position;
            float range = AutoAttackRange;

            // Priority 1: nearest alive enemy within 7.5 m
            PrimitiveEnemyController closeEnemy = run.GetNearestEnemyWithin(pos, Mathf.Min(EnemyPriorityRange, range));
            if (closeEnemy != null)
            {
                return closeEnemy.transform;
            }

            // Priority 2: nearest alive enemy within full AutoAttackRange
            PrimitiveEnemyController rangeEnemy = run.GetNearestEnemyWithin(pos, range);
            if (rangeEnemy != null)
            {
                return rangeEnemy.transform;
            }

            // Priority 3: nearest alive generator tower within AutoAttackRange (+ surface offset)
            GeneratorTowerBehaviour tower = run.GetNearestAliveTowerWithin(pos, range + TowerSurfaceOffset);
            if (tower != null)
            {
                return tower.transform;
            }

            return null;
        }

        private void FirePsychicPulseVolley(Era1RunManager run, Vector3 aimDir)
        {
            CombatModifiers mods = GetModifiers();
            float fireRate = Mathf.Max(0.25f, BaseFireRate * mods.FireRateMultiplier);
            _fireTimer = 1f / fireRate;
            LastShotTime = Time.time;

            float damage = BaseAutoDamage * mods.DamageMultiplier;
            float speed = BaseProjectileSpeed * mods.ProjectileSpeedMultiplier;
            float maxDist = AutoAttackRange + TowerSurfaceOffset + 1.5f;
            float knockback = BaseKnockback * mods.KnockbackMultiplier;
            float slowPct = mods.SlowPercent;
            float towerMult = mods.TowerDamageMultiplier;

            int count = 1 + Mathf.Max(0, mods.ExtraProjectiles);
            Vector3 origin = transform.position + Vector3.up * 0.95f + aimDir * 0.55f;

            for (int i = 0; i < count; i++)
            {
                float angleDeg = (count == 1) ? 0f : (i - (count - 1) * 0.5f) * MultishotSpreadDeg;
                Vector3 dir = (angleDeg == 0f)
                    ? aimDir
                    : (Quaternion.Euler(0f, angleDeg, 0f) * aimDir);

                run.SpawnPsychicPulse(origin, dir, speed, damage, maxDist, knockback, slowPct, towerMult);
            }
        }

        private void UpdateRepulseRingAnim(float dt)
        {
            if (_repulseAnimTimer <= 0f || _repulseRingGo == null)
            {
                return;
            }

            _repulseAnimTimer -= dt;
            if (_repulseAnimTimer <= 0f)
            {
                _repulseAnimTimer = 0f;
                _repulseRingGo.SetActive(false);
                return;
            }

            float progress = 1f - (_repulseAnimTimer / RepulseAnimDuration);
            float easeOut = 1f - (1f - progress) * (1f - progress);
            float radius = Mathf.Lerp(0.6f, RepulseRadius, easeOut);
            _repulseRingGo.transform.localScale = new Vector3(radius, 1f, radius);
            ApplyRepulseRingColor(1f - progress);
        }

        private void ApplyRepulseRingColor(float alphaFactor)
        {
            if (_repulseRingRenderer == null || _repulseRingRenderer.sharedMaterial == null)
            {
                return;
            }

            Color c = RepulseCyanColor;
            c.a = Mathf.Clamp01(RepulseCyanColor.a * alphaFactor);
            _mpb.Clear();
            if (_repulseRingRenderer.sharedMaterial.HasProperty(BaseColorId))
            {
                _mpb.SetColor(BaseColorId, c);
            }
            if (_repulseRingRenderer.sharedMaterial.HasProperty(ColorId))
            {
                _mpb.SetColor(ColorId, c);
            }
            _repulseRingRenderer.SetPropertyBlock(_mpb);
        }

        private void TriggerFlash()
        {
            _flashTimer = 0.1f;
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
                    _mpb.SetColor(BaseColorId, HitFlashColor);
                }
                if (r.sharedMaterial.HasProperty(ColorId))
                {
                    _mpb.SetColor(ColorId, HitFlashColor);
                }
                if (r.sharedMaterial.HasProperty(EmissionColorId))
                {
                    _mpb.SetColor(EmissionColorId, HitFlashColor * 0.65f);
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

        private static CombatModifiers GetModifiers()
        {
            Era1RunManager run = Era1RunManager.Instance;
            if (run != null && run.Draft != null && run.Draft.Modifiers != null)
            {
                return run.Draft.Modifiers;
            }

            return DefaultModifiers;
        }

        private static Mesh CreateFlatRingMesh(float innerRadius, float outerRadius, int segments)
        {
            Vector3[] verts = new Vector3[segments * 2];
            Vector2[] uvs = new Vector2[segments * 2];
            int[] tris = new int[segments * 6];

            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)segments;
                float ang = t * Mathf.PI * 2f;
                float ca = Mathf.Cos(ang);
                float sa = Mathf.Sin(ang);

                verts[i * 2] = new Vector3(ca * innerRadius, 0f, sa * innerRadius);
                verts[i * 2 + 1] = new Vector3(ca * outerRadius, 0f, sa * outerRadius);
                uvs[i * 2] = new Vector2(t, 0f);
                uvs[i * 2 + 1] = new Vector2(t, 1f);

                int next = (i + 1) % segments;
                int a = i * 2;
                int b = i * 2 + 1;
                int c = next * 2;
                int d = next * 2 + 1;
                int ti = i * 6;

                tris[ti] = a;
                tris[ti + 1] = c;
                tris[ti + 2] = b;
                tris[ti + 3] = b;
                tris[ti + 4] = c;
                tris[ti + 5] = d;
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_RepulseWaveRing_Runtime";
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
