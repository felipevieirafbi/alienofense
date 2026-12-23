using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChronoCoalition.Runtime.Combat
{
    public class CombatProjectile : MonoBehaviour
    {
        private const float EnemyHitRadius = 0.85f;
        private const float TowerHitRadius = 3.35f;
        private const float HeroHitRadius = 0.95f;
        private const float AnchorHitRadius = 3.85f;
        private const float EnemyHitRadiusSq = EnemyHitRadius * EnemyHitRadius;
        private const float TowerHitRadiusSq = TowerHitRadius * TowerHitRadius;
        private const float HeroHitRadiusSq = HeroHitRadius * HeroHitRadius;
        private const float AnchorHitRadiusSq = AnchorHitRadius * AnchorHitRadius;
        private const float SlowDurationSeconds = 1.6f;
        private static readonly Color PsychicPulseSparkColor = new Color(0x38 / 255f, 0xB6 / 255f, 1f, 1f);

        private bool _isActive;
        private Vector3 _dir;
        private float _speed;
        private float _damage;
        private float _maxDist;
        private float _distanceTraveled;
        private bool _isFromPlayer;
        private float _knockback;
        private float _slowPct;
        private float _towerDamageMult;
        private string _sourceType;
        private Action<CombatProjectile> _returnToPool;
        private Era1RunManager _manager;

        public bool IsActive => _isActive;

        public void Launch(
            Vector3 origin,
            Vector3 dir,
            float speed,
            float damage,
            float maxDist,
            bool isFromPlayer,
            float knockback,
            float slowPct,
            float towerDamageMult,
            string sourceType,
            Action<CombatProjectile> returnToPool)
        {
            Vector3 flatDir = new Vector3(dir.x, 0f, dir.z);
            if (flatDir.sqrMagnitude < 0.0001f)
            {
                flatDir = Vector3.forward;
            }
            else
            {
                flatDir.Normalize();
            }

            _dir = flatDir;
            _speed = Mathf.Max(0.5f, speed);
            _damage = Mathf.Max(0f, damage);
            _maxDist = Mathf.Max(0.5f, maxDist);
            _distanceTraveled = 0f;
            _isFromPlayer = isFromPlayer;
            _knockback = Mathf.Max(0f, knockback);
            _slowPct = Mathf.Clamp(slowPct, 0f, 0.65f);
            _towerDamageMult = Mathf.Max(0.1f, towerDamageMult);
            _sourceType = string.IsNullOrEmpty(sourceType) ? (isFromPlayer ? "psychic_pulse" : "slinger") : sourceType;
            _returnToPool = returnToPool;
            _manager = Era1RunManager.Instance;

            transform.position = origin;
            transform.rotation = Quaternion.LookRotation(_dir, Vector3.up);
            _isActive = true;
            gameObject.SetActive(true);
        }

        public void ForceDespawn()
        {
            if (!_isActive)
            {
                gameObject.SetActive(false);
                return;
            }

            ReturnInternal();
        }

        private void Update()
        {
            if (!_isActive)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            float step = _speed * dt;
            Vector3 pos = transform.position + _dir * step;
            transform.position = pos;
            _distanceTraveled += step;

            if (_manager == null)
            {
                _manager = Era1RunManager.Instance;
            }

            if (_manager != null)
            {
                if (_isFromPlayer)
                {
                    if (CheckHitEnemies(pos) || CheckHitTowers(pos))
                    {
                        ReturnInternal();
                        return;
                    }
                }
                else
                {
                    if (CheckHitHero(pos) || CheckHitAnchor(pos))
                    {
                        ReturnInternal();
                        return;
                    }
                }
            }

            if (_distanceTraveled >= _maxDist)
            {
                ReturnInternal();
            }
        }

        private bool CheckHitEnemies(Vector3 pos)
        {
            IReadOnlyList<PrimitiveEnemyController> enemies = _manager.ActiveEnemies;
            if (enemies == null)
            {
                return false;
            }

            int count = enemies.Count;
            for (int i = 0; i < count; i++)
            {
                PrimitiveEnemyController enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive)
                {
                    continue;
                }

                Vector3 ep = enemy.transform.position;
                float dx = pos.x - ep.x;
                float dz = pos.z - ep.z;
                float distSq = dx * dx + dz * dz;
                if (distSq <= EnemyHitRadiusSq)
                {
                    enemy.ApplyDamage(_damage, _dir * _knockback, _slowPct, SlowDurationSeconds);
                    CombatVfxPool.Instance?.SpawnHitSpark(pos, PsychicPulseSparkColor, 0.7f);
                    return true;
                }
            }

            return false;
        }

        private bool CheckHitTowers(Vector3 pos)
        {
            GeneratorTowerBehaviour[] towers = _manager.Towers;
            if (towers == null)
            {
                return false;
            }

            for (int i = 0; i < towers.Length; i++)
            {
                GeneratorTowerBehaviour tower = towers[i];
                if (tower == null || tower.IsDestroyed)
                {
                    continue;
                }

                Vector3 tp = tower.transform.position;
                float dx = pos.x - tp.x;
                float dz = pos.z - tp.z;
                float distSq = dx * dx + dz * dz;
                if (distSq <= TowerHitRadiusSq)
                {
                    tower.ApplyDamage(_damage * _towerDamageMult);
                    CombatVfxPool.Instance?.SpawnHitSpark(pos, PsychicPulseSparkColor, 0.75f);
                    return true;
                }
            }

            return false;
        }

        private bool CheckHitHero(Vector3 pos)
        {
            HeroCombatController hero = _manager.Hero;
            if (hero == null || hero.IsDead)
            {
                return false;
            }

            Vector3 hp = hero.transform.position;
            float dx = pos.x - hp.x;
            float dz = pos.z - hp.z;
            if ((dx * dx + dz * dz) <= HeroHitRadiusSq)
            {
                hero.ApplyDamage(_damage, _sourceType);
                return true;
            }

            return false;
        }

        private bool CheckHitAnchor(Vector3 pos)
        {
            TemporalAnchorHealth anchor = _manager.Anchor;
            if (anchor == null || anchor.IsDead)
            {
                return false;
            }

            Vector3 ap = anchor.transform.position;
            float dx = pos.x - ap.x;
            float dz = pos.z - ap.z;
            if ((dx * dx + dz * dz) <= AnchorHitRadiusSq)
            {
                anchor.ApplyDamage(_damage, _sourceType);
                return true;
            }

            return false;
        }

        private void ReturnInternal()
        {
            _isActive = false;
            gameObject.SetActive(false);
            Action<CombatProjectile> cb = _returnToPool;
            _returnToPool = null;
            if (cb != null)
            {
                cb(this);
            }
        }
    }
}
