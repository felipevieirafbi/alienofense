using System;
using System.Collections.Generic;
using System.IO;
using ChronoCoalition.Core;
using UnityEditor;
using UnityEngine;

namespace ChronoCoalition.Editor
{
    public sealed class EnvironmentMeshBank
    {
        public Mesh RockA;
        public Mesh RockB;
        public Mesh CanopyCluster;
        public Mesh TrunkTapered;
        public Mesh FlameTongue;
        public Mesh StandingStone;
        public Mesh FernCluster;
        public Mesh GrassTuft;
        public Mesh PalisadePost;
        public Mesh CaveArch;
        public Mesh PortalArchRing;
        public Mesh UgaClub;
        public Mesh OrganicRiverRibbon;
        public Mesh OrganicRiverBedRibbon;
        public Mesh OrganicBaseRiverRibbon;
        public Mesh OrganicBaseRiverBedRibbon;
        public Mesh OrganicCliffSkirt;
        public Mesh HillMound;
        public Mesh SleekGateArch;
        public Mesh BushCluster;
        public Mesh Era1EastTerrainMesh;
        public Mesh Era1WestTerrainMesh;
        public Mesh BuildSlotPlinth;
    }

    public static class ChronoMeshFactory
    {
        public const string MeshesFolder = "Assets/Art/Meshes";

        private static readonly string[] GemMeshNames =
        {
            "Gem_01_Hexagon",
            "Gem_02_Triangle",
            "Gem_03_Teardrop",
            "Gem_04_Square",
            "Gem_05_Oval",
            "Gem_06_Diamond"
        };

        [MenuItem("Chrono Coalition/Generate Gem Meshes")]
        public static Mesh[] EnsureAllGemMeshes()
        {
            EnsureFolder(MeshesFolder);

            Mesh[] result = new Mesh[6];
            result[(int)GemShape.Hexagon] = SaveOrUpdateMesh(GemMeshNames[0], BuildHexagonPoints(), 0.62f, 0.24f, 0.08f);
            result[(int)GemShape.Triangle] = SaveOrUpdateMesh(GemMeshNames[1], BuildTrianglePoints(), 0.60f, 0.24f, 0.08f);
            result[(int)GemShape.Teardrop] = SaveOrUpdateMesh(GemMeshNames[2], BuildTeardropPoints(20), 0.60f, 0.26f, 0.09f);
            result[(int)GemShape.Square] = SaveOrUpdateMesh(GemMeshNames[3], BuildSquarePoints(), 0.62f, 0.24f, 0.09f);
            result[(int)GemShape.Oval] = SaveOrUpdateMesh(GemMeshNames[4], BuildOvalPoints(20), 0.62f, 0.25f, 0.09f);
            result[(int)GemShape.Diamond] = SaveOrUpdateMesh(GemMeshNames[5], BuildDiamondPoints(), 0.58f, 0.26f, 0.08f);

            AssetDatabase.SaveAssets();
            return result;
        }

        [MenuItem("Chrono Coalition/Generate Environment Meshes")]
        public static EnvironmentMeshBank EnsureEnvironmentMeshes()
        {
            EnsureFolder(MeshesFolder);

            EnvironmentMeshBank bank = new EnvironmentMeshBank
            {
                RockA = SaveOrUpdateGeneratedMesh("Mesh_StylizedRock_A", BuildStylizedRockAMesh()),
                RockB = SaveOrUpdateGeneratedMesh("Mesh_StylizedRock_B", BuildStylizedRockBMesh()),
                CanopyCluster = SaveOrUpdateGeneratedMesh("Mesh_CanopyCluster", BuildCanopyClusterMesh()),
                TrunkTapered = SaveOrUpdateGeneratedMesh("Mesh_TrunkTapered", BuildTrunkTaperedMesh()),
                FlameTongue = SaveOrUpdateGeneratedMesh("Mesh_FlameTongue", BuildFlameTongueMesh()),
                StandingStone = SaveOrUpdateGeneratedMesh("Mesh_StandingStone", BuildStandingStoneMesh()),
                FernCluster = SaveOrUpdateGeneratedMesh("Mesh_FernCluster", BuildFernClusterMesh()),
                GrassTuft = SaveOrUpdateGeneratedMesh("Mesh_GrassTuft", BuildGrassTuftMesh()),
                PalisadePost = SaveOrUpdateGeneratedMesh("Mesh_PalisadePost", BuildPalisadePostMesh()),
                CaveArch = SaveOrUpdateGeneratedMesh("Mesh_CaveArch", BuildCaveArchMesh()),
                PortalArchRing = SaveOrUpdateGeneratedMesh("Mesh_PortalArchRing", BuildPortalArchRingMesh()),
                UgaClub = SaveOrUpdateGeneratedMesh("Mesh_UgaClub", BuildUgaClubMesh()),
                OrganicRiverRibbon = SaveOrUpdateGeneratedMesh("Mesh_OrganicRiverRibbon", BuildOrganicRiverRibbonMesh()),
                OrganicRiverBedRibbon = SaveOrUpdateGeneratedMesh("Mesh_OrganicRiverBedRibbon", BuildOrganicRiverBedRibbonMesh()),
                OrganicBaseRiverRibbon = SaveOrUpdateGeneratedMesh("Mesh_OrganicBaseRiverRibbon", BuildOrganicBaseRiverRibbonMesh()),
                OrganicBaseRiverBedRibbon = SaveOrUpdateGeneratedMesh("Mesh_OrganicBaseRiverBedRibbon", BuildOrganicBaseRiverBedRibbonMesh()),
                OrganicCliffSkirt = SaveOrUpdateGeneratedMesh("Mesh_OrganicCliffSkirt", BuildOrganicCliffSkirtMesh()),
                HillMound = SaveOrUpdateGeneratedMesh("Mesh_HillMound", BuildHillMoundMesh()),
                SleekGateArch = SaveOrUpdateGeneratedMesh("Mesh_SleekGateArch", BuildSleekGateArchMesh()),
                BushCluster = SaveOrUpdateGeneratedMesh("Mesh_BushCluster", BuildBushClusterMesh()),
                Era1EastTerrainMesh = SaveOrUpdateGeneratedMesh("Mesh_Era1EastTerrain", BuildEra1BankTerrainMesh(true)),
                Era1WestTerrainMesh = SaveOrUpdateGeneratedMesh("Mesh_Era1WestTerrain", BuildEra1BankTerrainMesh(false)),
                BuildSlotPlinth = SaveOrUpdateGeneratedMesh("Mesh_BuildSlotPlinth", BuildBuildSlotPlinthMesh())
            };

            AssetDatabase.SaveAssets();
            return bank;
        }

        // Exact analytical river centerline shared with ChronoEra1Ground.shader (Z in [-2, 196])
        public static float SampleEra1RiverCenterX(float z)
        {
            return -14.15f + 2.25f * Mathf.Sin(z * 0.078f + 0.85f) + 0.85f * Mathf.Cos(z * 0.042f - 0.35f);
        }

        // Exact analytical river half-width shared with ChronoEra1Ground.shader (east in [-11.80, -6.65], west >= -23.50, hw in [3.60, 6.40])
        public static float SampleEra1RiverHalfWidth(float z)
        {
            float baseW = 5.20f + 0.95f * Mathf.Sin(z * 0.095f + 0.25f) + 0.45f * Mathf.Cos(z * 0.175f + 0.50f);
            float bridgeDb = (z - 18.0f) / 9.5f;
            float r1Db = (z - 62.0f) / 11.0f;
            float pinch = Mathf.Max(1.15f * Mathf.Exp(-(bridgeDb * bridgeDb)), 0.55f * Mathf.Exp(-(r1Db * r1Db)));

            float cx = SampleEra1RiverCenterX(z);
            float hw = Mathf.Max(baseW - pinch, -11.80f - cx);
            float maxE = -6.65f - cx;
            float maxW = cx - (-23.50f);
            float softMax = Mathf.Min(maxE, maxW);

            const float k = 0.35f;
            float h = Mathf.Clamp01(0.5f + 0.5f * (softMax - hw) / k);
            float sm = Mathf.Lerp(softMax, hw, h) - k * h * (1.0f - h);
            return Mathf.Clamp(sm, 3.60f, 6.40f);
        }

        // Exact analytical curved Base river centerline shared with ChronoBaseIslandGround.shader
        // Pronounced S-meander across Base north vista while staying safely north of BaseDeck and Caverna NW
        public static float SampleBaseRiverCenterZ(float x)
        {
            return 18.8f - 0.05f * x + 5.6f * Mathf.Sin(x * 0.18f - 2.15f) + 1.8f * Mathf.Cos(x * 0.09f + 0.4f);
        }

        // Exact analytical curved Base river half-width shared with ChronoBaseIslandGround.shader
        public static float SampleBaseRiverHalfWidth(float x)
        {
            float hw = 3.15f + 0.48f * Mathf.Sin(x * 0.11f + 0.4f) + 0.22f * Mathf.Cos(x * 0.19f);
            return Mathf.Clamp(hw, 2.45f, 3.85f);
        }

        public static string GetGemMeshPath(GemShape shape)
        {
            int idx = Mathf.Clamp((int)shape, 0, GemMeshNames.Length - 1);
            return MeshesFolder + "/" + GemMeshNames[idx] + ".asset";
        }

        // ===================================================================
        // Environment Meshes (Flat-Shaded Low-Poly Stylized)
        // ===================================================================
        private static Mesh BuildStylizedRockAMesh()
        {
            const int sides = 9;
            float[] heights = { 0f, 0.28f, 0.66f, 0.94f };
            float[] baseRadii = { 0.88f, 0.98f, 0.72f, 0.36f };
            float[] angleShifts = { 0f, 0.14f, 0.30f, 0.18f };
            Vector2[] ringCenters =
            {
                new Vector2(0f, 0f),
                new Vector2(0.05f, -0.04f),
                new Vector2(-0.08f, 0.06f),
                new Vector2(-0.14f, 0.09f)
            };

            Vector3[][] rings = new Vector3[heights.Length][];
            for (int r = 0; r < heights.Length; r++)
            {
                rings[r] = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float t = i / (float)sides;
                    float ang = t * Mathf.PI * 2f + angleShifts[r];
                    float asym = 0.84f
                                 + 0.18f * Mathf.Sin(ang * 2f + 0.7f + r * 0.6f)
                                 + 0.12f * Mathf.Cos(ang * 3f - 1.1f + r * 0.4f);
                    float xStretch = 1.08f;
                    float zStretch = 0.88f;
                    float rad = baseRadii[r] * asym;
                    float y = heights[r];
                    if (r > 0)
                    {
                        y += 0.08f * Mathf.Sin(ang * 2f + r * 1.4f) + 0.05f * Mathf.Cos(ang * 3f - 0.5f);
                        if (y < 0.04f) y = 0.04f;
                    }
                    rings[r][i] = new Vector3(
                        ringCenters[r].x + Mathf.Cos(ang) * rad * xStretch,
                        y,
                        ringCenters[r].y + Mathf.Sin(ang) * rad * zStretch);
                }
            }

            Vector3 bottomCenter = Vector3.zero;
            Vector3 topCenter = new Vector3(-0.16f, 1.09f, 0.05f);
            return BuildFlatLoftMesh("Mesh_StylizedRock_A", rings, true, bottomCenter, true, topCenter, 0.65f);
        }

        private static Mesh BuildStylizedRockBMesh()
        {
            const int sides = 10;
            float[] heights = { 0f, 0.24f, 0.52f };
            float[] baseRadii = { 1.18f, 1.24f, 0.82f };
            float[] angleShifts = { 0f, 0.18f, 0.08f };
            Vector2[] ringCenters =
            {
                new Vector2(0f, 0f),
                new Vector2(0.06f, 0.02f),
                new Vector2(-0.04f, -0.05f)
            };

            Vector3[][] rings = new Vector3[heights.Length][];
            for (int r = 0; r < heights.Length; r++)
            {
                rings[r] = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f + angleShifts[r];
                    float asym = 0.86f
                                 + 0.16f * Mathf.Cos(ang * 2f - 0.4f + r * 0.5f)
                                 + 0.11f * Mathf.Sin(ang * 3f + 1.2f);
                    float rad = baseRadii[r] * asym;
                    float y = heights[r];
                    if (r == 1)
                    {
                        y += 0.06f * Mathf.Sin(ang * 2f + 0.8f);
                    }
                    else if (r == 2)
                    {
                        y += 0.09f * Mathf.Cos(ang * 2f - 0.6f) + 0.04f * Mathf.Sin(ang * 4f);
                    }
                    rings[r][i] = new Vector3(
                        ringCenters[r].x + Mathf.Cos(ang) * rad * 1.18f,
                        Mathf.Max(0f, y),
                        ringCenters[r].y + Mathf.Sin(ang) * rad * 0.86f);
                }
            }

