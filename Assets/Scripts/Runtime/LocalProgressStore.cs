using System;
using System.IO;
using System.Text;
using ChronoCoalition.Core;
using UnityEngine;

namespace ChronoCoalition.Runtime
{
    /// <summary>
    /// Persistencia local de progresso (progress.json) sem conta, nuvem ou PII.
    /// Suporta modo transitorio em memoria para runners de showcase e gravacao atomica segura.
    /// </summary>
    public class LocalProgressStore
    {
        private const string DefaultFileName = "progress.json";
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        public LocalProgressData Data { get; private set; }
        public string FilePath { get; }
        public bool TransientMode { get; private set; }

        public event Action<LocalProgressData> OnProgressChanged;

        public LocalProgressStore()
            : this(Path.Combine(Application.persistentDataPath, DefaultFileName))
        {
        }

        public LocalProgressStore(string customFilePath)
        {
            FilePath = string.IsNullOrWhiteSpace(customFilePath) ? string.Empty : customFilePath;
            Data = LocalProgressData.CreateDefault();
        }

        public void SetTransientMode(bool transient)
        {
            TransientMode = transient;
        }

        public LocalProgressData Load()
        {
            LocalProgressData loaded = null;

            if (!string.IsNullOrEmpty(FilePath) && File.Exists(FilePath))
            {
                try
                {
                    string json = File.ReadAllText(FilePath, Utf8NoBom);
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        loaded = JsonUtility.FromJson<LocalProgressData>(json);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[LocalProgress] Falha ao ler progresso local; restaurando padroes canonicos: " + ex.Message);
                    loaded = null;
                }
            }

            Data = loaded ?? LocalProgressData.CreateDefault();
            Data.EnsureCanonicalDefaults();
            return Data;
        }

        public void Save()
        {
            if (TransientMode || string.IsNullOrEmpty(FilePath))
            {
                return;
            }

            if (Data == null)
            {
                Data = LocalProgressData.CreateDefault();
            }

            Data.EnsureCanonicalDefaults();

            string tempPath = FilePath + ".tmp";
            try
            {
                string directory = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonUtility.ToJson(Data, true);
                byte[] bytes = Utf8NoBom.GetBytes(json);

                using (FileStream fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    fs.Write(bytes, 0, bytes.Length);
                    fs.Flush(true);
                }

                ReplaceFileAtomically(tempPath, FilePath);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[LocalProgress] Falha ao gravar progresso local: " + ex.Message);
                TryDeleteFileQuietly(tempPath);
            }
        }

        public void RecordRun(
            string eraId,
            string outcome,
            int towersDestroyed,
            float progress01,
            int enemiesContained,
            float durationSeconds)
        {
            if (Data == null)
            {
                Data = LocalProgressData.CreateDefault();
            }

            Data.RecordRunOutcome(eraId, outcome, towersDestroyed, progress01, enemiesContained, durationSeconds);
            Save();
            OnProgressChanged?.Invoke(Data);
        }

        public void ResetAndDelete()
        {
            Data = LocalProgressData.CreateDefault();

            if (!TransientMode && !string.IsNullOrEmpty(FilePath))
            {
                TryDeleteFile(FilePath);
                TryDeleteFile(FilePath + ".tmp");
            }

            OnProgressChanged?.Invoke(Data);
        }

        private static void ReplaceFileAtomically(string tempPath, string destinationPath)
        {
            if (File.Exists(destinationPath))
            {
                try
                {
                    File.Replace(tempPath, destinationPath, null);
                }
                catch (Exception)
                {
                    File.Delete(destinationPath);
                    File.Move(tempPath, destinationPath);
                }
            }
            else
            {
                File.Move(tempPath, destinationPath);
            }
        }

        private static void TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[LocalProgress] Falha ao remover arquivo de progresso: " + ex.Message);
            }
        }

        private static void TryDeleteFileQuietly(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception)
            {
                // Melhor esforco ao limpar temporario apos falha de gravacao.
            }
        }
    }
}
