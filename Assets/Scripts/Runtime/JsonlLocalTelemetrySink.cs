using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ChronoCoalition.Core.Telemetry;
using UnityEngine;

namespace ChronoCoalition.Runtime
{
    public sealed class JsonlLocalTelemetrySink : ITelemetrySink
    {
        private const int MaxQueueCapacity = 512;
        private const int FlushBatchThreshold = 25;
        private const float FlushIntervalSeconds = 2.0f;
        private const long MaxFileBytes = 5L * 1024L * 1024L;
        private const long MaxFolderBytes = 25L * 1024L * 1024L;
        private const int RetentionDays = 7;

        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        private readonly object _sync = new object();
        private readonly Queue<string> _queue = new Queue<string>(MaxQueueCapacity);
        private readonly string _sessionId;
        private readonly string _folderPath;

        private bool _isEnabled;
        private int _partIndex;
        private string _currentFilePath;
        private long _currentFileBytes;
        private float _timeSinceFlush;
        private int _writtenCount;
        private int _droppedCount;

        public bool IsEnabled
        {
            get
            {
                lock (_sync)
                {
                    return _isEnabled;
                }
            }
            set
            {
                lock (_sync)
                {
                    _isEnabled = value;
                    if (!value)
                    {
                        _queue.Clear();
                        _timeSinceFlush = 0f;
                    }
                }
            }
        }

        public int WrittenCount
        {
            get
            {
                lock (_sync)
                {
                    return _writtenCount;
                }
            }
        }

        public int DroppedCount
        {
            get
            {
                lock (_sync)
                {
                    return _droppedCount;
                }
            }
        }

        public JsonlLocalTelemetrySink(string sessionId, bool enabled)
        {
            _sessionId = string.IsNullOrEmpty(sessionId) ? Guid.NewGuid().ToString("D") : sessionId;
            _folderPath = Path.Combine(Application.persistentDataPath, "telemetry");
            _isEnabled = enabled;
            _partIndex = 0;
            _currentFilePath = BuildPartFilePath(_partIndex);
            _currentFileBytes = 0;

            EnsureFolderAndPrune();
            RefreshCurrentFileBytes();
        }

        public void Emit(in TelemetryEvent telemetryEvent)
        {
            string line;
            try
            {
                line = TelemetrySerializer.ToJsonLine(in telemetryEvent);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Telemetry] Falha ao serializar evento: " + ex.Message);
                return;
            }

            bool shouldFlushNow = false;
            lock (_sync)
            {
                if (!_isEnabled)
                {
                    return;
                }

                if (_queue.Count >= MaxQueueCapacity)
                {
                    _queue.Dequeue();
                    _droppedCount++;
                }

                _queue.Enqueue(line);
                if (_queue.Count >= FlushBatchThreshold)
                {
                    shouldFlushNow = true;
                }
            }

            if (shouldFlushNow)
            {
                Flush();
            }
        }

        public void Tick(float unscaledDeltaTime)
        {
            bool shouldFlush = false;
            lock (_sync)
            {
                if (!_isEnabled || _queue.Count == 0)
                {
                    _timeSinceFlush = 0f;
                    return;
                }

                _timeSinceFlush += Mathf.Max(0f, unscaledDeltaTime);
                if (_timeSinceFlush >= FlushIntervalSeconds)
                {
                    shouldFlush = true;
                }
            }

            if (shouldFlush)
            {
                Flush();
            }
        }

