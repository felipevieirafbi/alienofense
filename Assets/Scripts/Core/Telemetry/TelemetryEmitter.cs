using System;
using System.Collections.Generic;
using System.Globalization;

namespace ChronoCoalition.Core.Telemetry
{
    public sealed class TelemetryEmitter
    {
        public const double DamageThrottleWindowSeconds = 2.0;

        private static readonly DateTime UnixEpochUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private static readonly HashSet<string> AllowedModes =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "solo", "hub", "coop", "versus" };

        private readonly ITimeProvider _time;
        private readonly string _buildVersion;
        private readonly string _platform;
        private readonly Dictionary<DamageBucketKey, DamageBucket> _pendingDamage;

        private ITelemetrySink _sink;

        public TelemetryEmitter(
            ITelemetrySink sink,
            ITimeProvider time,
            string sessionId,
            string anonPlayerId,
            string buildVersion,
            string platform)
        {
            _sink = sink ?? NullTelemetrySink.Instance;
            _time = time ?? SystemTimeProvider.Instance;
            SessionId = string.IsNullOrWhiteSpace(sessionId) ? Guid.NewGuid().ToString("D") : sessionId.Trim();
            AnonPlayerId = string.IsNullOrWhiteSpace(anonPlayerId) ? Guid.NewGuid().ToString("D") : anonPlayerId.Trim();
            _buildVersion = string.IsNullOrWhiteSpace(buildVersion) ? "0.1.0-greybox" : buildVersion.Trim();
            _platform = string.IsNullOrWhiteSpace(platform) ? "unknown" : platform.Trim();
            DefaultMode = "solo";
            CurrentEraId = null;
            CurrentHeroId = null;
            _pendingDamage = new Dictionary<DamageBucketKey, DamageBucket>();
        }

        public bool IsEnabled
        {
            get { return _sink != null && _sink.IsEnabled; }
        }

        public string SessionId { get; private set; }
        public string AnonPlayerId { get; private set; }
        public string DefaultMode { get; private set; }
        public string CurrentEraId { get; private set; }
        public string CurrentHeroId { get; private set; }
        public int DroppedByErrorCount { get; private set; }

        public void SetSink(ITelemetrySink sink)
        {
            ITelemetrySink next = sink ?? NullTelemetrySink.Instance;
            if (!next.IsEnabled)
            {
                _pendingDamage.Clear();
            }

            _sink = next;
        }

        public void SetContext(string mode, string eraId, string heroId)
        {
            if (!string.IsNullOrWhiteSpace(mode))
            {
                string trimmed = mode.Trim().ToLowerInvariant();
                DefaultMode = AllowedModes.Contains(trimmed) ? trimmed : "solo";
            }

            CurrentEraId = string.IsNullOrWhiteSpace(eraId) ? null : eraId.Trim();
            CurrentHeroId = string.IsNullOrWhiteSpace(heroId) ? null : heroId.Trim();
        }

        public void RotateAnonPlayerId(string newId)
        {
            AnonPlayerId = string.IsNullOrWhiteSpace(newId) ? Guid.NewGuid().ToString("D") : newId.Trim();
        }

        public void Track(string eventName, IDictionary<string, object> payload = null)
        {
            if (!IsEnabled || !TelemetryAllowlist.IsEventAllowed(eventName))
            {
                return;
            }

            if (string.Equals(eventName, "run_ended", StringComparison.Ordinal))
            {
                FlushPendingDamage(true);
            }

            EmitInternal(eventName, payload);

            if (string.Equals(eventName, "run_ended", StringComparison.Ordinal))
            {
                SafeFlushSink();
            }
        }

        public void TrackDamaged(
            string eventName,
            string targetType,
            string sourceType,
            float damage,
            float hpAfter,
            bool isLethal)
        {
            if (!IsEnabled)
            {
                return;
            }

            if (!string.Equals(eventName, "player_damaged", StringComparison.Ordinal) &&
                !string.Equals(eventName, "anchor_damaged", StringComparison.Ordinal))
            {
                return;
            }

            string normalizedTarget = string.IsNullOrWhiteSpace(targetType) ? "unknown" : targetType.Trim();
            string normalizedSource = string.IsNullOrWhiteSpace(sourceType) ? "unknown" : sourceType.Trim();
            float clampedDamage = (float.IsNaN(damage) || float.IsInfinity(damage) || damage < 0f) ? 0f : damage;
            float clampedHp = (float.IsNaN(hpAfter) || float.IsInfinity(hpAfter)) ? 0f : hpAfter;

            double nowSeconds = GetNowSeconds();
            DamageBucketKey key = new DamageBucketKey(eventName, normalizedTarget, normalizedSource);

            DamageBucket bucket;
            if (_pendingDamage.TryGetValue(key, out bucket))
            {
                if ((nowSeconds - bucket.StartSeconds) >= DamageThrottleWindowSeconds)
                {
                    EmitDamageBucket(key, bucket, nowSeconds);
                    bucket = new DamageBucket(nowSeconds, clampedDamage, clampedHp, isLethal);
                }
                else
                {
                    bucket.DamageTotal += clampedDamage;
                    bucket.HitCount += 1;
                    bucket.HpAfter = clampedHp;
                    bucket.IsLethal = bucket.IsLethal || isLethal;
                    bucket.LastSeconds = nowSeconds;
                }
            }
            else
            {
                bucket = new DamageBucket(nowSeconds, clampedDamage, clampedHp, isLethal);
            }

            if (bucket.IsLethal)
            {
                _pendingDamage.Remove(key);
                EmitDamageBucket(key, bucket, nowSeconds);
            }
            else
            {
                _pendingDamage[key] = bucket;
            }
        }