            Vector3 bottomCenter = Vector3.zero;
            Vector3 topCenter = new Vector3(-0.03f, 0.64f, -0.02f);
            return BuildFlatLoftMesh("Mesh_StylizedRock_B", rings, true, bottomCenter, true, topCenter, 0.55f);
        }

        private static Mesh BuildCanopyClusterMesh()
        {
            // Rich 6-lobe asymmetric painterly canopy: broad main crown + 4 varied mid/lower lobes + elevated top puff
            List<Vector3> verts = new List<Vector3>(960);
            List<Vector2> uvs = new List<Vector2>(960);
            List<int> tris = new List<int>(960);

            AppendCanopyLobe(verts, uvs, tris, new Vector3(0.02f, 0.12f, 0.02f), 1.06f, 0.82f, 1.00f, 12, 0.0f);
            AppendCanopyLobe(verts, uvs, tris, new Vector3(-0.56f, -0.08f, 0.28f), 0.70f, 0.56f, 0.64f, 10, 1.1f);
            AppendCanopyLobe(verts, uvs, tris, new Vector3(0.58f, -0.14f, 0.16f), 0.68f, 0.54f, 0.62f, 10, 2.3f);
            AppendCanopyLobe(verts, uvs, tris, new Vector3(0.08f, -0.08f, -0.56f), 0.66f, 0.52f, 0.60f, 9, 3.7f);
            AppendCanopyLobe(verts, uvs, tris, new Vector3(-0.24f, -0.20f, -0.34f), 0.52f, 0.42f, 0.48f, 8, 4.9f);
            AppendCanopyLobe(verts, uvs, tris, new Vector3(0.22f, 0.48f, 0.18f), 0.58f, 0.48f, 0.54f, 9, 5.8f);

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_CanopyCluster";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AppendCanopyLobe(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3 center,
            float rx,
            float ry,
            float rz,
            int sides,
            float seed)
        {
            float[] normH = { -0.62f, -0.22f, 0.24f, 0.64f };
            float[] normR = { 0.66f, 1.02f, 0.86f, 0.48f };

            Vector3[][] rings = new Vector3[normH.Length][];
            for (int r = 0; r < normH.Length; r++)
            {
                rings[r] = new Vector3[sides];
                float shift = seed + (r % 2) * (Mathf.PI / sides) + r * 0.14f;
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f + shift;
                    float lobe = 0.87f
                                 + 0.14f * Mathf.Sin(ang * 3f + seed + r * 0.85f)
                                 + 0.08f * Mathf.Cos(ang * 5f - r * 0.55f);
                    float yBump = 0.07f * Mathf.Cos(ang * 3f + seed - r * 0.6f) + 0.04f * Mathf.Sin(ang * 4f + r);
                    rings[r][i] = new Vector3(
                        center.x + Mathf.Cos(ang) * rx * normR[r] * lobe,
                        center.y + (normH[r] + yBump) * ry,
                        center.z + Mathf.Sin(ang) * rz * normR[r] * lobe);
                }
            }

            Vector3 bottomCenter = new Vector3(center.x, center.y - 0.72f * ry, center.z);
            Vector3 topCenter = new Vector3(center.x + 0.02f * rx, center.y + 0.82f * ry, center.z - 0.02f * rz);
            AppendLoftToSubmesh(verts, uvs, tris, rings, true, bottomCenter, true, topCenter, 0.55f);
        }

        private static Mesh BuildTrunkTaperedMesh()
        {
            // Gnarled trunk with 5 pronounced buttress roots anchored down to Y=-0.06 plus subtle Y-fork upper branches
            List<Vector3> verts = new List<Vector3>(420);
            List<Vector2> uvs = new List<Vector2>(420);
            List<int> tris = new List<int>(420);

            const int sides = 10;
            float[] heights = { -0.06f, 0.12f, 0.30f, 0.56f, 0.78f, 1.00f };
            float[] baseRadii = { 0.48f, 0.31f, 0.23f, 0.19f, 0.16f, 0.12f };
            float[] twists = { 0f, 0.10f, 0.22f, 0.36f, 0.50f, 0.62f };
            Vector2[] lean =
            {
                new Vector2(0f, 0f),
                new Vector2(0.01f, -0.01f),
                new Vector2(0.05f, -0.02f),
                new Vector2(0.07f, 0.01f),
                new Vector2(0.03f, 0.04f),
                new Vector2(-0.04f, 0.05f)
            };

            Vector3[][] rings = new Vector3[heights.Length][];
            for (int r = 0; r < heights.Length; r++)
            {
                rings[r] = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f + twists[r];
                    float rootFlare = 1f;
                    if (r == 0)
                    {
                        rootFlare = (i % 2 == 0) ? 1.42f : 0.78f;
                    }
                    else if (r == 1)
                    {
                        rootFlare = (i % 2 == 0) ? 1.18f : 0.88f;
                    }
                    else if (r == 2)
                    {
                        rootFlare = 0.96f + 0.10f * Mathf.Cos(ang * 5f);
                    }
                    else
                    {
                        rootFlare = 0.93f + 0.08f * Mathf.Sin(ang * 3f + r);
                    }

                    float rad = baseRadii[r] * rootFlare;
                    rings[r][i] = new Vector3(
                        lean[r].x + Mathf.Cos(ang) * rad,
                        heights[r],
                        lean[r].y + Mathf.Sin(ang) * rad);
                }
            }
            AppendLoftToSubmesh(verts, uvs, tris, rings, true, new Vector3(0f, -0.06f, 0f), true, new Vector3(-0.04f, 1.02f, 0.05f), 1.0f);

            // Subtle upper Y-fork bifurcation branch A (+X/+Z) & branch B (-X/-Z)
            AppendTrunkBranch(verts, uvs, tris, new Vector3(0.04f, 0.66f, 0.02f), new Vector3(0.28f, 1.06f, 0.16f), 0.125f, 0.065f);
            AppendTrunkBranch(verts, uvs, tris, new Vector3(0.02f, 0.72f, 0.03f), new Vector3(-0.24f, 1.04f, -0.14f), 0.105f, 0.055f);

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_TrunkTapered";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AppendTrunkBranch(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3 start,
            Vector3 end,
            float startR,
            float endR)
        {
            const int sides = 6;
            Vector3 dir = (end - start).normalized;
            Vector3 refVec = Mathf.Abs(Vector3.Dot(dir, Vector3.forward)) < 0.85f ? Vector3.forward : Vector3.right;
            Vector3 right = Vector3.Cross(dir, refVec).normalized;
            Vector3 fwd = Vector3.Cross(right, dir).normalized;

            Vector3[][] rings = new Vector3[3][];
            for (int r = 0; r < 3; r++)
            {
                float t = r * 0.5f;
                Vector3 c = Vector3.Lerp(start, end, t) + right * (Mathf.Sin(t * Mathf.PI) * 0.03f);
                float rad = Mathf.Lerp(startR, endR, t);
                rings[r] = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f + r * 0.25f;
                    rings[r][i] = c + (right * Mathf.Cos(ang) + fwd * Mathf.Sin(ang)) * rad;
                }
            }
            AppendLoftToSubmesh(verts, uvs, tris, rings, false, start, true, end + dir * 0.02f, 1.0f);
        }

        private static Mesh BuildFlameTongueMesh()
        {
            // Dedicated flame blade mesh guaranteeing UV.y == 0.0 at base (Y=0) and 1.0 at tip (Y=1)
            // for ChronoStylizedFire.shader vertical turbulence & gradient!
            List<Vector3> verts = new List<Vector3>(360);
            List<Vector2> uvs = new List<Vector2>(360);
            List<int> tris = new List<int>(360);

            AppendFlameBlade(verts, uvs, tris, Vector3.zero, 1.0f, 1.0f, 0.0f);
            AppendFlameBlade(verts, uvs, tris, new Vector3(0.14f, 0.02f, -0.06f), 0.58f, 0.72f, 1.8f);
            AppendFlameBlade(verts, uvs, tris, new Vector3(-0.12f, 0.02f, 0.08f), 0.52f, 0.64f, 3.7f);

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_FlameTongue";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AppendFlameBlade(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3 offset,
            float widthScale,
            float heightScale,
            float seed)
        {
            const int sides = 10;
            float[] heights = { 0.0f, 0.14f, 0.30f, 0.48f, 0.66f, 0.84f };
            float[] baseRadii = { 0.28f, 0.42f, 0.40f, 0.29f, 0.18f, 0.075f };
            float[] twists = { 0f, 0.18f, 0.42f, 0.74f, 1.12f, 1.54f };

            Vector3[][] rings = new Vector3[heights.Length][];
            Vector2[] centers = new Vector2[heights.Length];
            for (int r = 0; r < heights.Length; r++)
            {
                float h = heights[r];
                centers[r] = new Vector2(
                    offset.x + Mathf.Sin(h * 5.2f + seed) * 0.055f * widthScale * h,
                    offset.z + Mathf.Cos(h * 4.4f + seed) * 0.045f * widthScale * h);
                rings[r] = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f + twists[r] + seed * 0.3f;
                    float ridge = (i % 2 == 0) ? 1.18f : 0.80f;
                    float asym = 0.92f + 0.14f * Mathf.Sin(ang * 2f + r * 0.85f + seed);
                    float rad = baseRadii[r] * widthScale * ridge * asym;
                    rings[r][i] = new Vector3(
                        centers[r].x + Mathf.Cos(ang) * rad,
                        offset.y + h * heightScale,
                        centers[r].y + Mathf.Sin(ang) * rad * 0.88f);
                }
            }

            Vector3 bottomCenter = new Vector3(offset.x, offset.y, offset.z);
            Vector3 topCenter = new Vector3(
                offset.x + Mathf.Sin(5.2f + seed) * 0.08f * widthScale,
                offset.y + heightScale,
                offset.z + Mathf.Cos(4.4f + seed) * 0.06f * widthScale);

            for (int r = 0; r < heights.Length - 1; r++)
            {
                float v0 = heights[r];
                float v1 = heights[r + 1];
                Vector3 bandCenter = new Vector3(
                    (centers[r].x + centers[r + 1].x) * 0.5f,
                    offset.y + (v0 + v1) * 0.5f * heightScale,
                    (centers[r].y + centers[r + 1].y) * 0.5f);

                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    float u0 = i / (float)sides;
                    float u1 = (i + 1) / (float)sides;
                    Vector3 a = rings[r][i];
                    Vector3 b = rings[r][j];
                    Vector3 c = rings[r + 1][j];
                    Vector3 d = rings[r + 1][i];
                    Vector3 outDir = ((a + b + c + d) * 0.25f) - bandCenter;
                    if (outDir.sqrMagnitude < 1e-6f) outDir = Vector3.right;

                    AddFlatUvTriOutward(verts, uvs, tris, a, b, c, new Vector2(u0, v0), new Vector2(u1, v0), new Vector2(u1, v1), outDir);
                    AddFlatUvTriOutward(verts, uvs, tris, a, c, d, new Vector2(u0, v0), new Vector2(u1, v1), new Vector2(u0, v1), outDir);
                }
            }

            // Tip cap strictly UV.y == 1.0
            int topRing = heights.Length - 1;
            float vTopRing = heights[topRing];
            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                float u0 = i / (float)sides;
                float u1 = (i + 1) / (float)sides;
                float um = (u0 + u1) * 0.5f;
                AddFlatUvTriOutward(verts, uvs, tris, topCenter, rings[topRing][i], rings[topRing][j],
                    new Vector2(um, 1.0f), new Vector2(u0, vTopRing), new Vector2(u1, vTopRing), Vector3.up);
            }

            // Bottom cap strictly UV.y == 0.0
            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                float u0 = i / (float)sides;
                float u1 = (i + 1) / (float)sides;
                AddFlatUvTriOutward(verts, uvs, tris, bottomCenter, rings[0][j], rings[0][i],
                    new Vector2((u0 + u1) * 0.5f, 0.0f), new Vector2(u1, 0.0f), new Vector2(u0, 0.0f), Vector3.down);
            }
        }

        private static Mesh BuildStandingStoneMesh()
        {
            const int sides = 7;
            float[] heights = { 0f, 0.32f, 0.72f, 0.90f };
            float[] baseRadii = { 0.48f, 0.54f, 0.42f, 0.24f };
            float[] shifts = { 0f, 0.06f, 0.12f, 0.08f };
            Vector2[] centers =
            {
                new Vector2(0f, 0f),
                new Vector2(0.02f, -0.01f),
                new Vector2(-0.03f, 0.02f),
                new Vector2(-0.05f, 0.01f)
            };

            Vector3[][] rings = new Vector3[heights.Length][];
            for (int r = 0; r < heights.Length; r++)
            {
                rings[r] = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f + shifts[r];
                    float slab = 0.85f + 0.22f * Mathf.Cos(ang * 2f + 0.35f) + 0.08f * Mathf.Sin(ang * 3f + r);
                    float rad = baseRadii[r] * slab;
                    float y = heights[r];
                    if (r == heights.Length - 1)
                    {
                        // Chiseled angled menhir shoulder
                        y += 0.06f * Mathf.Cos(ang - 0.5f);
                    }
                    rings[r][i] = new Vector3(
                        centers[r].x + Mathf.Cos(ang) * rad * 1.12f,
                        y,
                        centers[r].y + Mathf.Sin(ang) * rad * 0.76f);
                }
            }

            Vector3 bottomCenter = Vector3.zero;
            Vector3 topCenter = new Vector3(-0.04f, 1.02f, 0f);
            return BuildFlatLoftMesh("Mesh_StandingStone", rings, true, bottomCenter, true, topCenter, 0.9f);
        }

        private static Mesh BuildFernClusterMesh()
        {
            const int frondCount = 7;
            const int segs = 5;
            List<Vector3> verts = new List<Vector3>(frondCount * segs * 12);
            List<Vector2> uvs = new List<Vector2>(frondCount * segs * 12);
            List<int> tris = new List<int>(frondCount * segs * 12);

            for (int f = 0; f < frondCount; f++)
            {
                float yaw = (f / (float)frondCount) * Mathf.PI * 2f + 0.25f * Mathf.Sin(f * 2.1f);
                float len = 0.95f + 0.24f * Mathf.Sin(f * 1.9f + 0.4f);
                float archHeight = 0.46f + 0.14f * Mathf.Cos(f * 1.7f);
                float maxWidth = 0.22f + 0.04f * (f % 2);
                float tipDroop = 0.08f + 0.05f * Mathf.Sin(f * 2.3f);

                Vector3 fwd = new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw));
                Vector3 right = new Vector3(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));

                Vector3[] leftPts = new Vector3[segs + 1];
                Vector3[] rightPts = new Vector3[segs + 1];
                Vector3[] spinePts = new Vector3[segs + 1];
                float[] vCoords = new float[segs + 1];

                for (int s = 0; s <= segs; s++)
                {
                    float t = s / (float)segs;
                    vCoords[s] = t;
                    float dist = t * len;
                    float y = Mathf.Sin(t * Mathf.PI * 0.86f) * archHeight - (t * t * tipDroop);
                    if (s == 0) y = 0f;
                    // Stylized frond width profile: narrow stem, lush middle, pointed tip
                    float width = (s == segs) ? 0.008f : maxWidth * (0.18f + 0.82f * Mathf.Sin(Mathf.Pow(t, 0.72f) * Mathf.PI));
                    float vCrease = width * 0.18f;
                    Vector3 spine = fwd * dist + Vector3.up * y;
                    spinePts[s] = spine;
                    leftPts[s] = spine - right * width + Vector3.up * vCrease;
                    rightPts[s] = spine + right * width + Vector3.up * vCrease;
                }

                for (int s = 0; s < segs; s++)
                {
                    Vector2 uvS0 = new Vector2(0.5f, vCoords[s]);
                    Vector2 uvS1 = new Vector2(0.5f, vCoords[s + 1]);
                    Vector2 uvL0 = new Vector2(0f, vCoords[s]);
                    Vector2 uvL1 = new Vector2(0f, vCoords[s + 1]);
                    Vector2 uvR0 = new Vector2(1f, vCoords[s]);
                    Vector2 uvR1 = new Vector2(1f, vCoords[s + 1]);

                    // Double-sided V-folded leaflet blade so fronds read cleanly from every camera angle
                    AddDoubleSidedTri(verts, uvs, tris, spinePts[s], leftPts[s], leftPts[s + 1], uvS0, uvL0, uvL1);
                    AddDoubleSidedTri(verts, uvs, tris, spinePts[s], leftPts[s + 1], spinePts[s + 1], uvS0, uvL1, uvS1);
                    AddDoubleSidedTri(verts, uvs, tris, spinePts[s], spinePts[s + 1], rightPts[s + 1], uvS0, uvS1, uvR1);
                    AddDoubleSidedTri(verts, uvs, tris, spinePts[s], rightPts[s + 1], rightPts[s], uvS0, uvR1, uvR0);
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_FernCluster";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildGrassTuftMesh()
        {
            const int bladeCount = 3;
            const int segs = 3;
            List<Vector3> verts = new List<Vector3>(bladeCount * segs * 12);
            List<Vector2> uvs = new List<Vector2>(bladeCount * segs * 12);
            List<int> tris = new List<int>(bladeCount * segs * 12);

            float[] yaws = { 0f, 60f, 120f };
            float[] heights = { 0.68f, 0.56f, 0.62f };
            float[] widths = { 0.34f, 0.30f, 0.32f };
            float[] leans = { 0.14f, -0.12f, 0.10f };

            for (int b = 0; b < bladeCount; b++)
            {
                float rad = yaws[b] * Mathf.Deg2Rad;
                Vector3 right = new Vector3(Mathf.Cos(rad), 0f, -Mathf.Sin(rad));
                Vector3 fwd = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));

                for (int s = 0; s < segs; s++)
                {
                    float t0 = s / (float)segs;
                    float t1 = (s + 1) / (float)segs;
                    float w0 = widths[b] * (1f - t0 * 0.78f) * 0.5f;
                    float w1 = (s == segs - 1) ? 0.01f : widths[b] * (1f - t1 * 0.78f) * 0.5f;
                    Vector3 c0 = Vector3.up * (t0 * heights[b]) + fwd * (t0 * t0 * leans[b]);
                    Vector3 c1 = Vector3.up * (t1 * heights[b]) + fwd * (t1 * t1 * leans[b]);

                    Vector3 l0 = c0 - right * w0;
                    Vector3 r0 = c0 + right * w0;
                    Vector3 l1 = c1 - right * w1;
                    Vector3 r1 = c1 + right * w1;

                    AddDoubleSidedTri(verts, uvs, tris, l0, r0, r1, new Vector2(0f, t0), new Vector2(1f, t0), new Vector2(1f, t1));
                    AddDoubleSidedTri(verts, uvs, tris, l0, r1, l1, new Vector2(0f, t0), new Vector2(1f, t1), new Vector2(0f, t1));
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_GrassTuft";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildPalisadePostMesh()
        {
            const int sides = 7;
            float[] heights = { 0f, 0.36f, 0.72f, 0.88f };
            float[] baseRadii = { 0.165f, 0.155f, 0.145f, 0.075f };
            float[] twists = { 0f, 0.08f, 0.16f, 0.22f };

            Vector3[][] rings = new Vector3[heights.Length][];
            for (int r = 0; r < heights.Length; r++)
            {
                rings[r] = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f + twists[r];
                    float bark = 0.90f + 0.12f * Mathf.Sin(ang * 3f + r * 0.7f);
                    float rad = baseRadii[r] * bark;
                    float y = heights[r];
                    if (r == heights.Length - 1)
                    {
                        // Slightly slanted axe-sharpened palisade bevel
                        y += 0.045f * Mathf.Cos(ang - 0.4f);
                    }
                    rings[r][i] = new Vector3(Mathf.Cos(ang) * rad, y, Mathf.Sin(ang) * rad);
                }
            }

            Vector3 bottomCenter = Vector3.zero;
            Vector3 topCenter = new Vector3(0.01f, 1.0f, -0.01f);
            return BuildFlatLoftMesh("Mesh_PalisadePost", rings, true, bottomCenter, true, topCenter, 1.4f);
        }

        private static Mesh BuildCaveArchMesh()
        {
            // True 3D vaulted rocky cave tunnel opening along -Z (recedes 4.5 m into +Z, base at Y=0):
            // inclined inner rock walls, solid stone floor, closed rocky rear dome, and irregular boulder arch!
            const int archSegs = 12;
            const int depthSegs = 5;
            const float zFront = -0.25f;
            const float zBack = 4.50f;
            const float uvScale = 0.22f;

            Vector3[,] innerGrid = new Vector3[depthSegs + 1, archSegs + 1];
            Vector3[,] outerGrid = new Vector3[depthSegs + 1, archSegs + 1];

            for (int d = 0; d <= depthSegs; d++)
            {
                float dt = d / (float)depthSegs;
                float z = Mathf.Lerp(zFront, zBack, dt);
                // Walls incline & vault narrows naturally into the dark deep chamber
                float inRx = Mathf.Lerp(3.25f, 1.95f, Mathf.Pow(dt, 0.85f));
                float inRy = Mathf.Lerp(3.95f, 2.55f, Mathf.Pow(dt, 0.90f));
                float outRx = Mathf.Lerp(5.85f, 3.85f, dt * 0.72f);
                float outRy = Mathf.Lerp(6.25f, 4.35f, dt * 0.72f);

                for (int i = 0; i <= archSegs; i++)
                {
                    float t = i / (float)archSegs;
                    float ang = Mathf.Lerp(Mathf.PI, 0f, t); // left foot -> crown -> right foot
                    float cosA = Mathf.Cos(ang);
                    float sinA = Mathf.Sin(ang);

                    float inJag = 0.92f + 0.11f * Mathf.Sin(t * 10.5f + dt * 4.2f) + 0.06f * Mathf.Cos(t * 16.0f - dt * 3.1f);
                    float outJag = 0.92f + 0.15f * Mathf.Sin(t * 8.2f - 0.4f + dt * 2.5f) + 0.09f * Mathf.Cos(t * 14.0f + dt * 1.9f);

                    float ix = cosA * inRx * inJag;
                    float iy = (i == 0 || i == archSegs) ? -0.10f : Mathf.Max(-0.08f, sinA * inRy * inJag);
                    float ox = cosA * outRx * outJag;
                    float oy = (i == 0 || i == archSegs) ? -0.32f : Mathf.Max(-0.26f, sinA * outRy * outJag);
                    float zJitterIn = 0.18f * Mathf.Sin(i * 2.1f + d * 1.4f);
                    float zJitterOut = 0.34f * Mathf.Cos(i * 1.7f + d * 1.5f);

                    innerGrid[d, i] = new Vector3(ix, iy, z + zJitterIn);
                    outerGrid[d, i] = new Vector3(ox, oy, z + zJitterOut);
                }
            }

            List<Vector3> verts = new List<Vector3>(1400);
            List<Vector2> uvs = new List<Vector2>(1400);
            List<int> tris = new List<int>(1400);

            // Outer rock hillside shell & inclined vaulted inner tunnel walls
            for (int d = 0; d < depthSegs; d++)
            {
                for (int i = 0; i < archSegs; i++)
                {
                    Vector3 o00 = outerGrid[d, i];
                    Vector3 o01 = outerGrid[d, i + 1];
                    Vector3 o11 = outerGrid[d + 1, i + 1];
                    Vector3 o10 = outerGrid[d + 1, i];
                    Vector3 oMid = (o00 + o01 + o11 + o10) * 0.25f;
                    Vector3 oOut = new Vector3(oMid.x, Mathf.Max(0.15f, oMid.y - 0.6f), 0.15f).normalized;
                    AddFlatTriOutward(verts, uvs, tris, o00, o01, o11, oOut, uvScale);
                    AddFlatTriOutward(verts, uvs, tris, o00, o11, o10, oOut, uvScale);

                    Vector3 i00 = innerGrid[d, i];
                    Vector3 i01 = innerGrid[d, i + 1];
                    Vector3 i11 = innerGrid[d + 1, i + 1];
                    Vector3 i10 = innerGrid[d + 1, i];
                    Vector3 iMid = (i00 + i01 + i11 + i10) * 0.25f;
                    Vector3 iOut = new Vector3(-iMid.x, -(iMid.y - 0.4f), -0.10f).normalized;
                    AddFlatTriOutward(verts, uvs, tris, i00, i11, i01, iOut, uvScale);
                    AddFlatTriOutward(verts, uvs, tris, i00, i10, i11, iOut, uvScale);
                }
            }

            // Thick rock arch front collar (-Z)
            for (int i = 0; i < archSegs; i++)
            {
                AddFlatTriOutward(verts, uvs, tris, outerGrid[0, i], outerGrid[0, i + 1], innerGrid[0, i + 1], Vector3.back, uvScale);
                AddFlatTriOutward(verts, uvs, tris, outerGrid[0, i], innerGrid[0, i + 1], innerGrid[0, i], Vector3.back, uvScale);
            }

            // Closed vaulted rear rocky wall dome inside zBack (faces -Z inward) + outer back shell (+Z)
            Vector3 backInApex = new Vector3(0f, 1.05f, zBack + 0.55f);
            Vector3 backOutApex = new Vector3(0f, 1.45f, zBack + 1.25f);
            for (int i = 0; i < archSegs; i++)
            {
                AddFlatTriOutward(verts, uvs, tris, backInApex, innerGrid[depthSegs, i], innerGrid[depthSegs, i + 1], Vector3.back, uvScale);
                AddFlatTriOutward(verts, uvs, tris, backOutApex, outerGrid[depthSegs, i + 1], outerGrid[depthSegs, i], Vector3.forward, uvScale);
            }

            // Solid stone tunnel floor (sloping up gently from -0.02 at z=-0.65 apron to +0.16 at zBack)
            const int floorCols = 4;
            Vector3[,] floorPts = new Vector3[depthSegs + 2, floorCols + 1];
            for (int rz = 0; rz <= depthSegs + 1; rz++)
            {
                float z = (rz == 0) ? -0.85f : Mathf.Lerp(zFront, zBack + 0.4f, (rz - 1) / (float)depthSegs);
                float dt = Mathf.Clamp01((z - zFront) / (zBack - zFront));
                float hw = Mathf.Lerp(3.35f, 2.05f, dt);
                float baseY = Mathf.Lerp(-0.02f, 0.16f, dt);
                for (int ix = 0; ix <= floorCols; ix++)
                {
                    float u = ix / (float)floorCols;
                    float x = Mathf.Lerp(-hw, hw, u);
                    float stoneBump = 0.045f * Mathf.Sin(x * 1.9f + z * 1.3f) + 0.025f * Mathf.Cos(z * 2.7f);
                    floorPts[rz, ix] = new Vector3(x, baseY + stoneBump, z);
                }
            }
            for (int rz = 0; rz <= depthSegs; rz++)
            {
                for (int ix = 0; ix < floorCols; ix++)
                {
                    AddFlatTriOutward(verts, uvs, tris, floorPts[rz, ix], floorPts[rz + 1, ix], floorPts[rz + 1, ix + 1], Vector3.up, uvScale);
                    AddFlatTriOutward(verts, uvs, tris, floorPts[rz, ix], floorPts[rz + 1, ix + 1], floorPts[rz, ix + 1], Vector3.up, uvScale);
                }
            }

            // Bottom foot caps
            for (int d = 0; d < depthSegs; d++)
            {
                AddFlatTriOutward(verts, uvs, tris, outerGrid[d, 0], innerGrid[d, 0], innerGrid[d + 1, 0], Vector3.down, uvScale);
                AddFlatTriOutward(verts, uvs, tris, outerGrid[d, 0], innerGrid[d + 1, 0], outerGrid[d + 1, 0], Vector3.down, uvScale);
                AddFlatTriOutward(verts, uvs, tris, innerGrid[d, archSegs], outerGrid[d, archSegs], outerGrid[d + 1, archSegs], Vector3.down, uvScale);
                AddFlatTriOutward(verts, uvs, tris, innerGrid[d, archSegs], outerGrid[d + 1, archSegs], innerGrid[d + 1, archSegs], Vector3.down, uvScale);
            }

            // 7 irregular chunky boulders fused around the cave mouth framing a dramatic prehistoric entrance
            AppendCaveBoulder(verts, uvs, tris, new Vector3(-4.25f, 0.95f, -0.45f), 1.95f, 1.85f, 1.65f, 0.4f);
            AppendCaveBoulder(verts, uvs, tris, new Vector3(-3.35f, 3.05f, -0.25f), 1.85f, 1.55f, 1.50f, 1.3f);
            AppendCaveBoulder(verts, uvs, tris, new Vector3(-1.45f, 4.65f, -0.35f), 1.95f, 1.38f, 1.65f, 2.2f);
            AppendCaveBoulder(verts, uvs, tris, new Vector3(0.75f, 4.90f, -0.20f), 2.10f, 1.45f, 1.72f, 3.1f);
            AppendCaveBoulder(verts, uvs, tris, new Vector3(2.95f, 3.55f, -0.32f), 1.90f, 1.60f, 1.55f, 4.0f);
            AppendCaveBoulder(verts, uvs, tris, new Vector3(4.30f, 1.15f, -0.42f), 2.05f, 1.90f, 1.68f, 4.9f);
            AppendCaveBoulder(verts, uvs, tris, new Vector3(0.15f, 5.45f, 1.65f), 3.15f, 1.40f, 2.40f, 5.7f);

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_CaveArch";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AppendCaveBoulder(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3 center,
            float rx,
            float ry,
            float rz,
            float seed)
        {
            const int sides = 7;
            float[] normH = { -0.78f, -0.18f, 0.45f };
            float[] normR = { 0.85f, 1.04f, 0.62f };
            Vector3[][] rings = new Vector3[normH.Length][];
            for (int r = 0; r < normH.Length; r++)
            {
                rings[r] = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f + seed + r * 0.25f;
                    float jag = 0.82f + 0.20f * Mathf.Sin(ang * 2f + seed + r) + 0.12f * Mathf.Cos(ang * 3f - seed);
                    rings[r][i] = new Vector3(
                        center.x + Mathf.Cos(ang) * rx * normR[r] * jag,
                        center.y + normH[r] * ry + 0.08f * Mathf.Sin(ang * 3f + seed),
                        center.z + Mathf.Sin(ang) * rz * normR[r] * jag);
                }
            }
            AppendLoftToSubmesh(verts, uvs, tris, rings, true,
                new Vector3(center.x, center.y - 0.90f * ry, center.z), true,
                new Vector3(center.x + 0.08f * rx, center.y + 0.86f * ry, center.z), 0.24f);
        }

        private static Mesh BuildPortalArchRingMesh()
        {
            // Monumental sleek beveled alien torus standing in XY plane facing -Z (Ø ~8.0 m at majorRadius = 3.95f)
            const int radialSegs = 48;
            const int tubeSegs = 12;
            const float majorRadius = 3.95f;
            const float baseRadialHalf = 0.36f; // bolder sculpted silver ring matching 03b
            const float baseDepthHalf = 0.36f;  // 0.72 m Z depth

            Vector3[,] ringVerts = new Vector3[radialSegs, tubeSegs];
            for (int r = 0; r < radialSegs; r++)
            {
                // Start at 12h (90 deg) and go clockwise in XY seen from -Z
                float u = (r / (float)radialSegs) * Mathf.PI * 2f;
                float ang = (Mathf.PI * 0.5f) - u;
                float cx = Mathf.Cos(ang);
                float cy = Mathf.Sin(ang);

                // Robust socket bosses bulge around the 6 clock positions (every 60 deg = every 8 radial segments)
                int mod8 = r % 8;
                bool isSocket = (mod8 == 0 || mod8 == 1 || mod8 == 7);
                bool isRib = (mod8 == 4);
                float radialScale = isSocket ? 1.44f : (isRib ? 1.16f : 1.0f);
                float depthScale = isSocket ? 1.38f : (isRib ? 1.12f : 1.0f);

                Vector3 center = new Vector3(cx * majorRadius, cy * majorRadius, 0f);
                Vector3 radialOut = new Vector3(cx, cy, 0f);

                for (int t = 0; t < tubeSegs; t++)
                {
                    // Crisp 12-sided beveled cross-section
                    float v = (t / (float)tubeSegs) * Mathf.PI * 2f + Mathf.PI / tubeSegs;
                    float cr = Mathf.Cos(v) * baseRadialHalf * radialScale;
                    float cz = Mathf.Sin(v) * baseDepthHalf * depthScale;
                    ringVerts[r, t] = center + radialOut * cr + Vector3.forward * cz;
                }
            }

            List<Vector3> verts = new List<Vector3>(radialSegs * tubeSegs * 6);
            List<Vector2> uvs = new List<Vector2>(radialSegs * tubeSegs * 6);
            List<int> tris = new List<int>(radialSegs * tubeSegs * 6);

            for (int r = 0; r < radialSegs; r++)
            {
                int rn = (r + 1) % radialSegs;
                float u0 = r / (float)radialSegs;
                float u1 = (r + 1) / (float)radialSegs;
                Vector3 segCenter = (GetRingCentroid(ringVerts, r, tubeSegs) + GetRingCentroid(ringVerts, rn, tubeSegs)) * 0.5f;

                for (int t = 0; t < tubeSegs; t++)
                {
                    int tn = (t + 1) % tubeSegs;
                    float v0 = t / (float)tubeSegs;
                    float v1 = (t + 1) / (float)tubeSegs;

                    Vector3 a = ringVerts[r, t];
                    Vector3 b = ringVerts[rn, t];
                    Vector3 c = ringVerts[rn, tn];
                    Vector3 d = ringVerts[r, tn];
                    Vector3 outDir = ((a + b + c + d) * 0.25f) - segCenter;

                    AddFlatUvTriOutward(verts, uvs, tris, a, b, c, new Vector2(u0 * 6f, v0), new Vector2(u1 * 6f, v0), new Vector2(u1 * 6f, v1), outDir);
                    AddFlatUvTriOutward(verts, uvs, tris, a, c, d, new Vector2(u0 * 6f, v0), new Vector2(u1 * 6f, v1), new Vector2(u0 * 6f, v1), outDir);
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_PortalArchRing";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildOrganicRiverRibbonMesh()
        {
            const float zStart = -2f;
            const float zEnd = 196f;
            const int segsZ = 120;
            const int stripsX = 8;

            int cols = stripsX + 1;
            int rows = segsZ + 1;
            Vector3[] verts = new Vector3[rows * cols];
            Vector2[] uvs = new Vector2[rows * cols];
            int[] tris = new int[segsZ * stripsX * 6];

            for (int rz = 0; rz < rows; rz++)
            {
                float tz = rz / (float)segsZ;
                float z = Mathf.Lerp(zStart, zEnd, tz);
                float cx = SampleEra1RiverCenterX(z);
                float hw = SampleEra1RiverHalfWidth(z);
                float v = (z - zStart) / 10f;

                for (int ix = 0; ix < cols; ix++)
                {
                    float u = ix / (float)stripsX;
                    float x = Mathf.Lerp(cx - hw, cx + hw, u);
                    int idx = rz * cols + ix;
                    verts[idx] = new Vector3(x, 0f, z);
                    uvs[idx] = new Vector2(u, v);
                }
            }

            int ti = 0;
            for (int rz = 0; rz < segsZ; rz++)
            {
                for (int ix = 0; ix < stripsX; ix++)
                {
                    int bl = rz * cols + ix;
                    int br = bl + 1;
                    int tl = (rz + 1) * cols + ix;
                    int tr = tl + 1;

                    // Winding faces strictly +Y (Cull Back)
                    tris[ti++] = bl; tris[ti++] = tl; tris[ti++] = tr;
                    tris[ti++] = bl; tris[ti++] = tr; tris[ti++] = br;
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_OrganicRiverRibbon";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildOrganicRiverBedRibbonMesh()
        {
            const float zStart = -2f;
            const float zEnd = 196f;
            const int segsZ = 120;
            const int cols = 6; // west lip, west slope foot, mid-west, mid-east, east slope foot, east lip
            const int stripsX = cols - 1;

            int rows = segsZ + 1;
            Vector3[] verts = new Vector3[rows * cols];
            Vector2[] uvs = new Vector2[rows * cols];
            int[] tris = new int[segsZ * stripsX * 6];

            for (int rz = 0; rz < rows; rz++)
            {
                float tz = rz / (float)segsZ;
                float z = Mathf.Lerp(zStart, zEnd, tz);
                float cx = SampleEra1RiverCenterX(z);
                float hw = SampleEra1RiverHalfWidth(z);
                float v = (z - zStart) / 8f;

                int rowBase = rz * cols;
                verts[rowBase + 0] = new Vector3(cx - hw - 1.55f, -0.50f, z);
                verts[rowBase + 1] = new Vector3(cx - hw - 0.18f, -0.80f, z);
                verts[rowBase + 2] = new Vector3(cx - hw * 0.35f, -0.86f, z);
                verts[rowBase + 3] = new Vector3(cx + hw * 0.35f, -0.86f, z);
                verts[rowBase + 4] = new Vector3(cx + hw + 0.18f, -0.80f, z);
                verts[rowBase + 5] = new Vector3(cx + hw + 1.55f, -0.50f, z);

                for (int ix = 0; ix < cols; ix++)
                {
                    uvs[rowBase + ix] = new Vector2(ix / (float)stripsX, v);
                }
            }

            int ti = 0;
            for (int rz = 0; rz < segsZ; rz++)
            {
                for (int ix = 0; ix < stripsX; ix++)
                {
                    int bl = rz * cols + ix;
                    int br = bl + 1;
                    int tl = (rz + 1) * cols + ix;
                    int tr = tl + 1;

                    tris[ti++] = bl; tris[ti++] = tl; tris[ti++] = tr;
                    tris[ti++] = bl; tris[ti++] = tr; tris[ti++] = br;
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_OrganicRiverBedRibbon";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildOrganicBaseRiverRibbonMesh()
        {
            // Curved backdrop river sweeping behind Coalition Base: X in [-68, +68], local Y=0 (place at Y=-1.16f)
            const float xStart = -68f;
            const float xEnd = 68f;
            const int segsX = 96;
            const int stripsZ = 8;

            int cols = stripsZ + 1;
            int rows = segsX + 1;
            Vector3[] verts = new Vector3[rows * cols];
            Vector2[] uvs = new Vector2[rows * cols];
            int[] tris = new int[segsX * stripsZ * 6];

            for (int rx = 0; rx < rows; rx++)
            {
                float tx = rx / (float)segsX;
                float x = Mathf.Lerp(xStart, xEnd, tx);
                float cz = SampleBaseRiverCenterZ(x);
                float hw = SampleBaseRiverHalfWidth(x);
                float v = (x - xStart) / 10f;

                for (int iz = 0; iz < cols; iz++)
                {
                    float u = iz / (float)stripsZ; // 0 = south edge, 1 = north edge (hugs CrystalWater shoreline foam!)
                    float z = Mathf.Lerp(cz - hw, cz + hw, u);
                    int idx = rx * cols + iz;
                    verts[idx] = new Vector3(x, 0f, z);
                    uvs[idx] = new Vector2(u, v);
                }
            }

            int ti = 0;
            for (int rx = 0; rx < segsX; rx++)
            {
                for (int iz = 0; iz < stripsZ; iz++)
                {
                    int bl = rx * cols + iz;
                    int br = bl + 1;
                    int tl = (rx + 1) * cols + iz;
                    int tr = tl + 1;

                    // Cross(br - bl, tr - bl) = (+Z) x (+X + +Z) = +Y (Cull Back)
                    tris[ti++] = bl; tris[ti++] = br; tris[ti++] = tr;
                    tris[ti++] = bl; tris[ti++] = tr; tris[ti++] = tl;
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_OrganicBaseRiverRibbon";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildOrganicBaseRiverBedRibbonMesh()
        {
            // Submerged pebble bed matching SampleBaseRiverCenterZ/HalfWidth with outer lips at Y=-0.50f
            const float xStart = -68f;
            const float xEnd = 68f;
            const int segsX = 96;
            const int cols = 6;
            const int stripsZ = cols - 1;

            int rows = segsX + 1;
            Vector3[] verts = new Vector3[rows * cols];
            Vector2[] uvs = new Vector2[rows * cols];
            int[] tris = new int[segsX * stripsZ * 6];

            for (int rx = 0; rx < rows; rx++)
            {
                float tx = rx / (float)segsX;
                float x = Mathf.Lerp(xStart, xEnd, tx);
                float cz = SampleBaseRiverCenterZ(x);
                float hw = SampleBaseRiverHalfWidth(x);
                float v = (x - xStart) / 8f;

                int rowBase = rx * cols;
                verts[rowBase + 0] = new Vector3(x, -0.50f, cz - hw - 1.55f);
                verts[rowBase + 1] = new Vector3(x, -0.80f, cz - hw - 0.18f);
                verts[rowBase + 2] = new Vector3(x, -0.88f, cz - hw * 0.35f);
                verts[rowBase + 3] = new Vector3(x, -0.88f, cz + hw * 0.35f);
                verts[rowBase + 4] = new Vector3(x, -0.80f, cz + hw + 0.18f);
                verts[rowBase + 5] = new Vector3(x, -0.50f, cz + hw + 1.55f);

                for (int iz = 0; iz < cols; iz++)
                {
                    uvs[rowBase + iz] = new Vector2(iz / (float)stripsZ, v);
                }
            }

            int ti = 0;
            for (int rx = 0; rx < segsX; rx++)
            {
                for (int iz = 0; iz < stripsZ; iz++)
                {
                    int bl = rx * cols + iz;
                    int br = bl + 1;
                    int tl = (rx + 1) * cols + iz;
                    int tr = tl + 1;

                    tris[ti++] = bl; tris[ti++] = br; tris[ti++] = tr;
                    tris[ti++] = bl; tris[ti++] = tr; tris[ti++] = tl;
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_OrganicBaseRiverBedRibbon";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildEra1BankTerrainMesh(bool eastSide)
        {
            // Seamless organic grass/sand terrain ribbons sloping directly into the sinuous river (submerged lips Y=-0.50)
            const float zStart = 0f;
            const float zEnd = 196f;
            const int segsZ = 120;
            const int cols = 5;
            const int stripsX = cols - 1;

            int rows = segsZ + 1;
            Vector3[] verts = new Vector3[rows * cols];
            Vector2[] uvs = new Vector2[rows * cols];
            int[] tris = new int[segsZ * stripsX * 6];

            for (int rz = 0; rz < rows; rz++)
            {
                float tz = rz / (float)segsZ;
                float z = Mathf.Lerp(zStart, zEnd, tz);
                float cx = SampleEra1RiverCenterX(z);
                float hw = SampleEra1RiverHalfWidth(z);
                float v = z / 10f;
                int rowBase = rz * cols;

                if (eastSide)
                {
                    verts[rowBase + 0] = new Vector3(cx + hw - 0.38f, -0.50f, z);
                    verts[rowBase + 1] = new Vector3(cx + hw + 0.06f, -0.26f, z);
                    verts[rowBase + 2] = new Vector3(cx + hw + 0.68f, -0.04f, z);
                    verts[rowBase + 3] = new Vector3(cx + hw + 1.50f, 0.0f, z);
                    verts[rowBase + 4] = new Vector3(7.35f, 0.0f, z);
                }
                else
                {
                    verts[rowBase + 0] = new Vector3(-25.50f, 0.0f, z);
                    verts[rowBase + 1] = new Vector3(cx - hw - 1.50f, 0.0f, z);
                    verts[rowBase + 2] = new Vector3(cx - hw - 0.68f, -0.04f, z);
                    verts[rowBase + 3] = new Vector3(cx - hw - 0.06f, -0.26f, z);
                    verts[rowBase + 4] = new Vector3(cx - hw + 0.38f, -0.50f, z);
                }

                for (int ix = 0; ix < cols; ix++)
                {
                    uvs[rowBase + ix] = new Vector2(ix / (float)stripsX, v);
                }
            }

            int ti = 0;
            for (int rz = 0; rz < segsZ; rz++)
            {
                for (int ix = 0; ix < stripsX; ix++)
                {
                    int bl = rz * cols + ix;
                    int br = bl + 1;
                    int tl = (rz + 1) * cols + ix;
                    int tr = tl + 1;

                    // Winding faces strictly +Y (Cull Back)
                    tris[ti++] = bl; tris[ti++] = tl; tris[ti++] = tr;
                    tris[ti++] = bl; tris[ti++] = tr; tris[ti++] = br;
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = eastSide ? "Mesh_Era1EastTerrain" : "Mesh_Era1WestTerrain";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildBuildSlotPlinthMesh()
        {
            // Sculpted circular masonry & recessed packed-dirt build plot (Onda A4):
            // 16 radial segments, max radius 2.28 m (strictly < 2.50 m cartographic radius),
            // planar top-down UVs aligned 1:1 with tex_build_slot_pad.png
            const int sides = 16;
            const float uvSpan = 4.56f;
            float[] radii = { 0.62f, 0.78f, 1.48f, 1.72f, 2.12f, 2.28f };
            float[] ys    = { 0.11f, 0.045f, 0.055f, 0.175f, 0.165f, -0.05f };

            Vector3[,] rings = new Vector3[radii.Length, sides];
            for (int r = 0; r < radii.Length; r++)
            {
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f;
                    float y = ys[r];
                    float rad = radii[r];
                    if (r == 3)
                    {
                        y += 0.018f * Mathf.Sin(i * 2.7f + 0.4f);
                        rad += 0.025f * Mathf.Cos(i * 3.1f);
                    }
                    else if (r == 4)
                    {
                        y += 0.015f * Mathf.Cos(i * 2.3f - 0.5f);
                        rad += 0.03f * Mathf.Sin(i * 2.9f + 0.8f);
                    }
                    rings[r, i] = new Vector3(Mathf.Cos(ang) * rad, y, Mathf.Sin(ang) * rad);
                }
            }

            List<Vector3> verts = new List<Vector3>(sides * (radii.Length * 6 + 3));
            List<Vector2> uvs = new List<Vector2>(sides * (radii.Length * 6 + 3));
            List<int> tris = new List<int>(sides * (radii.Length * 6 + 3));

            Vector3 center = new Vector3(0f, 0.13f, 0f);
            Vector2 uvCenter = new Vector2(0.5f, 0.5f);

            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                Vector3 a = rings[0, i];
                Vector3 b = rings[0, j];
                Vector2 uvA = new Vector2(0.5f + a.x / uvSpan, 0.5f + a.z / uvSpan);
                Vector2 uvB = new Vector2(0.5f + b.x / uvSpan, 0.5f + b.z / uvSpan);
                AddFlatUvTriOutward(verts, uvs, tris, center, b, a, uvCenter, uvB, uvA, Vector3.up);
            }

            for (int r = 0; r < radii.Length - 1; r++)
            {
                bool isOuterSkirt = (r == radii.Length - 2);
                bool isInnerCurb = (r == 2);
                bool isMedRim = (r == 0);
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    Vector3 a = rings[r, i];
                    Vector3 b = rings[r, j];
                    Vector3 c = rings[r + 1, j];
                    Vector3 d = rings[r + 1, i];
                    Vector3 mid = (a + b + c + d) * 0.25f;
                    Vector3 radOut = new Vector3(mid.x, 0f, mid.z).normalized;
                    Vector3 expOut = isOuterSkirt
                        ? (radOut * 0.85f + Vector3.up * 0.52f).normalized
                        : (isInnerCurb
                            ? (-radOut * 0.65f + Vector3.up * 0.76f).normalized
                            : (isMedRim
                                ? (radOut * 0.45f + Vector3.up * 0.89f).normalized
                                : Vector3.up));

                    Vector2 uvA = new Vector2(0.5f + a.x / uvSpan, 0.5f + a.z / uvSpan);
                    Vector2 uvB = new Vector2(0.5f + b.x / uvSpan, 0.5f + b.z / uvSpan);
                    Vector2 uvC = new Vector2(0.5f + c.x / uvSpan, 0.5f + c.z / uvSpan);
                    Vector2 uvD = new Vector2(0.5f + d.x / uvSpan, 0.5f + d.z / uvSpan);

                    AddFlatUvTriOutward(verts, uvs, tris, a, b, c, uvA, uvB, uvC, expOut);
                    AddFlatUvTriOutward(verts, uvs, tris, a, c, d, uvA, uvC, uvD, expOut);
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_BuildSlotPlinth";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildOrganicCliffSkirtMesh()
        {
            // Stepped 3-tier stratified limestone escarpment dressing for eastern flank face at X=7.0 (Onda A4/A6):
            // length 10.0 m along Z ([-5, +5]), height [-0.22, +1.56], zero dark inverted overhang or module seam!
            const int zSegs = 14;
            const int yLevels = 7;
            float[] ys =    { -0.22f,  0.38f,  0.48f,  0.92f,  1.02f,  1.48f,  1.56f };
            float[] baseX = { -0.95f, -0.82f, -0.52f, -0.44f, -0.14f, -0.02f,  0.26f };

            Vector3[,] frontGrid = new Vector3[yLevels, zSegs + 1];
            Vector3[] innerMid = new Vector3[zSegs + 1];
            Vector3[] innerTop = new Vector3[zSegs + 1];

            for (int iz = 0; iz <= zSegs; iz++)
            {
                float tz = iz / (float)zSegs;
                float z = Mathf.Lerp(-5f, 5f, tz);
                float endTaper = Mathf.Sin(tz * Mathf.PI);
                float taperMix = Mathf.Lerp(0.78f, 1.0f, endTaper);

                for (int iy = 0; iy < yLevels; iy++)
                {
                    float jag = Mathf.Sin(z * 0.95f + iy * 0.28f) * 0.18f
                              + Mathf.Cos(z * 1.85f - iy * 0.22f) * 0.10f
                              + Mathf.Sin(z * 3.10f + iy * 0.45f) * 0.03f;
                    float x = Mathf.Clamp(baseX[iy] + jag * taperMix, -1.25f, 0.44f);
                    float y = ys[iy];
                    if (iy > 0 && iy < yLevels - 1)
                    {
                        y += Mathf.Sin(z * 1.55f + iy * 0.85f) * 0.055f;
                    }
                    frontGrid[iy, iz] = new Vector3(x, y, z);
                }

                // Tuck crest cleanly under FlankTopCap (Y=1.508 m) so no shadow gap or Z-fighting appears
                innerMid[iz] = new Vector3(0.58f, 1.535f + Mathf.Sin(z * 1.4f) * 0.012f, z);
                innerTop[iz] = new Vector3(0.92f, 1.495f, z);
            }

            List<Vector3> verts = new List<Vector3>(zSegs * (yLevels + 5) * 6);
            List<Vector2> uvs = new List<Vector2>(zSegs * (yLevels + 5) * 6);
            List<int> tris = new List<int>(zSegs * (yLevels + 5) * 6);
            const float uvScale = 0.28f;

            // 3 vertical rock faces + 2 sunlit horizontal rock ledges + rounded crest shoulder
            for (int iy = 0; iy < yLevels - 1; iy++)
            {
                Vector3 expOut;
                if (iy == 1 || iy == 3)
                {
                    expOut = new Vector3(-0.35f, 0.94f, 0f).normalized;
                }
                else if (iy == 5)
                {
                    expOut = new Vector3(-0.45f, 0.89f, 0f).normalized;
                }
                else
                {
                    expOut = Vector3.left;
                }

                for (int iz = 0; iz < zSegs; iz++)
                {
                    Vector3 a = frontGrid[iy, iz];
                    Vector3 b = frontGrid[iy, iz + 1];
                    Vector3 c = frontGrid[iy + 1, iz + 1];
                    Vector3 d = frontGrid[iy + 1, iz];
                    AddFlatTriOutward(verts, uvs, tris, a, b, c, expOut, uvScale);
                    AddFlatTriOutward(verts, uvs, tris, a, c, d, expOut, uvScale);
                }
            }

            // Mossy horizontal top shelf sloping down cleanly into the flank top cap
            for (int iz = 0; iz < zSegs; iz++)
            {
                Vector3 o0 = frontGrid[yLevels - 1, iz];
                Vector3 o1 = frontGrid[yLevels - 1, iz + 1];
                Vector3 m0 = innerMid[iz];
                Vector3 m1 = innerMid[iz + 1];
                Vector3 i0 = innerTop[iz];
                Vector3 i1 = innerTop[iz + 1];
                AddFlatTriOutward(verts, uvs, tris, o0, o1, m1, Vector3.up, uvScale);
                AddFlatTriOutward(verts, uvs, tris, o0, m1, m0, Vector3.up, uvScale);
                AddFlatTriOutward(verts, uvs, tris, m0, m1, i1, Vector3.up, uvScale);
                AddFlatTriOutward(verts, uvs, tris, m0, i1, i0, Vector3.up, uvScale);
            }

            // Clean side caps at Z = -5 and Z = +5
            for (int iy = 0; iy < yLevels - 1; iy++)
            {
                Vector3 backL = new Vector3(0.92f, frontGrid[iy, 0].y, -5f);
                Vector3 backLTop = new Vector3(0.92f, frontGrid[iy + 1, 0].y, -5f);
                AddFlatTriOutward(verts, uvs, tris, backL, frontGrid[iy, 0], frontGrid[iy + 1, 0], Vector3.back, uvScale);
                AddFlatTriOutward(verts, uvs, tris, backL, frontGrid[iy + 1, 0], backLTop, Vector3.back, uvScale);

                Vector3 backR = new Vector3(0.92f, frontGrid[iy, zSegs].y, 5f);
                Vector3 backRTop = new Vector3(0.92f, frontGrid[iy + 1, zSegs].y, 5f);
                AddFlatTriOutward(verts, uvs, tris, frontGrid[iy, zSegs], backR, backRTop, Vector3.forward, uvScale);
                AddFlatTriOutward(verts, uvs, tris, frontGrid[iy, zSegs], backRTop, frontGrid[iy + 1, zSegs], Vector3.forward, uvScale);
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_OrganicCliffSkirt";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildHillMoundMesh()
        {
            // Asymmetric organic low-poly hill (~10x8 m base, ~2.4 m height) for real silhouette relief
            const int sides = 12;
            float[] heights = { -0.18f, 0.55f, 1.38f, 2.02f };
            float[] rx = { 5.2f, 4.4f, 3.1f, 1.55f };
            float[] rz = { 4.2f, 3.55f, 2.45f, 1.25f };
            Vector2[] shifts =
            {
                new Vector2(0f, 0f),
                new Vector2(0.18f, -0.12f),
                new Vector2(-0.35f, 0.22f),
                new Vector2(-0.55f, 0.14f)
            };

            Vector3[][] rings = new Vector3[heights.Length][];
            for (int r = 0; r < heights.Length; r++)
            {
                rings[r] = new Vector3[sides];
                float angOff = r * 0.16f;
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f + angOff;
                    float lobe = 0.88f
                                 + 0.14f * Mathf.Sin(ang * 2f + 0.5f + r * 0.5f)
                                 + 0.09f * Mathf.Cos(ang * 3f - 0.8f + r * 0.35f);
                    float yBump = (r > 0) ? (0.14f * Mathf.Sin(ang * 2f - r * 0.7f) + 0.08f * Mathf.Cos(ang * 3f + r)) : 0f;
                    rings[r][i] = new Vector3(
                        shifts[r].x + Mathf.Cos(ang) * rx[r] * lobe,
                        heights[r] + yBump,
                        shifts[r].y + Mathf.Sin(ang) * rz[r] * lobe);
                }
            }

            Vector3 bottomCenter = new Vector3(0f, -0.18f, 0f);
            Vector3 topCenter = new Vector3(-0.60f, 2.42f, 0.16f);
            return BuildFlatLoftMesh("Mesh_HillMound", rings, true, bottomCenter, true, topCenter, 0.16f);
        }

        private static Mesh BuildSleekGateArchMesh()
        {
            // Sleek beveled metallic Gate Zero arch (03b reference — NO massive dome!):
            // centerline rx = 4.55 m, ry = 5.40 m -> inner clear span ~8.40 m (innerRx = 4.20 m), total height ~5.8 m
            const int archSegs = 36;
            const int tubeSegs = 10;
            const float rx = 4.55f;
            const float ry = 5.40f;
            const float baseRadialHalf = 0.35f; // foot inner = 4.55 - 0.35 = 4.20 m -> clear span 8.40 m
            const float baseDepthHalf = 0.36f;  // sleek 0.72 m Z depth at base

            Vector3[,] ringVerts = new Vector3[archSegs + 1, tubeSegs];
            for (int r = 0; r <= archSegs; r++)
            {
                float t = r / (float)archSegs;
                float ang = Mathf.Lerp(Mathf.PI, 0f, t); // left foot -> apex -> right foot
                float cosA = Mathf.Cos(ang);
                float sinA = Mathf.Sin(ang);

                Vector3 center = new Vector3(cosA * rx, sinA * ry, 0f);
                if (r == 0 || r == archSegs)
                {
                    center.y = -0.15f; // sink slightly into ground so arch never floats
                }

                // Ellipse outward normal in XY plane
                Vector3 radialOut = new Vector3(cosA / rx, sinA / ry, 0f).normalized;

                // Graceful taper toward apex + subtle flared feet + 3 elegant rib collars (t=0.22, 0.50 keystone, 0.78)
                float crownFactor = Mathf.Sin(t * Mathf.PI);
                float taper = Mathf.Lerp(1.0f, 0.76f, crownFactor);
                float footFlare = (t < 0.09f) ? Mathf.Lerp(1.24f, 1.0f, t / 0.09f)
                                : (t > 0.91f ? Mathf.Lerp(1.0f, 1.24f, (t - 0.91f) / 0.09f) : 1.0f);
                float dRibA = (t - 0.22f) / 0.028f;
                float dRibB = (t - 0.78f) / 0.028f;
                float dKey = (t - 0.50f) / 0.040f;
                float ribA = 1.0f + 0.16f * Mathf.Exp(-(dRibA * dRibA));
                float ribB = 1.0f + 0.16f * Mathf.Exp(-(dRibB * dRibB));
                float keystone = 1.0f + 0.32f * Mathf.Exp(-(dKey * dKey));
                float ribMul = Mathf.Max(keystone, Mathf.Max(ribA, ribB));

                float hr = baseRadialHalf * taper * footFlare * ribMul;
                float hz = baseDepthHalf * taper * footFlare * Mathf.Lerp(1.0f, 1.18f, (ribMul - 1.0f) / 0.32f);

                for (int i = 0; i < tubeSegs; i++)
                {
                    float v = (i / (float)tubeSegs) * Mathf.PI * 2f + Mathf.PI / tubeSegs;
                    ringVerts[r, i] = center + radialOut * (Mathf.Cos(v) * hr) + Vector3.forward * (Mathf.Sin(v) * hz);
                }
            }

            List<Vector3> verts = new List<Vector3>(archSegs * tubeSegs * 6 + tubeSegs * 6);
            List<Vector2> uvs = new List<Vector2>(archSegs * tubeSegs * 6 + tubeSegs * 6);
            List<int> tris = new List<int>(archSegs * tubeSegs * 6 + tubeSegs * 6);

            for (int r = 0; r < archSegs; r++)
            {
                float u0 = r / (float)archSegs;
                float u1 = (r + 1) / (float)archSegs;
                Vector3 segCenter = (GetRingCentroid(ringVerts, r, tubeSegs) + GetRingCentroid(ringVerts, r + 1, tubeSegs)) * 0.5f;

                for (int i = 0; i < tubeSegs; i++)
                {
                    int j = (i + 1) % tubeSegs;
                    float v0 = i / (float)tubeSegs;
                    float v1 = (i + 1) / (float)tubeSegs;

                    Vector3 a = ringVerts[r, i];
                    Vector3 b = ringVerts[r + 1, i];
                    Vector3 c = ringVerts[r + 1, j];
                    Vector3 d = ringVerts[r, j];
                    Vector3 outDir = ((a + b + c + d) * 0.25f) - segCenter;

                    AddFlatUvTriOutward(verts, uvs, tris, a, b, c, new Vector2(u0 * 6f, v0), new Vector2(u1 * 6f, v0), new Vector2(u1 * 6f, v1), outDir);
                    AddFlatUvTriOutward(verts, uvs, tris, a, c, d, new Vector2(u0 * 6f, v0), new Vector2(u1 * 6f, v1), new Vector2(u0 * 6f, v1), outDir);
                }
            }

            // Cap left & right feet downward
            Vector3 leftCenter = GetRingCentroid(ringVerts, 0, tubeSegs);
            Vector3 rightCenter = GetRingCentroid(ringVerts, archSegs, tubeSegs);
            for (int i = 0; i < tubeSegs; i++)
            {
                int j = (i + 1) % tubeSegs;
                AddFlatTriOutward(verts, uvs, tris, leftCenter, ringVerts[0, j], ringVerts[0, i], Vector3.down, 0.5f);
                AddFlatTriOutward(verts, uvs, tris, rightCenter, ringVerts[archSegs, i], ringVerts[archSegs, j], Vector3.down, 0.5f);
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_SleekGateArch";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildBushClusterMesh()
        {
            // Dense 4-lobe organic bush cluster (~1.8 x 1.1 x 1.6 m) for banks, cliff bases, and island rims
            List<Vector3> verts = new List<Vector3>(420);
            List<Vector2> uvs = new List<Vector2>(420);
            List<int> tris = new List<int>(420);

            AppendBushLobe(verts, uvs, tris, new Vector3(0f, 0.44f, 0.02f), 0.58f, 0.62f, 0.52f, 8, 0.4f);
            AppendBushLobe(verts, uvs, tris, new Vector3(-0.46f, 0.30f, -0.18f), 0.44f, 0.44f, 0.42f, 7, 1.9f);
            AppendBushLobe(verts, uvs, tris, new Vector3(0.46f, 0.32f, 0.14f), 0.45f, 0.46f, 0.42f, 7, 3.2f);
            AppendBushLobe(verts, uvs, tris, new Vector3(-0.08f, 0.28f, 0.38f), 0.40f, 0.38f, 0.38f, 7, 4.7f);

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_BushCluster";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AppendBushLobe(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3 center,
            float rx,
            float ry,
            float rz,
            int sides,
            float seed)
        {
            float[] normH = { -0.78f, -0.18f, 0.42f };
            float[] normR = { 0.84f, 1.00f, 0.66f };

            Vector3[][] rings = new Vector3[normH.Length][];
            for (int r = 0; r < normH.Length; r++)
            {
                rings[r] = new Vector3[sides];
                float shift = seed + r * 0.24f;
                for (int i = 0; i < sides; i++)
                {
                    float ang = (i / (float)sides) * Mathf.PI * 2f + shift;
                    float lump = 0.86f + 0.16f * Mathf.Sin(ang * 3f + seed + r) + 0.08f * Mathf.Cos(ang * 2f - seed);
                    float y = Mathf.Max(-0.06f, center.y + normH[r] * ry + 0.04f * Mathf.Sin(ang * 3f + r));
                    rings[r][i] = new Vector3(
                        center.x + Mathf.Cos(ang) * rx * normR[r] * lump,
                        y,
                        center.z + Mathf.Sin(ang) * rz * normR[r] * lump);
                }
            }

            Vector3 bottomCenter = new Vector3(center.x, -0.06f, center.z);
            Vector3 topCenter = new Vector3(center.x, center.y + 0.96f * ry, center.z);
            AppendLoftToSubmesh(verts, uvs, tris, rings, true, bottomCenter, true, topCenter, 0.8f);
        }

        private static Mesh BuildUgaClubMesh()
        {
            // Multi-submesh tribal club matching 04-lider-uga.png:
            // submesh 0 = wooden shaft, submesh 1 = lashed chipped stone head, submesh 2 = rope bindings
            List<Vector3> verts = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> woodTris = new List<int>();
            List<int> stoneTris = new List<int>();
            List<int> ropeTris = new List<int>();

            // 1. Wooden shaft (base at Y=0, handle slightly flared, thicker head socket at Y=1.72..2.08)
            const int shaftSides = 8;
            float[] shY = { 0f, 0.16f, 0.72f, 1.32f, 1.72f, 2.08f };
            float[] shR = { 0.12f, 0.085f, 0.095f, 0.125f, 0.165f, 0.135f };
            Vector2[] shC =
            {
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0.03f, 0.01f),
                new Vector2(0.01f, -0.02f),
                new Vector2(0f, 0f),
                new Vector2(-0.02f, 0.01f)
            };
            Vector3[][] shRings = new Vector3[shY.Length][];
            for (int r = 0; r < shY.Length; r++)
            {
                shRings[r] = new Vector3[shaftSides];
                for (int i = 0; i < shaftSides; i++)
                {
                    float ang = (i / (float)shaftSides) * Mathf.PI * 2f + r * 0.12f;
                    float knot = 0.92f + 0.12f * Mathf.Sin(ang * 3f + r);
                    float rad = shR[r] * knot;
                    shRings[r][i] = new Vector3(shC[r].x + Mathf.Cos(ang) * rad, shY[r], shC[r].y + Mathf.Sin(ang) * rad);
                }
            }
            AppendLoftToSubmesh(verts, uvs, woodTris, shRings, true, Vector3.zero, true, new Vector3(-0.02f, 2.16f, 0.01f), 1.3f);

            // 2. Chipped double-ended stone blade lashed across X at Y=1.70
            const int stoneSides = 6;
            float[] stX = { -0.58f, -0.34f, 0f, 0.34f, 0.58f };
            float[] stRy = { 0.08f, 0.25f, 0.28f, 0.24f, 0.09f };
            float[] stRz = { 0.06f, 0.18f, 0.22f, 0.19f, 0.07f };
            Vector3[][] stRings = new Vector3[stX.Length][];
            for (int r = 0; r < stX.Length; r++)
            {
                stRings[r] = new Vector3[stoneSides];
                for (int i = 0; i < stoneSides; i++)
                {
                    float ang = (i / (float)stoneSides) * Mathf.PI * 2f + r * 0.28f;
                    float chip = 0.88f + 0.16f * Mathf.Cos(ang * 2f + r * 1.1f);
                    stRings[r][i] = new Vector3(
                        stX[r],
                        1.70f + Mathf.Cos(ang) * stRy[r] * chip,
                        Mathf.Sin(ang) * stRz[r] * chip);
                }
            }
            AppendLoftToSubmesh(verts, uvs, stoneTris, stRings, true, new Vector3(-0.68f, 1.72f, 0f), true, new Vector3(0.68f, 1.68f, 0f), 1.2f);

            // 3. Rope lashings (handle grip wrap + crossed collar bands around stone head)
            AppendBandRing(verts, uvs, ropeTris, new Vector3(0f, 0.42f, 0f), Vector3.up, 0.112f, 0.16f, 10);
            AppendBandRing(verts, uvs, ropeTris, new Vector3(0f, 1.70f, 0f), new Vector3(0.68f, 0.72f, 0f).normalized, 0.29f, 0.09f, 10);
            AppendBandRing(verts, uvs, ropeTris, new Vector3(0f, 1.70f, 0f), new Vector3(-0.68f, 0.72f, 0f).normalized, 0.29f, 0.09f, 10);
            AppendBandRing(verts, uvs, ropeTris, new Vector3(0f, 1.46f, 0f), Vector3.up, 0.175f, 0.08f, 10);

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_UgaClub";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.subMeshCount = 3;
            mesh.SetTriangles(woodTris, 0);
            mesh.SetTriangles(stoneTris, 1);
            mesh.SetTriangles(ropeTris, 2);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AppendLoftToSubmesh(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3[][] rings,
            bool capStart,
            Vector3 startCenter,
            bool capEnd,
            Vector3 endCenter,
            float uvScale)
        {
            int ringCount = rings.Length;
            int sides = rings[0].Length;
            Vector3[] centroids = new Vector3[ringCount];
            for (int r = 0; r < ringCount; r++)
            {
                Vector3 c = Vector3.zero;
                for (int i = 0; i < sides; i++) c += rings[r][i];
                centroids[r] = c / sides;
            }

            for (int r = 0; r < ringCount - 1; r++)
            {
                Vector3 bandCenter = (centroids[r] + centroids[r + 1]) * 0.5f;
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    Vector3 a = rings[r][i];
                    Vector3 b = rings[r][j];
                    Vector3 c = rings[r + 1][j];
                    Vector3 d = rings[r + 1][i];
                    Vector3 outDir = ((a + b + c + d) * 0.25f) - bandCenter;
                    if (outDir.sqrMagnitude < 1e-6f) outDir = Vector3.right;
                    AddFlatTriOutward(verts, uvs, tris, a, b, c, outDir, uvScale);
                    AddFlatTriOutward(verts, uvs, tris, a, c, d, outDir, uvScale);
                }
            }

            if (capStart)
            {
                Vector3 outDir = (startCenter - centroids[0]).sqrMagnitude > 1e-6f
                    ? (startCenter - centroids[0]).normalized
                    : Vector3.down;
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    AddFlatTriOutward(verts, uvs, tris, startCenter, rings[0][j], rings[0][i], outDir, uvScale);
                }
            }

            if (capEnd)
            {
                int last = ringCount - 1;
                Vector3 outDir = (endCenter - centroids[last]).sqrMagnitude > 1e-6f
                    ? (endCenter - centroids[last]).normalized
                    : Vector3.up;
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    AddFlatTriOutward(verts, uvs, tris, endCenter, rings[last][i], rings[last][j], outDir, uvScale);
                }
            }
        }

        private static void AppendBandRing(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3 center,
            Vector3 axis,
            float radius,
            float height,
            int sides)
        {
            Vector3 up = axis.normalized;
            Vector3 refVec = Mathf.Abs(Vector3.Dot(up, Vector3.right)) < 0.9f ? Vector3.right : Vector3.forward;
            Vector3 tangent = Vector3.Cross(up, refVec).normalized;
            Vector3 bitangent = Vector3.Cross(up, tangent).normalized;
            float hh = height * 0.5f;

            Vector3[][] rings = new Vector3[2][];
            rings[0] = new Vector3[sides];
            rings[1] = new Vector3[sides];
            for (int i = 0; i < sides; i++)
            {
                float ang = (i / (float)sides) * Mathf.PI * 2f;
                Vector3 dir = tangent * Mathf.Cos(ang) + bitangent * Mathf.Sin(ang);
                rings[0][i] = center - up * hh + dir * radius;
                rings[1][i] = center + up * hh + dir * radius;
            }
            AppendLoftToSubmesh(verts, uvs, tris, rings, false, center, false, center, 2.0f);
        }

        private static Vector3 GetRingCentroid(Vector3[,] ringVerts, int r, int tubeSegs)
        {
            Vector3 sum = Vector3.zero;
            for (int t = 0; t < tubeSegs; t++)
            {
                sum += ringVerts[r, t];
            }
            return sum / tubeSegs;
        }

        private static void AddDoubleSidedTri(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3 a,
            Vector3 b,
            Vector3 c,
            Vector2 uvA,
            Vector2 uvB,
            Vector2 uvC)
        {
            int s = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            uvs.Add(uvA); uvs.Add(uvB); uvs.Add(uvC);
            tris.Add(s); tris.Add(s + 1); tris.Add(s + 2);

            int sb = verts.Count;
            verts.Add(a); verts.Add(c); verts.Add(b);
            uvs.Add(uvA); uvs.Add(uvC); uvs.Add(uvB);
            tris.Add(sb); tris.Add(sb + 1); tris.Add(sb + 2);
        }

        private static void AddFlatUvTriOutward(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3 a,
            Vector3 b,
            Vector3 c,
            Vector2 uvA,
            Vector2 uvB,
            Vector2 uvC,
            Vector3 expectedOutward)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            if (Vector3.Dot(n, expectedOutward) < 0f)
            {
                Vector3 tmp = b; b = c; c = tmp;
                Vector2 ut = uvB; uvB = uvC; uvC = ut;
            }
            int s = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            uvs.Add(uvA); uvs.Add(uvB); uvs.Add(uvC);
            tris.Add(s); tris.Add(s + 1); tris.Add(s + 2);
        }

        private static Mesh BuildFlatLoftMesh(
            string meshName,
            Vector3[][] rings,
            bool capBottom,
            Vector3 bottomCenter,
            bool capTop,
            Vector3 topCenter,
            float uvScale)
        {
            int ringCount = rings.Length;
            int sides = rings[0].Length;
            List<Vector3> verts = new List<Vector3>(ringCount * sides * 6 + sides * 6);
            List<Vector2> uvs = new List<Vector2>(ringCount * sides * 6 + sides * 6);
            List<int> tris = new List<int>(ringCount * sides * 6 + sides * 6);

            Vector3[] centroids = new Vector3[ringCount];
            for (int r = 0; r < ringCount; r++)
            {
                Vector3 c = Vector3.zero;
                for (int i = 0; i < sides; i++)
                {
                    c += rings[r][i];
                }
                centroids[r] = c / sides;
            }

            for (int r = 0; r < ringCount - 1; r++)
            {
                Vector3 bandCenter = (centroids[r] + centroids[r + 1]) * 0.5f;
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    Vector3 a = rings[r][i];
                    Vector3 b = rings[r][j];
                    Vector3 c = rings[r + 1][j];
                    Vector3 d = rings[r + 1][i];

                    Vector3 quadMid = (a + b + c + d) * 0.25f;
                    Vector3 outDir = quadMid - bandCenter;
                    if (outDir.sqrMagnitude < 1e-6f) outDir = Vector3.right;
                    AddFlatTriOutward(verts, uvs, tris, a, b, c, outDir, uvScale);
                    AddFlatTriOutward(verts, uvs, tris, a, c, d, outDir, uvScale);
                }
            }

            if (capBottom)
            {
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    AddFlatTriOutward(verts, uvs, tris, bottomCenter, rings[0][j], rings[0][i], Vector3.down, uvScale);
                }
            }

            if (capTop)
            {
                int topRing = ringCount - 1;
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    AddFlatTriOutward(verts, uvs, tris, topCenter, rings[topRing][i], rings[topRing][j], Vector3.up, uvScale);
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = meshName;
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddFlatTriOutward(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3 a,
            Vector3 b,
            Vector3 c,
            Vector3 expectedOutward,
            float uvScale)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            if (Vector3.Dot(n, expectedOutward) < 0f)
            {
                Vector3 tmp = b;
                b = c;
                c = tmp;
            }

            int start = verts.Count;
            verts.Add(a);
            verts.Add(b);
            verts.Add(c);
            uvs.Add(new Vector2(a.x * uvScale + 0.5f, a.y * uvScale + a.z * uvScale * 0.35f));
            uvs.Add(new Vector2(b.x * uvScale + 0.5f, b.y * uvScale + b.z * uvScale * 0.35f));
            uvs.Add(new Vector2(c.x * uvScale + 0.5f, c.y * uvScale + c.z * uvScale * 0.35f));
            tris.Add(start);
            tris.Add(start + 1);
            tris.Add(start + 2);
        }

        // ===================================================================
        // Gem Meshes
        // ===================================================================
        private static Vector2[] BuildHexagonPoints()
        {
            Vector2[] pts = new Vector2[6];
            for (int i = 0; i < 6; i++)
            {
                // Pointed-top vertical hexagon: vertex 0 at +Y (90 deg)
                float angle = (90f - i * 60f) * Mathf.Deg2Rad;
                pts[i] = new Vector2(Mathf.Cos(angle) * 0.42f, Mathf.Sin(angle) * 0.50f);
            }
            return pts;
        }

        private static Vector2[] BuildTrianglePoints()
        {
            // Equilateral-ish upright triangle pointing strictly +Y
            return new[]
            {
                new Vector2(0f, 0.52f),
                new Vector2(0.48f, -0.34f),
                new Vector2(-0.48f, -0.34f)
            };
        }

        private static Vector2[] BuildTeardropPoints(int segments)
        {
            Vector2[] pts = new Vector2[segments];
            for (int i = 0; i < segments; i++)
            {
                float t = (i / (float)segments) * Mathf.PI * 2f;
                float s = Mathf.Sin(t);
                float c = Mathf.Cos(t);
                // Pinch top tip (+Y), full rounded bottom (-Y)
                float pinch = Mathf.Pow(Mathf.Max(0f, 0.5f - 0.5f * c), 0.55f);
                float x = s * 0.36f * (0.26f + 0.86f * pinch);
                float y = c > 0f ? c * 0.52f : c * 0.44f;
                pts[i] = new Vector2(x, y - 0.04f);
            }
            return pts;
        }

        private static Vector2[] BuildSquarePoints()
        {
            // Straight axis-aligned square (NEVER rotated diamond!)
            return new[]
            {
                new Vector2(-0.40f, 0.40f),
                new Vector2(0.40f, 0.40f),
                new Vector2(0.40f, -0.40f),
                new Vector2(-0.40f, -0.40f)
            };
        }

        private static Vector2[] BuildOvalPoints(int segments)
        {
            Vector2[] pts = new Vector2[segments];
            for (int i = 0; i < segments; i++)
            {
                float angle = (90f - i * (360f / segments)) * Mathf.Deg2Rad;
                float s = Mathf.Sin(angle);
                float c = Mathf.Cos(angle);
                // Subtle egg taper: slightly narrower at +Y, fuller toward -Y
                float taper = 1f - 0.14f * s;
                pts[i] = new Vector2(c * 0.34f * taper, s * 0.50f);
            }
            return pts;
        }

        private static Vector2[] BuildDiamondPoints()
        {
            // Sharp vertical rhombus/diamond
            return new[]
            {
                new Vector2(0f, 0.54f),
                new Vector2(0.36f, 0f),
                new Vector2(0f, -0.54f),
                new Vector2(-0.36f, 0f)
            };
        }

        private static Mesh SaveOrUpdateMesh(string meshName, Vector2[] outer2D, float tableScale, float halfDepth, float girdleHalfZ)
        {
            Mesh generated = BuildFacetedGemMesh(meshName, outer2D, tableScale, halfDepth, girdleHalfZ);
            return SaveOrUpdateGeneratedMesh(meshName, generated);
        }

        private static Mesh SaveOrUpdateGeneratedMesh(string meshName, Mesh generated)
        {
            string path = MeshesFolder + "/" + meshName + ".asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(generated, existing);
                existing.name = meshName;
                EditorUtility.SetDirty(existing);
                UnityEngine.Object.DestroyImmediate(generated);
                return existing;
            }

            AssetDatabase.CreateAsset(generated, path);
            return generated;
        }

        private static Mesh BuildFacetedGemMesh(string meshName, Vector2[] outer2D, float tableScale, float halfDepth, float girdleHalfZ)
        {
            int n = outer2D.Length;
            Vector2 centroid = Vector2.zero;
            for (int i = 0; i < n; i++)
            {
                centroid += outer2D[i];
            }
            centroid /= n;

            Vector3[] fGirdle = new Vector3[n];
            Vector3[] bGirdle = new Vector3[n];
            Vector3[] fTable = new Vector3[n];
            Vector3[] bTable = new Vector3[n];

            for (int i = 0; i < n; i++)
            {
                Vector2 o = outer2D[i];
                Vector2 t = centroid + (o - centroid) * tableScale;
                fGirdle[i] = new Vector3(o.x, o.y, girdleHalfZ);
                bGirdle[i] = new Vector3(o.x, o.y, -girdleHalfZ);
                fTable[i] = new Vector3(t.x, t.y, halfDepth);
                bTable[i] = new Vector3(t.x, t.y, -halfDepth);
            }

            Vector3 fCenter = new Vector3(centroid.x, centroid.y, halfDepth + 0.015f);
            Vector3 bCenter = new Vector3(centroid.x, centroid.y, -(halfDepth + 0.015f));

            List<Vector3> verts = new List<Vector3>(n * 24);
            List<Vector2> uvs = new List<Vector2>(n * 24);
            List<int> tris = new List<int>(n * 24);

            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;

                // Front table cap
                AddTriOutward(verts, uvs, tris, fCenter, fTable[i], fTable[j], Vector3.forward);

                // Back table cap
                AddTriOutward(verts, uvs, tris, bCenter, bTable[j], bTable[i], Vector3.back);

                // Front crown bevel quad (2 crisp flat triangles)
                Vector3 fMid = (fGirdle[i] + fGirdle[j] + fTable[i] + fTable[j]) * 0.25f;
                Vector3 fOutDir = new Vector3(fMid.x - centroid.x, fMid.y - centroid.y, 0.45f).normalized;
                AddTriOutward(verts, uvs, tris, fGirdle[i], fGirdle[j], fTable[j], fOutDir);
                AddTriOutward(verts, uvs, tris, fGirdle[i], fTable[j], fTable[i], fOutDir);

                // Back crown bevel quad
                Vector3 bMid = (bGirdle[i] + bGirdle[j] + bTable[i] + bTable[j]) * 0.25f;
                Vector3 bOutDir = new Vector3(bMid.x - centroid.x, bMid.y - centroid.y, -0.45f).normalized;
                AddTriOutward(verts, uvs, tris, bGirdle[j], bGirdle[i], bTable[i], bOutDir);
                AddTriOutward(verts, uvs, tris, bGirdle[j], bTable[i], bTable[j], bOutDir);

                // Girdle side band
                Vector3 gMid = (fGirdle[i] + fGirdle[j] + bGirdle[i] + bGirdle[j]) * 0.25f;
                Vector3 gOutDir = new Vector3(gMid.x - centroid.x, gMid.y - centroid.y, 0f).normalized;
                AddTriOutward(verts, uvs, tris, bGirdle[i], bGirdle[j], fGirdle[j], gOutDir);
                AddTriOutward(verts, uvs, tris, bGirdle[i], fGirdle[j], fGirdle[i], gOutDir);
            }

            Mesh mesh = new Mesh();
            mesh.name = meshName;
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddTriOutward(
            List<Vector3> verts,
            List<Vector2> uvs,
            List<int> tris,
            Vector3 a,
            Vector3 b,
            Vector3 c,
            Vector3 expectedOutward)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            if (Vector3.Dot(n, expectedOutward) < 0f)
            {
                Vector3 tmp = b;
                b = c;
                c = tmp;
            }

            int start = verts.Count;
            verts.Add(a);
            verts.Add(b);
            verts.Add(c);
            uvs.Add(new Vector2(a.x + 0.5f, a.y + 0.5f));
            uvs.Add(new Vector2(b.x + 0.5f, b.y + 0.5f));
            uvs.Add(new Vector2(c.x + 0.5f, c.y + 0.5f));
            tris.Add(start);
            tris.Add(start + 1);
            tris.Add(start + 2);
        }

        public static void EnsureFolder(string assetFolderPath)
        {
            if (AssetDatabase.IsValidFolder(assetFolderPath))
            {
                return;
            }

            string normalized = assetFolderPath.Replace('\\', '/').TrimEnd('/');
            string[] parts = normalized.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
        }
    }
}
