using System;
using System.Collections.Generic;

namespace ChronoCoalition.Core
{
    /// <summary>
    /// Dados locais de progresso do jogador, compativeis com UnityEngine.JsonUtility e IL2CPP Android.
    /// Nao armazena PII, conta, nuvem, moeda, preco, FRAG. ou qualquer dado de monetizacao.
    /// </summary>
    [Serializable]
    public class LocalProgressData
    {
        public const int CurrentSchemaVersion = 1;
        public const string DefaultHeroId = "grey";
        public const string DefaultEraId = "era_01_primitiva";
        public const int MaxTowersPerRun = 3;

        public int SchemaVersion = CurrentSchemaVersion;
        public int TotalRuns;
        public int TotalVictories;
        public int TotalDefeats;
        public int TotalRetreats;
        public int TotalTowersDestroyed;
        public int TotalEnemiesContained;
        public int BestTowersDestroyed;
        public int BestAdvancePct;
        public float BestVictorySeconds;
        public string LastEraId = DefaultEraId;
        public string LastOutcome = "";
        public List<string> UnlockedHeroIds = new List<string>();
        public List<string> UnlockedEraIds = new List<string>();

        public static LocalProgressData CreateDefault()
        {
            LocalProgressData data = new LocalProgressData
            {
                SchemaVersion = CurrentSchemaVersion,
                TotalRuns = 0,
                TotalVictories = 0,
                TotalDefeats = 0,
                TotalRetreats = 0,
                TotalTowersDestroyed = 0,
                TotalEnemiesContained = 0,
                BestTowersDestroyed = 0,
                BestAdvancePct = 0,
                BestVictorySeconds = 0f,
                LastEraId = DefaultEraId,
                LastOutcome = string.Empty,
                UnlockedHeroIds = new List<string> { DefaultHeroId },
                UnlockedEraIds = new List<string> { DefaultEraId }
            };

            data.EnsureCanonicalDefaults();
            return data;
        }

        public void EnsureCanonicalDefaults()
        {
            if (SchemaVersion < CurrentSchemaVersion)
            {
                SchemaVersion = CurrentSchemaVersion;
            }

            if (TotalRuns < 0) TotalRuns = 0;
            if (TotalVictories < 0) TotalVictories = 0;
            if (TotalDefeats < 0) TotalDefeats = 0;
            if (TotalRetreats < 0) TotalRetreats = 0;
            if (TotalTowersDestroyed < 0) TotalTowersDestroyed = 0;
            if (TotalEnemiesContained < 0) TotalEnemiesContained = 0;

            BestTowersDestroyed = ClampInt(BestTowersDestroyed, 0, MaxTowersPerRun);
            BestAdvancePct = ClampInt(BestAdvancePct, 0, 100);

            if (float.IsNaN(BestVictorySeconds) || float.IsInfinity(BestVictorySeconds) || BestVictorySeconds < 0f)
            {
                BestVictorySeconds = 0f;
            }

            LastEraId = string.IsNullOrWhiteSpace(LastEraId) ? DefaultEraId : LastEraId.Trim();
            LastOutcome = string.IsNullOrWhiteSpace(LastOutcome) ? string.Empty : LastOutcome.Trim();

            UnlockedHeroIds = SanitizeIdList(UnlockedHeroIds, DefaultHeroId);
            UnlockedEraIds = SanitizeIdList(UnlockedEraIds, DefaultEraId);
        }

        public void RecordRunOutcome(
            string eraId,
            string outcome,
            int towersDestroyed,
            float progress01,
            int enemiesContained,
            float durationSeconds)
        {
            EnsureCanonicalDefaults();

            string safeEraId = string.IsNullOrWhiteSpace(eraId) ? DefaultEraId : eraId.Trim();
            string safeOutcome = string.IsNullOrWhiteSpace(outcome) ? string.Empty : outcome.Trim().ToLowerInvariant();
            int safeTowers = ClampInt(towersDestroyed, 0, MaxTowersPerRun);
            float safeProgress01 = SanitizeUnitFloat(progress01);
            int advancePct = ClampInt((int)Math.Round(safeProgress01 * 100f, MidpointRounding.AwayFromZero), 0, 100);
            int safeEnemies = enemiesContained > 0 ? enemiesContained : 0;
            float safeDuration = SanitizePositiveOrZeroFloat(durationSeconds);

            TotalRuns++;
            TotalTowersDestroyed += safeTowers;
            TotalEnemiesContained += safeEnemies;

            if (safeTowers > BestTowersDestroyed)
            {
                BestTowersDestroyed = safeTowers;
            }

            if (advancePct > BestAdvancePct)
            {
                BestAdvancePct = advancePct;
            }

            if (string.Equals(safeOutcome, "victory", StringComparison.Ordinal))
            {
                TotalVictories++;
                if (safeDuration > 0f && (BestVictorySeconds <= 0f || safeDuration < BestVictorySeconds))
                {
                    BestVictorySeconds = safeDuration;
                }
            }
            else if (string.Equals(safeOutcome, "defeat_hero", StringComparison.Ordinal)
                     || string.Equals(safeOutcome, "defeat_anchor", StringComparison.Ordinal))
            {
                TotalDefeats++;
            }
            else if (string.Equals(safeOutcome, "voluntary_retreat", StringComparison.Ordinal))
            {
                TotalRetreats++;
            }

            LastEraId = safeEraId;
            LastOutcome = safeOutcome;
        }

        public bool IsHeroUnlocked(string heroId)
        {
            return ContainsIgnoreCase(UnlockedHeroIds, heroId);
        }

        public bool IsEraUnlocked(string eraId)
        {
            return ContainsIgnoreCase(UnlockedEraIds, eraId);
        }

        private static List<string> SanitizeIdList(List<string> source, string requiredDefaultId)
        {
            List<string> sanitized = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (source != null)
            {
                for (int i = 0; i < source.Count; i++)
                {
                    string raw = source[i];
                    if (string.IsNullOrWhiteSpace(raw))
                    {
                        continue;
                    }

                    string trimmed = raw.Trim();
                    string canonical = string.Equals(trimmed, requiredDefaultId, StringComparison.OrdinalIgnoreCase)
                        ? requiredDefaultId
                        : trimmed;

                    if (seen.Add(canonical))
                    {
                        sanitized.Add(canonical);
                    }
                }
            }

            if (!seen.Contains(requiredDefaultId))
            {
                sanitized.Insert(0, requiredDefaultId);
            }

            return sanitized;
        }

        private static bool ContainsIgnoreCase(List<string> list, string targetId)
        {
            if (list == null || string.IsNullOrWhiteSpace(targetId))
            {
                return false;
            }

            string trimmed = targetId.Trim();
            for (int i = 0; i < list.Count; i++)
            {
                string item = list[i];
                if (!string.IsNullOrWhiteSpace(item)
                    && string.Equals(item.Trim(), trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static int ClampInt(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private static float SanitizeUnitFloat(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value < 0f)
            {
                return 0f;
            }

            if (value > 1f)
            {
                return 1f;
            }

            return value;
        }

        private static float SanitizePositiveOrZeroFloat(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value <= 0f)
            {
                return 0f;
            }

            return value;
        }
    }
}
