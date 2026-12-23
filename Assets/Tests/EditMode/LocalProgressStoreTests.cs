using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using ChronoCoalition.Core;
using ChronoCoalition.Runtime;
using NUnit.Framework;
using UnityEngine;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class LocalProgressStoreTests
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

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "cc_local_progress_tests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
            _tempPath = Path.Combine(_tempDir, "progress.json");
        }

        [TearDown]
        public void TearDown()
        {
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
        }

        [Test]
        public void Defaults_UnlockCanonicalGreyAndEra1Only()
        {
            LocalProgressStore store = new LocalProgressStore(_tempPath);
            LocalProgressData data = store.Load();

            Assert.IsNotNull(data);
            Assert.AreEqual(1, data.SchemaVersion);
            Assert.AreEqual(0, data.TotalRuns);
            Assert.AreEqual(0, data.TotalVictories);
            Assert.AreEqual(0, data.TotalDefeats);
            Assert.AreEqual(0, data.TotalRetreats);
            Assert.AreEqual(0, data.TotalTowersDestroyed);
            Assert.AreEqual(0, data.TotalEnemiesContained);
            Assert.AreEqual(0, data.BestTowersDestroyed);
            Assert.AreEqual(0, data.BestAdvancePct);
            Assert.AreEqual(0f, data.BestVictorySeconds, 0.001f);
            Assert.AreEqual("era_01_primitiva", data.LastEraId);
            Assert.AreEqual(string.Empty, data.LastOutcome);

            Assert.AreEqual(1, data.UnlockedHeroIds.Count);
            Assert.IsTrue(data.IsHeroUnlocked("grey"));
            Assert.IsTrue(data.IsHeroUnlocked("GREY"));
            Assert.IsFalse(data.IsHeroUnlocked("outro_heroi"));

            Assert.AreEqual(1, data.UnlockedEraIds.Count);
            Assert.IsTrue(data.IsEraUnlocked("era_01_primitiva"));
            Assert.IsTrue(data.IsEraUnlocked("ERA_01_PRIMITIVA"));
            Assert.IsFalse(data.IsEraUnlocked("era_02_egito"));

            string json = JsonUtility.ToJson(data, true);
            AssertNoPiiOrMonetization(json);
        }

        [Test]
        public void RoundTripSaveAndLoad_PreservesRunStatsBestVictoryAndUnlocks()
        {
            LocalProgressStore store = new LocalProgressStore(_tempPath);
            int changedEvents = 0;
            store.OnProgressChanged += _ => changedEvents++;

            store.RecordRun("era_01_primitiva", "victory", 3, 1.0f, 18, 45.2f);
            store.RecordRun("era_01_primitiva", "victory", 3, 1.0f, 22, 32.8f);
            store.RecordRun("era_01_primitiva", "defeat_hero", 1, 0.42f, 7, 19.5f);
            store.RecordRun("era_01_primitiva", "voluntary_retreat", 2, 0.78f, 11, 27.0f);

            Assert.AreEqual(4, changedEvents);
            Assert.IsTrue(File.Exists(_tempPath));
            Assert.IsFalse(File.Exists(_tempPath + ".tmp"));

            LocalProgressStore reloadedStore = new LocalProgressStore(_tempPath);
            LocalProgressData reloaded = reloadedStore.Load();

            Assert.AreEqual(1, reloaded.SchemaVersion);
            Assert.AreEqual(4, reloaded.TotalRuns);
            Assert.AreEqual(2, reloaded.TotalVictories);
            Assert.AreEqual(1, reloaded.TotalDefeats);
            Assert.AreEqual(1, reloaded.TotalRetreats);
            Assert.AreEqual(9, reloaded.TotalTowersDestroyed);
            Assert.AreEqual(58, reloaded.TotalEnemiesContained);
            Assert.AreEqual(3, reloaded.BestTowersDestroyed);
            Assert.AreEqual(100, reloaded.BestAdvancePct);
            Assert.AreEqual(32.8f, reloaded.BestVictorySeconds, 0.001f);
            Assert.AreEqual("era_01_primitiva", reloaded.LastEraId);
            Assert.AreEqual("voluntary_retreat", reloaded.LastOutcome);
            Assert.AreEqual(1, reloaded.UnlockedHeroIds.Count);
            Assert.IsTrue(reloaded.IsHeroUnlocked("grey"));
            Assert.AreEqual(1, reloaded.UnlockedEraIds.Count);
            Assert.IsTrue(reloaded.IsEraUnlocked("era_01_primitiva"));

            string json = File.ReadAllText(_tempPath, Utf8NoBom);
            AssertNoPiiOrMonetization(json);
        }

        [Test]
        public void CorruptOrInvalidJson_FallsBackCleanlyToCanonicalDefaults()
        {
            LocalProgressStore store = new LocalProgressStore(_tempPath);

            // JSON quebrado / lixo
            File.WriteAllText(_tempPath, "{ lixo_invalido : [", Utf8NoBom);
            LocalProgressData fromCorrupt = null;
            Assert.DoesNotThrow(() => fromCorrupt = store.Load());
            AssertCanonicalZeroDefaults(fromCorrupt);

            // Arquivo vazio / espacos
            File.WriteAllText(_tempPath, "   \r\n\t ", Utf8NoBom);
            LocalProgressData fromEmpty = null;
            Assert.DoesNotThrow(() => fromEmpty = store.Load());
            AssertCanonicalZeroDefaults(fromEmpty);

            // JSON sintaticamente valido, mas com negativos, limites invalidos e duplicatas
            const string dirtyJson =
                "{"
                + "\"SchemaVersion\":0,"
                + "\"TotalRuns\":-5,"
                + "\"TotalVictories\":-2,"
                + "\"TotalDefeats\":-1,"
                + "\"TotalRetreats\":-3,"
                + "\"TotalTowersDestroyed\":-10,"
                + "\"TotalEnemiesContained\":-25,"
                + "\"BestTowersDestroyed\":99,"
                + "\"BestAdvancePct\":-15,"
                + "\"BestVictorySeconds\":-42.5,"
                + "\"LastEraId\":\"   \","
                + "\"LastOutcome\":\"\","
                + "\"UnlockedHeroIds\":[\" \",\"GREY\",\"grey\"],"
                + "\"UnlockedEraIds\":[\"\",\"ERA_01_PRIMITIVA\",\"era_01_primitiva\"]"
                + "}";

            File.WriteAllText(_tempPath, dirtyJson, Utf8NoBom);
            LocalProgressData sanitized = null;
            Assert.DoesNotThrow(() => sanitized = store.Load());

            Assert.AreEqual(1, sanitized.SchemaVersion);
            Assert.AreEqual(0, sanitized.TotalRuns);
            Assert.AreEqual(0, sanitized.TotalVictories);
            Assert.AreEqual(0, sanitized.TotalDefeats);
            Assert.AreEqual(0, sanitized.TotalRetreats);
            Assert.AreEqual(0, sanitized.TotalTowersDestroyed);
            Assert.AreEqual(0, sanitized.TotalEnemiesContained);
            Assert.AreEqual(3, sanitized.BestTowersDestroyed);
            Assert.AreEqual(0, sanitized.BestAdvancePct);
            Assert.AreEqual(0f, sanitized.BestVictorySeconds, 0.001f);
            Assert.AreEqual("era_01_primitiva", sanitized.LastEraId);
            Assert.AreEqual(string.Empty, sanitized.LastOutcome);
            Assert.AreEqual(1, sanitized.UnlockedHeroIds.Count);
            Assert.IsTrue(sanitized.IsHeroUnlocked("grey"));
            Assert.AreEqual(1, sanitized.UnlockedEraIds.Count);
            Assert.IsTrue(sanitized.IsEraUnlocked("era_01_primitiva"));
        }

        [Test]
        public void TransientMode_UpdatesMemoryWithoutWritingDisk()
        {
            LocalProgressStore store = new LocalProgressStore(_tempPath);
            int changedEvents = 0;
            store.OnProgressChanged += _ => changedEvents++;

            store.SetTransientMode(true);
            Assert.IsTrue(store.TransientMode);

            store.RecordRun("era_01_primitiva", "victory", 3, 1.0f, 12, 25.0f);
            store.Save();

            Assert.AreEqual(1, changedEvents);
            Assert.AreEqual(1, store.Data.TotalRuns);
            Assert.AreEqual(1, store.Data.TotalVictories);
            Assert.AreEqual(3, store.Data.BestTowersDestroyed);
            Assert.AreEqual(100, store.Data.BestAdvancePct);
            Assert.AreEqual(25.0f, store.Data.BestVictorySeconds, 0.001f);
            Assert.IsFalse(File.Exists(_tempPath));
            Assert.IsFalse(File.Exists(_tempPath + ".tmp"));

            // ResetAndDelete respeita TransientMode e nao apaga arquivo existente em disco.
            File.WriteAllText(_tempPath, "{}", Utf8NoBom);
            store.ResetAndDelete();
            Assert.AreEqual(2, changedEvents);
            Assert.AreEqual(0, store.Data.TotalRuns);
            Assert.IsTrue(File.Exists(_tempPath));

            // Fora do modo transitorio, ResetAndDelete apaga arquivo principal e .tmp.
            string tmpPath = _tempPath + ".tmp";
            File.WriteAllText(tmpPath, "{}", Utf8NoBom);
            store.SetTransientMode(false);
            store.ResetAndDelete();
            Assert.IsFalse(File.Exists(_tempPath));
            Assert.IsFalse(File.Exists(tmpPath));
        }

        private static void AssertCanonicalZeroDefaults(LocalProgressData data)
        {
            Assert.IsNotNull(data);
            Assert.AreEqual(1, data.SchemaVersion);
            Assert.AreEqual(0, data.TotalRuns);
            Assert.AreEqual(0, data.TotalVictories);
            Assert.AreEqual(0, data.TotalDefeats);
            Assert.AreEqual(0, data.TotalRetreats);
            Assert.AreEqual(0, data.TotalTowersDestroyed);
            Assert.AreEqual(0, data.TotalEnemiesContained);
            Assert.AreEqual(0, data.BestTowersDestroyed);
            Assert.AreEqual(0, data.BestAdvancePct);
            Assert.AreEqual(0f, data.BestVictorySeconds, 0.001f);
            Assert.AreEqual("era_01_primitiva", data.LastEraId);
            Assert.AreEqual(string.Empty, data.LastOutcome);
            Assert.AreEqual(1, data.UnlockedHeroIds.Count);
            Assert.IsTrue(data.IsHeroUnlocked("grey"));
            Assert.AreEqual(1, data.UnlockedEraIds.Count);
            Assert.IsTrue(data.IsEraUnlocked("era_01_primitiva"));
        }

        private static void AssertNoPiiOrMonetization(string json)
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(json));
            Assert.IsFalse(PiiValueRegex.IsMatch(json), "Padrao de PII encontrado no JSON de progresso.");
            Assert.IsFalse(ForbiddenKeyRegex.IsMatch(json), "Chave proibida de PII/economia/conta encontrada no JSON.");
            Assert.AreEqual(-1, json.IndexOf("FRAG.", StringComparison.OrdinalIgnoreCase), "Referencia a FRAG. nao permitida no progresso local.");
        }
    }
}
