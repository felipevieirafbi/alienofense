using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace ChronoCoalition.Core.Telemetry
{
    public static class TelemetryAllowlist
    {
        public const string SchemaVersion = "1.0.0";
        public const int MaxStringLength = 128;
        public const int MaxCollectionLength = 32;

        private static readonly string[] CanonicalEvents =
        {
            "session_started",
            "session_ended",
            "base_station_interacted",
            "weapon_upgraded",
            "hero_unlocked",
            "run_started",
            "wave_spawned",
            "tower_destroyed",
            "player_damaged",
            "anchor_damaged",
            "retreat_triggered",
            "run_ended",
            "draft_offered",
            "draft_picked",
            "era_event_triggered",
            "era_event_resolved",
            "free_bait_skin_unlocked",
            "cosmetic_shop_opened",
            "friend_rank_viewed"
        };

        private static readonly HashSet<string> AllowedEventSet =
            new HashSet<string>(CanonicalEvents, StringComparer.Ordinal);

        public static readonly IReadOnlyCollection<string> AllowedEvents =
            Array.AsReadOnly(CanonicalEvents);

        private static readonly HashSet<string> ForbiddenExactKeys =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "email",
                "e_mail",
                "name",
                "nome",
                "full_name",
                "first_name",
                "last_name",
                "username",
                "user_name",
                "nickname",
                "nick",
                "apelido",
                "ip",
                "ip_address",
                "ipv4",
                "ipv6",
                "path",
                "filepath",
                "file_path",
                "dirpath",
                "dir_path",
                "directory",
                "phone",
                "telefone",
                "device_id",
                "deviceuniqueidentifier",
                "serial",
                "serial_number",
                "mac",
                "mac_address",
                "imei",
                "advertising_id",
                "token",
                "access_token",
                "auth_token",
                "secret",
                "password",
                "senha",
                "cookie",
                "api_key",
                "apikey",
                "chat",
                "message",
                "mensagem",
                "gps",
                "lat",
                "lon",
                "latitude",
                "longitude",
                "cep",
                "address",
                "endereco"
            };

        private static readonly HashSet<string> ForbiddenKeyTokens =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "email",
                "name",
                "nome",
                "username",
                "nickname",
                "nick",
                "apelido",
                "ip",
                "ipv4",
                "ipv6",
                "path",
                "filepath",
                "phone",
                "telefone",
                "serial",
                "mac",
                "imei",
                "token",
                "secret",
                "password",
                "senha",
                "cookie",
                "apikey",
                "chat",
                "message",
                "mensagem",
                "gps",
                "cep",
                "address",
                "endereco"
            };

        private static readonly char[] KeySeparators = { '_', '-', '.', '/' };

        private static readonly Regex EmailPattern =
            new Regex(@"[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}", RegexOptions.CultureInvariant);

        private static readonly Regex Ipv4Pattern =
            new Regex(@"\b(?:(?:25[0-5]|2[0-4]\d|1?\d?\d)\.){3}(?:25[0-5]|2[0-4]\d|1?\d?\d)\b", RegexOptions.CultureInvariant);

        private static readonly Regex OsUserPathPattern =
            new Regex(@"([A-Za-z]:[/\\]Users[/\\]|/Users/|/home/[^/\s]+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static readonly Regex SecretTokenPattern =
            new Regex(@"(?:Bearer\s+[A-Za-z0-9\-_.=]+|AIza[0-9A-Za-z\-_]{10,}|sk-[0-9A-Za-z\-_]{10,}|ghp_[0-9A-Za-z]{20,})", RegexOptions.CultureInvariant);

        private static readonly Regex MacAddressPattern =
            new Regex(@"\b(?:[0-9A-Fa-f]{2}[:-]){5}[0-9A-Fa-f]{2}\b", RegexOptions.CultureInvariant);

        private static readonly IReadOnlyDictionary<string, object> EmptyPayload =
            new ReadOnlyDictionary<string, object>(new Dictionary<string, object>(0));

        public static bool IsEventAllowed(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                return false;
            }

            return AllowedEventSet.Contains(eventName);
        }

        public static bool IsForbiddenKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return true;
            }

            string trimmed = key.Trim();
            if (ForbiddenExactKeys.Contains(trimmed))
            {
                return true;
            }

            string[] tokens = trimmed.Split(KeySeparators, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tokens.Length; i++)
            {
                if (ForbiddenKeyTokens.Contains(tokens[i]))
                {
                    return true;
                }
            }

            return false;
        }

        public static IReadOnlyDictionary<string, object> SanitizePayload(string eventName, IDictionary<string, object> raw)
        {
            if (!IsEventAllowed(eventName) || raw == null || raw.Count == 0)
            {
                return EmptyPayload;
            }

            Dictionary<string, object> sanitized = new Dictionary<string, object>(raw.Count);
            foreach (KeyValuePair<string, object> kvp in raw)
            {
                if (IsForbiddenKey(kvp.Key))
                {
                    continue;
                }

                object safeValue;
                if (TrySanitizeValue(kvp.Value, out safeValue))
                {
                    sanitized[kvp.Key.Trim()] = safeValue;
                }
            }

            if (sanitized.Count == 0)
            {
                return EmptyPayload;
            }

            return new ReadOnlyDictionary<string, object>(sanitized);
        }

        private static bool TrySanitizeValue(object value, out object sanitized)
        {
            if (value == null)
            {
                sanitized = null;
                return true;
            }

            if (TrySanitizeScalar(value, out sanitized))
            {
                return true;
            }

            // Rejeita dicionarios ou objetos arbitrarios; permite apenas colecoes simples
            if (value is IDictionary)
            {
                sanitized = null;
                return false;
            }

            IEnumerable enumerable = value as IEnumerable;
            if (enumerable != null)
            {
                List<object> list = new List<object>();
                foreach (object item in enumerable)
                {
                    if (list.Count >= MaxCollectionLength)
                    {
                        break;
                    }

                    object safeItem;
                    if (item == null || !TrySanitizeScalar(item, out safeItem))
                    {
                        sanitized = null;
                        return false;
                    }

                    list.Add(safeItem);
                }

                sanitized = list.AsReadOnly();
                return true;
            }

            sanitized = null;
            return false;
        }

        private static bool TrySanitizeScalar(object value, out object sanitized)
        {
            if (value is bool)
            {
                sanitized = value;
                return true;
            }

            if (value is int || value is long)
            {
                sanitized = value;
                return true;
            }

            if (value is short || value is byte || value is sbyte || value is ushort)
            {
                sanitized = Convert.ToInt32(value);
                return true;
            }

            if (value is uint)
            {
                sanitized = Convert.ToInt64(value);
                return true;
            }

            if (value is float)
            {
                float f = (float)value;
                if (float.IsNaN(f) || float.IsInfinity(f))
                {
                    sanitized = null;
                    return false;
                }

                sanitized = f;
                return true;
            }

            if (value is double)
            {
                double d = (double)value;
                if (double.IsNaN(d) || double.IsInfinity(d))
                {
                    sanitized = null;
                    return false;
                }

                sanitized = d;
                return true;
            }

            string str = value as string;
            if (str != null)
            {
                if (str.Length > MaxStringLength)
                {
                    str = str.Substring(0, MaxStringLength);
                }

                if (ContainsPiiPattern(str))
                {
                    sanitized = null;
                    return false;
                }

                sanitized = str;
                return true;
            }

            sanitized = null;
            return false;
        }

        private static bool ContainsPiiPattern(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            return EmailPattern.IsMatch(value) ||
                   Ipv4Pattern.IsMatch(value) ||
                   OsUserPathPattern.IsMatch(value) ||
                   SecretTokenPattern.IsMatch(value) ||
                   MacAddressPattern.IsMatch(value);
        }
    }
}
