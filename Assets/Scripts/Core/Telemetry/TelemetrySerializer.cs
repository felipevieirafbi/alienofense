using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ChronoCoalition.Core.Telemetry
{
    public static class TelemetrySerializer
    {
        public static string ToJsonLine(in TelemetryEvent evt)
        {
            StringBuilder sb = new StringBuilder(256);
            sb.Append('{');

            AppendStringField(sb, "schema_version", evt.SchemaVersion, false);
            AppendStringField(sb, "event_id", evt.EventId, true);
            AppendStringField(sb, "event_name", evt.EventName, true);
            AppendStringField(sb, "ts_utc", evt.TsUtc, true);
            AppendStringField(sb, "session_id", evt.SessionId, true);
            AppendStringField(sb, "anon_player_id", evt.AnonPlayerId, true);
            AppendStringField(sb, "build_version", evt.BuildVersion, true);
            AppendStringField(sb, "mode", evt.Mode, true);
            AppendStringField(sb, "era_id", evt.EraId, true);
            AppendStringField(sb, "hero_id", evt.HeroId, true);
            AppendStringField(sb, "platform", evt.Platform, true);

            sb.Append(",\"payload\":");
            AppendPayloadObject(sb, evt.Payload);

            sb.Append('}');
            return sb.ToString();
        }

        private static void AppendStringField(StringBuilder sb, string key, string value, bool leadingComma)
        {
            if (leadingComma)
            {
                sb.Append(',');
            }

            AppendEscapedString(sb, key);
            sb.Append(':');
            if (value == null)
            {
                sb.Append("null");
            }
            else
            {
                AppendEscapedString(sb, value);
            }
        }

        private static void AppendPayloadObject(StringBuilder sb, IReadOnlyDictionary<string, object> payload)
        {
            sb.Append('{');
            if (payload != null && payload.Count > 0)
            {
                bool first = true;
                foreach (KeyValuePair<string, object> kvp in payload)
                {
                    if (!first)
                    {
                        sb.Append(',');
                    }

                    first = false;
                    AppendEscapedString(sb, kvp.Key);
                    sb.Append(':');
                    AppendValue(sb, kvp.Value);
                }
            }

            sb.Append('}');
        }

        private static void AppendValue(StringBuilder sb, object value)
        {
            if (value == null)
            {
                sb.Append("null");
                return;
            }

            if (value is bool)
            {
                sb.Append((bool)value ? "true" : "false");
                return;
            }

            if (value is int)
            {
                sb.Append(((int)value).ToString(CultureInfo.InvariantCulture));
                return;
            }

            if (value is long)
            {
                sb.Append(((long)value).ToString(CultureInfo.InvariantCulture));
                return;
            }

            if (value is float)
            {
                float f = (float)value;
                if (float.IsNaN(f) || float.IsInfinity(f))
                {
                    sb.Append("null");
                }
                else
                {
                    sb.Append(f.ToString("G9", CultureInfo.InvariantCulture));
                }

                return;
            }

            if (value is double)
            {
                double d = (double)value;
                if (double.IsNaN(d) || double.IsInfinity(d))
                {
                    sb.Append("null");
                }
                else
                {
                    sb.Append(d.ToString("G17", CultureInfo.InvariantCulture));
                }

                return;
            }

            string str = value as string;
            if (str != null)
            {
                AppendEscapedString(sb, str);
                return;
            }

            IEnumerable enumerable = value as IEnumerable;
            if (enumerable != null)
            {
                sb.Append('[');
                bool first = true;
                foreach (object item in enumerable)
                {
                    if (!first)
                    {
                        sb.Append(',');
                    }

                    first = false;
                    AppendValue(sb, item);
                }

                sb.Append(']');
                return;
            }

            sb.Append("null");
        }

        private static void AppendEscapedString(StringBuilder sb, string value)
        {
            sb.Append('"');
            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                    char c = value[i];
                    switch (c)
                    {
                        case '"':
                            sb.Append("\\\"");
                            break;
                        case '\\':
                            sb.Append("\\\\");
                            break;
                        case '\b':
                            sb.Append("\\b");
                            break;
                        case '\f':
                            sb.Append("\\f");
                            break;
                        case '\n':
                            sb.Append("\\n");
                            break;
                        case '\r':
                            sb.Append("\\r");
                            break;
                        case '\t':
                            sb.Append("\\t");
                            break;
                        default:
                            if (c < 0x20)
                            {
                                sb.Append("\\u");
                                sb.Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                            }
                            else
                            {
                                sb.Append(c);
                            }

                            break;
                    }
                }
            }

            sb.Append('"');
        }
    }
}