        public void FlushPendingDamage(bool force = true)
        {
            if (!IsEnabled)
            {
                _pendingDamage.Clear();
                return;
            }

            if (_pendingDamage.Count == 0)
            {
                return;
            }

            double nowSeconds = GetNowSeconds();
            List<DamageBucketKey> toFlush = null;

            foreach (KeyValuePair<DamageBucketKey, DamageBucket> kvp in _pendingDamage)
            {
                if (force || (nowSeconds - kvp.Value.StartSeconds) >= DamageThrottleWindowSeconds)
                {
                    if (toFlush == null)
                    {
                        toFlush = new List<DamageBucketKey>();
                    }

                    toFlush.Add(kvp.Key);
                }
            }

            if (toFlush == null)
            {
                return;
            }

            for (int i = 0; i < toFlush.Count; i++)
            {
                DamageBucketKey key = toFlush[i];
                DamageBucket bucket = _pendingDamage[key];
                _pendingDamage.Remove(key);
                EmitDamageBucket(key, bucket, nowSeconds);
            }
        }

        public void Flush()
        {
            if (!IsEnabled)
            {
                _pendingDamage.Clear();
                return;
            }

            FlushPendingDamage(true);
            SafeFlushSink();
        }

        public bool ShouldAutoRotate(long createdUnixSeconds, int maxAgeDays = 30)
        {
            if (maxAgeDays <= 0)
            {
                return true;
            }

            long maxAgeSeconds = (long)maxAgeDays * 86400L;
            long now = _time.UnixSecondsNow;
            return (now - createdUnixSeconds) >= maxAgeSeconds;
        }

        private void EmitDamageBucket(DamageBucketKey key, DamageBucket bucket, double nowSeconds)
        {
            double windowSeconds = Math.Max(0.0, nowSeconds - bucket.StartSeconds);
            Dictionary<string, object> payload = new Dictionary<string, object>(7)
            {
                { "source_type", key.SourceType },
                { "damage_total", Math.Round((double)bucket.DamageTotal, 3) },
                { "hit_count", bucket.HitCount },
                { "hp_after", Math.Round((double)bucket.HpAfter, 3) },
                { "is_lethal", bucket.IsLethal },
                { "window_s", Math.Round(windowSeconds, 3) }
            };

            if (string.Equals(key.EventName, "anchor_damaged", StringComparison.Ordinal))
            {
                payload["target_type"] = key.TargetType;
            }

            EmitInternal(key.EventName, payload);
        }

        private void EmitInternal(string eventName, IDictionary<string, object> rawPayload)
        {
            if (!IsEnabled)
            {
                return;
            }

            IReadOnlyDictionary<string, object> sanitized = TelemetryAllowlist.SanitizePayload(eventName, rawPayload);
            TelemetryEvent evt = new TelemetryEvent(
                TelemetryAllowlist.SchemaVersion,
                Guid.NewGuid().ToString("D"),
                eventName,
                FormatUtcIso8601(_time.UtcNow),
                SessionId,
                AnonPlayerId,
                _buildVersion,
                DefaultMode,
                CurrentEraId,
                CurrentHeroId,
                _platform,
                sanitized);

            try
            {
                _sink.Emit(in evt);
            }
            catch
            {
                DroppedByErrorCount += 1;
            }
        }

        private void SafeFlushSink()
        {
            try
            {
                _sink.Flush();
            }
            catch
            {
                DroppedByErrorCount += 1;
            }
        }

        private double GetNowSeconds()
        {
            DateTime utc = NormalizeUtc(_time.UtcNow);
            return (utc - UnixEpochUtc).TotalSeconds;
        }

        private static string FormatUtcIso8601(DateTime timestamp)
        {
            DateTime utc = NormalizeUtc(timestamp);
            return utc.ToString("yyyy-MM-ddTHH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
        }

        private static DateTime NormalizeUtc(DateTime timestamp)
        {
            return timestamp.Kind == DateTimeKind.Utc ? timestamp : timestamp.ToUniversalTime();
        }

        private readonly struct DamageBucketKey : IEquatable<DamageBucketKey>
        {
            public readonly string EventName;
            public readonly string TargetType;
            public readonly string SourceType;

            public DamageBucketKey(string eventName, string targetType, string sourceType)
            {
                EventName = eventName;
                TargetType = targetType;
                SourceType = sourceType;
            }

            public bool Equals(DamageBucketKey other)
            {
                return string.Equals(EventName, other.EventName, StringComparison.Ordinal) &&
                       string.Equals(TargetType, other.TargetType, StringComparison.Ordinal) &&
                       string.Equals(SourceType, other.SourceType, StringComparison.Ordinal);
            }

            public override bool Equals(object obj)
            {
                return obj is DamageBucketKey && Equals((DamageBucketKey)obj);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = EventName != null ? EventName.GetHashCode() : 0;
                    hash = (hash * 397) ^ (TargetType != null ? TargetType.GetHashCode() : 0);
                    hash = (hash * 397) ^ (SourceType != null ? SourceType.GetHashCode() : 0);
                    return hash;
                }
            }
        }

        private struct DamageBucket
        {
            public double StartSeconds;
            public double LastSeconds;
            public float DamageTotal;
            public int HitCount;
            public float HpAfter;
            public bool IsLethal;

            public DamageBucket(double startSeconds, float damage, float hpAfter, bool isLethal)
            {
                StartSeconds = startSeconds;
                LastSeconds = startSeconds;
                DamageTotal = damage;
                HitCount = 1;
                HpAfter = hpAfter;
                IsLethal = isLethal;
            }
        }
    }
}
