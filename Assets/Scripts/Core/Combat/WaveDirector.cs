using System;
using System.Collections.Generic;

namespace ChronoCoalition.Core.Combat
{
    public enum PrimitiveEnemyKind
    {
        Clubman = 0,
        Slinger = 1
    }

    public readonly struct WaveSpawnRequest
    {
        public readonly int TowerIndex;
        public readonly string TowerId;
        public readonly int WaveIndex;
        public readonly PrimitiveEnemyKind[] Enemies;

        public WaveSpawnRequest(int towerIndex, string towerId, int waveIndex, PrimitiveEnemyKind[] enemies)
        {
            TowerIndex = towerIndex;
            TowerId = towerId;
            WaveIndex = waveIndex;
            Enemies = enemies;
        }
    }

    public sealed class WaveDirector
    {
        private const float TimerEpsilon = 0.0001f;

        private readonly struct TowerWaveSpec
        {
            public readonly string TowerId;
            public readonly float IntervalSeconds;
            public readonly PrimitiveEnemyKind[] Template;

            public TowerWaveSpec(string towerId, float intervalSeconds, PrimitiveEnemyKind[] template)
            {
                TowerId = towerId;
                IntervalSeconds = intervalSeconds;
                Template = template;
            }
        }

        private static readonly TowerWaveSpec[] Specs =
        {
            new TowerWaveSpec(
                MapCatalog.Era1Towers[0].Id,
                6.5f,
                new[] { PrimitiveEnemyKind.Clubman, PrimitiveEnemyKind.Clubman, PrimitiveEnemyKind.Slinger }),
            new TowerWaveSpec(
                MapCatalog.Era1Towers[1].Id,
                5.8f,
                new[]
                {
                    PrimitiveEnemyKind.Clubman,
                    PrimitiveEnemyKind.Clubman,
                    PrimitiveEnemyKind.Slinger,
                    PrimitiveEnemyKind.Slinger
                }),
            new TowerWaveSpec(
                MapCatalog.Era1Towers[2].Id,
                5.2f,
                new[]
                {
                    PrimitiveEnemyKind.Clubman,
                    PrimitiveEnemyKind.Clubman,
                    PrimitiveEnemyKind.Clubman,
                    PrimitiveEnemyKind.Slinger,
                    PrimitiveEnemyKind.Slinger
                })
        };

        private readonly int _maxAliveEnemies;
        private readonly float _initialDelaySeconds;
        private readonly bool[] _towerActive = new bool[3];
        private readonly float[] _towerTimers = new float[3];
        private readonly int[] _towerWaveIndices = new int[3];

        public int TotalWavesSpawned { get; private set; }
        public int ActiveFrontTowerIndex { get; private set; }

        public int ActiveTowerCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _towerActive.Length; i++)
                {
                    if (_towerActive[i])
                    {
                        count += 1;
                    }
                }

                return count;
            }
        }

        public WaveDirector(int maxAliveEnemies = 18, float initialDelaySeconds = 1.4f)
        {
            _maxAliveEnemies = maxAliveEnemies < 1 ? 1 : maxAliveEnemies;
            if (float.IsNaN(initialDelaySeconds) || float.IsInfinity(initialDelaySeconds) || initialDelaySeconds < 0f)
            {
                _initialDelaySeconds = 1.4f;
            }
            else
            {
                _initialDelaySeconds = initialDelaySeconds;
            }

            Reset();
        }

        public void NotifyTowerDestroyed(int towerIndex)
        {
            if (towerIndex < 0 || towerIndex >= _towerActive.Length)
            {
                return;
            }

            _towerActive[towerIndex] = false;
            _towerTimers[towerIndex] = 0f;
        }

        public void SetActiveFrontTower(int towerIndex)
        {
            if (towerIndex < 0 || towerIndex >= _towerActive.Length)
            {
                return;
            }

            ActiveFrontTowerIndex = towerIndex;
        }

        public int Tick(float dt, int currentAliveEnemies, List<WaveSpawnRequest> outRequests)
        {
            if (outRequests == null || float.IsNaN(dt) || float.IsInfinity(dt) || dt <= 0f)
            {
                return 0;
            }

            int idx = ActiveFrontTowerIndex;
            if (idx < 0 || idx >= _towerActive.Length || !_towerActive[idx])
            {
                return 0;
            }

            float nextTimer = _towerTimers[idx] - dt;
            _towerTimers[idx] = nextTimer > 0f ? nextTimer : 0f;
            if (_towerTimers[idx] > TimerEpsilon)
            {
                return 0;
            }

            int safeAlive = currentAliveEnemies < 0 ? 0 : currentAliveEnemies;
            int capacity = _maxAliveEnemies - safeAlive;
            if (capacity <= 0)
            {
                return 0;
            }

            TowerWaveSpec spec = Specs[idx];
            int spawnCount = Math.Min(spec.Template.Length, capacity);
            PrimitiveEnemyKind[] enemies = new PrimitiveEnemyKind[spawnCount];
            Array.Copy(spec.Template, 0, enemies, 0, spawnCount);

            _towerWaveIndices[idx] += 1;
            TotalWavesSpawned += 1;
            _towerTimers[idx] = spec.IntervalSeconds;

            outRequests.Add(new WaveSpawnRequest(idx, spec.TowerId, _towerWaveIndices[idx], enemies));
            return 1;
        }

        public bool ForceSpawnNow(int towerIndex, int currentAliveEnemies, out WaveSpawnRequest request)
        {
            if (towerIndex < 0 || towerIndex >= _towerActive.Length)
            {
                request = default;
                return false;
            }

            int safeAlive = currentAliveEnemies < 0 ? 0 : currentAliveEnemies;
            int capacity = _maxAliveEnemies - safeAlive;
            if (capacity <= 0)
            {
                request = default;
                return false;
            }

            TowerWaveSpec spec = Specs[towerIndex];
            int spawnCount = Math.Min(spec.Template.Length, capacity);
            PrimitiveEnemyKind[] enemies = new PrimitiveEnemyKind[spawnCount];
            Array.Copy(spec.Template, 0, enemies, 0, spawnCount);

            _towerWaveIndices[towerIndex] += 1;
            TotalWavesSpawned += 1;
            request = new WaveSpawnRequest(towerIndex, spec.TowerId, _towerWaveIndices[towerIndex], enemies);
            return true;
        }

        public bool IsTowerActive(int towerIndex)
        {
            if (towerIndex < 0 || towerIndex >= _towerActive.Length)
            {
                return false;
            }

            return _towerActive[towerIndex];
        }

        public void ApplyPostDraftGrace(float graceSeconds)
        {
            if (float.IsNaN(graceSeconds) || float.IsInfinity(graceSeconds) || graceSeconds <= 0f)
            {
                return;
            }

            int idx = ActiveFrontTowerIndex;
            if (idx < 0 || idx >= _towerActive.Length || !_towerActive[idx])
            {
                return;
            }

            if (_towerTimers[idx] < graceSeconds)
            {
                _towerTimers[idx] = graceSeconds;
            }
        }

        public float GetActiveTowerTimerForTest()
        {
            int idx = ActiveFrontTowerIndex;
            if (idx < 0 || idx >= _towerTimers.Length)
            {
                return 0f;
            }

            return _towerTimers[idx];
        }

        public void Reset()
        {
            for (int i = 0; i < _towerActive.Length; i++)
            {
                _towerActive[i] = true;
                _towerTimers[i] = _initialDelaySeconds;
                _towerWaveIndices[i] = 0;
            }

            TotalWavesSpawned = 0;
            ActiveFrontTowerIndex = 0;
        }
    }
}
