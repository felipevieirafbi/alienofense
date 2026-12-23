using System;
using System.Globalization;

namespace ChronoCoalition.Core
{
    public enum GemShape
    {
        Hexagon = 0,
        Triangle = 1,
        Teardrop = 2,
        Square = 3,
        Oval = 4,
        Diamond = 5
    }

    public readonly struct RaceDefinition
    {
        public readonly string Id;
        public readonly string DisplayName;
        public readonly string Role;
        public readonly string Verb;
        public readonly string ClockPosition;
        public readonly string GemName;
        public readonly string HexColor;
        public readonly GemShape GemShape;
        public readonly float MoveSpeed;
        public readonly float HeightMeters;
        public readonly float ColliderRadius;
        public readonly bool Floats;
        public readonly int UnlockCostFragments;
        public readonly string UnlockLabel;
        public readonly int[] Stats0To10;
        public readonly string SpecialStatLabel;

        public RaceDefinition(
            string id,
            string displayName,
            string role,
            string verb,
            string clockPosition,
            string gemName,
            string hexColor,
            GemShape gemShape,
            float moveSpeed,
            float heightMeters,
            float colliderRadius,
            bool floats,
            int unlockCostFragments,
            string unlockLabel,
            int[] stats0To10,
            string specialStatLabel)
        {
            Id = id;
            DisplayName = displayName;
            Role = role;
            Verb = verb;
            ClockPosition = clockPosition;
            GemName = gemName;
            HexColor = hexColor;
            GemShape = gemShape;
            MoveSpeed = moveSpeed;
            HeightMeters = heightMeters;
            ColliderRadius = colliderRadius;
            Floats = floats;
            UnlockCostFragments = unlockCostFragments;
            UnlockLabel = unlockLabel;
            Stats0To10 = stats0To10 != null ? (int[])stats0To10.Clone() : new int[6];
            SpecialStatLabel = specialStatLabel;
        }
    }

    public static class BiblePalette
    {
        public const string BgNightHex = "#0B1026";
        public const string PanelNavyHex = "#151B3D";
        public const string BorderSlateHex = "#2A3566";
        public const string TextPrimaryHex = "#F4F7FF";
        public const string TextSecondaryHex = "#A9B4D8";
        public const string ActionLimeHex = "#A6E22E";
        public const string DangerOrangeHex = "#FF7043";
        public const string GoldRewardHex = "#FFC94D";
        public const string TemporalVioletHex = "#8B7CFF";

        public const string GreyHex = "#38B6FF";
        public const string ReptilianoHex = "#FFB02E";
        public const string ArcturianoHex = "#7FE7DC";
        public const string AnunakiHex = "#D9A441";
        public const string MantisHex = "#A6E22E";
        public const string NordicoHex = "#8B7CFF";

        // Ordem horaria 12h -> 10h; Stats: [Vida, Dano, Vel., Alcance, Especial, Construcao]
        public static readonly RaceDefinition[] Races =
        {
            new RaceDefinition(
                "grey",
                "GREY",
                "Controlador",
                "CONTROLAR",
                "12h",
                "Safira pulso",
                GreyHex,
                GemShape.Hexagon,
                6.0f,
                1.45f,
                0.45f,
                true,
                0,
                "Grátis (inicial)",
                new[] { 3, 4, 6, 8, 10, 5 },
                "Controle"),
            new RaceDefinition(
                "reptiliano",
                "REPTILIANO",
                "Tanque",
                "SEGURAR",
                "2h",
                "Âmbar de guerra",
                ReptilianoHex,
                GemShape.Triangle,
                4.8f,
                2.25f,
                0.72f,
                false,
                0,
                "Rotação semanal",
                new[] { 10, 7, 4, 2, 5, 4 },
                "Controle"),
            new RaceDefinition(
                "arcturiano",
                "ARCTURIANO",
                "Suporte",
                "SUSTENTAR",
                "4h",
                "Opala de luz",
                ArcturianoHex,
                GemShape.Teardrop,
                5.5f,
                2.00f,
                0.50f,
                true,
                1200,
                "1.200 Fragmentos",
                new[] { 5, 3, 5, 7, 10, 6 },
                "Cura"),
            new RaceDefinition(
                "anunaki",
                "ANUNAKI",
                "Engenheiro de Cerco",
                "CONSTRUIR",
                "6h",
                "Topázio de fundação",
                AnunakiHex,
                GemShape.Square,
                4.5f,
                2.55f,
                0.85f,
                false,
                1200,
                "1.200 Fragmentos",
                new[] { 7, 5, 3, 4, 10, 10 },
                "Reparo"),
            new RaceDefinition(
                "mantis",
                "MANTIS",
                "Enxame",
                "MULTIPLICAR",
                "8h",
                "Peridoto vivo",
                MantisHex,
                GemShape.Oval,
                7.8f,
                1.75f,
                0.50f,
                false,
                1600,
                "1.600 Fragmentos",
                new[] { 4, 8, 10, 2, 10, 3 },
                "Enxame"),
            new RaceDefinition(
                "nordico",
                "NÓRDICO",
                "Atirador de Precisão",
                "APAGAR",
                "10h",
                "Ametista aurora",
                NordicoHex,
                GemShape.Diamond,
                6.2f,
                1.95f,
                0.48f,
                false,
                1600,
                "1.600 Fragmentos",
                new[] { 4, 9, 6, 10, 10, 4 },
                "Precisão")
        };

        public static RaceDefinition FindRace(string id)
        {
            RaceDefinition found;
            return TryFindRace(id, out found) ? found : Races[0];
        }

        public static bool TryFindRace(string id, out RaceDefinition race)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                string trimmed = id.Trim();
                for (int i = 0; i < Races.Length; i++)
                {
                    if (string.Equals(Races[i].Id, trimmed, StringComparison.OrdinalIgnoreCase))
                    {
                        race = Races[i];
                        return true;
                    }
                }
            }

            race = default(RaceDefinition);
            return false;
        }

        public static bool HexToRgb(string hex, out float r, out float g, out float b)
        {
            r = 0f;
            g = 0f;
            b = 0f;

            if (string.IsNullOrWhiteSpace(hex))
            {
                return false;
            }

            string clean = hex.Trim();
            if (clean[0] == '#')
            {
                clean = clean.Substring(1);
            }

            if (clean.Length != 6 && clean.Length != 8)
            {
                return false;
            }

            int rByte;
            int gByte;
            int bByte;
            if (!int.TryParse(clean.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out rByte) ||
                !int.TryParse(clean.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out gByte) ||
                !int.TryParse(clean.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out bByte))
            {
                return false;
            }

            if (clean.Length == 8)
            {
                int aByte;
                if (!int.TryParse(clean.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out aByte))
                {
                    return false;
                }
            }

            r = rByte / 255f;
            g = gByte / 255f;
            b = bByte / 255f;
            return true;
        }
    }
}
