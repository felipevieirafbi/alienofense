using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ChronoCoalition.Core.Telemetry
{
    public readonly struct TelemetryEvent
    {
        private static readonly IReadOnlyDictionary<string, object> EmptyPayload =
            new ReadOnlyDictionary<string, object>(new Dictionary<string, object>(0));

        public readonly string SchemaVersion;
        public readonly string EventId;
        public readonly string EventName;
        public readonly string TsUtc;
        public readonly string SessionId;
        public readonly string AnonPlayerId;
        public readonly string BuildVersion;
        public readonly string Mode;
        public readonly string EraId;
        public readonly string HeroId;
        public readonly string Platform;
        public readonly IReadOnlyDictionary<string, object> Payload;

        public TelemetryEvent(
            string schemaVersion,
            string eventId,
            string eventName,
            string tsUtc,
            string sessionId,
            string anonPlayerId,
            string buildVersion,
            string mode,
            string eraId,
            string heroId,
            string platform,
            IReadOnlyDictionary<string, object> payload)
        {
            SchemaVersion = schemaVersion;
            EventId = eventId;
            EventName = eventName;
            TsUtc = tsUtc;
            SessionId = sessionId;
            AnonPlayerId = anonPlayerId;
            BuildVersion = buildVersion;
            Mode = mode;
            EraId = eraId;
            HeroId = heroId;
            Platform = platform;
            Payload = ClonePayload(payload);
        }

        private static IReadOnlyDictionary<string, object> ClonePayload(IReadOnlyDictionary<string, object> source)
        {
            if (source == null || source.Count == 0)
            {
                return EmptyPayload;
            }

            Dictionary<string, object> copy = new Dictionary<string, object>(source.Count);
            foreach (KeyValuePair<string, object> kvp in source)
            {
                copy[kvp.Key] = CloneValue(kvp.Value);
            }

            return new ReadOnlyDictionary<string, object>(copy);
        }

        private static object CloneValue(object value)
        {
            if (value == null || value is string || value is bool || value is int || value is long || value is float || value is double)
            {
                return value;
            }

            IEnumerable enumerable = value as IEnumerable;
            if (enumerable != null)
            {
                List<object> items = new List<object>();
                foreach (object item in enumerable)
                {
                    items.Add(item);
                }

                return items.AsReadOnly();
            }

            return value;
        }
    }
}
