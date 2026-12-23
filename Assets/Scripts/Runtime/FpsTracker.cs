using System.Collections.Generic;
using UnityEngine;

namespace ChronoCoalition.Runtime
{
    public struct FpsStatsSnapshot
    {
        public float CurrentFps;
        public float MinFps;
        public float AvgFps;
        public float P95FrameMs;
        public float MaxFrameMs;
        public int SampleCount;
    }

    public class FpsTracker
    {
        private const int RollingWindowSize = 30;
        private const int MaxStoredFrameSamples = 1200;

        private readonly float[] _rollingMs = new float[RollingWindowSize];
        private readonly List<float> _sceneFrameMs = new List<float>(256);

        private int _rollingIndex;
        private int _rollingCount;
        private int _sceneRingIndex;
        private int _totalSceneFrames;
        private float _sceneSumMs;
        private float _sceneMaxMs;
        private float _sceneMinMs = float.MaxValue;

        public float CurrentFps { get; private set; }
        public float MinFps { get; private set; }
        public float AvgFps { get; private set; }
        public float P95FrameMs { get; private set; }
        public float MaxFrameMs { get; private set; }
        public int SampleCount => _sceneFrameMs.Count;

        public void RecordFrame(float unscaledDeltaTime)
        {
            if (unscaledDeltaTime <= 0.0001f || unscaledDeltaTime > 2.0f)
            {
                return;
            }

            float frameMs = unscaledDeltaTime * 1000f;

            _rollingMs[_rollingIndex] = frameMs;
            _rollingIndex = (_rollingIndex + 1) % RollingWindowSize;
            if (_rollingCount < RollingWindowSize)
            {
                _rollingCount++;
            }

            float rollingSum = 0f;
            for (int i = 0; i < _rollingCount; i++)
            {
                rollingSum += _rollingMs[i];
            }
            float avgRollingMs = rollingSum / _rollingCount;
            CurrentFps = avgRollingMs > 0.0001f ? 1000f / avgRollingMs : 0f;

            if (_sceneFrameMs.Count < MaxStoredFrameSamples)
            {
                _sceneFrameMs.Add(frameMs);
            }
            else
            {
                _sceneFrameMs[_sceneRingIndex] = frameMs;
                _sceneRingIndex = (_sceneRingIndex + 1) % MaxStoredFrameSamples;
            }

            _totalSceneFrames++;
            _sceneSumMs += frameMs;
            if (frameMs > _sceneMaxMs)
            {
                _sceneMaxMs = frameMs;
            }
            if (frameMs < _sceneMinMs)
            {
                _sceneMinMs = frameMs;
            }

            float avgSceneMs = _totalSceneFrames > 0 ? (_sceneSumMs / _totalSceneFrames) : 0f;
            AvgFps = avgSceneMs > 0.0001f ? 1000f / avgSceneMs : 0f;
            MaxFrameMs = _sceneMaxMs;
            MinFps = _sceneMaxMs > 0.0001f ? 1000f / _sceneMaxMs : 0f;
        }

        public FpsStatsSnapshot GetSnapshot()
        {
            float p95 = ComputePercentileMs(0.95f);
            P95FrameMs = p95;

            FpsStatsSnapshot snapshot = new FpsStatsSnapshot();
            snapshot.CurrentFps = CurrentFps;
            snapshot.MinFps = MinFps;
            snapshot.AvgFps = AvgFps;
            snapshot.P95FrameMs = p95;
            snapshot.MaxFrameMs = MaxFrameMs;
            snapshot.SampleCount = _sceneFrameMs.Count;
            return snapshot;
        }

        public void ResetSceneStats()
        {
            _sceneFrameMs.Clear();
            _sceneRingIndex = 0;
            _totalSceneFrames = 0;
            _sceneSumMs = 0f;
            _sceneMaxMs = 0f;
            _sceneMinMs = float.MaxValue;
            _rollingIndex = 0;
            _rollingCount = 0;
            CurrentFps = 0f;
            MinFps = 0f;
            AvgFps = 0f;
            P95FrameMs = 0f;
            MaxFrameMs = 0f;
        }

        private float ComputePercentileMs(float percentile)
        {
            int count = _sceneFrameMs.Count;
            if (count == 0)
            {
                return 0f;
            }

            List<float> sorted = new List<float>(_sceneFrameMs);
            sorted.Sort();
            int index = Mathf.Clamp(Mathf.CeilToInt(percentile * count) - 1, 0, count - 1);
            return sorted[index];
        }
    }
}
