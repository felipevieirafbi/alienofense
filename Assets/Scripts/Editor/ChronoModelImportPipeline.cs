using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using ChronoCoalition.Core;
using UnityEditor;
using UnityEngine;

namespace ChronoCoalition.Editor
{
    public static class ChronoModelImportPipeline
    {
        private const string DryRunDir = "Assets/Art/Models/_Phase3PipelineDryRun";
        private const string ReportPath = "docs/entregas/fase-3-preparacao/pipeline-dryrun-report.json";
        private const float RawPlaceholderHeightMeters = 2.90f;
        private const float RawPlaceholderMinYMeters = 0.50f;

        public static void ConfigureModelImporter(string assetPath, Phase3ModelSpec spec, float rawHeightMeters)
        {
            ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer == null)
            {
                throw new InvalidOperationException("ModelImporter ausente para: " + assetPath);
            }

            importer.globalScale = Phase3AssetSpecs.ComputeUniformScaleFactor(rawHeightMeters, spec.TargetHeightMeters);
            importer.isReadable = false;
            importer.meshCompression = ModelImporterMeshCompression.Medium;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            importer.SaveAndReimport();
        }

        public static GameObject BuildValidatedCharacterPrefab(
            string lod0AssetPath,
            string lod1AssetPath,
            string materialAssetPath,
            string prefabAssetPath,
            Phase3ModelSpec spec)
        {
            Mesh lod0Mesh = LoadFirstMesh(lod0AssetPath);
            Mesh lod1Mesh = LoadFirstMesh(lod1AssetPath);
            if (lod0Mesh == null || lod1Mesh == null)
            {
                throw new InvalidOperationException("Falha ao carregar malhas LOD0/LOD1 importadas.");
            }

            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                throw new InvalidOperationException("Shader 'Universal Render Pipeline/Lit' nao encontrado.");
            }

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(materialAssetPath);
            if (mat == null)
            {
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, materialAssetPath);
            }
            else
            {
                mat.shader = urpLit;
            }

            mat.SetColor("_BaseColor", new Color(0.557f, 0.639f, 0.745f, 1f)); // #8EA3BE Grey base
            mat.SetFloat("_Smoothness", 0.45f);
            mat.SetFloat("_Metallic", 0.15f);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);

            float pivotOffsetY = Phase3AssetSpecs.ComputePivotYOffset(lod0Mesh.bounds.min.y);

            GameObject root = new GameObject(spec.Id + "_Validated");
            GameObject lod0Go = new GameObject("LOD0");
            lod0Go.transform.SetParent(root.transform, false);
            lod0Go.transform.localPosition = new Vector3(0f, pivotOffsetY, 0f);
            MeshFilter mf0 = lod0Go.AddComponent<MeshFilter>();
            mf0.sharedMesh = lod0Mesh;
            MeshRenderer mr0 = lod0Go.AddComponent<MeshRenderer>();
            mr0.sharedMaterial = mat;

            GameObject lod1Go = new GameObject("LOD1");
            lod1Go.transform.SetParent(root.transform, false);
            lod1Go.transform.localPosition = new Vector3(0f, pivotOffsetY, 0f);
            MeshFilter mf1 = lod1Go.AddComponent<MeshFilter>();
            mf1.sharedMesh = lod1Mesh;
            MeshRenderer mr1 = lod1Go.AddComponent<MeshRenderer>();
            mr1.sharedMaterial = mat;

            LODGroup lodGroup = root.AddComponent<LODGroup>();
            LOD[] lods =
            {
                new LOD(spec.Lod0ScreenHeight, new Renderer[] { mr0 }),
                new LOD(spec.Lod1ScreenHeight, new Renderer[] { mr1 })
            };
            lodGroup.SetLODs(lods);
            lodGroup.RecalculateBounds();

            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.radius = spec.ColliderRadius;
            col.height = spec.TargetHeightMeters;
            col.center = new Vector3(0f, spec.TargetHeightMeters * 0.5f, 0f);

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabAssetPath);
            UnityEngine.Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            return saved;
        }

        [MenuItem("Chrono Coalition/Phase 3/Run Disposable Import Pipeline Dry-Run")]
        public static void RunPhase3ImportPipelineDryRun()
        {
            Directory.CreateDirectory(DryRunDir);
            string reportDir = Path.GetDirectoryName(ReportPath);
            if (!string.IsNullOrEmpty(reportDir))
            {
                Directory.CreateDirectory(reportDir);
            }

            string lod0Path = DryRunDir + "/GreyPlaceholder_LOD0.obj";
            string lod1Path = DryRunDir + "/GreyPlaceholder_LOD1.obj";
            string matPath = DryRunDir + "/Mat_GreyDryRun_URPLit.mat";
            string prefabPath = DryRunDir + "/GreyPlaceholder_Validated.prefab";

            WriteProceduralHumanoidObj(lod0Path, 16, RawPlaceholderMinYMeters, RawPlaceholderHeightMeters);
            WriteProceduralHumanoidObj(lod1Path, 6, RawPlaceholderMinYMeters, RawPlaceholderHeightMeters);

            AssetDatabase.ImportAsset(lod0Path, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(lod1Path, ImportAssetOptions.ForceUpdate);

            // Reset scale to 1.0 first so repeated runs always measure true raw bounds
            ResetImporterScale(lod0Path);
            ResetImporterScale(lod1Path);

            Mesh rawLod0 = LoadFirstMesh(lod0Path);
            if (rawLod0 == null)
            {
                throw new InvalidOperationException("Falha ao importar malha bruta LOD0.");
            }

            float rawHeight = rawLod0.bounds.size.y;
            float rawMinY = rawLod0.bounds.min.y;

            Phase3ModelSpec spec = Phase3AssetSpecs.P1Grey;
            ConfigureModelImporter(lod0Path, spec, rawHeight);
            ConfigureModelImporter(lod1Path, spec, rawHeight);

            GameObject prefab = BuildValidatedCharacterPrefab(lod0Path, lod1Path, matPath, prefabPath, spec);
            if (prefab == null)
            {
                throw new InvalidOperationException("Falha ao salvar prefab validado.");
            }

            // Re-instantiate prefab to audit all 6 invariants independently
            GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            try
            {
                LODGroup lodGroup = instance.GetComponent<LODGroup>();
                LOD[] lods = lodGroup != null ? lodGroup.GetLODs() : Array.Empty<LOD>();
                CapsuleCollider col = instance.GetComponent<CapsuleCollider>();
                Transform lod0Child = instance.transform.Find("LOD0");
                Transform lod1Child = instance.transform.Find("LOD1");
                MeshRenderer mr0 = lod0Child != null ? lod0Child.GetComponent<MeshRenderer>() : null;
                MeshFilter mf0 = lod0Child != null ? lod0Child.GetComponent<MeshFilter>() : null;
                MeshFilter mf1 = lod1Child != null ? lod1Child.GetComponent<MeshFilter>() : null;

                float finalHeight = mr0 != null ? mr0.bounds.size.y : 0f;
                float finalMinY = mr0 != null ? mr0.bounds.min.y : 999f;
                string shaderName = (mr0 != null && mr0.sharedMaterial != null && mr0.sharedMaterial.shader != null)
                    ? mr0.sharedMaterial.shader.name
                    : string.Empty;
                bool gpuInstancing = mr0 != null && mr0.sharedMaterial != null && mr0.sharedMaterial.enableInstancing;
                int lod0Tris = (mf0 != null && mf0.sharedMesh != null) ? (mf0.sharedMesh.triangles.Length / 3) : 0;
                int lod1Tris = (mf1 != null && mf1.sharedMesh != null) ? (mf1.sharedMesh.triangles.Length / 3) : 0;
                float lod0Screen = lods.Length > 0 ? lods[0].screenRelativeTransitionHeight : 0f;
                float lod1Screen = lods.Length > 1 ? lods[1].screenRelativeTransitionHeight : 0f;
                ModelImporter imp0 = AssetImporter.GetAtPath(lod0Path) as ModelImporter;
                bool isReadable = imp0 != null && imp0.isReadable;

                string metaFull = lod0Path + ".meta";
                bool metaForceText = File.Exists(metaFull) && File.ReadAllText(metaFull).StartsWith("fileFormatVersion: 2", StringComparison.Ordinal);
                bool prefabForceText = File.Exists(prefabPath) && File.ReadAllText(prefabPath).StartsWith("%YAML 1.1", StringComparison.Ordinal);

                bool heightOk = Mathf.Abs(finalHeight - spec.TargetHeightMeters) <= 0.02f;
                bool pivotOk = Mathf.Abs(finalMinY) <= 0.01f;
                bool urpOk = shaderName == "Universal Render Pipeline/Lit" && gpuInstancing;
                bool lodOk = lods.Length == 2 && lod0Tris > lod1Tris && lod1Tris > 0 &&
                             Mathf.Abs(lod0Screen - spec.Lod0ScreenHeight) <= 0.005f &&
                             Mathf.Abs(lod1Screen - spec.Lod1ScreenHeight) <= 0.005f;
                bool colOk = col != null &&
                             Mathf.Abs(col.radius - spec.ColliderRadius) <= 0.005f &&
                             Mathf.Abs(col.height - spec.TargetHeightMeters) <= 0.005f &&
                             Mathf.Abs(col.center.y - spec.TargetHeightMeters * 0.5f) <= 0.005f;
                bool hygieneOk = !isReadable && metaForceText && prefabForceText;
                bool allOk = heightOk && pivotOk && urpOk && lodOk && colOk && hygieneOk;

                CultureInfo inv = CultureInfo.InvariantCulture;
                StringBuilder sb = new StringBuilder(1024);
                sb.AppendLine("{");
                sb.AppendLine("  \"unity_version\": \"" + Application.unityVersion + "\",");
                sb.AppendLine("  \"spec_id\": \"" + spec.Id + "\",");
                sb.AppendLine("  \"source\": \"procedural_disposable_obj_zero_meshy\",");
                sb.AppendLine("  \"meshy_credits_spent\": 0,");
                sb.AppendLine("  \"raw_height_m\": " + rawHeight.ToString("0.000", inv) + ",");
                sb.AppendLine("  \"final_height_m\": " + finalHeight.ToString("0.000", inv) + ",");
                sb.AppendLine("  \"raw_min_y_m\": " + rawMinY.ToString("0.000", inv) + ",");
                sb.AppendLine("  \"final_min_y_m\": " + finalMinY.ToString("0.000", inv) + ",");
                sb.AppendLine("  \"applied_global_scale\": " + (imp0 != null ? imp0.globalScale : 1f).ToString("0.000", inv) + ",");
                sb.AppendLine("  \"shader_name\": \"" + shaderName + "\",");
                sb.AppendLine("  \"gpu_instancing\": " + (gpuInstancing ? "true" : "false") + ",");
                sb.AppendLine("  \"lod_count\": " + lods.Length + ",");
                sb.AppendLine("  \"lod0_tris\": " + lod0Tris + ",");
                sb.AppendLine("  \"lod1_tris\": " + lod1Tris + ",");
                sb.AppendLine("  \"lod0_screen\": " + lod0Screen.ToString("0.00", inv) + ",");
                sb.AppendLine("  \"lod1_screen\": " + lod1Screen.ToString("0.00", inv) + ",");
                sb.AppendLine("  \"collider_radius\": " + (col != null ? col.radius : 0f).ToString("0.000", inv) + ",");
                sb.AppendLine("  \"collider_height\": " + (col != null ? col.height : 0f).ToString("0.000", inv) + ",");
                sb.AppendLine("  \"collider_center_y\": " + (col != null ? col.center.y : 0f).ToString("0.000", inv) + ",");
                sb.AppendLine("  \"is_readable\": " + (isReadable ? "true" : "false") + ",");
                sb.AppendLine("  \"meta_force_text\": " + (metaForceText ? "true" : "false") + ",");
                sb.AppendLine("  \"prefab_force_text\": " + (prefabForceText ? "true" : "false") + ",");
                sb.AppendLine("  \"checks\": {");
                sb.AppendLine("    \"height_normalized\": " + (heightOk ? "true" : "false") + ",");
                sb.AppendLine("    \"pivot_at_feet\": " + (pivotOk ? "true" : "false") + ",");
                sb.AppendLine("    \"urp_lit_instanced\": " + (urpOk ? "true" : "false") + ",");
                sb.AppendLine("    \"lod_group_valid\": " + (lodOk ? "true" : "false") + ",");
                sb.AppendLine("    \"collider_matched\": " + (colOk ? "true" : "false") + ",");
                sb.AppendLine("    \"force_text_and_non_readable\": " + (hygieneOk ? "true" : "false"));
                sb.AppendLine("  },");
                sb.AppendLine("  \"all_checks_passed\": " + (allOk ? "true" : "false"));
                sb.AppendLine("}");
                File.WriteAllText(ReportPath, sb.ToString(), new UTF8Encoding(false));

                if (!allOk)
                {
                    Debug.LogError("[Phase3DryRun] Falha em invariantes: " + sb);
                    if (Application.isBatchMode) EditorApplication.Exit(1);
                    return;
                }

                Debug.Log("[Phase3DryRun] PASSOU 6/6 invariantes: rawH=" + rawHeight.ToString("0.00", inv) +
                          " -> finalH=" + finalHeight.ToString("0.00", inv) +
                          ", rawMinY=" + rawMinY.ToString("0.00", inv) +
                          " -> finalMinY=" + finalMinY.ToString("0.00", inv) +
                          ", LOD0=" + lod0Tris + " tris, LOD1=" + lod1Tris + " tris.");
            }
            finally
            {
                if (instance != null)
                {
                    UnityEngine.Object.DestroyImmediate(instance);
                }
            }
        }

        private static void ResetImporterScale(string assetPath)
        {
            ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer == null) return;
            importer.globalScale = 1f;
            importer.isReadable = false;
            importer.SaveAndReimport();
        }

        private static Mesh LoadFirstMesh(string assetPath)
        {
            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            for (int i = 0; i < assets.Length; i++)
            {
                Mesh m = assets[i] as Mesh;
                if (m != null)
                {
                    return m;
                }
            }
            return null;
        }

        private static void WriteProceduralHumanoidObj(string path, int radialSegments, float minY, float totalHeight)
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            StringBuilder sb = new StringBuilder(4096);
            sb.AppendLine("# Procedural disposable Grey silhouette placeholder (zero Meshy)");
            sb.AppendLine("o GreyPlaceholder");

            float[] heights = { 0f, 0.25f, 0.58f, 0.72f, 0.90f, 1.0f };
            float[] radii = { 0.24f, 0.36f, 0.44f, 0.22f, 0.32f, 0.14f };

            List<Vector3> verts = new List<Vector3>();
            int ringCount = heights.Length;
            for (int r = 0; r < ringCount; r++)
            {
                float y = minY + heights[r] * totalHeight;
                float rad = radii[r];
                for (int s = 0; s < radialSegments; s++)
                {
                    float ang = (s / (float)radialSegments) * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(ang) * rad, y, Mathf.Sin(ang) * rad));
                }
            }

            int bottomCenterIdx = verts.Count + 1;
            verts.Add(new Vector3(0f, minY, 0f));
            int topCenterIdx = verts.Count + 1;
            verts.Add(new Vector3(0f, minY + totalHeight, 0f));

            for (int i = 0; i < verts.Count; i++)
            {
                Vector3 v = verts[i];
                sb.AppendLine(string.Format(inv, "v {0:0.0000} {1:0.0000} {2:0.0000}", v.x, v.y, v.z));
            }

            for (int r = 0; r < ringCount - 1; r++)
            {
                int rowA = r * radialSegments + 1;
                int rowB = (r + 1) * radialSegments + 1;
                for (int s = 0; s < radialSegments; s++)
                {
                    int sn = (s + 1) % radialSegments;
                    int a = rowA + s;
                    int b = rowA + sn;
                    int c = rowB + sn;
                    int d = rowB + s;
                    sb.AppendLine($"f {a} {c} {b}");
                    sb.AppendLine($"f {a} {d} {c}");
                }
            }

            for (int s = 0; s < radialSegments; s++)
            {
                int sn = (s + 1) % radialSegments;
                sb.AppendLine($"f {bottomCenterIdx} {1 + s} {1 + sn}");
                int topBase = (ringCount - 1) * radialSegments + 1;
                sb.AppendLine($"f {topCenterIdx} {topBase + sn} {topBase + s}");
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        }
    }
}
