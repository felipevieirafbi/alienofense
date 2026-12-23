using System;
using System.Collections.Generic;
using ChronoCoalition.Core;
using ChronoCoalition.Core.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoCoalition.Runtime.Combat
{
    public class Era1RunManager : MonoBehaviour
    {
        private const int PoolSizeClubman = 14;
        private const int PoolSizeSlinger = 10;
        private const int PoolSizePsychicPulse = 28;
        private const int PoolSizeSlingStone = 20;

        public static Era1RunManager Instance { get; private set; }

        public GameObject EnemyClubmanPrefab;
        public GameObject EnemySlingerPrefab;
        public GameObject PsychicPulsePrefab;
        public GameObject SlingStonePrefab;

        public HeroCombatController Hero;
        public TemporalAnchorHealth Anchor;
        public GeneratorTowerBehaviour[] Towers = new GeneratorTowerBehaviour[3];
        public GameObject BossUgaRoot;

        public DraftSystem Draft { get; private set; }
        public TugOfWarState TugOfWar { get; private set; }
        public WaveDirector WaveDirector { get; private set; }

        private readonly List<PrimitiveEnemyController> _activeEnemies = new List<PrimitiveEnemyController>(24);
        private readonly Queue<PrimitiveEnemyController> _clubmanPool = new Queue<PrimitiveEnemyController>(PoolSizeClubman);
        private readonly Queue<PrimitiveEnemyController> _slingerPool = new Queue<PrimitiveEnemyController>(PoolSizeSlinger);
        private readonly Queue<CombatProjectile> _pulsePool = new Queue<CombatProjectile>(PoolSizePsychicPulse);
        private readonly Queue<CombatProjectile> _stonePool = new Queue<CombatProjectile>(PoolSizeSlingStone);
        private readonly List<WaveSpawnRequest> _spawnRequests = new List<WaveSpawnRequest>(4);

        private Transform _poolRoot;
        private Action<PrimitiveEnemyController> _returnClubmanAction;
        private Action<PrimitiveEnemyController> _returnSlingerAction;
        private Action<CombatProjectile> _returnPulseAction;
        private Action<CombatProjectile> _returnStoneAction;
        private bool _poolsInitialized;
        private bool _eventsBound;
        private bool _isDraftOpen;
        private bool _isRunEnded;
        private int _pendingDrafts;
        private DraftPowerDefinition[] _currentDraftOffer = Array.Empty<DraftPowerDefinition>();
        private int _currentDraftIndex;
        private float _draftOpenedRealtime;
        private int _enemiesKilled;
        private int _repulseWaveCasts;
        private float _elapsedRunSeconds;

        public IReadOnlyList<PrimitiveEnemyController> ActiveEnemies => _activeEnemies;
        public int EnemiesKilled => _enemiesKilled;
        public int AliveEnemyCount => _activeEnemies.Count;
        public int RepulseWaveCasts => _repulseWaveCasts;
        public float ElapsedRunSeconds => _elapsedRunSeconds;
        public bool IsDraftOpen => _isDraftOpen;
        public int PendingDrafts => _pendingDrafts;
        public bool IsRunEnded => _isRunEnded;
        public DraftPowerDefinition[] CurrentDraftOffer => _currentDraftOffer;
        public int CurrentDraftIndex => _currentDraftIndex;

        public event Action<DraftPowerDefinition[], int> OnDraftOpened;
        public event Action<DraftPowerDefinition> OnDraftPicked;
        public event Action<RunOutcome> OnRunFinished;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Draft = new DraftSystem();
            TugOfWar = new TugOfWarState();
            WaveDirector = new WaveDirector(18, 1.4f);
            _returnClubmanAction = ReturnClubmanToPool;
            _returnSlingerAction = ReturnSlingerToPool;
            _returnPulseAction = ReturnPulseToPool;
            _returnStoneAction = ReturnStoneToPool;

            ResolveSceneReferencesIfMissing();
            EnsurePoolsInitialized();
            CombatVfxPool.EnsureInScene();
        }

        private void Start()
        {
            Time.timeScale = 1f;
            ResolveSceneReferencesIfMissing();
            EnsurePoolsInitialized();
            CombatVfxPool.EnsureInScene();
            BindEvents();

            Draft.ResetRunPowers();
            TugOfWar.Reset();
            WaveDirector.Reset();
            _enemiesKilled = 0;
            _repulseWaveCasts = 0;
            _elapsedRunSeconds = 0f;
            _isDraftOpen = false;
            _isRunEnded = false;
            _pendingDrafts = 0;
            _currentDraftOffer = Array.Empty<DraftPowerDefinition>();
            _currentDraftIndex = 0;

            if (Hero != null)
            {
                Hero.ResetHero();
            }

            if (Anchor != null)
            {
                Anchor.ResetAnchor();
            }

            if (Towers != null)
            {
                for (int i = 0; i < Towers.Length; i++)
                {
                    if (Towers[i] != null)
                    {
                        Towers[i].ResetTower();
                    }
                }
            }

            if (BossUgaRoot != null)
            {
                BossUgaRoot.SetActive(true);
            }

            GeneratorTowerBehaviour first = GetNextAliveTower();
            if (first != null)
            {
                WaveDirector.SetActiveFrontTower(first.TowerIndex);
            }

            if (GameApp.Instance != null && !GameApp.Instance.IsRunActive)
            {
                GameApp.Instance.BeginEraRun("era_01_primitiva");
            }
        }

        private void OnDestroy()
        {
            UnbindEvents();
            Time.timeScale = 1f;

            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (_isRunEnded || ChronoCoalition.Runtime.Diagnostics.Phase1ShowcaseRunner.IsShowcaseRunning)
            {
                return;
            }

            if (_isDraftOpen)
            {
                if (Hero != null && Hero.GreyController != null && Hero.GreyController.InputSource != null)
                {
                    int choice = Hero.GreyController.InputSource.DraftChoicePressed;
                    if (choice >= 1 && choice <= 3)
                    {
                        SelectDraftOption(choice - 1);
                    }
                }
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            _elapsedRunSeconds += dt;

            GeneratorTowerBehaviour frontTower = GetNextAliveTower();
            if (frontTower != null)
            {
                frontTower.AddActiveCombatTime(dt);
            }

            _spawnRequests.Clear();
            WaveDirector.Tick(dt, _activeEnemies.Count, _spawnRequests);
            for (int i = 0; i < _spawnRequests.Count; i++)
            {
                SpawnWaveRequest(_spawnRequests[i]);
            }

            float heroZ = Hero != null ? Hero.transform.position.z : 0f;
            bool heroDead = Hero != null && Hero.IsDead;
            bool anchorDead = Anchor != null && Anchor.IsDead;
            TugOfWar.Update(CountDestroyedTowers(), heroZ, heroDead, anchorDead);

            if (TugOfWar.Outcome != RunOutcome.InProgress)
            {
                FinishRun(TugOfWar.Outcome);
            }
        }

        public bool SelectDraftOption(int slotIndex)
        {
            if (!_isDraftOpen || Draft == null)
            {
                return false;
            }

            DraftPowerDefinition picked;
            float heroHeal;
            float maxHpDelta;
            float anchorHeal;
            if (!Draft.TryPick(slotIndex, out picked, out heroHeal, out maxHpDelta, out anchorHeal))
            {
                return false;
            }

            float decisionSeconds = Mathf.Max(0f, Time.realtimeSinceStartup - _draftOpenedRealtime);

            if (Hero != null)
            {
                if (maxHpDelta > 0f)
                {
                    Hero.ApplyMaxHpIncrease(maxHpDelta, false);
                }

                if (heroHeal > 0f)
                {
                    Hero.Heal(heroHeal);
                }

                if (Hero.GreyController != null)
                {
                    Hero.GreyController.SetMoveSpeedMultiplier(Draft.Modifiers.MoveSpeedMultiplier);
                }
            }

            if (anchorHeal > 0f && Anchor != null)
            {
                Anchor.Heal(anchorHeal);
            }

            if (GameApp.HasInstance)
            {
                GameApp.Instance.TrackDraftPicked(_currentDraftIndex, picked.Id, decisionSeconds);
            }

            _isDraftOpen = false;
            _currentDraftOffer = Array.Empty<DraftPowerDefinition>();

            OnDraftPicked?.Invoke(picked);

            if (_pendingDrafts > 0 && !_isRunEnded)
            {
                _pendingDrafts--;
                OpenDraftModal();
                return true;
            }

            WaveDirector.ApplyPostDraftGrace(1.8f);
            Time.timeScale = 1f;
            return true;
        }

        public void TriggerReturnToBase()
        {
            Time.timeScale = 1f;

            if (!_isRunEnded)
            {
                TugOfWar.TriggerVoluntaryRetreat();
                EndRunTelemetry("voluntary_retreat");
                _isRunEnded = true;
            }

            _pendingDrafts = 0;
            if (Draft != null)
            {
                Draft.ResetRunPowers();
            }

            LoadTargetScene(SceneNames.CoalitionBase);
        }

        public void TriggerRestartEra1()
        {
            Time.timeScale = 1f;

            if (!_isRunEnded)
            {
                EndRunTelemetry("abandoned");
                _isRunEnded = true;
            }

            _pendingDrafts = 0;
            if (Draft != null)
            {
                Draft.ResetRunPowers();
            }

            LoadTargetScene(SceneNames.Era01Primitiva);
        }

        public int ForceSpawnWaveForTest()
        {
            if (_isRunEnded)
            {
                return 0;
            }

            EnsurePoolsInitialized();
            GeneratorTowerBehaviour tower = GetNextAliveTower();
            int towerIndex = tower != null ? tower.TowerIndex : 0;

            WaveSpawnRequest req;
            if (!WaveDirector.ForceSpawnNow(towerIndex, _activeEnemies.Count, out req))
            {
                return 0;
            }

            return SpawnWaveRequest(req);
        }

        public GeneratorTowerBehaviour GetNextAliveTower()
        {
            if (Towers == null)
            {
                return null;
            }

            GeneratorTowerBehaviour best = null;
            for (int i = 0; i < Towers.Length; i++)
            {
                GeneratorTowerBehaviour t = Towers[i];
                if (t == null || t.IsDestroyed)
                {
                    continue;
                }

                if (best == null || t.TowerIndex < best.TowerIndex)
                {
                    best = t;
                }
            }

            return best;
        }

        public PrimitiveEnemyController SpawnEnemyAt(PrimitiveEnemyKind kind, Vector3 pos)
        {
            EnsurePoolsInitialized();
            PrimitiveEnemyController enemy = AcquireEnemy(kind);
            if (enemy == null)
            {
                return null;
            }

            _activeEnemies.Add(enemy);
            Action<PrimitiveEnemyController> returnCb = kind == PrimitiveEnemyKind.Slinger
                ? _returnSlingerAction
                : _returnClubmanAction;

            enemy.Activate(pos, this, returnCb);
            return enemy;
        }

        public CombatProjectile SpawnPsychicPulse(
            Vector3 origin,
            Vector3 dir,
            float speed,
            float damage,
            float maxDist,
            float knockback,
            float slowPct,
            float towerDamageMult)
        {
            EnsurePoolsInitialized();
            CombatProjectile proj = AcquireProjectile(_pulsePool, PsychicPulsePrefab);
            if (proj == null)
            {
                return null;
            }

            proj.Launch(
                origin,
                dir,
                speed,
                damage,
                maxDist,
                true,
                knockback,
                slowPct,
                towerDamageMult,
                "psychic_pulse",
                _returnPulseAction);
            return proj;
        }

        public CombatProjectile SpawnSlingStone(
            Vector3 origin,
            Vector3 dir,
            float speed,
            float damage,
            float maxDist)
        {
            EnsurePoolsInitialized();
            CombatProjectile proj = AcquireProjectile(_stonePool, SlingStonePrefab);
            if (proj == null)
            {
                return null;
            }

            proj.Launch(
                origin,
                dir,
                speed,
                damage,
                maxDist,
                false,
                0f,
                0f,
                1f,
                "slinger",
                _returnStoneAction);
            return proj;
        }

        public PrimitiveEnemyController GetNearestEnemyWithin(Vector3 origin, float maxRange)
        {
            float bestSq = maxRange * maxRange;
            PrimitiveEnemyController best = null;
            int count = _activeEnemies.Count;

            for (int i = 0; i < count; i++)
            {
                PrimitiveEnemyController e = _activeEnemies[i];
                if (e == null || !e.IsAlive)
                {
                    continue;
                }

                Vector3 ep = e.transform.position;
                float dx = ep.x - origin.x;
                float dz = ep.z - origin.z;
                float dSq = dx * dx + dz * dz;
                if (dSq <= bestSq)
                {
                    bestSq = dSq;
                    best = e;
                }
            }

            return best;
        }

        public GeneratorTowerBehaviour GetNearestAliveTowerWithin(Vector3 origin, float maxRange)
        {
            if (Towers == null)
            {
                return null;
            }

            float bestSq = maxRange * maxRange;
            GeneratorTowerBehaviour best = null;

            for (int i = 0; i < Towers.Length; i++)
            {
                GeneratorTowerBehaviour t = Towers[i];
                if (t == null || t.IsDestroyed)
                {
                    continue;
                }

                Vector3 tp = t.transform.position;
                float dx = tp.x - origin.x;
                float dz = tp.z - origin.z;
                float dSq = dx * dx + dz * dz;
                if (dSq <= bestSq)
                {
                    bestSq = dSq;
                    best = t;
                }
            }

            return best;
        }

        public void RegisterRepulseCast()
        {
            _repulseWaveCasts++;
        }

        public void NotifyEnemyDied(PrimitiveEnemyController enemy)
        {
            if (enemy != null)
            {
                _activeEnemies.Remove(enemy);
            }

            _enemiesKilled++;

            if (Hero != null && !Hero.IsDead && Draft != null && Draft.Modifiers != null && Draft.Modifiers.HealOnKill > 0f)
            {
                Hero.Heal(Draft.Modifiers.HealOnKill);
            }
        }

        private int SpawnWaveRequest(WaveSpawnRequest req)
        {
            if (req.Enemies == null || req.Enemies.Length == 0)
            {
                return 0;
            }

            GeneratorTowerBehaviour tower = FindTowerByIndex(req.TowerIndex);
            Vector3 anchorPos = tower != null
                ? tower.transform.position
                : new Vector3(0f, 0f, 55f);

            int clubmen = 0;
            int slingers = 0;
            int spawned = 0;

            for (int i = 0; i < req.Enemies.Length; i++)
            {
                PrimitiveEnemyKind kind = req.Enemies[i];
                float lateral = (i - (req.Enemies.Length - 1) * 0.5f) * 1.45f;
                float zOffset = -3.8f - (i % 2) * 1.15f;
                Vector3 pos = new Vector3(anchorPos.x + lateral, 0f, anchorPos.z + zOffset);

                if (SpawnEnemyAt(kind, pos) != null)
                {
                    spawned++;
                    if (kind == PrimitiveEnemyKind.Slinger)
                    {
                        slingers++;
                    }
                    else
                    {
                        clubmen++;
                    }
                }
            }

            if (spawned > 0 && GameApp.HasInstance)
            {
                GameApp.Instance.TrackWaveSpawned(WaveDirector.TotalWavesSpawned, req.TowerId, spawned, clubmen, slingers, req.WaveIndex);
            }

            return spawned;
        }

        private void HandleTowerDestroyed(GeneratorTowerBehaviour tower)
        {
            if (_isRunEnded || tower == null)
            {
                return;
            }

            WaveDirector.NotifyTowerDestroyed(tower.TowerIndex);

            int destroyedCount = CountDestroyedTowers();
            GeneratorTowerBehaviour nextAlive = GetNextAliveTower();
            if (nextAlive != null)
            {
                WaveDirector.SetActiveFrontTower(nextAlive.TowerIndex);
            }

            float heroZ = Hero != null ? Hero.transform.position.z : 0f;
            bool heroDead = Hero != null && Hero.IsDead;
            bool anchorDead = Anchor != null && Anchor.IsDead;
            TugOfWar.Update(destroyedCount, heroZ, heroDead, anchorDead);

            if (GameApp.HasInstance)
            {
                GameApp.Instance.TrackTowerDestroyed(
                    tower.TowerId,
                    tower.TowerIndex,
                    tower.MaxHp,
                    tower.ActiveCombatSeconds,
                    TugOfWar.Progress01);
            }

            if (nextAlive == null || TugOfWar.Outcome == RunOutcome.Victory)
            {
                if (BossUgaRoot != null)
                {
                    BossUgaRoot.SetActive(false);
                }

                FinishRun(RunOutcome.Victory);
                return;
            }

            if (_isDraftOpen)
            {
                _pendingDrafts++;
                return;
            }

            OpenDraftModal();
        }

        private void HandleHeroDied()
        {
            if (_isRunEnded)
            {
                return;
            }

            float heroZ = Hero != null ? Hero.transform.position.z : 0f;
            bool anchorDead = Anchor != null && Anchor.IsDead;
            TugOfWar.Update(CountDestroyedTowers(), heroZ, true, anchorDead);
            FinishRun(TugOfWar.Outcome != RunOutcome.InProgress ? TugOfWar.Outcome : RunOutcome.DefeatHero);
        }

        private void HandleAnchorDied()
        {
            if (_isRunEnded)
            {
                return;
            }

            float heroZ = Hero != null ? Hero.transform.position.z : 0f;
            bool heroDead = Hero != null && Hero.IsDead;
            TugOfWar.Update(CountDestroyedTowers(), heroZ, heroDead, true);
            FinishRun(TugOfWar.Outcome != RunOutcome.InProgress ? TugOfWar.Outcome : RunOutcome.DefeatAnchor);
        }

        private void OpenDraftModal()
        {
            _currentDraftOffer = Draft.OfferThree();
            _currentDraftIndex = Draft.DraftsCompleted + 1;
            _isDraftOpen = true;
            _draftOpenedRealtime = Time.realtimeSinceStartup;
            Time.timeScale = 0f;

            if (GameApp.HasInstance)
            {
                string[] offeredIds = new string[_currentDraftOffer.Length];
                for (int i = 0; i < _currentDraftOffer.Length; i++)
                {
                    offeredIds[i] = _currentDraftOffer[i].Id;
                }

                GameApp.Instance.TrackDraftOffered(_currentDraftIndex, offeredIds);
            }

            OnDraftOpened?.Invoke(_currentDraftOffer, _currentDraftIndex);
        }

        private void FinishRun(RunOutcome outcome)
        {
            if (_isRunEnded)
            {
                return;
            }

            _isRunEnded = true;
            _isDraftOpen = false;
            _pendingDrafts = 0;
            Time.timeScale = 0f;

            EndRunTelemetry(TugOfWar.ToTelemetryEndReason());
            OnRunFinished?.Invoke(outcome);
        }

        private void EndRunTelemetry(string endReason)
        {
            if (!GameApp.HasInstance)
            {
                return;
            }

            string[] pickedIds = CopyPickedPowerIds();
            GameApp.Instance.EndEraRun(
                endReason,
                CountDestroyedTowers(),
                Hero != null ? Hero.HpPercent : 0f,
                Anchor != null ? Anchor.HpPercent : 0f,
                _enemiesKilled,
                _repulseWaveCasts,
                pickedIds,
                _elapsedRunSeconds,
                TugOfWar != null ? TugOfWar.Progress01 : (float?)null);
        }

        private string[] CopyPickedPowerIds()
        {
            if (Draft == null || Draft.PickedPowerIds == null || Draft.PickedPowerIds.Count == 0)
            {
                return Array.Empty<string>();
            }

            IReadOnlyList<string> src = Draft.PickedPowerIds;
            string[] copy = new string[src.Count];
            for (int i = 0; i < src.Count; i++)
            {
                copy[i] = src[i];
            }

            return copy;
        }

        private int CountDestroyedTowers()
        {
            if (Towers == null)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < Towers.Length; i++)
            {
                if (Towers[i] != null && Towers[i].IsDestroyed)
                {
                    count++;
                }
            }

            return count;
        }

        private GeneratorTowerBehaviour FindTowerByIndex(int towerIndex)
        {
            if (Towers == null)
            {
                return null;
            }

            for (int i = 0; i < Towers.Length; i++)
            {
                if (Towers[i] != null && Towers[i].TowerIndex == towerIndex)
                {
                    return Towers[i];
                }
            }

            return GetNextAliveTower();
        }

        private void ResolveSceneReferencesIfMissing()
        {
            if (Hero == null)
            {
                Hero = FindFirstObjectByType<HeroCombatController>();
            }

            if (Anchor == null)
            {
                Anchor = FindFirstObjectByType<TemporalAnchorHealth>();
            }

            if (Towers == null || Towers.Length == 0 || Towers[0] == null)
            {
                GeneratorTowerBehaviour[] found = FindObjectsByType<GeneratorTowerBehaviour>(FindObjectsSortMode.None);
                if (found != null && found.Length > 0)
                {
                    Array.Sort(found, (a, b) => a.TowerIndex.CompareTo(b.TowerIndex));
                    Towers = found;
                }
            }

            if (BossUgaRoot == null)
            {
                BossUgaRoot = GameObject.Find("BossPlaceholder_Uga");
            }
        }

        private void BindEvents()
        {
            if (_eventsBound)
            {
                return;
            }

            _eventsBound = true;

            if (Towers != null)
            {
                for (int i = 0; i < Towers.Length; i++)
                {
                    if (Towers[i] != null)
                    {
                        Towers[i].OnTowerDestroyed += HandleTowerDestroyed;
                    }
                }
            }

            if (Hero != null)
            {
                Hero.Health.OnDied += HandleHeroDied;
            }

            if (Anchor != null)
            {
                Anchor.Health.OnDied += HandleAnchorDied;
            }
        }

        private void UnbindEvents()
        {
            if (!_eventsBound)
            {
                return;
            }

            _eventsBound = false;

            if (Towers != null)
            {
                for (int i = 0; i < Towers.Length; i++)
                {
                    if (Towers[i] != null)
                    {
                        Towers[i].OnTowerDestroyed -= HandleTowerDestroyed;
                    }
                }
            }

            if (Hero != null && Hero.Health != null)
            {
                Hero.Health.OnDied -= HandleHeroDied;
            }

            if (Anchor != null && Anchor.Health != null)
            {
                Anchor.Health.OnDied -= HandleAnchorDied;
            }
        }

        private void EnsurePoolsInitialized()
        {
            if (_poolsInitialized)
            {
                return;
            }

            _poolsInitialized = true;
            if (_returnClubmanAction == null) _returnClubmanAction = ReturnClubmanToPool;
            if (_returnSlingerAction == null) _returnSlingerAction = ReturnSlingerToPool;
            if (_returnPulseAction == null) _returnPulseAction = ReturnPulseToPool;
            if (_returnStoneAction == null) _returnStoneAction = ReturnStoneToPool;
            GameObject poolGo = new GameObject("RuntimePools");
            poolGo.transform.SetParent(transform, false);
            _poolRoot = poolGo.transform;

            PrewarmEnemies(EnemyClubmanPrefab, PoolSizeClubman, _clubmanPool);
            PrewarmEnemies(EnemySlingerPrefab, PoolSizeSlinger, _slingerPool);
            PrewarmProjectiles(PsychicPulsePrefab, PoolSizePsychicPulse, _pulsePool);
            PrewarmProjectiles(SlingStonePrefab, PoolSizeSlingStone, _stonePool);
        }

        private void PrewarmEnemies(GameObject prefab, int count, Queue<PrimitiveEnemyController> queue)
        {
            if (prefab == null)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                GameObject go = Instantiate(prefab, _poolRoot);
                go.SetActive(false);
                PrimitiveEnemyController ctrl = go.GetComponent<PrimitiveEnemyController>();
                if (ctrl != null)
                {
                    queue.Enqueue(ctrl);
                }
            }
        }

        private void PrewarmProjectiles(GameObject prefab, int count, Queue<CombatProjectile> queue)
        {
            if (prefab == null)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                GameObject go = Instantiate(prefab, _poolRoot);
                go.SetActive(false);
                CombatProjectile proj = go.GetComponent<CombatProjectile>();
                if (proj != null)
                {
                    queue.Enqueue(proj);
                }
            }
        }

        private PrimitiveEnemyController AcquireEnemy(PrimitiveEnemyKind kind)
        {
            Queue<PrimitiveEnemyController> queue = kind == PrimitiveEnemyKind.Slinger ? _slingerPool : _clubmanPool;
            while (queue.Count > 0)
            {
                PrimitiveEnemyController e = queue.Dequeue();
                if (e != null)
                {
                    return e;
                }
            }

            GameObject prefab = kind == PrimitiveEnemyKind.Slinger ? EnemySlingerPrefab : EnemyClubmanPrefab;
            if (prefab == null)
            {
                return null;
            }

            GameObject go = Instantiate(prefab, _poolRoot);
            return go.GetComponent<PrimitiveEnemyController>();
        }

        private CombatProjectile AcquireProjectile(Queue<CombatProjectile> queue, GameObject prefab)
        {
            while (queue.Count > 0)
            {
                CombatProjectile p = queue.Dequeue();
                if (p != null)
                {
                    return p;
                }
            }

            if (prefab == null)
            {
                return null;
            }

            GameObject go = Instantiate(prefab, _poolRoot);
            return go.GetComponent<CombatProjectile>();
        }

        private void ReturnClubmanToPool(PrimitiveEnemyController enemy)
        {
            if (enemy != null)
            {
                _activeEnemies.Remove(enemy);
                _clubmanPool.Enqueue(enemy);
            }
        }

        private void ReturnSlingerToPool(PrimitiveEnemyController enemy)
        {
            if (enemy != null)
            {
                _activeEnemies.Remove(enemy);
                _slingerPool.Enqueue(enemy);
            }
        }

        private void ReturnPulseToPool(CombatProjectile proj)
        {
            if (proj != null)
            {
                _pulsePool.Enqueue(proj);
            }
        }

        private void ReturnStoneToPool(CombatProjectile proj)
        {
            if (proj != null)
            {
                _stonePool.Enqueue(proj);
            }
        }

        private static void LoadTargetScene(string sceneName)
        {
            if (GameApp.HasInstance && GameApp.Instance.Flow != null)
            {
                GameApp.Instance.Flow.LoadScene(sceneName);
            }
            else
            {
                SceneManager.LoadScene(sceneName);
            }
        }
    }
}
