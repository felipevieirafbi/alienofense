using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using ChronoCoalition.Core;
using ChronoCoalition.Core.Combat;
using ChronoCoalition.Runtime;
using ChronoCoalition.Runtime.Combat;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ChronoCoalition.Tests.PlayMode
{
    public sealed class LocalProgressPlayModeTests
    {
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        private static readonly Regex PiiValueRegex = new Regex(
            @"([A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}|[A-Za-z]:[/\\]Users[/\\]|/Users/|/home/[^/\s]+|\b(?:(?:25[0-5]|2[0-4]\d|1?\d?\d)\.){3}(?:25[0-5]|2[0-4]\d|1?\d?\d)\b|Bearer\s+[A-Za-z0-9\-_.=]+|AIza[0-9A-Za-z\-_]{10,}|sk-[0-9A-Za-z\-_]{10,}|ghp_[0-9A-Za-z]{20,}|\b(?:[0-9A-Fa-f]{2}[:-]){5}[0-9A-Fa-f]{2}\b)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static readonly Regex ForbiddenKeyRegex = new Regex(
            "\"(email|user_email|username|nickname|phone|device_id|serial|mac|ip|token|secret|password|account|cloud|currency|moeda|coins?|gold|gems?|price|preco|frag|fragments?|wallet|purchase|store|shop)\"\\s*:",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private string _tempDir;
        private string _tempPath;
        private LocalProgressStore _originalStore;
        private bool _storeOverridden;

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;

            if (_storeOverridden && GameApp.HasInstance && GameApp.Instance != null)
            {
                GameApp.Instance.OverrideProgressStoreForTest(_originalStore);
            }

            _storeOverridden = false;
            _originalStore = null;

            try
            {
                if (!string.IsNullOrEmpty(_tempDir) && Directory.Exists(_tempDir))
                {
                    Directory.Delete(_tempDir, true);
                }
            }
            catch (Exception)
            {
                // Ignora falha de limpeza em diretorio temporario de teste.
            }

            _tempDir = null;
            _tempPath = null;
        }

        [UnityTest]
        public IEnumerator Era1Victory_PersistsProgressToDiskAndReloadsInFreshStore()
        {
            Time.timeScale = 1f;

            // Aguarda eventual transicao ativa do SceneFlowController antes de carregar a cena.
            float waitFade = 0f;
            while (GameApp.HasInstance
                   && GameApp.Instance.Flow != null
                   && GameApp.Instance.Flow.IsTransitioning
                   && waitFade < 5.0f)
            {
                waitFade += Time.unscaledDeltaTime;
                yield return null;
            }

            if (GameApp.HasInstance && GameApp.Instance.Flow != null)
            {
                Assert.IsFalse(GameApp.Instance.Flow.IsTransitioning, "SceneFlowController ainda estava em transicao.");
            }

            _tempDir = Path.Combine(Path.GetTempPath(), "cc_progress_playmode_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
            _tempPath = Path.Combine(_tempDir, "progress.json");

            GameApp app = GameApp.Instance;
            Assert.IsNotNull(app, "GameApp.Instance nao encontrado.");

            _originalStore = app.Progress;
            LocalProgressStore testStore = new LocalProgressStore(_tempPath);
            testStore.Load();
            app.OverrideProgressStoreForTest(testStore);
            _storeOverridden = true;

            AsyncOperation load = SceneManager.LoadSceneAsync(SceneNames.Era01Primitiva, LoadSceneMode.Single);
            while (load != null && !load.isDone)
            {
                yield return null;
            }

            yield return null;
            yield return null;

            Era1RunManager run = Era1RunManager.Instance;
            Assert.IsNotNull(run, "Era1RunManager.Instance nao encontrado em Era01_Primitiva.");

            run.Towers[0].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(run.IsDraftOpen);
            Assert.IsTrue(run.SelectDraftOption(0));
            yield return null;

            run.Towers[1].ApplyDamage(9999f);
            yield return null;
            Assert.IsTrue(run.IsDraftOpen);
            Assert.IsTrue(run.SelectDraftOption(0));
            yield return null;

            run.Towers[2].ApplyDamage(9999f);
            yield return null;

            Assert.AreEqual(RunOutcome.Victory, run.TugOfWar.Outcome);
            Assert.IsTrue(File.Exists(_tempPath), "Arquivo progress.json nao foi persistido apos vitoria na Era 1.");

            LocalProgressStore freshStore = new LocalProgressStore(_tempPath);
            LocalProgressData reloaded = freshStore.Load();

            Assert.GreaterOrEqual(reloaded.TotalRuns, 1);
            Assert.AreEqual(1, reloaded.TotalVictories);
            Assert.AreEqual(3, reloaded.BestTowersDestroyed);
            Assert.AreEqual(100, reloaded.BestAdvancePct);
            Assert.IsTrue(reloaded.IsHeroUnlocked("grey"));
            Assert.IsTrue(reloaded.IsEraUnlocked("era_01_primitiva"));

            string json = File.ReadAllText(_tempPath, Utf8NoBom);
            Assert.IsFalse(string.IsNullOrWhiteSpace(json));
            Assert.IsFalse(PiiValueRegex.IsMatch(json), "Padrao de PII encontrado no JSON persistido.");
            Assert.IsFalse(ForbiddenKeyRegex.IsMatch(json), "Chave proibida de PII/economia/conta encontrada no JSON persistido.");
            Assert.AreEqual(-1, json.IndexOf("FRAG.", StringComparison.OrdinalIgnoreCase), "Referencia a FRAG. nao permitida no JSON persistido.");
        }
    }
}
