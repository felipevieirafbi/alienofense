using System.Collections.Generic;
using ChronoCoalition.Core.Combat;
using NUnit.Framework;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class WaveDirectorTests
    {
        [Test]
        public void InitialDelayAndEscalation_T1ToT2ToT3()
        {
            WaveDirector director = new WaveDirector(18, 1.4f);
            List<WaveSpawnRequest> requests = new List<WaveSpawnRequest>();

            Assert.AreEqual(3, director.ActiveTowerCount);
            Assert.AreEqual(0, director.ActiveFrontTowerIndex);
            Assert.AreEqual(0, director.Tick(1.0f, 0, requests));
            Assert.AreEqual(0, requests.Count);

            // T1 primeiro spawn em 1.4s: 2 Clubman + 1 Slinger
            Assert.AreEqual(1, director.Tick(0.4f, 0, requests));
            Assert.AreEqual(1, director.TotalWavesSpawned);
            Assert.AreEqual(0, requests[0].TowerIndex);
            Assert.AreEqual("T1", requests[0].TowerId);
            Assert.AreEqual(1, requests[0].WaveIndex);
            CollectionAssert.AreEqual(
                new[] { PrimitiveEnemyKind.Clubman, PrimitiveEnemyKind.Clubman, PrimitiveEnemyKind.Slinger },
                requests[0].Enemies);

            // T1 cadencia 6.5s
            requests.Clear();
            Assert.AreEqual(0, director.Tick(6.4f, 0, requests));
            Assert.AreEqual(1, director.Tick(0.1f, 0, requests));
            Assert.AreEqual(2, requests[0].WaveIndex);

            // Avanca para T2: cadencia 5.8s, 2 Clubman + 2 Slinger
            director.NotifyTowerDestroyed(0);
            director.SetActiveFrontTower(1);
            Assert.AreEqual(2, director.ActiveTowerCount);
            Assert.AreEqual(1, director.ActiveFrontTowerIndex);

            requests.Clear();
            Assert.AreEqual(1, director.Tick(1.4f, 0, requests));
            Assert.AreEqual("T2", requests[0].TowerId);
            CollectionAssert.AreEqual(
                new[]
                {
                    PrimitiveEnemyKind.Clubman,
                    PrimitiveEnemyKind.Clubman,
                    PrimitiveEnemyKind.Slinger,
                    PrimitiveEnemyKind.Slinger
                },
                requests[0].Enemies);

            requests.Clear();
            Assert.AreEqual(0, director.Tick(5.7f, 0, requests));
            Assert.AreEqual(1, director.Tick(0.1f, 0, requests));
            Assert.AreEqual(2, requests[0].WaveIndex);

            // Avanca para T3: cadencia 5.2s, 3 Clubman + 2 Slinger
            director.NotifyTowerDestroyed(1);
            director.SetActiveFrontTower(2);
            requests.Clear();
            Assert.AreEqual(1, director.Tick(1.4f, 0, requests));
            Assert.AreEqual("T3", requests[0].TowerId);
            CollectionAssert.AreEqual(
                new[]
                {
                    PrimitiveEnemyKind.Clubman,
                    PrimitiveEnemyKind.Clubman,
                    PrimitiveEnemyKind.Clubman,
                    PrimitiveEnemyKind.Slinger,
                    PrimitiveEnemyKind.Slinger
                },
                requests[0].Enemies);

            requests.Clear();
            Assert.AreEqual(0, director.Tick(5.1f, 0, requests));
            Assert.AreEqual(1, director.Tick(0.1f, 0, requests));
            Assert.AreEqual(6, director.TotalWavesSpawned);
        }

        [Test]
        public void NotifyTowerDestroyed_StopsSpawnsImmediately()
        {
            WaveDirector director = new WaveDirector(18, 0.5f);
            List<WaveSpawnRequest> requests = new List<WaveSpawnRequest>();

            Assert.IsTrue(director.IsTowerActive(0));
            director.NotifyTowerDestroyed(0);
            Assert.IsFalse(director.IsTowerActive(0));
            Assert.AreEqual(2, director.ActiveTowerCount);

            Assert.AreEqual(0, director.Tick(10.0f, 0, requests));
            Assert.AreEqual(0, requests.Count);
            Assert.AreEqual(0, director.TotalWavesSpawned);

            director.Reset();
            Assert.AreEqual(3, director.ActiveTowerCount);
            Assert.IsTrue(director.IsTowerActive(0));
            Assert.AreEqual(0, director.ActiveFrontTowerIndex);
            Assert.AreEqual(1, director.Tick(0.5f, 0, requests));
        }

        [Test]
        public void MaxAliveEnemies_SkipsWhenFullAndTruncatesWhenPartiallyFull()
        {
            WaveDirector director = new WaveDirector(10, 1.0f);
            List<WaveSpawnRequest> requests = new List<WaveSpawnRequest>();

            // Cheio (10/10): pula sem incrementar TotalWavesSpawned
            Assert.AreEqual(0, director.Tick(1.5f, 10, requests));
            Assert.AreEqual(0, requests.Count);
            Assert.AreEqual(0, director.TotalWavesSpawned);

            // Liberou 2 vagas (8/10): trunca onda de T1 (3 -> 2)
            Assert.AreEqual(1, director.Tick(0.1f, 8, requests));
            Assert.AreEqual(1, director.TotalWavesSpawned);
            Assert.AreEqual(2, requests[0].Enemies.Length);
            CollectionAssert.AreEqual(
                new[] { PrimitiveEnemyKind.Clubman, PrimitiveEnemyKind.Clubman },
                requests[0].Enemies);
        }

        [Test]
        public void ForceSpawnNow_IncrementsCountersMonotonicallyAndRespectsCap()
        {
            WaveDirector director = new WaveDirector(10, 5.0f);
            WaveSpawnRequest req;

            Assert.IsTrue(director.ForceSpawnNow(0, 0, out req));
            Assert.AreEqual("T1", req.TowerId);
            Assert.AreEqual(1, req.WaveIndex);
            Assert.AreEqual(1, director.TotalWavesSpawned);

            Assert.IsTrue(director.ForceSpawnNow(1, 2, out req));
            Assert.AreEqual("T2", req.TowerId);
            Assert.AreEqual(1, req.WaveIndex);
            Assert.AreEqual(2, director.TotalWavesSpawned);

            Assert.IsTrue(director.ForceSpawnNow(1, 8, out req));
            Assert.AreEqual(2, req.WaveIndex);
            Assert.AreEqual(3, director.TotalWavesSpawned);
            Assert.AreEqual(2, req.Enemies.Length);

            Assert.IsFalse(director.ForceSpawnNow(1, 10, out req));
            Assert.AreEqual(3, director.TotalWavesSpawned);
            Assert.IsFalse(director.ForceSpawnNow(-1, 0, out req));
            Assert.IsFalse(director.ForceSpawnNow(3, 0, out req));
        }

        [Test]
        public void OutOfOrderTowerDestruction_KeepsFrontTowerActiveThenSkipsDestroyedTower()
        {
            WaveDirector director = new WaveDirector(18, 1.0f);
            List<WaveSpawnRequest> requests = new List<WaveSpawnRequest>();

            director.NotifyTowerDestroyed(1);
            Assert.IsFalse(director.IsTowerActive(1));
            Assert.AreEqual(2, director.ActiveTowerCount);

            // T1 (frente atual) continua gerando normalmente mesmo apos T2 cair
            Assert.AreEqual(1, director.Tick(1.0f, 0, requests));
            Assert.AreEqual("T1", requests[0].TowerId);

            // Ao avancar para T2 destruida, nenhuma onda sai
            director.NotifyTowerDestroyed(0);
            director.SetActiveFrontTower(1);
            requests.Clear();
            Assert.AreEqual(0, director.Tick(10.0f, 0, requests));
            Assert.AreEqual(0, requests.Count);

            // Ao avancar para T3 ainda ativa, gera ondas normalmente
            director.SetActiveFrontTower(2);
            requests.Clear();
            Assert.AreEqual(1, director.Tick(1.0f, 0, requests));
            Assert.AreEqual("T3", requests[0].TowerId);
        }

        [Test]
        public void InvalidDtOrNullOutList_AreSafelyIgnored()
        {
            WaveDirector director = new WaveDirector(18, 0.5f);
            List<WaveSpawnRequest> requests = new List<WaveSpawnRequest>();

            Assert.AreEqual(0, director.Tick(0f, 0, requests));
            Assert.AreEqual(0, director.Tick(-2f, 0, requests));
            Assert.AreEqual(0, director.Tick(float.NaN, 0, requests));
            Assert.AreEqual(0, director.Tick(float.PositiveInfinity, 0, requests));
            Assert.AreEqual(0, director.Tick(1.0f, 0, null));
            Assert.AreEqual(0, director.TotalWavesSpawned);
            Assert.AreEqual(0, requests.Count);
        }

        [Test]
        public void ApplyPostDraftGrace_DelaysNextWaveWithoutStallingOrResettingCounts()
        {
            WaveDirector director = new WaveDirector(18, 0.5f);
            List<WaveSpawnRequest> requests = new List<WaveSpawnRequest>();

            // Primeiro spawn normal em 0.5s
            Assert.AreEqual(1, director.Tick(0.5f, 0, requests));
            Assert.AreEqual(1, director.TotalWavesSpawned);

            // Simula timer quase zerando ao derrubar torre e abrir draft
            director.Tick(6.3f, 0, requests);
            Assert.Less(director.GetActiveTowerTimerForTest(), 0.25f);

            // Grace pos-draft segura nova onda por pelo menos 1.8s
            director.ApplyPostDraftGrace(1.8f);
            Assert.AreEqual(1.8f, director.GetActiveTowerTimerForTest(), 0.001f);
            requests.Clear();
            Assert.AreEqual(0, director.Tick(1.7f, 0, requests));
            Assert.AreEqual(1, director.TotalWavesSpawned);

            // Ao terminar a grace, onda dispara normalmente sem perder contagem
            Assert.AreEqual(1, director.Tick(0.11f, 0, requests));
            Assert.AreEqual(2, director.TotalWavesSpawned);
            Assert.AreEqual(2, requests[0].WaveIndex);

            // Grace menor que timer existente nao acelera spawn; valores invalidos sao ignorados
            director.ApplyPostDraftGrace(1.0f);
            Assert.Greater(director.GetActiveTowerTimerForTest(), 5.0f);
            director.ApplyPostDraftGrace(float.NaN);
            director.ApplyPostDraftGrace(-3f);
            Assert.Greater(director.GetActiveTowerTimerForTest(), 5.0f);
        }
    }
}
