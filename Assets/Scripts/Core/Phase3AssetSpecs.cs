using System;

namespace ChronoCoalition.Core
{
    public readonly struct Phase3ModelSpec
    {
        public readonly string Id;
        public readonly string DisplayName;
        public readonly string Category;
        public readonly float TargetHeightMeters;
        public readonly float ColliderRadius;
        public readonly int Lod0MaxTris;
        public readonly int Lod1MaxTris;
        public readonly int MaxTextureSizeAndroid;
        public readonly float Lod0ScreenHeight;
        public readonly float Lod1ScreenHeight;
        public readonly string TargetAssetFolder;
        public readonly int BaseCreditCost;
        public readonly int RerollCreditCost;

        public Phase3ModelSpec(
            string id,
            string displayName,
            string category,
            float targetHeightMeters,
            float colliderRadius,
            int lod0MaxTris,
            int lod1MaxTris,
            int maxTextureSizeAndroid,
            float lod0ScreenHeight,
            float lod1ScreenHeight,
            string targetAssetFolder,
            int baseCreditCost,
            int rerollCreditCost)
        {
            Id = id;
            DisplayName = displayName;
            Category = category;
            TargetHeightMeters = targetHeightMeters;
            ColliderRadius = colliderRadius;
            Lod0MaxTris = lod0MaxTris;
            Lod1MaxTris = lod1MaxTris;
            MaxTextureSizeAndroid = maxTextureSizeAndroid;
            Lod0ScreenHeight = lod0ScreenHeight;
            Lod1ScreenHeight = lod1ScreenHeight;
            TargetAssetFolder = targetAssetFolder;
            BaseCreditCost = baseCreditCost;
            RerollCreditCost = rerollCreditCost;
        }
    }

    public static class Phase3AssetSpecs
    {
        public const float DefaultLod0ScreenHeight = 0.25f;
        public const float DefaultLod1ScreenHeight = 0.04f;

        public static readonly Phase3ModelSpec P1Grey = new Phase3ModelSpec(
            "P1_Grey",
            "Grey (Controlador)",
            "Heroes",
            BiblePalette.Races[0].HeightMeters,
            BiblePalette.Races[0].ColliderRadius,
            12000,
            5500,
            1024,
            DefaultLod0ScreenHeight,
            DefaultLod1ScreenHeight,
            "Assets/Art/Models/Heroes/Grey/",
            50,
            80);

        public static readonly Phase3ModelSpec P2Clubman = new Phase3ModelSpec(
            "P2_Clubman",
            "Homem de Clava (Era 1)",
            "Enemies",
            1.70f,
            0.45f,
            4500,
            1800,
            512,
            DefaultLod0ScreenHeight,
            DefaultLod1ScreenHeight,
            "Assets/Art/Models/Enemies/Era01/Clubman/",
            46,
            76);

        public static readonly Phase3ModelSpec P3Slinger = new Phase3ModelSpec(
            "P3_Slinger",
            "Atirador de Estilingue (Era 1)",
            "Enemies",
            1.65f,
            0.42f,
            4500,
            1800,
            512,
            DefaultLod0ScreenHeight,
            DefaultLod1ScreenHeight,
            "Assets/Art/Models/Enemies/Era01/Slinger/",
            46,
            76);

        public static readonly Phase3ModelSpec P4Uga = new Phase3ModelSpec(
            "P4_Uga",
            "Uga, o Primeiro Teimoso (Era 1)",
            "Bosses",
            2.70f,
            0.85f,
            9500,
            4500,
            1024,
            DefaultLod0ScreenHeight,
            DefaultLod1ScreenHeight,
            "Assets/Art/Models/Bosses/Era01/Uga/",
            50,
            80);

        public static readonly Phase3ModelSpec P5Bonfire = new Phase3ModelSpec(
            "P5_Bonfire",
            "Grande Fogueira / Totens (T1-T3)",
            "Towers",
            8.00f,
            2.95f,
            7000,
            3000,
            1024,
            DefaultLod0ScreenHeight,
            DefaultLod1ScreenHeight,
            "Assets/Art/Models/Towers/Era01/Bonfire/",
            35,
            65);

        public static readonly Phase3ModelSpec[] Lote1Specs =
        {
            P1Grey,
            P2Clubman,
            P3Slinger,
            P4Uga,
            P5Bonfire
        };

        public static float ComputeUniformScaleFactor(float rawHeightMeters, float targetHeightMeters)
        {
            if (rawHeightMeters <= 0.0001f || targetHeightMeters <= 0.0001f)
            {
                return 1f;
            }

            return targetHeightMeters / rawHeightMeters;
        }

        public static float ComputePivotYOffset(float boundsMinY)
        {
            return -boundsMinY;
        }

        public static int SumLote1BaseCredits()
        {
            int total = 0;
            for (int i = 0; i < Lote1Specs.Length; i++)
            {
                total += Lote1Specs[i].BaseCreditCost;
            }
            return total;
        }

        public static int SumLote1RerollCredits()
        {
            int total = 0;
            for (int i = 0; i < Lote1Specs.Length; i++)
            {
                total += Lote1Specs[i].RerollCreditCost;
            }
            return total;
        }
    }
}
