namespace ChronoCoalition.Core
{
    public readonly struct MapPoint3
    {
        public readonly string Id;
        public readonly string Label;
        public readonly float X;
        public readonly float Y;
        public readonly float Z;
        public readonly float Radius;

        public MapPoint3(string id, string label, float x, float y, float z, float radius)
        {
            Id = id;
            Label = label;
            X = x;
            Y = y;
            Z = z;
            Radius = radius;
        }
    }

    public readonly struct TowerSpec
    {
        public readonly string Id;
        public readonly string Label;
        public readonly float X;
        public readonly float Y;
        public readonly float Z;
        public readonly float Diameter;
        public readonly float Height;
        public readonly float MaxHp;

        public TowerSpec(string id, string label, float x, float y, float z, float diameter, float height, float maxHp)
        {
            Id = id;
            Label = label;
            X = x;
            Y = y;
            Z = z;
            Diameter = diameter;
            Height = height;
            MaxHp = maxHp;
        }
    }

    public static class MapCatalog
    {
        // Camera canonica (CAD 01a - preservada intacta)
        public const float CameraPitchDeg = 52f;
        public const float CameraDistance = 18f;
        public const float CameraFovDeg = 40f;

        // Calibracao MOBA mobile-first (framing aproximado em gameplay)
        public const float MobaGameplayPitchDeg = 47f;
        public const float MobaGameplayDistance = 13.5f;
        public const float MobaGameplayFovDeg = 38f;

        public const float GreyAutoAttackRange = 11f;
        public const float ElevatedFlankRangeBonus = 1.5f;

        // mapa-00 Base da Coalizao (48x36 m)
        public const float BaseMinX = -24f;
        public const float BaseMaxX = 24f;
        public const float BaseMinZ = -36f;
        public const float BaseMaxZ = 0f;
        public const float BaseWidth = 48f;
        public const float BaseLength = 36f;
        public const float GateZeroWidth = 14f;
        public const float GateZeroHalfWidth = 7f;

        public static readonly MapPoint3 BaseSpawn = new MapPoint3("spawn_inicial", "Spawn Inicial", 0f, 0f, -28f, 1.5f);
        public static readonly MapPoint3 BaseAnchor = new MapPoint3("ancora_temporal", "Âncora Temporal", 0f, 0f, -14f, 4.0f);
        public static readonly MapPoint3 BaseGateZero = new MapPoint3("portao_zero", "Portão Zero", 0f, 0f, 0f, 7.0f);

        public static readonly MapPoint3[] BaseStations =
        {
            new MapPoint3("ancora_temporal", "Âncora Temporal", 0f, 0f, -14f, 4.0f),
            new MapPoint3("selecao_raca_skins", "Seleção de Raça / Skins", -14f, 0f, -22f, 3.5f),
            new MapPoint3("bancada_armas", "Bancada de Armas", 14f, 0f, -22f, 3.5f),
            new MapPoint3("ranking_arquivo", "Ranking / Arquivo", -15f, 0f, -8f, 3.0f),
            new MapPoint3("boneco_treino", "Boneco de Treino", 15f, 0f, -8f, 3.0f)
        };

        // mapa-01 Era 1 Primitiva (204x36 m, Arena ate Z=183 m)
        public const float Era1MinX = -18f;
        public const float Era1MaxX = 18f;
        public const float Era1MinZ = -24f;
        public const float Era1MaxZ = 183f;
        public const float Era1NominalMaxZ = 180f;

        public const float RiverMinX = -18f;
        public const float RiverMaxX = -7f;
        public const float RoadMinX = -7f;
        public const float RoadMaxX = 7f;
        public const float FlankMinX = 7f;
        public const float FlankMaxX = 18f;
        public const float FlankElevationY = 1.5f;

        public const float ChokepointStartZ = 115f;
        public const float ChokepointEndZ = 160f;
        public const float ChokepointHalfWidth = 5f;

        public const float EventStartZ = 65f;
        public const float EventEndZ = 105f;
        public const float ScenicBridgeZ = 18f;

        public static readonly float[] Era1RampZs = { 30f, 85f, 135f };

        public static readonly MapPoint3 Era1Anchor = new MapPoint3("ancora_era1", "Âncora Temporal", 0f, 0f, -12f, 4.0f);
        public static readonly MapPoint3 Era1Spawn = new MapPoint3("spawn_era1", "Entrada da Base", 0f, 0f, -18f, 1.5f);
        public static readonly MapPoint3 Era1BossArena = new MapPoint3("boss_arena", "Arena do Chefe · Uga", 0f, 0f, 172f, 11.0f);

        public static readonly TowerSpec[] Era1Towers =
        {
            new TowerSpec("T1", "Grande Fogueira T1", 0f, 0f, 55f, 6f, 8f, 450f),
            new TowerSpec("T2", "Grande Fogueira T2", 0f, 0f, 115f, 6f, 8.5f, 750f),
            new TowerSpec("T3", "Grande Fogueira T3", 0f, 0f, 160f, 6f, 9f, 1100f)
        };

        public static readonly MapPoint3[] Era1BuildSlots =
        {
            new MapPoint3("C1", "Canteiro C1", -4.35f, 0f, 22f, 2.5f),
            new MapPoint3("C2", "Canteiro C2", 4.35f, 0f, 38f, 2.5f),
            new MapPoint3("C3", "Canteiro C3", -4.35f, 0f, 72f, 2.5f),
            new MapPoint3("C4", "Canteiro C4", 11f, 1.5f, 92f, 2.5f),
            new MapPoint3("C5", "Canteiro C5", 0f, 0f, 100f, 2.5f),
            new MapPoint3("C6", "Canteiro C6", -3.2f, 0f, 130f, 2.5f),
            new MapPoint3("C7", "Canteiro C7", 10.0f, 1.5f, 142f, 2.5f),
            new MapPoint3("C8", "Canteiro C8", -3.2f, 0f, 152f, 2.5f)
        };

        public static readonly MapPoint3[] Era1ShelterPockets =
        {
            new MapPoint3("R1", "Recuo R1", -8f, 0f, 62f, 2.0f),
            new MapPoint3("R2", "Recuo R2", 8f, 0f, 122f, 2.0f)
        };

        public static string DescribeEra1Zone(float z)
        {
            if (z < 0f)
            {
                return "Base Avançada · Âncora";
            }

            if (z < 55f)
            {
                return "Estrada Inicial (Ponte → T1)";
            }

            if (z < EventStartZ)
            {
                return "Aproximação Pós-T1";
            }

            if (z <= EventEndZ)
            {
                return "Zona de Evento Anti-Repetição";
            }

            if (z < ChokepointStartZ)
            {
                return "Aproximação da Torre T2";
            }

            if (z <= ChokepointEndZ)
            {
                return "Gargalo Estreito (T2 → T3)";
            }

            if (z <= Era1MaxZ)
            {
                return "Arena do Chefe · Uga";
            }

            return "Além da Arena";
        }
    }
}