        public void Flush()
        {
            List<string> batch = null;
            lock (_sync)
            {
                _timeSinceFlush = 0f;
                if (!_isEnabled || _queue.Count == 0)
                {
                    return;
                }

                batch = new List<string>(_queue.Count);
                while (_queue.Count > 0)
                {
                    batch.Add(_queue.Dequeue());
                }
            }

            try
            {
                if (!Directory.Exists(_folderPath))
                {
                    Directory.CreateDirectory(_folderPath);
                }

                for (int i = 0; i < batch.Count; i++)
                {
                    string entry = batch[i] + "\n";
                    byte[] bytes = Utf8NoBom.GetBytes(entry);

                    if (_currentFileBytes + bytes.Length > MaxFileBytes && _currentFileBytes > 0)
                    {
                        _partIndex++;
                        _currentFilePath = BuildPartFilePath(_partIndex);
                        _currentFileBytes = 0;
                    }

                    using (FileStream fs = new FileStream(_currentFilePath, FileMode.Append, FileAccess.Write, FileShare.Read))
                    {
                        fs.Write(bytes, 0, bytes.Length);
                    }

                    lock (_sync)
                    {
                        _currentFileBytes += bytes.Length;
                        _writtenCount++;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Telemetry] Falha ao gravar JSONL local: " + ex.Message);
            }
        }

        public void DeleteAllLogs()
        {
            lock (_sync)
            {
                _queue.Clear();
                _timeSinceFlush = 0f;
                _partIndex = 0;
                _currentFilePath = BuildPartFilePath(0);
                _currentFileBytes = 0;
                _writtenCount = 0;
            }

            try
            {
                if (!Directory.Exists(_folderPath))
                {
                    return;
                }

                string[] files = Directory.GetFiles(_folderPath, "*.jsonl");
                for (int i = 0; i < files.Length; i++)
                {
                    try
                    {
                        File.Delete(files[i]);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning("[Telemetry] Nao foi possivel apagar log: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Telemetry] Falha ao limpar diretorio de logs: " + ex.Message);
            }
        }

        public string GetCurrentLogFilePath()
        {
            lock (_sync)
            {
                return _currentFilePath;
            }
        }

        public string ExportFolderPath()
        {
            return _folderPath;
        }

        private string BuildPartFilePath(int part)
        {
            string filename = part <= 0
                ? "session-" + _sessionId + ".jsonl"
                : "session-" + _sessionId + "-part" + part + ".jsonl";
            return Path.Combine(_folderPath, filename);
        }

        private void RefreshCurrentFileBytes()
        {
            try
            {
                if (File.Exists(_currentFilePath))
                {
                    FileInfo info = new FileInfo(_currentFilePath);
                    _currentFileBytes = info.Length;
                }
            }
            catch (Exception)
            {
                _currentFileBytes = 0;
            }
        }

        private void EnsureFolderAndPrune()
        {
            try
            {
                if (!Directory.Exists(_folderPath))
                {
                    Directory.CreateDirectory(_folderPath);
                    return;
                }

                DateTime cutoffUtc = DateTime.UtcNow.AddDays(-RetentionDays);
                DirectoryInfo dir = new DirectoryInfo(_folderPath);
                FileInfo[] files = dir.GetFiles("*.jsonl");

                List<FileInfo> remaining = new List<FileInfo>(files.Length);
                long totalBytes = 0;

                for (int i = 0; i < files.Length; i++)
                {
                    FileInfo f = files[i];
                    if (f.LastWriteTimeUtc < cutoffUtc)
                    {
                        try
                        {
                            f.Delete();
                            continue;
                        }
                        catch (Exception)
                        {
                            // Keep going safely if file is locked.
                        }
                    }

                    remaining.Add(f);
                    totalBytes += f.Length;
                }

                if (totalBytes > MaxFolderBytes)
                {
                    remaining.Sort((a, b) => a.LastWriteTimeUtc.CompareTo(b.LastWriteTimeUtc));
                    for (int i = 0; i < remaining.Count && totalBytes > MaxFolderBytes; i++)
                    {
                        FileInfo oldest = remaining[i];
                        long len = oldest.Length;
                        try
                        {
                            oldest.Delete();
                            totalBytes -= len;
                        }
                        catch (Exception)
                        {
                            // Keep going safely.
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Telemetry] Falha ao aplicar retencao de logs: " + ex.Message);
            }
        }
    }
}
