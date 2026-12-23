using System;
using System.Collections.Generic;
using System.IO;
using ChronoCoalition.Core;
using ChronoCoalition.Core.Combat;
using ChronoCoalition.Runtime;
using ChronoCoalition.Runtime.Combat;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;

namespace ChronoCoalition.Editor
{
    public static class ChronoProjectSetup
    {
        private const string MaterialsDir = "Assets/Art/Materials";
        private const string PrefabsDir = "Assets/Prefabs";
        private const string ScenesDir = "Assets/Scenes";
        private const string FontsDir = "Assets/Art/Fonts";
        private const string ResourcesDir = "Assets/Resources";

        private const string DisplayFontAssetPath = FontsDir + "/Bahnschrift SDF.asset";
        private const string BodyFontAssetPath = FontsDir + "/SegoeUI SDF.asset";
        private const string ThemeAssetPath = ResourcesDir + "/BibleThemeAssets.asset";

        private const int LayerGround = 8;
        private const int LayerElevatedFlank = 9;
        private const int LayerInvisibleWall = 10;
        private const int LayerLoSBlocker = 11;
        private const int LayerHero = 12;
        private const int LayerEnemy = 13;
        private const int LayerBuildSlot = 14;
        private const int LayerEnemyTower = 15;
        private const int LayerAllyTower = 16;
        private const int LayerProjectile = 17;

        private const string PreloadCharacters =
            " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
            "áéíóúâêôãõçÁÉÍÓÚÂÊÔÃÕÇàÀ°ºª·—–•×→←↑↓Ø…“”‘’";

        private sealed class MaterialBank
        {
            public Material BaseDeck;
            public Material BaseIslandGround;
            public Material Era1Ground;
            public Material Era1Grass;
            public Material Era1Road;
            public Material Era1RoadChoke;
            public Material Era1Flank;
            public Material Era1Cliff;
            public Material Era1River;
            public Material BaseRiver;
            public Material RiverBedPebbles;
            public Material StoneDark;
            public Material ArenaStone;
            public Material RampStone;
            public Material WoodLogs;
            public Material WoodBridge;
            public Material DarkSlate;
            public Material NavyTrim;
            public Material BrushedSilver;
            public Material SteelDark;
            public Material TealEnergy;
            public Material GoldTrim;
            public Material GreySuit;
            public Material GreyCloak;
            public Material GreySkin;
            public Material GreyEye;
            public Material FoliageGreen;
            public Material FoliageLight;
            public Material FoliageDarkPine;
            public Material FoliageDeep;
            public Material FoliageMid;
            public Material FoliageSun;
            public Material FoliageSunBright;
            public Material BushDeep;
            public Material BushBright;
            public Material RockMossy;
            public Material RockWarm;
            public Material TrunkBrown;
            public Material WoodBench;
            public Material BrassTrim;
            public Material DirtRamp;
            public Material BuildSlotPad;
            public Material CyanEnergy;
            public Material DangerOrange;
            public Material BannerOrange;
            public Material CaveDark;
            public Material FireAmber;
            public Material FireCore;
            public Material EmberPit;
            public Material FlameOuter;
            public Material FlameMid;
            public Material FlameInner;
            public Material FlameStylizedMain;
            public Material FlameStylizedOuter;
            public Material FireGlowPool;
            public Material RopeGold;
            public Material BadgeBg;
            public Material BadgeBorder;
            public Material GroundShadow;
            public Material PortalCurtain;
            public Material PortalVortexCyan;
            public Material PortalVortexTeal;
            public Material PortalWaterPool;
            public Material HoverRing;
            public Material ShelterCyan;
            public Material SlotEmerald;
            public Material SlotDiscLime;
            public Material TrailGlow;
            public Material ParticleAdditive;
            public Material ParticleAlpha;
            public Material HoloPurple;
            public Material HoloCyan;
            public Material HoloOrange;
            public Material HoloGreen;
            public Material SkinUga;
            public Material UgaFurDark;
            public Material UgaPelt;
            public Material UgaHair;
            public Material BoneWhite;
            public Material EnemySkinClubman;
            public Material EnemySkinSlinger;
            public Material PsychicPulseCore;
            public Material PsychicPulseHalo;
            public Material HealthBarFillEnemy;
            public Material HealthBarFillHero;
            public Material[] Gems = new Material[6];
        }

        private sealed class PrefabBank
        {
            public GameObject GreyTestCharacter;
            public GameObject TemporalAnchor;
            public GameObject GateZero;
            public GameObject GeneratorTowerBonfire;
            public GameObject BuildSlot;
            public GameObject ShelterPocket;
            public GameObject BaseStation;
            public GameObject EnemyClubman;
            public GameObject EnemySlinger;
            public GameObject PsychicPulseProjectile;
            public GameObject SlingStoneProjectile;
        }

        [MenuItem("Chrono Coalition/Build All Phase 0 & 1")]
        public static void BuildAllPhase0And1()
        {
            Debug.Log("[ChronoProjectSetup] === INICIANDO SETUP FASE 0 & 1 ===");

            ImportTmpEssentialResourcesIfNeeded();
            ConfigureProjectSettingsAndUrp();
            ConfigureTextureImporters();

            TMP_FontAsset displayFont = EnsureDynamicSdfFont(FontsDir + "/Bahnschrift.ttf", DisplayFontAssetPath, "Bahnschrift SDF");
            TMP_FontAsset bodyFont = EnsureDynamicSdfFont(FontsDir + "/SegoeUI.ttf", BodyFontAssetPath, "SegoeUI SDF");
            if (displayFont != null && bodyFont != null)
            {
                if (displayFont.fallbackFontAssetTable == null)
                {
                    displayFont.fallbackFontAssetTable = new List<TMP_FontAsset>();
                }
                if (!displayFont.fallbackFontAssetTable.Contains(bodyFont))
                {
                    displayFont.fallbackFontAssetTable.Add(bodyFont);
                    EditorUtility.SetDirty(displayFont);
                }
            }

            BibleThemeAssets theme = BuildOrUpdateThemeAsset(displayFont, bodyFont);

            Mesh[] gemMeshes = ChronoMeshFactory.EnsureAllGemMeshes();
            EnvironmentMeshBank envMeshes = ChronoMeshFactory.EnsureEnvironmentMeshes();
            MaterialBank mats = BuildMaterials();
            VolumeProfile baseProfile = EnsureVolumeProfile(MaterialsDir + "/Profile_CoalitionBase.asset");
            VolumeProfile era1Profile = EnsureVolumeProfile(MaterialsDir + "/Profile_Era01.asset");

            PrefabBank prefabs = BuildPrefabs(gemMeshes, envMeshes, mats);

            BuildBootScene();
            BuildMainMenuScene();
            BuildCoalitionBaseScene(prefabs, gemMeshes, envMeshes, mats, baseProfile, displayFont);
            BuildEra01PrimitivaScene(prefabs, envMeshes, mats, era1Profile, displayFont);

            UpdateBuildSettingsScenes();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[ChronoProjectSetup] === CONCLUÍDO COM SUCESSO (Tema: " + (theme != null ? theme.name : "null") + ") ===");
        }

        // ===================================================================
        // 1. TMP Essential Resources
        // ===================================================================
        private static void ImportTmpEssentialResourcesIfNeeded()
        {
            if (Directory.Exists("Assets/TextMesh Pro"))
            {
                return;
            }

            if (!Directory.Exists("Library/PackageCache"))
            {
                Debug.LogWarning("[ChronoProjectSetup] Library/PackageCache ausente; pulando importação automática do TMP.");
                return;
            }

            string[] uguiDirs = Directory.GetDirectories("Library/PackageCache", "com.unity.ugui*");
            for (int i = 0; i < uguiDirs.Length; i++)
            {
                string pkgPath = Path.Combine(uguiDirs[i], "Package Resources", "TMP Essential Resources.unitypackage");
                if (File.Exists(pkgPath))
                {
                    Debug.Log("[ChronoProjectSetup] Importando TMP Essential Resources de: " + pkgPath);
                    AssetDatabase.ImportPackage(pkgPath, false);
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    return;
                }
            }

            Debug.LogWarning("[ChronoProjectSetup] TMP Essential Resources.unitypackage não encontrado em com.unity.ugui*.");
        }

        // ===================================================================
        // 2. TextureImporters
        // ===================================================================
        private static void ConfigureTextureImporters()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            ConfigureSpriteImporter("Assets/Art/Branding/logo-v3-04-clean.png", true, 1024, Vector4.zero, TextureWrapMode.Clamp, TextureImporterCompression.CompressedHQ);
            ConfigureSpriteImporter("Assets/Art/Branding/key-art-02a-1080p.png", false, 2048, Vector4.zero, TextureWrapMode.Clamp, TextureImporterCompression.Compressed);

            string[] gemPaths =
            {
                "Assets/Art/Gems/gem_01_grey_hexagon.png",
                "Assets/Art/Gems/gem_02_reptiliano_triangle.png",
                "Assets/Art/Gems/gem_03_arcturiano_teardrop.png",
                "Assets/Art/Gems/gem_04_anunaki_square.png",
                "Assets/Art/Gems/gem_05_mantis_oval.png",
                "Assets/Art/Gems/gem_06_nordico_diamond.png"
            };
            for (int i = 0; i < gemPaths.Length; i++)
            {
                ConfigureSpriteImporter(gemPaths[i], true, 256, Vector4.zero, TextureWrapMode.Clamp, TextureImporterCompression.CompressedHQ, true);
            }

            string[] heroPaths =
            {
                "Assets/Art/Heroes/hero_01_grey.png",
                "Assets/Art/Heroes/hero_02_reptiliano.png",
                "Assets/Art/Heroes/hero_03_arcturiano.png",
                "Assets/Art/Heroes/hero_04_anunaki.png",
                "Assets/Art/Heroes/hero_05_mantis.png",
                "Assets/Art/Heroes/hero_06_nordico.png"
            };
            for (int i = 0; i < heroPaths.Length; i++)
            {
                ConfigureSpriteImporter(heroPaths[i], true, 1024, Vector4.zero, TextureWrapMode.Clamp, TextureImporterCompression.CompressedHQ, false);
            }

            ConfigureSpriteImporter("Assets/Art/UI/ui_panel_9slice.png", true, 512, new Vector4(32f, 32f, 32f, 32f), TextureWrapMode.Clamp, TextureImporterCompression.CompressedHQ);
            ConfigureSpriteImporter("Assets/Art/UI/ui_button_9slice.png", true, 512, new Vector4(22f, 22f, 22f, 22f), TextureWrapMode.Clamp, TextureImporterCompression.CompressedHQ);
            ConfigureSpriteImporter("Assets/Art/UI/ui_button_obsidian_gold.png", true, 512, new Vector4(32f, 32f, 32f, 32f), TextureWrapMode.Clamp, TextureImporterCompression.CompressedHQ);
            ConfigureSpriteImporter("Assets/Art/UI/ui_button_primary_gold.png", true, 512, new Vector4(32f, 32f, 32f, 32f), TextureWrapMode.Clamp, TextureImporterCompression.CompressedHQ);
            ConfigureSpriteImporter("Assets/Art/UI/ui_badge_pill.png", true, 512, new Vector4(24f, 24f, 24f, 24f), TextureWrapMode.Clamp, TextureImporterCompression.CompressedHQ);
            ConfigureSpriteImporter("Assets/Art/UI/ui_circle_soft.png", true, 256, Vector4.zero, TextureWrapMode.Clamp, TextureImporterCompression.CompressedHQ);
            ConfigureSpriteImporter("Assets/Art/UI/ui_ring.png", true, 256, Vector4.zero, TextureWrapMode.Clamp, TextureImporterCompression.CompressedHQ);

            ConfigureTileTextureImporter("Assets/Art/Textures/tex_era1_grass.png", 1024, TextureWrapMode.Repeat, false);
            ConfigureTileTextureImporter("Assets/Art/Textures/tex_era1_road.png", 1024, TextureWrapMode.Repeat, false);
            ConfigureTileTextureImporter("Assets/Art/Textures/tex_era1_cliff.png", 1024, TextureWrapMode.Repeat, false);
            ConfigureTileTextureImporter("Assets/Art/Textures/tex_riverbed_pebbles.png", 1024, TextureWrapMode.Repeat, false);
            ConfigureTileTextureImporter("Assets/Art/Textures/tex_arena_stone.png", 1024, TextureWrapMode.Repeat, false);
            ConfigureTileTextureImporter("Assets/Art/Textures/tex_base_deck.png", 1024, TextureWrapMode.Repeat, false);
            ConfigureTileTextureImporter("Assets/Art/Textures/tex_water_caustics.png", 512, TextureWrapMode.Repeat, true);
            ConfigureTileTextureImporter("Assets/Art/Textures/tex_wood_logs.png", 512, TextureWrapMode.Repeat, false);
            ConfigureTileTextureImporter("Assets/Art/Textures/tex_particle_soft.png", 128, TextureWrapMode.Clamp, true);

            // Legacy textures kept at 512 for backwards safety
            string[] legacyTexPaths =
            {
                "Assets/Art/Textures/tex_era1_flank.png",
                "Assets/Art/Textures/tex_era1_river.png",
                "Assets/Art/Textures/tex_stone_dark.png",
                "Assets/Art/Textures/tex_wood_bridge.png"
            };
            for (int i = 0; i < legacyTexPaths.Length; i++)
            {
                if (File.Exists(legacyTexPaths[i]))
                {
                    ConfigureTileTextureImporter(legacyTexPaths[i], 512, TextureWrapMode.Repeat, false);
                }
            }
        }

        private static void ConfigureSpriteImporter(
            string path,
            bool alphaIsTransparency,
            int maxSize,
            Vector4 border,
            TextureWrapMode wrap,
            TextureImporterCompression compression,
            bool isReadable = false)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning("[ChronoProjectSetup] TextureImporter ausente para sprite: " + path);
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = alphaIsTransparency;
            importer.isReadable = isReadable;
            importer.mipmapEnabled = false;
            importer.wrapMode = wrap;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = maxSize;
            importer.textureCompression = compression;
            importer.spriteBorder = border;
            importer.SaveAndReimport();
        }

        private static void ConfigureTileTextureImporter(
            string path,
            int maxSize = 1024,
            TextureWrapMode wrapMode = TextureWrapMode.Repeat,
            bool alphaIsTransparency = false)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning("[ChronoProjectSetup] TextureImporter ausente para textura: " + path);
                return;
            }

            importer.textureType = TextureImporterType.Default;
            importer.alphaIsTransparency = alphaIsTransparency;
            importer.wrapMode = wrapMode;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = wrapMode == TextureWrapMode.Repeat;
            importer.anisoLevel = wrapMode == TextureWrapMode.Repeat ? 4 : 1;
            importer.maxTextureSize = maxSize;
            importer.textureCompression = alphaIsTransparency ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Compressed;
            importer.SaveAndReimport();
        }

        // ===================================================================
        // 3. Dynamic SDF Fonts (with embedded atlas & material sub-assets!)
        // ===================================================================
        private static TMP_FontAsset EnsureDynamicSdfFont(string ttfPath, string assetPath, string assetName)
        {
            ChronoMeshFactory.EnsureFolder(FontsDir);

            Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (sourceFont == null)
            {
                Debug.LogError("[ChronoProjectSetup] Fonte TTF ausente: " + ttfPath);
                return null;
            }

            if (File.Exists(assetPath))
            {
                AssetDatabase.DeleteAsset(assetPath);
            }

            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                sourceFont,
                90,
                9,
                GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                true);

            if (fontAsset == null)
            {
                Debug.LogError("[ChronoProjectSetup] TMP_FontAsset.CreateFontAsset retornou null para: " + ttfPath);
                return null;
            }

            fontAsset.name = assetName;
            AssetDatabase.CreateAsset(fontAsset, assetPath);

            // Attach atlas textures and material as sub-assets (MANDATORY for Standalone builds!)
            if (fontAsset.atlasTexture != null)
            {
                fontAsset.atlasTexture.name = assetName + " Atlas";
                if (!AssetDatabase.Contains(fontAsset.atlasTexture))
                {
                    AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);
                }
            }

            if (fontAsset.material != null)
            {
                fontAsset.material.name = assetName + " Material";
                if (!AssetDatabase.Contains(fontAsset.material))
                {
                    AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
                }
            }

            string missing;
            bool ok = fontAsset.TryAddCharacters(PreloadCharacters, out missing);
            if (!ok && !string.IsNullOrEmpty(missing))
            {
                Debug.LogWarning("[ChronoProjectSetup] Caracteres ausentes em " + assetName + ": " + missing);
            }

            // Re-check any additional atlas textures created during TryAddCharacters
            if (fontAsset.atlasTextures != null)
            {
                for (int i = 0; i < fontAsset.atlasTextures.Length; i++)
                {
                    Texture2D tex = fontAsset.atlasTextures[i];
                    if (tex != null && !AssetDatabase.Contains(tex))
                    {
                        tex.name = assetName + " Atlas " + i;
                        AssetDatabase.AddObjectToAsset(tex, fontAsset);
                    }
                }
            }

            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            return fontAsset;
        }

        // ===================================================================
        // 4. BibleThemeAssets
        // ===================================================================
        private static BibleThemeAssets BuildOrUpdateThemeAsset(TMP_FontAsset displayFont, TMP_FontAsset bodyFont)
        {
            ChronoMeshFactory.EnsureFolder(ResourcesDir);

            BibleThemeAssets theme = AssetDatabase.LoadAssetAtPath<BibleThemeAssets>(ThemeAssetPath);
            if (theme == null)
            {
                theme = ScriptableObject.CreateInstance<BibleThemeAssets>();
                AssetDatabase.CreateAsset(theme, ThemeAssetPath);
            }

            theme.LogoOfficial = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Branding/logo-v3-04-clean.png");
            theme.KeyArtNoLogo = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Branding/key-art-02a-1080p.png");
            theme.GemSprites = new Sprite[6]
            {
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Gems/gem_01_grey_hexagon.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Gems/gem_02_reptiliano_triangle.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Gems/gem_03_arcturiano_teardrop.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Gems/gem_04_anunaki_square.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Gems/gem_05_mantis_oval.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Gems/gem_06_nordico_diamond.png")
            };
            theme.HeroPortraits = new Sprite[6]
            {
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Heroes/hero_01_grey.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Heroes/hero_02_reptiliano.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Heroes/hero_03_arcturiano.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Heroes/hero_04_anunaki.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Heroes/hero_05_mantis.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Heroes/hero_06_nordico.png")
            };
            theme.PanelFrameSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_panel_9slice.png");
            theme.ButtonSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_button_9slice.png");
            theme.ButtonObsidianGoldSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_button_obsidian_gold.png");
            theme.ButtonPrimaryGoldSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_button_primary_gold.png");
            theme.BadgePillSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_badge_pill.png");
            theme.CircleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_circle_soft.png");
            theme.DisplayFont = displayFont;
            theme.BodyFont = bodyFont;

            EditorUtility.SetDirty(theme);
            AssetDatabase.SaveAssets();
            return theme;
        }

        // ===================================================================
        // 5. ProjectSettings + TagManager + URP Assets
        // ===================================================================
        private static void ConfigureProjectSettingsAndUrp()
        {
            PlayerSettings.companyName = "Chrono Coalition";
            PlayerSettings.productName = "Chrono Coalition";
            PlayerSettings.bundleVersion = GameApp.BuildVersion;

            // Landscape-only mobile-first orientation
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.Android.renderOutsideSafeArea = true;

            // Canonical layers in TagManager.asset
            UnityEngine.Object[] tagAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (tagAssets != null && tagAssets.Length > 0)
            {
                SerializedObject tagManager = new SerializedObject(tagAssets[0]);
                SerializedProperty layersProp = tagManager.FindProperty("layers");
                if (layersProp != null && layersProp.isArray)
                {
                    SetLayerIfEmpty(layersProp, LayerGround, "Ground");
                    SetLayerIfEmpty(layersProp, LayerElevatedFlank, "ElevatedFlank");
                    SetLayerIfEmpty(layersProp, LayerInvisibleWall, "InvisibleWall");
                    SetLayerIfEmpty(layersProp, LayerLoSBlocker, "LoSBlocker");
                    SetLayerIfEmpty(layersProp, LayerHero, "Hero");
                    SetLayerIfEmpty(layersProp, LayerEnemy, "Enemy");
                    SetLayerIfEmpty(layersProp, LayerBuildSlot, "BuildSlot");
                    SetLayerIfEmpty(layersProp, LayerEnemyTower, "EnemyTower");
                    SetLayerIfEmpty(layersProp, LayerAllyTower, "AllyTower");
                    SetLayerIfEmpty(layersProp, LayerProjectile, "Projectile");
                    tagManager.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            ConfigureUrpAsset("Assets/Settings/Mobile_RPAsset.asset", 0.8f, 1, 1024, 45f, 1, true);
            ConfigureUrpAsset("Assets/Settings/PC_RPAsset.asset", 1.0f, 4, 2048, 70f, 2, true);
        }

        private static void SetLayerIfEmpty(SerializedProperty layersProp, int index, string layerName)
        {
            if (index < 0 || index >= layersProp.arraySize)
            {
                return;
            }

            SerializedProperty sp = layersProp.GetArrayElementAtIndex(index);
            if (string.IsNullOrEmpty(sp.stringValue) || string.Equals(sp.stringValue, layerName, StringComparison.Ordinal))
            {
                sp.stringValue = layerName;
            }
            else
            {
                Debug.LogWarning("[ChronoProjectSetup] Layer " + index + " já ocupada por '" + sp.stringValue + "', esperado '" + layerName + "'.");
            }
        }

        private static void ConfigureUrpAsset(
            string assetPath,
            float renderScale,
            int msaa,
            int shadowRes,
            float shadowDist,
            int cascades,
            bool supportsHdr)
        {
            UniversalRenderPipelineAsset asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
            if (asset == null)
            {
                Debug.LogWarning("[ChronoProjectSetup] URP asset ausente: " + assetPath);
                return;
            }

            SerializedObject so = new SerializedObject(asset);
            SetFloatProp(so, "m_RenderScale", renderScale);
            SetIntProp(so, "m_MSAA", msaa);
            SetIntProp(so, "m_MainLightShadowmapResolution", shadowRes);
            SetFloatProp(so, "m_ShadowDistance", shadowDist);
            SetIntProp(so, "m_ShadowCascadeCount", cascades);
            SetBoolProp(so, "m_SupportsHDR", supportsHdr);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        private static void SetFloatProp(SerializedObject so, string name, float value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.floatValue = value;
        }

        private static void SetIntProp(SerializedObject so, string name, int value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.intValue = value;
        }

        private static void SetBoolProp(SerializedObject so, string name, bool value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.boolValue = value;
        }

        // ===================================================================
        // 6. Materials & Volume Profiles
        // ===================================================================
        private static MaterialBank BuildMaterials()
        {
            ChronoMeshFactory.EnsureFolder(MaterialsDir);

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Universal Render Pipeline/Simple Lit");
            if (lit == null) lit = Shader.Find("Standard");

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null) unlit = lit;

            Shader era1GroundShader = Shader.Find("ChronoCoalition/Era1Ground");
            if (era1GroundShader == null)
            {
                Debug.LogError("[ChronoProjectSetup] Shader ChronoCoalition/Era1Ground não encontrado! Usando fallback URP/Lit.");
                era1GroundShader = lit;
            }

            Shader baseIslandGroundShader = Shader.Find("ChronoCoalition/BaseIslandGround");
            if (baseIslandGroundShader == null)
            {
                Debug.LogError("[ChronoProjectSetup] Shader ChronoCoalition/BaseIslandGround não encontrado! Usando fallback URP/Lit.");
                baseIslandGroundShader = lit;
            }

            Shader portalVortexShader = Shader.Find("ChronoCoalition/PortalVortex");
            if (portalVortexShader == null)
            {
                Debug.LogError("[ChronoProjectSetup] Shader ChronoCoalition/PortalVortex não encontrado! Usando fallback URP/Unlit.");
                portalVortexShader = unlit;
            }

            Shader crystalWaterShader = Shader.Find("ChronoCoalition/CrystalWater");
            if (crystalWaterShader == null)
            {
                Debug.LogError("[ChronoProjectSetup] Shader ChronoCoalition/CrystalWater não encontrado! Usando fallback URP/Lit.");
                crystalWaterShader = lit;
            }

            Shader mossyRockShader = Shader.Find("ChronoCoalition/MossyRock");
            if (mossyRockShader == null)
            {
                Debug.LogError("[ChronoProjectSetup] Shader ChronoCoalition/MossyRock não encontrado! Usando fallback URP/Lit.");
                mossyRockShader = lit;
            }

            Shader stylizedFireShader = Shader.Find("ChronoCoalition/StylizedFire");
            if (stylizedFireShader == null)
            {
                Debug.LogError("[ChronoProjectSetup] Shader ChronoCoalition/StylizedFire não encontrado! Usando fallback URP/Unlit.");
                stylizedFireShader = unlit;
            }

            Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (particleShader == null)
            {
                Debug.LogWarning("[ChronoProjectSetup] URP Particles/Unlit ausente; usando fallback Sprites/Default.");
                particleShader = Shader.Find("Sprites/Default");
                if (particleShader == null) particleShader = unlit;
            }

            MaterialBank bank = new MaterialBank();

            Texture2D texDeck = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_base_deck.png");
            Texture2D texGrass = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_era1_grass.png");
            Texture2D texRoad = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_era1_road.png");
            Texture2D texCliff = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_era1_cliff.png");
            Texture2D texPebbles = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_riverbed_pebbles.png");
            Texture2D texCaustics = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_water_caustics.png");
            Texture2D texArenaStone = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_arena_stone.png");
            Texture2D texWoodLogs = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_wood_logs.png");
            Texture2D texParticleSoft = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_particle_soft.png");
            Texture2D texFlankLegacy = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_era1_flank.png");
            Texture2D texRiverLegacy = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_era1_river.png");
            Texture2D texStoneLegacy = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_stone_dark.png");

            bank.BaseDeck = SaveLitMat("Mat_BaseDeck", lit, Color.white, texDeck, new Vector2(6f, 4.5f), 0.30f, 0.54f);
            bank.Era1Grass = SaveLitMat("Mat_Era1Grass", lit, Color.white, texGrass, new Vector2(18f, 22f), 0.0f, 0.14f);
            bank.Era1Road = SaveLitMat("Mat_Era1Road", lit, Color.white, texRoad, new Vector2(2.2f, 28f), 0.0f, 0.12f);
            bank.Era1RoadChoke = SaveLitMat("Mat_Era1RoadChoke", lit, new Color(0.92f, 0.85f, 0.76f, 1f), texRoad, new Vector2(1.6f, 7f), 0.0f, 0.14f);
            bank.Era1Flank = SaveLitMat("Mat_Era1Flank", lit, Color.white, texFlankLegacy != null ? texFlankLegacy : texCliff, new Vector2(1.8f, 10f), 0.0f, 0.16f);

            // Custom shader materials (with safe Lit/Unlit fallbacks)
            bank.BaseIslandGround = SaveBaseIslandGroundMat("Mat_BaseIslandGround", baseIslandGroundShader, baseIslandGroundShader != lit, texGrass, texRoad, texPebbles);
            bank.Era1Ground = SaveEra1GroundMat("Mat_Era1Ground", era1GroundShader, era1GroundShader != lit, texGrass, texRoad, texPebbles);
            bank.Era1River = SaveCrystalWaterMat("Mat_Era1River", crystalWaterShader, crystalWaterShader != lit, texCaustics, texRiverLegacy);
            bank.BaseRiver = SaveCrystalWaterMat("Mat_BaseRiver", crystalWaterShader, crystalWaterShader != lit, texCaustics, texRiverLegacy);
            bank.RiverBedPebbles = SaveLitMat("Mat_RiverBedPebbles", lit, Color.white, texPebbles, new Vector2(3.5f, 28f), 0.0f, 0.18f);
            bank.RockMossy = SaveMossyRockMat("Mat_RockMossy", mossyRockShader, mossyRockShader != lit, texCliff, texGrass, 0.48f);
            bank.Era1Cliff = SaveMossyRockMat("Mat_Era1Cliff", mossyRockShader, mossyRockShader != lit, texCliff, texGrass, 0.74f, Hex("#E8D4B2"));

            bank.StoneDark = SaveLitMat("Mat_StoneDark", lit, Color.white, texStoneLegacy != null ? texStoneLegacy : texArenaStone, new Vector2(2f, 2f), 0.05f, 0.24f);
            bank.ArenaStone = SaveLitMat("Mat_ArenaStone", lit, Color.white, texArenaStone, new Vector2(2.4f, 2.4f), 0.03f, 0.22f);
            bank.RampStone = SaveLitMat("Mat_RampStone", lit, new Color(1.06f, 1.04f, 0.98f, 1f), texArenaStone != null ? texArenaStone : texStoneLegacy, new Vector2(1.8f, 2.2f), 0.04f, 0.24f);
            bank.WoodLogs = SaveLitMat("Mat_WoodLogs", lit, Color.white, texWoodLogs, new Vector2(1.2f, 1.8f), 0.0f, 0.20f);
            bank.WoodBridge = bank.WoodLogs;

            bank.DarkSlate = SaveLitMat("Mat_DarkSlate", lit, Hex("#1A223A"), null, Vector2.one, 0.36f, 0.46f);
            bank.NavyTrim = SaveLitMat("Mat_NavyTrim", lit, Hex("#2C3B63"), null, Vector2.one, 0.46f, 0.54f);
            bank.BrushedSilver = SaveLitMat("Mat_BrushedSilver", lit, Hex("#9FB2C6"), null, Vector2.one, 0.62f, 0.66f);
            bank.SteelDark = SaveLitMat("Mat_SteelDark", lit, Hex("#3B4960"), null, Vector2.one, 0.48f, 0.55f);
            bank.TealEnergy = SaveEmissiveLitMat("Mat_TealEnergy", lit, Hex("#2CE8C8"), Hex("#2CE8C8"), 1.85f, 0.15f, 0.78f);
            bank.CyanEnergy = SaveEmissiveLitMat("Mat_CyanEnergy", lit, Hex("#00D4FF"), Hex("#00D4FF"), 1.95f, 0.15f, 0.82f);
            bank.GoldTrim = SaveLitMat("Mat_GoldTrim", lit, Hex("#D9A441"), null, Vector2.one, 0.78f, 0.68f);
            bank.BrassTrim = SaveLitMat("Mat_BrassTrim", lit, Hex("#D9A441"), null, Vector2.one, 0.78f, 0.68f);
            bank.WoodBench = SaveLitMat("Mat_WoodBench", lit, Hex("#6D4A2E"), texWoodLogs, new Vector2(1.4f, 1.4f), 0.0f, 0.24f);
            bank.DirtRamp = SaveLitMat("Mat_DirtRamp", lit, Hex("#C4A57A"), texRoad, new Vector2(1.6f, 2.2f), 0.0f, 0.10f);
            // Sculpted BuildSlot pad albedo + tangent-space normal map (Onda A4)
            string slotNormalPath = "Assets/Art/Textures/tex_build_slot_pad_normal.png";
            TextureImporter slotNormImp = AssetImporter.GetAtPath(slotNormalPath) as TextureImporter;
            if (slotNormImp != null && slotNormImp.textureType != TextureImporterType.NormalMap)
            {
                slotNormImp.textureType = TextureImporterType.NormalMap;
                slotNormImp.SaveAndReimport();
            }
            Texture2D texSlotPad = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/tex_build_slot_pad.png");
            Texture2D texSlotPadNormal = AssetDatabase.LoadAssetAtPath<Texture2D>(slotNormalPath);
            bank.BuildSlotPad = SaveLitMat("Mat_BuildSlotPad", lit, Color.white, texSlotPad, Vector2.one, 0.04f, 0.22f);
            if (texSlotPadNormal != null && bank.BuildSlotPad.HasProperty("_BumpMap"))
            {
                bank.BuildSlotPad.SetTexture("_BumpMap", texSlotPadNormal);
                if (bank.BuildSlotPad.HasProperty("_BumpScale")) bank.BuildSlotPad.SetFloat("_BumpScale", 1.15f);
                bank.BuildSlotPad.EnableKeyword("_NORMALMAP");
                EditorUtility.SetDirty(bank.BuildSlotPad);
            }

            bank.GreySuit = SaveLitMat("Mat_GreySuit", lit, Hex("#1A2648"), null, Vector2.one, 0.25f, 0.48f);
            bank.GreyCloak = SaveLitMat("Mat_GreyCloak", lit, Hex("#E8EEF8"), null, Vector2.one, 0.08f, 0.36f);
            bank.GreySkin = SaveLitMat("Mat_GreySkin", lit, Hex("#8EA3BE"), null, Vector2.one, 0.05f, 0.38f);
            bank.GreyEye = SaveLitMat("Mat_GreyEye", lit, Hex("#070A12"), null, Vector2.one, 0.15f, 0.92f);

            bank.FoliageGreen = SaveLitMat("Mat_FoliageGreen", lit, Hex("#3A7D38"), null, Vector2.one, 0.0f, 0.14f);
            bank.FoliageLight = SaveLitMat("Mat_FoliageLight", lit, Hex("#5CA148"), null, Vector2.one, 0.0f, 0.16f);
            bank.FoliageDarkPine = SaveLitMat("Mat_FoliageDarkPine", lit, Hex("#1C4E24"), null, Vector2.one, 0.0f, 0.12f);
            bank.FoliageDeep = SaveLitMat("Mat_FoliageDeep", lit, Hex("#2D6B33"), null, Vector2.one, 0.0f, 0.12f);
            bank.FoliageMid = SaveLitMat("Mat_FoliageMid", lit, Hex("#4C9342"), null, Vector2.one, 0.0f, 0.14f);
            bank.FoliageSun = SaveLitMat("Mat_FoliageSun", lit, Hex("#7BB84B"), null, Vector2.one, 0.0f, 0.16f);
            bank.FoliageSunBright = SaveLitMat("Mat_FoliageSunBright", lit, Hex("#9AD14B"), null, Vector2.one, 0.0f, 0.18f);
            bank.BushDeep = SaveLitMat("Mat_BushDeep", lit, Hex("#2B6930"), null, Vector2.one, 0.0f, 0.12f);
            bank.BushBright = SaveLitMat("Mat_BushBright", lit, Hex("#5CA643"), null, Vector2.one, 0.0f, 0.16f);
            bank.RockWarm = SaveLitMat("Mat_RockWarm", lit, Hex("#8D806E"), texCliff, new Vector2(1.4f, 1.4f), 0.0f, 0.22f);
            bank.TrunkBrown = bank.WoodLogs;

            bank.DangerOrange = SaveEmissiveLitMat("Mat_DangerOrange", lit, Hex("#FF7043"), Hex("#FF7043"), 1.35f, 0.1f, 0.4f);
            bank.BannerOrange = SaveLitMat("Mat_BannerOrange", lit, Hex("#E05C2E"), null, Vector2.one, 0.0f, 0.26f);
            bank.CaveDark = SaveOpaqueUnlitMat("Mat_CaveDark", unlit, Hex("#161210"));
            bank.FireAmber = SaveEmissiveLitMat("Mat_FireAmber", lit, Hex("#FF8F30"), Hex("#FF7043"), 1.65f, 0.0f, 0.2f);
            bank.FireCore = SaveEmissiveLitMat("Mat_FireCore", lit, Hex("#FFF0A6"), Hex("#FFC94D"), 1.95f, 0.0f, 0.2f);
            bank.EmberPit = SaveEmissiveLitMat("Mat_EmberPit", lit, Hex("#8C2710"), Hex("#FF4D1A"), 1.5f, 0.0f, 0.18f);
            bank.FlameOuter = SaveEmissiveLitMat("Mat_FlameOuter", lit, Hex("#D93608"), Hex("#D93608"), 0.95f, 0.0f, 0.08f);
            bank.FlameMid = SaveEmissiveLitMat("Mat_FlameMid", lit, Hex("#FF7E12"), Hex("#FF7E12"), 1.20f, 0.0f, 0.08f);
            bank.FlameInner = SaveEmissiveLitMat("Mat_FlameInner", lit, Hex("#FFD34E"), Hex("#FFD34E"), 1.38f, 0.0f, 0.08f);
            bank.FlameStylizedMain = SaveStylizedFireMat("Mat_FlameStylizedMain", stylizedFireShader, stylizedFireShader != unlit,
                Hex("#FFE066"), Hex("#FF7A0E"), Hex("#E63206"), Hex("#8F1102"), 2.6f, 0.94f, 0.92f);
            bank.FlameStylizedOuter = SaveStylizedFireMat("Mat_FlameStylizedOuter", stylizedFireShader, stylizedFireShader != unlit,
                Hex("#FFA020"), Hex("#F04E08"), Hex("#B81E04"), Hex("#5A0A02"), 2.1f, 0.84f, 0.78f);
            bank.FireGlowPool = SaveFireGlowPoolMat("Mat_FireGlowPool", particleShader, texParticleSoft);
            bank.RopeGold = SaveLitMat("Mat_RopeGold", lit, Hex("#C49A55"), null, Vector2.one, 0.05f, 0.24f);
            bank.ShelterCyan = SaveEmissiveLitMat("Mat_ShelterCyan", lit, Hex("#7FE7DC"), Hex("#7FE7DC"), 0.85f, 0.15f, 0.5f);
            bank.SlotEmerald = SaveEmissiveLitMat("Mat_SlotEmerald", lit, Hex("#1B4D2E"), Hex("#7FD138"), 0.32f, 0.2f, 0.45f);
            bank.SlotDiscLime = SaveTransparentUnlitMat("Mat_SlotDiscLime", unlit, new Color(0.65f, 0.89f, 0.18f, 0.34f));
            bank.TrailGlow = SaveEmissiveLitMat("Mat_TrailGlow", lit, Hex("#1E5594"), Hex("#38B6FF"), 1.15f, 0.3f, 0.65f);
            bank.PortalWaterPool = SaveEmissiveLitMat("Mat_PortalWaterPool", lit, Hex("#0F6CE8"), Hex("#1CA8FF"), 1.15f, 0.12f, 0.94f);

            bank.BadgeBg = SaveOpaqueUnlitMat("Mat_BadgeBg", unlit, Hex("#0B1026"));
            bank.BadgeBorder = SaveOpaqueUnlitMat("Mat_BadgeBorder", unlit, Hex("#D9A441"));
            bank.GroundShadow = SaveTransparentUnlitMat("Mat_GroundShadow", unlit, new Color(0f, 0f, 0f, 0.38f));
            bank.PortalCurtain = SaveTransparentUnlitMat("Mat_PortalCurtain", unlit, new Color(0.28f, 0.82f, 0.98f, 0.30f));
            bank.PortalVortexCyan = SavePortalVortexMat("Mat_PortalVortexCyan", portalVortexShader, portalVortexShader != unlit,
                Hex("#80EBFF"), Hex("#00A4EE"), Hex("#0A32B8"), 0.88f, 1.45f, 0.0f);
            bank.PortalVortexTeal = SavePortalVortexMat("Mat_PortalVortexTeal", portalVortexShader, portalVortexShader != unlit,
                Hex("#58FFE0"), Hex("#14D8A0"), Hex("#0B9E78"), 0.88f, 1.65f, 1.0f);
            bank.HoverRing = SaveTransparentUnlitMat("Mat_HoverRing", unlit, new Color(0.22f, 0.72f, 1.0f, 0.55f));

            bank.ParticleAdditive = SaveParticleMat("Mat_ParticleAdditive", particleShader, texParticleSoft, true);
            bank.ParticleAlpha = SaveParticleMat("Mat_ParticleAlpha", particleShader, texParticleSoft, false);

            bank.HoloPurple = SaveTransparentUnlitMat("Mat_HoloPurple", unlit, new Color(0.55f, 0.49f, 1.0f, 0.62f));
            bank.HoloCyan = SaveTransparentUnlitMat("Mat_HoloCyan", unlit, new Color(0.50f, 0.91f, 0.86f, 0.56f));
            bank.HoloOrange = SaveTransparentUnlitMat("Mat_HoloOrange", unlit, new Color(1.0f, 0.44f, 0.26f, 0.64f));
            bank.HoloGreen = SaveTransparentUnlitMat("Mat_HoloGreen", unlit, new Color(0.65f, 0.89f, 0.18f, 0.56f));

            bank.SkinUga = SaveLitMat("Mat_SkinUga", lit, Hex("#B87D52"), null, Vector2.one, 0.0f, 0.28f);
            bank.UgaFurDark = SaveLitMat("Mat_UgaFurDark", lit, Hex("#4C3322"), null, Vector2.one, 0.0f, 0.12f);
            bank.UgaPelt = SaveLitMat("Mat_UgaPelt", lit, Hex("#C89B5A"), null, Vector2.one, 0.0f, 0.16f);
            bank.UgaHair = SaveLitMat("Mat_UgaHair", lit, Hex("#241B17"), null, Vector2.one, 0.0f, 0.18f);
            bank.BoneWhite = SaveLitMat("Mat_BoneWhite", lit, Hex("#ECE3CC"), null, Vector2.one, 0.0f, 0.34f);

            bank.EnemySkinClubman = SaveLitMat("Mat_EnemySkinClubman", lit, Hex("#B87D52"), null, Vector2.one, 0.0f, 0.26f);
            bank.EnemySkinSlinger = SaveLitMat("Mat_EnemySkinSlinger", lit, Hex("#C48B5E"), null, Vector2.one, 0.0f, 0.28f);
            bank.PsychicPulseCore = SaveEmissiveLitMat("Mat_PsychicPulseCore", lit, Hex("#38B6FF"), Hex("#38B6FF"), 2.2f, 0.05f, 0.85f);
            bank.PsychicPulseHalo = SaveTransparentUnlitMat("Mat_PsychicPulseHalo", unlit, new Color(0.22f, 0.72f, 1.0f, 0.38f));
            bank.HealthBarFillEnemy = SaveOpaqueUnlitMat("Mat_HealthBarFillEnemy", unlit, Hex("#FF7043"));
            bank.HealthBarFillHero = SaveOpaqueUnlitMat("Mat_HealthBarFillHero", unlit, Hex("#38B6FF"));

            string[] gemMatNames =
            {
                "Mat_Gem_01_Grey",
                "Mat_Gem_02_Reptiliano",
                "Mat_Gem_03_Arcturiano",
                "Mat_Gem_04_Anunaki",
                "Mat_Gem_05_Mantis",
                "Mat_Gem_06_Nordico"
            };
            string[] gemHexes =
            {
                "#0084FF", // Grey (Hexagon 12h)
                "#F26C00", // Reptiliano (Triangle 2h)
                "#00D4C8", // Arcturiano (Teardrop 4h)
                "#F5A400", // Anunaki (Square 6h)
                "#4CD900", // Mantis (Oval 8h)
                "#7E2EFF"  // Nordico (Diamond 10h)
            };
            for (int i = 0; i < 6; i++)
            {
                Color c = Hex(gemHexes[i]);
                bank.Gems[i] = SaveEmissiveLitMat(gemMatNames[i], lit, c, c, 0.92f, 0.18f, 0.96f);
            }

            AssetDatabase.SaveAssets();
            return bank;
        }

        private static Material SaveLitMat(
            string matName,
            Shader shader,
            Color baseColor,
            Texture2D albedoTex,
            Vector2 tiling,
            float metallic,
            float smoothness)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            mat.SetColor("_BaseColor", baseColor);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", baseColor);
            if (albedoTex != null)
            {
                mat.SetTexture("_BaseMap", albedoTex);
                mat.SetTextureScale("_BaseMap", tiling);
                if (mat.HasProperty("_MainTex"))
                {
                    mat.SetTexture("_MainTex", albedoTex);
                    mat.SetTextureScale("_MainTex", tiling);
                }
            }
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SaveEmissiveLitMat(
            string matName,
            Shader shader,
            Color baseColor,
            Color emissionColor,
            float emissionIntensity,
            float metallic,
            float smoothness)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            mat.SetColor("_BaseColor", baseColor);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", baseColor);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emissionColor * emissionIntensity);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SaveOpaqueUnlitMat(string matName, Shader shader, Color color)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 0f);
            if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.One);
            if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)BlendMode.Zero);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 1f);
            mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Opaque");
            mat.renderQueue = (int)RenderQueue.Geometry;
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SaveTransparentUnlitMat(string matName, Shader shader, Color color)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
            if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent;
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SaveBaseIslandGroundMat(
            string matName,
            Shader shader,
            bool isCustomShader,
            Texture2D grassTex,
            Texture2D roadTex,
            Texture2D pebbleTex)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            if (isCustomShader)
            {
                if (grassTex != null && mat.HasProperty("_GrassMap")) mat.SetTexture("_GrassMap", grassTex);
                if (roadTex != null && mat.HasProperty("_RoadMap")) mat.SetTexture("_RoadMap", roadTex);
                if (pebbleTex != null && mat.HasProperty("_PebbleMap")) mat.SetTexture("_PebbleMap", pebbleTex);
                if (mat.HasProperty("_AnchorPos")) mat.SetVector("_AnchorPos", new Vector4(0f, -14f, 0f, 0f));
                if (mat.HasProperty("_HubRadius")) mat.SetFloat("_HubRadius", 13.2f);
                if (mat.HasProperty("_GlowColor")) mat.SetColor("_GlowColor", Hex("#00D4FF"));
                if (mat.HasProperty("_MetallicColor")) mat.SetColor("_MetallicColor", new Color(0.30f, 0.36f, 0.44f, 1f));
                if (mat.HasProperty("_TrimColor")) mat.SetColor("_TrimColor", new Color(0.70f, 0.77f, 0.86f, 1f));
            }
            else
            {
                mat.SetColor("_BaseColor", Hex("#6A9E52"));
                if (grassTex != null)
                {
                    mat.SetTexture("_BaseMap", grassTex);
                    mat.SetTextureScale("_BaseMap", new Vector2(10f, 8f));
                }
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_Smoothness", 0.22f);
            }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SavePortalVortexMat(
            string matName,
            Shader shader,
            bool isCustomShader,
            Color coreColor,
            Color midColor,
            Color rimColor,
            float alpha,
            float swirlSpeed,
            float isHalfEllipse)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            if (isCustomShader)
            {
                if (mat.HasProperty("_CoreColor")) mat.SetColor("_CoreColor", coreColor);
                if (mat.HasProperty("_MidColor")) mat.SetColor("_MidColor", midColor);
                if (mat.HasProperty("_RimColor")) mat.SetColor("_RimColor", rimColor);
                if (isHalfEllipse < 0.5f && mat.HasProperty("_DeepColor")) mat.SetColor("_DeepColor", rimColor);
                if (mat.HasProperty("_Alpha")) mat.SetFloat("_Alpha", alpha);
                if (mat.HasProperty("_SwirlSpeed")) mat.SetFloat("_SwirlSpeed", swirlSpeed);
                if (mat.HasProperty("_IsHalfEllipse")) mat.SetFloat("_IsHalfEllipse", isHalfEllipse);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }
            else
            {
                Color fb = midColor;
                fb.a = alpha * 0.45f;
                mat.SetColor("_BaseColor", fb);
                if (mat.HasProperty("_Color")) mat.SetColor("_Color", fb);
                if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
                if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
                if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SaveStylizedFireMat(
            string matName,
            Shader shader,
            bool isCustomShader,
            Color coreColor,
            Color midColor,
            Color outerColor,
            Color tipColor,
            float scrollSpeed,
            float intensity,
            float alpha)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            if (isCustomShader)
            {
                if (mat.HasProperty("_CoreColor")) mat.SetColor("_CoreColor", coreColor);
                if (mat.HasProperty("_MidColor")) mat.SetColor("_MidColor", midColor);
                if (mat.HasProperty("_OuterColor")) mat.SetColor("_OuterColor", outerColor);
                if (mat.HasProperty("_TipColor")) mat.SetColor("_TipColor", tipColor);
                if (mat.HasProperty("_ScrollSpeed")) mat.SetFloat("_ScrollSpeed", scrollSpeed);
                if (mat.HasProperty("_Intensity")) mat.SetFloat("_Intensity", intensity);
                if (mat.HasProperty("_Alpha")) mat.SetFloat("_Alpha", alpha);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }
            else
            {
                Color fb = midColor;
                fb.a = alpha;
                mat.SetColor("_BaseColor", fb);
                if (mat.HasProperty("_Color")) mat.SetColor("_Color", fb);
                if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
                if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
                if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SaveFireGlowPoolMat(string matName, Shader shader, Texture2D particleTex)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            Color warmGlow = new Color(1.0f, 0.56f, 0.12f, 0.24f);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", warmGlow);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", warmGlow);
            if (particleTex != null)
            {
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", particleTex);
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", particleTex);
            }
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 2f);
            if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)BlendMode.One);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
            if (mat.HasProperty("_Cull")) mat.SetFloat("_Cull", (float)CullMode.Off);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent;
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SaveEra1GroundMat(
            string matName,
            Shader shader,
            bool isCustomShader,
            Texture2D grassTex,
            Texture2D roadTex,
            Texture2D pebbleTex)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            if (isCustomShader)
            {
                if (grassTex != null && mat.HasProperty("_GrassMap")) mat.SetTexture("_GrassMap", grassTex);
                if (roadTex != null && mat.HasProperty("_RoadMap")) mat.SetTexture("_RoadMap", roadTex);
                if (pebbleTex != null && mat.HasProperty("_PebbleMap")) mat.SetTexture("_PebbleMap", pebbleTex);
                if (mat.HasProperty("_RoadEdgeNoise")) mat.SetFloat("_RoadEdgeNoise", 2.45f);
                if (mat.HasProperty("_MacroStrength")) mat.SetFloat("_MacroStrength", 0.16f);
            }
            else
            {
                mat.SetColor("_BaseColor", Color.white);
                if (grassTex != null)
                {
                    mat.SetTexture("_BaseMap", grassTex);
                    mat.SetTextureScale("_BaseMap", new Vector2(18f, 22f));
                }
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_Smoothness", 0.14f);
            }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SaveCrystalWaterMat(
            string matName,
            Shader shader,
            bool isCustomShader,
            Texture2D causticsTex,
            Texture2D fallbackRiverTex)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            if (isCustomShader)
            {
                if (causticsTex != null && mat.HasProperty("_CausticsMap")) mat.SetTexture("_CausticsMap", causticsTex);
                if (mat.HasProperty("_CausticsStrength")) mat.SetFloat("_CausticsStrength", 0.70f);
                if (mat.HasProperty("_FoamWidth")) mat.SetFloat("_FoamWidth", 0.19f);
                if (mat.HasProperty("_ShallowColor")) mat.SetColor("_ShallowColor", new Color(0.12f, 0.83f, 0.87f, 0.42f));
                if (mat.HasProperty("_DeepColor")) mat.SetColor("_DeepColor", new Color(0.03f, 0.36f, 0.46f, 0.74f));
            }
            else
            {
                mat.SetColor("_BaseColor", new Color(0.28f, 0.78f, 0.90f, 0.72f));
                if (fallbackRiverTex != null)
                {
                    mat.SetTexture("_BaseMap", fallbackRiverTex);
                    mat.SetTextureScale("_BaseMap", new Vector2(2f, 24f));
                }
                mat.SetFloat("_Metallic", 0.08f);
                mat.SetFloat("_Smoothness", 0.88f);
            }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SaveMossyRockMat(
            string matName,
            Shader shader,
            bool isCustomShader,
            Texture2D rockTex,
            Texture2D mossTex,
            float mossThreshold,
            Color? rockTint = null)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            if (isCustomShader)
            {
                if (rockTex != null && mat.HasProperty("_RockMap")) mat.SetTexture("_RockMap", rockTex);
                if (mossTex != null && mat.HasProperty("_MossMap")) mat.SetTexture("_MossMap", mossTex);
                if (mat.HasProperty("_MossThreshold")) mat.SetFloat("_MossThreshold", mossThreshold);
                if (mat.HasProperty("_RockTint")) mat.SetColor("_RockTint", rockTint.HasValue ? rockTint.Value : Color.white);
            }
            else
            {
                mat.SetColor("_BaseColor", new Color(0.62f, 0.60f, 0.54f, 1f));
                if (rockTex != null)
                {
                    mat.SetTexture("_BaseMap", rockTex);
                    mat.SetTextureScale("_BaseMap", new Vector2(2f, 2f));
                }
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_Smoothness", 0.20f);
            }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material SaveParticleMat(string matName, Shader shader, Texture2D particleTex, bool additive)
        {
            string path = MaterialsDir + "/" + matName + ".mat";
            Material mat = LoadOrCreateMaterial(path, shader);
            mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", Color.white);
            if (particleTex != null)
            {
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", particleTex);
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", particleTex);
            }
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", additive ? 2f : 0f);
            if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
            if (mat.HasProperty("_Cull")) mat.SetFloat("_Cull", (float)CullMode.Off);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent;
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material LoadOrCreateMaterial(string path, Shader shader)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }
            return mat;
        }

        private static VolumeProfile EnsureVolumeProfile(string path)
        {
            if (File.Exists(path))
            {
                AssetDatabase.DeleteAsset(path);
            }

            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            Tonemapping tonemap = profile.Add<Tonemapping>(true);
            tonemap.mode.overrideState = true;
            tonemap.mode.value = TonemappingMode.ACES;
            if (!AssetDatabase.Contains(tonemap)) AssetDatabase.AddObjectToAsset(tonemap, profile);

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 1.05f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 0.22f;
            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.55f;
            bloom.highQualityFiltering.overrideState = true;
            bloom.highQualityFiltering.value = false;
            if (!AssetDatabase.Contains(bloom)) AssetDatabase.AddObjectToAsset(bloom, profile);

            ColorAdjustments colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.postExposure.overrideState = true;
            colorAdj.postExposure.value = 0.08f;
            colorAdj.contrast.overrideState = true;
            colorAdj.contrast.value = 10f;
            colorAdj.saturation.overrideState = true;
            colorAdj.saturation.value = 14f;
            if (!AssetDatabase.Contains(colorAdj)) AssetDatabase.AddObjectToAsset(colorAdj, profile);

            Vignette vig = profile.Add<Vignette>(true);
            vig.intensity.overrideState = true;
            vig.intensity.value = 0.10f;
            vig.smoothness.overrideState = true;
            vig.smoothness.value = 0.42f;
            if (!AssetDatabase.Contains(vig)) AssetDatabase.AddObjectToAsset(vig, profile);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        // ===================================================================
        // 7. Prefabs
        // ===================================================================
        private static PrefabBank BuildPrefabs(Mesh[] gemMeshes, EnvironmentMeshBank envMeshes, MaterialBank mats)
        {
            ChronoMeshFactory.EnsureFolder(PrefabsDir);

            PrefabBank bank = new PrefabBank();
            bank.GreyTestCharacter = BuildGreyTestCharacterPrefab(gemMeshes[(int)GemShape.Hexagon], mats);
            bank.TemporalAnchor = BuildTemporalAnchorPrefab(gemMeshes, envMeshes, mats);
            bank.GateZero = BuildGateZeroPrefab(envMeshes, mats);
            bank.GeneratorTowerBonfire = BuildGeneratorTowerPrefab(envMeshes, mats);
            bank.BuildSlot = BuildSlotPrefab(envMeshes, mats);
            bank.ShelterPocket = BuildShelterPocketPrefab(envMeshes, mats);
            bank.BaseStation = BuildBaseStationPrefab(mats);
            bank.EnemyClubman = BuildEnemyClubmanPrefab(mats);
            bank.EnemySlinger = BuildEnemySlingerPrefab(mats);
            bank.PsychicPulseProjectile = BuildPsychicPulseProjectilePrefab(mats);
            bank.SlingStoneProjectile = BuildSlingStoneProjectilePrefab(envMeshes, mats);

            AssetDatabase.SaveAssets();
            return bank;
        }

        private static GameObject BuildGreyTestCharacterPrefab(Mesh hexMesh, MaterialBank mats)
        {
            GameObject root = new GameObject("GreyTestCharacter");
            root.layer = LayerHero;

            CharacterController cc = root.AddComponent<CharacterController>();
            cc.height = 1.45f;
            cc.radius = 0.45f;
            cc.stepOffset = 0.45f;
            cc.slopeLimit = 45f;
            cc.center = new Vector3(0f, 0.725f, 0f);

            root.AddComponent<CompositePlayerInput>();
            GreyTestController ctrl = root.AddComponent<GreyTestController>();

            // Soft ground contact shadow just beneath HoverRing
            GameObject shadow = CreatePrim(PrimitiveType.Cylinder, "GroundContactShadow", root.transform,
                new Vector3(0f, 0.025f, 0f), Vector3.zero, new Vector3(1.08f, 0.01f, 1.08f), mats.GroundShadow, false);
            shadow.layer = LayerHero;

            // Ground hover cyan ring (stays planted at Y=0.04)
            GameObject ring = CreatePrim(PrimitiveType.Cylinder, "HoverRing", root.transform,
                new Vector3(0f, 0.04f, 0f), Vector3.zero, new Vector3(0.95f, 0.015f, 0.95f), mats.HoverRing, false);
            ring.layer = LayerHero;

            GameObject visualRoot = new GameObject("VisualRoot");
            visualRoot.transform.SetParent(root.transform, false);
            visualRoot.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            visualRoot.transform.localScale = Vector3.one * 1.18f;

            // Stylized "menino de boliche" torso & legs jumpsuit
            CreatePrim(PrimitiveType.Capsule, "BodySuit", visualRoot.transform,
                new Vector3(0f, 0.56f, 0f), Vector3.zero, new Vector3(0.42f, 0.34f, 0.36f), mats.GreySuit, false);
            CreatePrim(PrimitiveType.Capsule, "LegL", visualRoot.transform,
                new Vector3(-0.11f, 0.24f, 0f), Vector3.zero, new Vector3(0.14f, 0.18f, 0.15f), mats.GreySuit, false);
            CreatePrim(PrimitiveType.Capsule, "LegR", visualRoot.transform,
                new Vector3(0.11f, 0.24f, 0f), Vector3.zero, new Vector3(0.14f, 0.18f, 0.15f), mats.GreySuit, false);

            // Crisp off-white high sci-fi mantle/collar
            CreatePrim(PrimitiveType.Cylinder, "MantleShoulders", visualRoot.transform,
                new Vector3(0f, 0.76f, -0.02f), Vector3.zero, new Vector3(0.56f, 0.09f, 0.42f), mats.GreyCloak, false);
            CreatePrim(PrimitiveType.Cylinder, "HighCollar", visualRoot.transform,
                new Vector3(0f, 0.90f, -0.10f), new Vector3(-22f, 0f, 0f), new Vector3(0.46f, 0.14f, 0.28f), mats.GreyCloak, false);
            CreatePrim(PrimitiveType.Cube, "BackCoatTail", visualRoot.transform,
                new Vector3(0f, 0.48f, -0.16f), new Vector3(12f, 0f, 0f), new Vector3(0.36f, 0.48f, 0.08f), mats.GreyCloak, false);
            CreatePrim(PrimitiveType.Cube, "LapelGoldL", visualRoot.transform,
                new Vector3(-0.19f, 0.785f, 0.145f), new Vector3(10f, 18f, 22f), new Vector3(0.055f, 0.22f, 0.045f), mats.GoldTrim, false);
            CreatePrim(PrimitiveType.Cube, "LapelGoldR", visualRoot.transform,
                new Vector3(0.19f, 0.785f, 0.145f), new Vector3(10f, -18f, -22f), new Vector3(0.055f, 0.22f, 0.045f), mats.GoldTrim, false);
            CreatePrim(PrimitiveType.Cube, "ShoulderGoldL", visualRoot.transform,
                new Vector3(-0.245f, 0.815f, -0.01f), new Vector3(0f, 0f, 10f), new Vector3(0.095f, 0.032f, 0.22f), mats.GoldTrim, false);
            CreatePrim(PrimitiveType.Cube, "ShoulderGoldR", visualRoot.transform,
                new Vector3(0.245f, 0.815f, -0.01f), new Vector3(0f, 0f, -10f), new Vector3(0.095f, 0.032f, 0.22f), mats.GoldTrim, false);

            // Arms + right pulse glove emitter
            CreatePrim(PrimitiveType.Capsule, "ArmL", visualRoot.transform,
                new Vector3(-0.26f, 0.58f, 0.04f), new Vector3(12f, 0f, 18f), new Vector3(0.12f, 0.20f, 0.12f), mats.GreyCloak, false);
            CreatePrim(PrimitiveType.Capsule, "ArmR", visualRoot.transform,
                new Vector3(0.26f, 0.58f, 0.08f), new Vector3(24f, 0f, -18f), new Vector3(0.12f, 0.20f, 0.12f), mats.GreyCloak, false);
            CreatePrim(PrimitiveType.Sphere, "PulseGloveOrb", visualRoot.transform,
                new Vector3(0.31f, 0.47f, 0.17f), Vector3.zero, new Vector3(0.12f, 0.12f, 0.12f), mats.Gems[0], false);

            // Big stylized oval Grey head + expressive glossy black almond eyes
            CreatePrim(PrimitiveType.Sphere, "Head", visualRoot.transform,
                new Vector3(0f, 1.12f, 0.03f), Vector3.zero, new Vector3(0.44f, 0.52f, 0.46f), mats.GreySkin, false);
            CreatePrim(PrimitiveType.Sphere, "EyeL", visualRoot.transform,
                new Vector3(-0.11f, 1.12f, 0.22f), new Vector3(8f, -20f, -20f), new Vector3(0.13f, 0.09f, 0.06f), mats.GreyEye, false);
            CreatePrim(PrimitiveType.Sphere, "EyeR", visualRoot.transform,
                new Vector3(0.11f, 1.12f, 0.22f), new Vector3(8f, 20f, 20f), new Vector3(0.13f, 0.09f, 0.06f), mats.GreyEye, false);

            // Official hexagonal blue gem on chest
            GameObject chestGem = CreateMeshGo("ChestGem_Hex", visualRoot.transform, hexMesh, mats.Gems[0],
                new Vector3(0f, 0.69f, 0.215f), Vector3.zero, new Vector3(0.23f, 0.23f, 0.22f));
            chestGem.layer = LayerHero;

            // Orbiting HaloRoot with 3 glowing cyan spheres connected by thin translucent ring (BackHaloArc dark nodes removed in Onda A5)
            GameObject haloRoot = new GameObject("HaloRoot");
            haloRoot.transform.SetParent(visualRoot.transform, false);
            haloRoot.transform.localPosition = new Vector3(0f, 1.15f, -0.02f);
            Mesh haloLinkMesh = EnsureHaloLinkRingMesh();
            GameObject haloLink = CreateMeshGo("HaloLinkRing", haloRoot.transform, haloLinkMesh, mats.HoverRing,
                new Vector3(0f, 0.22f, 0f), Vector3.zero, Vector3.one);
            haloLink.layer = LayerHero;
            for (int i = 0; i < 3; i++)
            {
                float ang = i * 120f * Mathf.Deg2Rad;
                Vector3 pos = new Vector3(Mathf.Sin(ang) * 0.56f, 0.22f + Mathf.Cos(ang * 2f) * 0.06f, Mathf.Cos(ang) * 0.56f);
                CreatePrim(PrimitiveType.Sphere, "HaloOrb_" + i, haloRoot.transform,
                    pos, Vector3.zero, new Vector3(0.13f, 0.13f, 0.13f), mats.Gems[0], false);
            }

            ctrl.SetVisualRoots(visualRoot.transform, haloRoot.transform);
            SerializedObject ctrlSo = new SerializedObject(ctrl);
            ctrlSo.FindProperty("_visualRoot").objectReferenceValue = visualRoot.transform;
            ctrlSo.FindProperty("_haloRoot").objectReferenceValue = haloRoot.transform;
            ctrlSo.ApplyModifiedPropertiesWithoutUndo();

            return SaveAndDestroyPrefab(root, PrefabsDir + "/GreyTestCharacter.prefab");
        }

        private static GameObject BuildTemporalAnchorPrefab(Mesh[] gemMeshes, EnvironmentMeshBank envMeshes, MaterialBank mats)
        {
            GameObject root = new GameObject("TemporalAnchor");
            root.layer = LayerAllyTower;

            // Circular stepped brushed-silver platform Ø 11.4 / 9.2 / 7.2 m (03b-mapa-base-coalizao reference)
            CreatePrim(PrimitiveType.Cylinder, "SilverStep_0_Base", root.transform,
                new Vector3(0f, 0.08f, 0f), Vector3.zero, new Vector3(11.4f, 0.08f, 11.4f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cylinder, "StepTrim_0_Cyan", root.transform,
                new Vector3(0f, 0.145f, 0f), Vector3.zero, new Vector3(10.95f, 0.022f, 10.95f), mats.TrailGlow, false);
            CreatePrim(PrimitiveType.Cylinder, "SilverStep_1_Mid", root.transform,
                new Vector3(0f, 0.22f, 0f), Vector3.zero, new Vector3(9.2f, 0.08f, 9.2f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cylinder, "SilverStep_1_Top", root.transform,
                new Vector3(0f, 0.29f, 0f), Vector3.zero, new Vector3(8.95f, 0.03f, 8.95f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cylinder, "StepTrim_1_Cyan", root.transform,
                new Vector3(0f, 0.315f, 0f), Vector3.zero, new Vector3(8.35f, 0.02f, 8.35f), mats.Gems[0], false);
            CreatePrim(PrimitiveType.Cylinder, "SilverStep_2_Top", root.transform,
                new Vector3(0f, 0.39f, 0f), Vector3.zero, new Vector3(7.2f, 0.09f, 7.2f), mats.BrushedSilver, false);

            // Short frontal brushed-silver steps at -Z leading cleanly up onto the Ø 7.2 m dais
            CreatePrim(PrimitiveType.Cube, "FrontStep_0", root.transform,
                new Vector3(0f, 0.08f, -5.85f), Vector3.zero, new Vector3(3.2f, 0.16f, 0.72f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cube, "FrontStep_1", root.transform,
                new Vector3(0f, 0.19f, -5.12f), Vector3.zero, new Vector3(2.85f, 0.22f, 0.68f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "FrontStep_2", root.transform,
                new Vector3(0f, 0.30f, -4.40f), Vector3.zero, new Vector3(2.55f, 0.26f, 0.65f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cube, "FrontStep_CyanLip", root.transform,
                new Vector3(0f, 0.435f, -4.08f), Vector3.zero, new Vector3(2.40f, 0.035f, 0.12f), mats.Gems[0], false);

            // Luminous cyan temporal water pool (#38B6FF) inside the upper dais
            CreatePrim(PrimitiveType.Cylinder, "PoolSteelLip", root.transform,
                new Vector3(0f, 0.47f, 0f), Vector3.zero, new Vector3(5.85f, 0.045f, 5.85f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cylinder, "PoolSilverLip", root.transform,
                new Vector3(0f, 0.495f, 0f), Vector3.zero, new Vector3(5.55f, 0.03f, 5.55f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cylinder, "TemporalWaterPool", root.transform,
                new Vector3(0f, 0.515f, 0f), Vector3.zero, new Vector3(5.15f, 0.04f, 5.15f), mats.PortalWaterPool, false);

            // Monumental upright alien portal ring (PortalArchRing majorRadius=3.95f, brushed-silver outer sculpted torus matching 03b)
            const float archCenterY = 4.65f;
            const float ringR = 3.95f;
            GameObject archGo = CreateMeshGo("PortalArchRing", root.transform, envMeshes.PortalArchRing, mats.BrushedSilver,
                new Vector3(0f, archCenterY, 0f), Vector3.zero, Vector3.one);
            archGo.layer = LayerAllyTower;

            // Inner brushed-silver collar & bright #00D4FF emissive ring framing the circular vortex opening
            // Note: EnsureHaloLinkRingMesh has majorRadius = 0.56f (scale 6.55 -> r=3.67 m, scale 6.32 -> r=3.54 m)
            Mesh innerTrimMesh = EnsureHaloLinkRingMesh();
            CreateMeshGo("PortalInnerSilverRing", root.transform, innerTrimMesh, mats.BrushedSilver,
                new Vector3(0f, archCenterY, 0f), new Vector3(90f, 0f, 0f), Vector3.one * 6.55f);
            CreateMeshGo("PortalInnerCyanRing", root.transform, innerTrimMesh, mats.CyanEnergy,
                new Vector3(0f, archCenterY, 0f), new Vector3(90f, 0f, 0f), Vector3.one * 6.32f);

            // Sleek SteelDark + BrushedSilver support cradles anchoring ring into top dais
            CreatePrim(PrimitiveType.Cube, "ArchCradleL", root.transform,
                new Vector3(-2.22f, 0.98f, 0f), new Vector3(0f, 0f, 26f), new Vector3(1.12f, 1.48f, 1.36f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "ArchCradleR", root.transform,
                new Vector3(2.22f, 0.98f, 0f), new Vector3(0f, 0f, -26f), new Vector3(1.12f, 1.48f, 1.36f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "ArchCradleCapL", root.transform,
                new Vector3(-2.40f, 1.42f, 0f), new Vector3(0f, 0f, 26f), new Vector3(1.26f, 0.24f, 1.48f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cube, "ArchCradleCapR", root.transform,
                new Vector3(2.40f, 1.42f, 0f), new Vector3(0f, 0f, -26f), new Vector3(1.26f, 0.24f, 1.48f), mats.BrushedSilver, false);

            // Circular swirling cyan vortex curtain (Quad UV [0..1] exact fit Ø 7.25 m)
            CreatePrim(PrimitiveType.Quad, "PortalCurtain", root.transform,
                new Vector3(0f, archCenterY, 0f), Vector3.zero, new Vector3(7.25f, 7.25f, 1f), mats.PortalVortexCyan, false);

            // 6 Official 3D Gems mounted on the Ø 7.90 m XY ring in exact clockwise order 12h -> 10h (seen from -Z!)
            Vector2[] clockCoords =
            {
                new Vector2(0f, ringR),                          // 12h Grey hex #00B8FF
                new Vector2(0.8660254f * ringR, 0.5f * ringR),   // 2h Reptiliano tri #FF9900
                new Vector2(0.8660254f * ringR, -0.5f * ringR),  // 4h Arcturiano gota #2BF0E0
                new Vector2(0f, -ringR),                         // 6h Anunaki quad #FFB800
                new Vector2(-0.8660254f * ringR, -0.5f * ringR), // 8h Mantis oval #7BFF1A
                new Vector2(-0.8660254f * ringR, 0.5f * ringR)   // 10h Nordico losango #8C4CFF
            };
            string[] gemLabels = { "12h_Grey", "2h_Reptiliano", "4h_Arcturiano", "6h_Anunaki", "8h_Mantis", "10h_Nordico" };
            for (int i = 0; i < 6; i++)
            {
                Vector3 socketPos = new Vector3(clockCoords[i].x, archCenterY + clockCoords[i].y, 0f);
                CreatePrim(PrimitiveType.Cylinder, "SocketHousing_" + gemLabels[i], root.transform,
                    socketPos, new Vector3(90f, 0f, 0f), new Vector3(1.66f, 0.56f, 1.66f), mats.SteelDark, false);
                CreatePrim(PrimitiveType.Cylinder, "SocketSilverBezel_" + gemLabels[i], root.transform,
                    socketPos, new Vector3(90f, 0f, 0f), new Vector3(1.46f, 0.60f, 1.46f), mats.BrushedSilver, false);

                // Front (-Z) & rear (+Z) official faceted jewel gems at bold 1.44f hero scale
                CreateMeshGo("GemFront_" + gemLabels[i], root.transform, gemMeshes[i], mats.Gems[i],
                    socketPos + new Vector3(0f, 0f, -0.64f), Vector3.zero, Vector3.one * 1.44f);
                CreateMeshGo("GemBack_" + gemLabels[i], root.transform, gemMeshes[i], mats.Gems[i],
                    socketPos + new Vector3(0f, 0f, 0.64f), new Vector3(0f, 180f, 0f), Vector3.one * 1.44f);
            }

            // Solid central core collider preserved for navigation & interaction
            CapsuleCollider coreCol = root.AddComponent<CapsuleCollider>();
            coreCol.center = new Vector3(0f, 2.0f, 0f);
            coreCol.radius = 1.25f;
            coreCol.height = 4.0f;

            // Gentle drifting cyan temporal motes
            AddTemporalMotes(root.transform, new Vector3(0f, archCenterY, 0f), 3.4f, Hex("#00D4FF"), mats.ParticleAdditive);

            // Vibrant cyan anchor light illuminating the silver dais & nearby base
            GameObject lightGo = new GameObject("AnchorLight");
            lightGo.transform.SetParent(root.transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 4.4f, -1.8f);
            Light pl = lightGo.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.color = Hex("#00D4FF");
            pl.intensity = 3.8f;
            pl.range = 17f;
            pl.shadows = LightShadows.None;

            return SaveAndDestroyPrefab(root, PrefabsDir + "/TemporalAnchor.prefab");
        }

        private static GameObject BuildGateZeroPrefab(EnvironmentMeshBank envMeshes, MaterialBank mats)
        {
            GameObject root = new GameObject("GateZero");
            root.layer = LayerDefaultSafe();

            // Sleek chamfered silver/stone plinths anchoring open Gate Zero arch feet (rx = 4.00 m, ry = 5.08 m, apex ~5.42 m)
            // plus 2 low silver/rock boundary markers at X = +-6.8 m (preserving exact 14 m trigger!)
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "L" : "R";
                float px = s * 4.00f;
                CreatePrim(PrimitiveType.Cube, "PillarBaseSteel_" + side, root.transform,
                    new Vector3(px, 0.24f, 0f), new Vector3(0f, 0f, -s * 4f), new Vector3(1.10f, 0.54f, 1.24f), mats.SteelDark, true);
                CreatePrim(PrimitiveType.Cube, "PillarBaseSilver_" + side, root.transform,
                    new Vector3(px, 0.54f, 0f), new Vector3(0f, 0f, -s * 4f), new Vector3(0.98f, 0.22f, 1.10f), mats.BrushedSilver, false);
                CreatePrim(PrimitiveType.Cube, "PillarBaseGlow_" + side, root.transform,
                    new Vector3(px - s * 0.44f, 0.36f, 0f), new Vector3(0f, 0f, -s * 4f), new Vector3(0.08f, 0.48f, 0.84f), mats.TealEnergy, false);

                // Low outer framing marker at X = +-6.8 m (brushed silver + mossy boulder)
                float mx = s * 6.80f;
                CreateMeshGo("GateMarkerRockBase_" + side, root.transform, envMeshes.RockB, mats.RockMossy,
                    new Vector3(mx + s * 0.25f, -0.04f, -0.15f), new Vector3(0f, s > 0 ? 52f : 215f, 0f), new Vector3(0.95f, 0.85f, 0.90f));
                CreatePrim(PrimitiveType.Cube, "GateMarkerPost_" + side, root.transform,
                    new Vector3(mx, 0.55f, 0f), new Vector3(0f, 0f, -s * 6f), new Vector3(0.56f, 1.10f, 0.68f), mats.BrushedSilver, false);
                CreatePrim(PrimitiveType.Cube, "GateMarkerCap_" + side, root.transform,
                    new Vector3(mx, 1.12f, 0f), Vector3.zero, new Vector3(0.62f, 0.14f, 0.74f), mats.SteelDark, false);
                CreatePrim(PrimitiveType.Cube, "GateMarkerStrip_" + side, root.transform,
                    new Vector3(mx - s * 0.28f, 0.68f, 0f), new Vector3(0f, 0f, -s * 6f), new Vector3(0.08f, 0.72f, 0.36f), mats.TealEnergy, false);

                // Mossy boulders & lush shrubs softening Gate Zero footing against the green island
                CreateMeshGo("GateFootRockA_" + side, root.transform, envMeshes.RockA, mats.RockMossy,
                    new Vector3(s * 5.20f, -0.05f, -0.58f), new Vector3(0f, s > 0 ? 45f : 210f, 0f), new Vector3(0.94f, 0.82f, 0.90f));
                CreateMeshGo("GateFootRockB_" + side, root.transform, envMeshes.RockB, mats.RockMossy,
                    new Vector3(s * 7.85f, -0.04f, 0.72f), new Vector3(0f, s > 0 ? 120f : 310f, 0f), new Vector3(1.02f, 0.74f, 0.92f));
                CreateMeshGo("GateFootBushA_" + side, root.transform, envMeshes.BushCluster, mats.BushDeep,
                    new Vector3(s * 5.75f, -0.02f, 0.92f), new Vector3(0f, s > 0 ? 18f : 195f, 0f), new Vector3(0.94f, 0.88f, 0.90f));
                CreateMeshGo("GateFootBushB_" + side, root.transform, envMeshes.BushCluster, mats.BushBright,
                    new Vector3(s * 8.15f, -0.02f, -0.82f), new Vector3(0f, s > 0 ? 75f : 255f, 0f), new Vector3(0.96f, 0.88f, 0.92f));
            }

            // Tall sculpted open metallic arch matching 03b (rx = 4.00 m, ry = 5.08 m, apex ~5.42 m, clear span ~7.35 m)
            CreateMeshGo("SleekGateArchBody", root.transform, envMeshes.SleekGateArch, mats.BrushedSilver,
                Vector3.zero, Vector3.zero, new Vector3(0.88f, 0.94f, 0.94f));
            // Continuous inner teal glowing ribbon hugging the inside profile cleanly
            CreateMeshGo("SleekGateArchTealTrim", root.transform, envMeshes.SleekGateArch, mats.TealEnergy,
                new Vector3(0f, -0.04f, 0f), Vector3.zero, new Vector3(0.852f, 0.912f, 0.90f));

            // 3 sculpted architectural ribs/keystone bands echoing 03b segment silhouette
            string[] ribNames = { "ArchRib_L", "ArchKeystone_Top", "ArchRib_R" };
            float[] ribTs = { 0.22f, 0.50f, 0.78f };
            for (int r = 0; r < ribTs.Length; r++)
            {
                float ang = Mathf.Lerp(Mathf.PI, 0f, ribTs[r]);
                float rxPos = Mathf.Cos(ang) * 4.00f;
                float ryPos = Mathf.Sin(ang) * 5.08f;
                Vector3 outNormal = new Vector3(Mathf.Cos(ang) / 4.00f, Mathf.Sin(ang) / 5.08f, 0f).normalized;
                float ribRotZ = Mathf.Atan2(outNormal.y, outNormal.x) * Mathf.Rad2Deg - 90f;
                bool isKeystone = (r == 1);
                Vector3 ribScale = isKeystone ? new Vector3(1.18f, 0.84f, 1.06f) : new Vector3(0.76f, 0.82f, 0.98f);
                CreatePrim(PrimitiveType.Cube, ribNames[r], root.transform,
                    new Vector3(rxPos, ryPos, 0f), new Vector3(0f, 0f, ribRotZ), ribScale, mats.SteelDark, false);
                CreatePrim(PrimitiveType.Cube, ribNames[r] + "_Trim", root.transform,
                    new Vector3(rxPos, ryPos, 0f), new Vector3(0f, 0f, ribRotZ),
                    new Vector3(ribScale.x + 0.04f, ribScale.y * 0.24f, ribScale.z + 0.05f), mats.TealEnergy, false);
            }

            // Threshold floor strip glowing soft teal across the ~7.3 m clear arch opening
            CreatePrim(PrimitiveType.Cube, "ThresholdStrip", root.transform,
                new Vector3(0f, 0.03f, 0f), Vector3.zero, new Vector3(7.3f, 0.055f, 0.84f), mats.TealEnergy, false);

            // Half-ellipse open-center teal rim curtain fitted cleanly inside SleekGateArch
            Mesh curtainMesh = EnsureHalfEllipseCurtainMesh("Mesh_GateZeroCurtain", 3.74f, 4.74f, 28);
            GameObject curtain = CreateMeshGo("PortalCurtain", root.transform, curtainMesh, mats.PortalVortexTeal,
                new Vector3(0f, 0.05f, 0f), Vector3.zero, Vector3.one);

            // Trigger collider spanning entire 14 m gate (X = -7..+7)
            BoxCollider trig = root.AddComponent<BoxCollider>();
            trig.isTrigger = true;
            trig.center = new Vector3(0f, 3.2f, 0f);
            trig.size = new Vector3(MapCatalog.GateZeroWidth, 6.4f, 2.8f);

            GatePortalTrigger portal = root.AddComponent<GatePortalTrigger>();
            portal.TargetSceneName = SceneNames.Era01Primitiva;
            portal.TargetEraId = "era_01_primitiva";
            portal.PortalGlowRenderer = curtain.GetComponent<Renderer>();
            portal.TriggerHalfWidth = MapCatalog.GateZeroHalfWidth;
            portal.TriggerDepth = 2.8f;

            Color tealColor = Hex("#2CE8C8");
            AddTemporalMotes(root.transform, new Vector3(0f, 2.4f, 0f), 2.3f, tealColor, mats.ParticleAdditive);

            GameObject lightGo = new GameObject("GateLight");
            lightGo.transform.SetParent(root.transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 3.1f, -1.3f);
            Light pl = lightGo.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.color = tealColor;
            pl.intensity = 2.4f;
            pl.range = 13f;
            pl.shadows = LightShadows.None;

            return SaveAndDestroyPrefab(root, PrefabsDir + "/GateZero.prefab");
        }

        private static GameObject BuildGeneratorTowerPrefab(EnvironmentMeshBank envMeshes, MaterialBank mats)
        {
            GameObject root = new GameObject("GeneratorTower_Bonfire");
            root.layer = LayerEnemyTower;

            // Warm radial fire glow pool projected on the dirt road beneath T1/T2/T3
            CreatePrim(PrimitiveType.Quad, "FireGlowPool", root.transform,
                new Vector3(0f, 0.055f, 0f), new Vector3(90f, 0f, 0f), new Vector3(7.2f, 7.2f, 1f), mats.FireGlowPool, false);

            // Subtle glowing ground threat halo ring around circular platform
            CreatePrim(PrimitiveType.Cylinder, "DangerRing", root.transform,
                new Vector3(0f, 0.03f, 0f), Vector3.zero, new Vector3(6.6f, 0.02f, 6.6f), mats.DangerOrange, false);

            // Stepped circular stone dais (matches approved 03-torre-grande-fogueira with MossyRock & WoodLogs)
            CreatePrim(PrimitiveType.Cylinder, "StoneBase", root.transform,
                new Vector3(0f, 0.25f, 0f), Vector3.zero, new Vector3(6.2f, 0.25f, 6.2f), mats.RockMossy, false);
            CreatePrim(PrimitiveType.Cylinder, "StoneTier2", root.transform,
                new Vector3(0f, 0.62f, 0f), Vector3.zero, new Vector3(4.9f, 0.20f, 4.9f), mats.ArenaStone, false);

            // 3 frontal steps at -Z leading cleanly up onto StoneTier2
            CreatePrim(PrimitiveType.Cube, "FrontStep_0", root.transform,
                new Vector3(0f, 0.14f, -3.05f), Vector3.zero, new Vector3(2.2f, 0.28f, 0.45f), mats.RockMossy, false);
            CreatePrim(PrimitiveType.Cube, "FrontStep_1", root.transform,
                new Vector3(0f, 0.36f, -2.70f), Vector3.zero, new Vector3(2.0f, 0.32f, 0.45f), mats.ArenaStone, false);
            CreatePrim(PrimitiveType.Cube, "FrontStep_2", root.transform,
                new Vector3(0f, 0.58f, -2.35f), Vector3.zero, new Vector3(1.8f, 0.32f, 0.45f), mats.ArenaStone, false);

            // 6 vertical faceted standing stones (menhirs) leaving frontal -Z stair gap (180 deg) open
            float[] menhirAngles = { 30f, 90f, 150f, 210f, 270f, 330f };
            float[] menhirHeights = { 2.55f, 2.35f, 2.65f, 2.48f, 2.40f, 2.60f };
            Vector3[] ropeAnchors = new Vector3[6];
            for (int i = 0; i < 6; i++)
            {
                float ang = menhirAngles[i];
                float rad = ang * Mathf.Deg2Rad;
                Vector3 basePos = new Vector3(Mathf.Sin(rad) * 2.55f, 0.36f, Mathf.Cos(rad) * 2.55f);
                float h = menhirHeights[i];
                CreateMeshGo("StandingStone_" + i, root.transform, envMeshes.StandingStone, mats.RockMossy,
                    basePos,
                    new Vector3((i % 2 == 0 ? 3f : -2.5f), ang + 12f, (i % 3 == 0 ? 3f : -2f)),
                    new Vector3(0.76f, h, 0.72f));

                // Rope collar wrap around mid-height of each menhir
                Vector3 collarPos = new Vector3(basePos.x, basePos.y + h * 0.42f, basePos.z);
                CreatePrim(PrimitiveType.Cylinder, "StoneRopeCollar_" + i, root.transform,
                    collarPos, new Vector3(0f, ang, 0f), new Vector3(0.72f, 0.08f, 0.56f), mats.RopeGold, false);
                ropeAnchors[i] = collarPos;
            }

            // Gold ropes linking menhirs around back/sides (skipping front stair gap between index 2->3)
            int[,] ropePairs = { { 5, 0 }, { 0, 1 }, { 1, 2 }, { 3, 4 }, { 4, 5 } };
            for (int i = 0; i < ropePairs.GetLength(0); i++)
            {
                Vector3 a = ropeAnchors[ropePairs[i, 0]];
                Vector3 b = ropeAnchors[ropePairs[i, 1]];
                Vector3 mid = (a + b) * 0.5f + new Vector3(0f, -0.22f, 0f);
                CreateRopeSegment(root.transform, "RopeSpan_" + i + "A", a, mid, 0.055f, mats.RopeGold);
                CreateRopeSegment(root.transform, "RopeSpan_" + i + "B", mid, b, 0.055f, mats.RopeGold);
            }

            // 2 sculpted wooden tribal totems flanking front-sides (enlarged 1.3x for landmark silhouette)
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "L" : "R";
                GameObject totem = new GameObject("TribalTotem_" + side);
                totem.transform.SetParent(root.transform, false);
                totem.transform.localPosition = new Vector3(s * 2.28f, 0.68f, -1.22f);
                totem.transform.localEulerAngles = new Vector3(0f, s * 22f, 0f);
                totem.transform.localScale = Vector3.one * 1.30f;

                CreatePrim(PrimitiveType.Cylinder, "Post", totem.transform, new Vector3(0f, 1.15f, 0f), Vector3.zero, new Vector3(0.46f, 1.15f, 0.46f), mats.TrunkBrown, false);
                CreatePrim(PrimitiveType.Cylinder, "CarvedBandA", totem.transform, new Vector3(0f, 0.55f, 0f), Vector3.zero, new Vector3(0.54f, 0.08f, 0.54f), mats.RopeGold, false);
                CreatePrim(PrimitiveType.Cylinder, "CarvedBandB", totem.transform, new Vector3(0f, 1.45f, 0f), Vector3.zero, new Vector3(0.56f, 0.08f, 0.56f), mats.RopeGold, false);
                CreatePrim(PrimitiveType.Cube, "MaskHead", totem.transform, new Vector3(0f, 2.10f, -0.04f), Vector3.zero, new Vector3(0.62f, 0.80f, 0.50f), mats.WoodBridge, false);
                CreatePrim(PrimitiveType.Cube, "BrowRidge", totem.transform, new Vector3(0f, 2.34f, -0.26f), Vector3.zero, new Vector3(0.66f, 0.14f, 0.16f), mats.TrunkBrown, false);
                // Glowing runic eyes facing camera (-Z)
                CreatePrim(PrimitiveType.Sphere, "RuneEyeL", totem.transform, new Vector3(-0.15f, 2.14f, -0.30f), Vector3.zero, new Vector3(0.14f, 0.12f, 0.08f), mats.FireCore, false);
                CreatePrim(PrimitiveType.Sphere, "RuneEyeR", totem.transform, new Vector3(0.15f, 2.14f, -0.30f), Vector3.zero, new Vector3(0.14f, 0.12f, 0.08f), mats.FireCore, false);
                // Curved horn pair
                CreatePrim(PrimitiveType.Cylinder, "HornL", totem.transform, new Vector3(-0.36f, 2.66f, -0.04f), new Vector3(0f, 0f, 34f), new Vector3(0.11f, 0.42f, 0.11f), mats.RampStone, false);
                CreatePrim(PrimitiveType.Cylinder, "HornR", totem.transform, new Vector3(0.36f, 2.66f, -0.04f), new Vector3(0f, 0f, -34f), new Vector3(0.11f, 0.42f, 0.11f), mats.RampStone, false);
            }

            // 2 tribal drums flanking front apron (X = +-2.35, Z = -2.0)
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "L" : "R";
                GameObject drum = new GameObject("TribalDrum_" + side);
                drum.transform.SetParent(root.transform, false);
                drum.transform.localPosition = new Vector3(s * 2.35f, 0.44f, -2.0f);

                CreatePrim(PrimitiveType.Cylinder, "Shell", drum.transform, new Vector3(0f, 0.34f, 0f), Vector3.zero, new Vector3(0.68f, 0.34f, 0.68f), mats.WoodBridge, false);
                CreatePrim(PrimitiveType.Cylinder, "SkinTop", drum.transform, new Vector3(0f, 0.69f, 0f), Vector3.zero, new Vector3(0.64f, 0.03f, 0.64f), mats.RampStone, false);
                CreatePrim(PrimitiveType.Cylinder, "RimRope", drum.transform, new Vector3(0f, 0.62f, 0f), Vector3.zero, new Vector3(0.73f, 0.04f, 0.73f), mats.RopeGold, false);
                CreatePrim(PrimitiveType.Cylinder, "MidRope", drum.transform, new Vector3(0f, 0.30f, 0f), Vector3.zero, new Vector3(0.71f, 0.035f, 0.71f), mats.RopeGold, false);
            }

            // Glowing ember pit bed
            CreatePrim(PrimitiveType.Cylinder, "EmberBed", root.transform,
                new Vector3(0f, 0.85f, 0f), Vector3.zero, new Vector3(3.1f, 0.08f, 3.1f), mats.EmberPit, false);

            // 4-layer pyramidal crossed-log pyre shrinking from 2.45 m down to 1.10 m
            float[] layerYs = { 1.02f, 1.32f, 1.62f, 1.92f };
            float[] layerLens = { 2.45f, 2.00f, 1.55f, 1.10f };
            float[] layerThickness = { 0.24f, 0.22f, 0.20f, 0.18f };
            float[] layerSpacing = { 0.42f, 0.34f, 0.26f, 0.18f };
            for (int layer = 0; layer < 4; layer++)
            {
                float yawBase = (layer % 2 == 0) ? 0f : 45f;
                float thick = layerThickness[layer];
                float len = layerLens[layer];
                float sp = layerSpacing[layer];
                float ly = layerYs[layer];

                for (int pair = -1; pair <= 1; pair += 2)
                {
                    Vector3 offsetA = Quaternion.Euler(0f, yawBase, 0f) * new Vector3(0f, 0f, pair * sp);
                    CreatePrim(PrimitiveType.Cylinder, "PyreLog_" + layer + "_A" + (pair > 0 ? "1" : "0"), root.transform,
                        new Vector3(offsetA.x, ly, offsetA.z),
                        new Vector3(0f, yawBase, 90f),
                        new Vector3(thick, len * 0.5f, thick), mats.TrunkBrown, false);

                    Vector3 offsetB = Quaternion.Euler(0f, yawBase + 90f, 0f) * new Vector3(0f, 0f, pair * sp);
                    CreatePrim(PrimitiveType.Cylinder, "PyreLog_" + layer + "_B" + (pair > 0 ? "1" : "0"), root.transform,
                        new Vector3(offsetB.x, ly + thick * 0.45f, offsetB.z),
                        new Vector3(0f, yawBase + 90f, 90f),
                        new Vector3(thick * 0.94f, len * 0.48f, thick * 0.94f), mats.WoodBridge, false);
                }
            }

            // Diagonal outer brace logs leaning into pyre for authentic silhouette
            for (int i = 0; i < 4; i++)
            {
                float ang = (45f + i * 90f) * Mathf.Deg2Rad;
                CreatePrim(PrimitiveType.Cylinder, "LeanLog_" + i, root.transform,
                    new Vector3(Mathf.Sin(ang) * 1.15f, 1.55f, Mathf.Cos(ang) * 1.15f),
                    new Vector3(Mathf.Cos(ang) * -28f, 0f, Mathf.Sin(ang) * 28f),
                    new Vector3(0.20f, 1.10f, 0.20f), mats.TrunkBrown, false);
            }

            // Multi-layered stylized bonfire flames using ChronoCoalition/StylizedFire (balanced ~3.3 m height so Uga stays readable behind T3!)
            GameObject flameRoot = new GameObject("FlameRoot");
            flameRoot.transform.SetParent(root.transform, false);
            flameRoot.transform.localPosition = new Vector3(0f, 1.78f, 0f);
            AmbientFloatSpin spin = flameRoot.AddComponent<AmbientFloatSpin>();
            spin.SpinSpeedDegPerSec = 6f;
            spin.BobAmplitude = 0.06f;
            spin.BobSpeed = 2.6f;

            CreateMeshGo("FlameOuterMain", flameRoot.transform, envMeshes.FlameTongue, mats.FlameStylizedOuter,
                Vector3.zero, Vector3.zero, new Vector3(2.05f, 3.35f, 2.05f));
            for (int i = 0; i < 3; i++)
            {
                float ang = i * 120f;
                float rad = ang * Mathf.Deg2Rad;
                CreateMeshGo("FlameOuterSide_" + i, flameRoot.transform, envMeshes.FlameTongue, mats.FlameStylizedOuter,
                    new Vector3(Mathf.Sin(rad) * 0.66f, 0.02f, Mathf.Cos(rad) * 0.66f),
                    new Vector3(Mathf.Cos(rad) * 14f, ang + 35f, Mathf.Sin(rad) * -14f),
                    new Vector3(1.28f, 2.20f + (i * 0.22f), 1.28f));
            }
            CreateMeshGo("FlameMid", flameRoot.transform, envMeshes.FlameTongue, mats.FlameStylizedMain,
                new Vector3(0f, 0.06f, 0f), new Vector3(0f, 65f, 0f), new Vector3(1.42f, 2.65f, 1.42f));
            CreateMeshGo("FlameInnerCore", flameRoot.transform, envMeshes.FlameTongue, mats.FlameStylizedMain,
                new Vector3(0f, 0.12f, 0f), new Vector3(0f, -35f, 0f), new Vector3(0.86f, 1.78f, 0.86f));

            // Light mobile-safe bonfire embers & soft smoke particles
            AddBonfireParticles(root.transform, new Vector3(0f, 2.55f, 0f), mats.ParticleAdditive, mats.ParticleAlpha);

            // Solid tower collider (exact world radius 2.95 m; adjusted per tower scale in BuildEra01PrimitivaScene)
            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 4.0f, 0f);
            col.radius = 2.95f;
            col.height = 8.0f;

            // Warm bright bonfire light illuminating road, menhirs & totems
            GameObject lightGo = new GameObject("BonfireLight");
            lightGo.transform.SetParent(root.transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 4.6f, 0f);
            Light pl = lightGo.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.color = Hex("#FF8E32");
            pl.intensity = 5.0f;
            pl.range = 18f;
            pl.shadows = LightShadows.None;

            WorldHealthBar hb = CreateWorldHealthBar(root.transform, new Vector3(0f, 5.20f, 0f), 3.8f, 0.42f, Hex("#FF7043"), false, mats);
            GeneratorTowerBehaviour towerBehaviour = root.AddComponent<GeneratorTowerBehaviour>();
            SerializedObject towerSo = new SerializedObject(towerBehaviour);
            towerSo.FindProperty("TowerId").stringValue = "T1";
            towerSo.FindProperty("TowerIndex").intValue = 0;
            towerSo.FindProperty("MaxHp").floatValue = 450f;
            towerSo.FindProperty("_healthBar").objectReferenceValue = hb;
            towerSo.ApplyModifiedPropertiesWithoutUndo();

            return SaveAndDestroyPrefab(root, PrefabsDir + "/GeneratorTower_Bonfire.prefab");
        }

        private static GameObject BuildSlotPrefab(EnvironmentMeshBank envMeshes, MaterialBank mats)
        {
            GameObject root = new GameObject("BuildSlot");
            root.layer = LayerBuildSlot;

            // Sculpted masonry plinth & recessed packed-dirt construction plot (Onda A4, r <= 2.28 m < 2.50 m)
            CreateMeshGo("SculptedSlotPlinth", root.transform, envMeshes.BuildSlotPlinth, mats.BuildSlotPad,
                Vector3.zero, Vector3.zero, Vector3.one);

            // 4 low radial ArenaStone ribs linking carved center medallion to the 4 corner runestones
            for (int i = 0; i < 4; i++)
            {
                float angDeg = 45f + i * 90f;
                float rad = angDeg * Mathf.Deg2Rad;
                CreatePrim(PrimitiveType.Cube, "RadialRib_" + i, root.transform,
                    new Vector3(Mathf.Sin(rad) * 1.12f, 0.075f, Mathf.Cos(rad) * 1.12f),
                    new Vector3(0f, angDeg, 0f),
                    new Vector3(0.20f, 0.06f, 0.68f), mats.ArenaStone, false);
            }

            // 8 irregular masonry stones around rim + small organic grass tufts tucked outside
            for (int i = 0; i < 8; i++)
            {
                float angDeg = i * 45f + (i % 2 == 0 ? 4f : -5f);
                float rad = angDeg * Mathf.Deg2Rad;
                float rDist = 2.24f + (i % 2 == 0 ? 0.04f : -0.03f);
                float stoneW = 0.58f + (i % 3) * 0.06f;
                CreateMeshGo("BorderStone_" + i, root.transform, envMeshes.RockB, mats.ArenaStone,
                    new Vector3(Mathf.Sin(rad) * rDist, -0.02f, Mathf.Cos(rad) * rDist),
                    new Vector3(0f, angDeg + 18f, 0f),
                    new Vector3(stoneW, 0.26f + (i % 2) * 0.06f, 0.42f));

                float gAng = (i * 45f + 22.5f) * Mathf.Deg2Rad;
                CreateMeshGo("SlotGrass_" + i, root.transform, envMeshes.GrassTuft,
                    (i % 2 == 0) ? mats.FoliageSun : mats.FoliageMid,
                    new Vector3(Mathf.Sin(gAng) * 2.40f, -0.01f, Mathf.Cos(gAng) * 2.40f),
                    new Vector3(0f, i * 47f, 0f),
                    Vector3.one * (0.56f + (i % 2) * 0.14f));
            }

            // 4 low corner runestones signaling interactive build plot without flat neon disc
            for (int i = 0; i < 4; i++)
            {
                float angDeg = 45f + i * 90f;
                float rad = angDeg * Mathf.Deg2Rad;
                Vector3 pos = new Vector3(Mathf.Sin(rad) * 2.08f, 0.18f, Mathf.Cos(rad) * 2.08f);
                CreatePrim(PrimitiveType.Cube, "CornerRunestone_" + i, root.transform,
                    pos, new Vector3(0f, angDeg, 0f), new Vector3(0.46f, 0.36f, 0.36f), mats.RockMossy, false);
                CreatePrim(PrimitiveType.Cube, "CornerRuneGold_" + i, root.transform,
                    pos + new Vector3(0f, 0.09f, 0f), new Vector3(0f, angDeg, 0f), new Vector3(0.49f, 0.05f, 0.39f), mats.GoldTrim, false);
                CreatePrim(PrimitiveType.Cube, "CornerRuneGlow_" + i, root.transform,
                    pos + new Vector3(0f, 0.17f, 0f), new Vector3(0f, angDeg, 0f), new Vector3(0.48f, 0.06f, 0.38f), mats.SlotEmerald, false);
            }

            return SaveAndDestroyPrefab(root, PrefabsDir + "/BuildSlot.prefab");
        }

        private static GameObject BuildShelterPocketPrefab(EnvironmentMeshBank envMeshes, MaterialBank mats)
        {
            GameObject root = new GameObject("ShelterPocket");
            root.layer = LayerLoSBlocker;

            // Organic mossy cover rocks marked with subtle cyan strip (preserves exact LoS collider!)
            GameObject colA = new GameObject("CoverColliderMain");
            colA.transform.SetParent(root.transform, false);
            colA.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            colA.transform.localEulerAngles = new Vector3(0f, 8f, 0f);
            colA.layer = LayerLoSBlocker;
            BoxCollider bcA = colA.AddComponent<BoxCollider>();
            bcA.size = new Vector3(1.4f, 1.7f, 2.8f);

            GameObject colB = new GameObject("CoverColliderSide");
            colB.transform.SetParent(root.transform, false);
            colB.transform.localPosition = new Vector3(0f, 0.55f, -1.6f);
            colB.transform.localEulerAngles = new Vector3(0f, -18f, 0f);
            colB.layer = LayerLoSBlocker;
            BoxCollider bcB = colB.AddComponent<BoxCollider>();
            bcB.size = new Vector3(1.1f, 1.1f, 1.3f);

            CreateMeshGo("CoverRockMain", root.transform, envMeshes.RockA, mats.RockMossy,
                new Vector3(0f, -0.08f, 0.15f), new Vector3(0f, 12f, 0f), new Vector3(1.05f, 1.65f, 1.55f));
            CreateMeshGo("CoverRockSide", root.transform, envMeshes.RockB, mats.RockMossy,
                new Vector3(-0.08f, -0.06f, -1.55f), new Vector3(0f, -24f, 0f), new Vector3(0.88f, 1.70f, 0.96f));

            CreatePrim(PrimitiveType.Cube, "ShelterBeaconStrip", root.transform,
                new Vector3(0f, 1.52f, 0.15f), new Vector3(0f, 8f, 0f), new Vector3(0.55f, 0.09f, 1.75f), mats.ShelterCyan, false);

            return SaveAndDestroyPrefab(root, PrefabsDir + "/ShelterPocket.prefab");
        }

        private static GameObject BuildBaseStationPrefab(MaterialBank mats)
        {
            GameObject root = new GameObject("BaseStation");

            // Ground highlight ring (driven by BaseStationTrigger via MaterialPropertyBlock!)
            GameObject ring = CreatePrim(PrimitiveType.Cylinder, "HighlightRing", root.transform,
                new Vector3(0f, 0.04f, 0f), Vector3.zero, new Vector3(4.3f, 0.035f, 4.3f), mats.Gems[0], false);
            CreatePrim(PrimitiveType.Cylinder, "InnerPad", root.transform,
                new Vector3(0f, 0.06f, 0f), Vector3.zero, new Vector3(3.75f, 0.035f, 3.75f), mats.SteelDark, false);

            // Stylized brushed-silver pedestal
            CreatePrim(PrimitiveType.Cylinder, "PedestalBase", root.transform,
                new Vector3(0f, 0.52f, 0f), Vector3.zero, new Vector3(1.35f, 0.52f, 1.35f), mats.BrushedSilver, true);
            CreatePrim(PrimitiveType.Cylinder, "PedestalCap", root.transform,
                new Vector3(0f, 1.06f, 0f), Vector3.zero, new Vector3(1.58f, 0.09f, 1.58f), mats.SteelDark, false);

            SphereCollider trig = root.AddComponent<SphereCollider>();
            trig.isTrigger = true;
            trig.center = new Vector3(0f, 1.0f, 0f);
            trig.radius = 3.5f;

            BaseStationTrigger station = root.AddComponent<BaseStationTrigger>();
            station.HighlightRenderer = ring.GetComponent<Renderer>();
            station.InteractRadius = 4.2f;

            return SaveAndDestroyPrefab(root, PrefabsDir + "/BaseStation.prefab");
        }

        private static GameObject BuildEnemyClubmanPrefab(MaterialBank mats)
        {
            GameObject root = new GameObject("Enemy_Clubman");
            root.layer = LayerEnemy;

            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.9f, 0f);
            col.radius = 0.48f;
            col.height = 1.8f;

            CreatePrim(PrimitiveType.Cylinder, "GroundContactShadow", root.transform,
                new Vector3(0f, 0.025f, 0f), Vector3.zero, new Vector3(1.02f, 0.01f, 1.02f), mats.GroundShadow, false);

            GameObject visualRoot = new GameObject("VisualRoot");
            visualRoot.transform.SetParent(root.transform, false);

            // Legs (#B87D52) with unscaled hip pivots for clean swing animation
            GameObject legL = new GameObject("LegL");
            legL.transform.SetParent(visualRoot.transform, false);
            legL.transform.localPosition = new Vector3(-0.16f, 0.56f, 0f);
            CreatePrim(PrimitiveType.Capsule, "LegLMesh", legL.transform,
                new Vector3(0f, -0.22f, 0f), Vector3.zero, new Vector3(0.22f, 0.30f, 0.22f), mats.EnemySkinClubman, false);

            GameObject legR = new GameObject("LegR");
            legR.transform.SetParent(visualRoot.transform, false);
            legR.transform.localPosition = new Vector3(0.16f, 0.56f, 0f);
            CreatePrim(PrimitiveType.Capsule, "LegRMesh", legR.transform,
                new Vector3(0f, -0.22f, 0f), Vector3.zero, new Vector3(0.22f, 0.30f, 0.22f), mats.EnemySkinClubman, false);

            // Loincloth (#4C3322) + rope belt
            CreatePrim(PrimitiveType.Cylinder, "Loincloth", visualRoot.transform,
                new Vector3(0f, 0.62f, 0f), Vector3.zero, new Vector3(0.68f, 0.22f, 0.56f), mats.UgaFurDark, false);
            CreatePrim(PrimitiveType.Cylinder, "Belt", visualRoot.transform,
                new Vector3(0f, 0.78f, 0f), Vector3.zero, new Vector3(0.66f, 0.06f, 0.54f), mats.RopeGold, false);

            // Broad torso + orange tribal chest sash (#E05C2E)
            CreatePrim(PrimitiveType.Capsule, "Torso", visualRoot.transform,
                new Vector3(0f, 1.06f, 0f), Vector3.zero, new Vector3(0.68f, 0.42f, 0.50f), mats.EnemySkinClubman, false);
            CreatePrim(PrimitiveType.Cube, "TribalSash", visualRoot.transform,
                new Vector3(0f, 1.08f, 0.20f), new Vector3(0f, 0f, 34f), new Vector3(0.76f, 0.16f, 0.16f), mats.BannerOrange, false);

            // Arms with unscaled shoulder pivots + heavy primitive wooden/stone club
            GameObject armL = new GameObject("ArmL");
            armL.transform.SetParent(visualRoot.transform, false);
            armL.transform.localPosition = new Vector3(-0.38f, 1.24f, 0.02f);
            CreatePrim(PrimitiveType.Capsule, "ArmLMesh", armL.transform,
                new Vector3(-0.04f, -0.22f, 0.02f), new Vector3(12f, 0f, 20f), new Vector3(0.20f, 0.28f, 0.20f), mats.EnemySkinClubman, false);

            GameObject armR = new GameObject("ArmR");
            armR.transform.SetParent(visualRoot.transform, false);
            armR.transform.localPosition = new Vector3(0.38f, 1.24f, 0.02f);
            CreatePrim(PrimitiveType.Capsule, "ArmRMesh", armR.transform,
                new Vector3(0.04f, -0.20f, 0.08f), new Vector3(-28f, 0f, -18f), new Vector3(0.20f, 0.28f, 0.20f), mats.EnemySkinClubman, false);
            CreatePrim(PrimitiveType.Cylinder, "ClubHandle", armR.transform,
                new Vector3(0.10f, -0.34f, 0.34f), new Vector3(68f, 0f, 0f), new Vector3(0.095f, 0.34f, 0.095f), mats.WoodLogs, false);
            CreatePrim(PrimitiveType.Sphere, "ClubStoneHead", armR.transform,
                new Vector3(0.10f, -0.22f, 0.64f), Vector3.zero, new Vector3(0.25f, 0.24f, 0.28f), mats.RockWarm, false);
            CreatePrim(PrimitiveType.Cylinder, "ClubLash", armR.transform,
                new Vector3(0.10f, -0.26f, 0.54f), new Vector3(68f, 0f, 0f), new Vector3(0.125f, 0.055f, 0.125f), mats.RopeGold, false);

            // Head + hair + tribal orange headband
            CreatePrim(PrimitiveType.Sphere, "Head", visualRoot.transform,
                new Vector3(0f, 1.56f, 0.02f), Vector3.zero, new Vector3(0.48f, 0.50f, 0.48f), mats.EnemySkinClubman, false);
            CreatePrim(PrimitiveType.Sphere, "Hair", visualRoot.transform,
                new Vector3(0f, 1.66f, -0.06f), Vector3.zero, new Vector3(0.52f, 0.36f, 0.48f), mats.UgaHair, false);
            CreatePrim(PrimitiveType.Cylinder, "TribalBand", visualRoot.transform,
                new Vector3(0f, 1.66f, 0.03f), Vector3.zero, new Vector3(0.51f, 0.06f, 0.51f), mats.BannerOrange, false);

            WorldHealthBar hb = CreateWorldHealthBar(root.transform, new Vector3(0f, 2.38f, 0f), 1.28f, 0.18f, Hex("#FF7043"), true, mats);
            PrimitiveEnemyController ctrl = root.AddComponent<PrimitiveEnemyController>();
            SerializedObject ctrlSo = new SerializedObject(ctrl);
            ctrlSo.FindProperty("Kind").enumValueIndex = (int)PrimitiveEnemyKind.Clubman;
            ctrlSo.FindProperty("_healthBar").objectReferenceValue = hb;
            ctrlSo.ApplyModifiedPropertiesWithoutUndo();

            return SaveAndDestroyPrefab(root, PrefabsDir + "/Enemy_Clubman.prefab");
        }

        private static GameObject BuildEnemySlingerPrefab(MaterialBank mats)
        {
            GameObject root = new GameObject("Enemy_Slinger");
            root.layer = LayerEnemy;

            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.85f, 0f);
            col.radius = 0.40f;
            col.height = 1.7f;

            CreatePrim(PrimitiveType.Cylinder, "GroundContactShadow", root.transform,
                new Vector3(0f, 0.025f, 0f), Vector3.zero, new Vector3(0.88f, 0.01f, 0.88f), mats.GroundShadow, false);

            GameObject visualRoot = new GameObject("VisualRoot");
            visualRoot.transform.SetParent(root.transform, false);

            // Slender legs (#C48B5E) with unscaled hip pivots for clean swing animation
            GameObject legL = new GameObject("LegL");
            legL.transform.SetParent(visualRoot.transform, false);
            legL.transform.localPosition = new Vector3(-0.12f, 0.56f, 0f);
            CreatePrim(PrimitiveType.Capsule, "LegLMesh", legL.transform,
                new Vector3(0f, -0.22f, 0f), Vector3.zero, new Vector3(0.16f, 0.30f, 0.16f), mats.EnemySkinSlinger, false);

            GameObject legR = new GameObject("LegR");
            legR.transform.SetParent(visualRoot.transform, false);
            legR.transform.localPosition = new Vector3(0.12f, 0.56f, 0f);
            CreatePrim(PrimitiveType.Capsule, "LegRMesh", legR.transform,
                new Vector3(0f, -0.22f, 0f), Vector3.zero, new Vector3(0.16f, 0.30f, 0.16f), mats.EnemySkinSlinger, false);

            // Loincloth + stone pouch at hip
            CreatePrim(PrimitiveType.Cylinder, "Loincloth", visualRoot.transform,
                new Vector3(0f, 0.62f, 0f), Vector3.zero, new Vector3(0.50f, 0.20f, 0.42f), mats.UgaFurDark, false);
            CreatePrim(PrimitiveType.Sphere, "StonePouch", visualRoot.transform,
                new Vector3(-0.28f, 0.66f, 0.04f), Vector3.zero, new Vector3(0.22f, 0.20f, 0.18f), mats.UgaPelt, false);

            // Leaner torso + vivid orange tribal band (#E05C2E)
            CreatePrim(PrimitiveType.Capsule, "Torso", visualRoot.transform,
                new Vector3(0f, 1.02f, 0f), Vector3.zero, new Vector3(0.46f, 0.40f, 0.36f), mats.EnemySkinSlinger, false);
            CreatePrim(PrimitiveType.Cube, "TribalSash", visualRoot.transform,
                new Vector3(0f, 1.05f, 0.14f), new Vector3(0f, 0f, -32f), new Vector3(0.58f, 0.14f, 0.14f), mats.BannerOrange, false);

            // Arms with unscaled shoulder pivots + wooden slingshot
            GameObject armL = new GameObject("ArmL");
            armL.transform.SetParent(visualRoot.transform, false);
            armL.transform.localPosition = new Vector3(-0.26f, 1.20f, 0.02f);
            CreatePrim(PrimitiveType.Capsule, "ArmLMesh", armL.transform,
                new Vector3(-0.04f, -0.20f, 0.04f), new Vector3(14f, 0f, 18f), new Vector3(0.14f, 0.26f, 0.14f), mats.EnemySkinSlinger, false);

            GameObject armR = new GameObject("ArmR");
            armR.transform.SetParent(visualRoot.transform, false);
            armR.transform.localPosition = new Vector3(0.26f, 1.20f, 0.02f);
            CreatePrim(PrimitiveType.Capsule, "ArmRMesh", armR.transform,
                new Vector3(0.04f, -0.16f, 0.12f), new Vector3(-42f, 0f, -12f), new Vector3(0.14f, 0.26f, 0.14f), mats.EnemySkinSlinger, false);
            CreatePrim(PrimitiveType.Cylinder, "SlingShaft", armR.transform,
                new Vector3(0.06f, -0.20f, 0.36f), new Vector3(58f, 0f, 0f), new Vector3(0.06f, 0.19f, 0.06f), mats.WoodLogs, false);
            CreatePrim(PrimitiveType.Cube, "SlingFork", armR.transform,
                new Vector3(0.06f, -0.10f, 0.48f), new Vector3(58f, 0f, 0f), new Vector3(0.22f, 0.06f, 0.06f), mats.WoodLogs, false);
            CreatePrim(PrimitiveType.Sphere, "LoadedStone", armR.transform,
                new Vector3(0.06f, -0.09f, 0.51f), Vector3.zero, new Vector3(0.11f, 0.11f, 0.11f), mats.RockWarm, false);

            // Head + hair + bright orange headband
            CreatePrim(PrimitiveType.Sphere, "Head", visualRoot.transform,
                new Vector3(0f, 1.50f, 0.02f), Vector3.zero, new Vector3(0.42f, 0.44f, 0.42f), mats.EnemySkinSlinger, false);
            CreatePrim(PrimitiveType.Sphere, "Hair", visualRoot.transform,
                new Vector3(0f, 1.60f, -0.06f), Vector3.zero, new Vector3(0.46f, 0.30f, 0.42f), mats.UgaHair, false);
            CreatePrim(PrimitiveType.Cylinder, "TribalBand", visualRoot.transform,
                new Vector3(0f, 1.58f, 0.03f), Vector3.zero, new Vector3(0.45f, 0.07f, 0.45f), mats.BannerOrange, false);

            WorldHealthBar hb = CreateWorldHealthBar(root.transform, new Vector3(0f, 2.22f, 0f), 1.15f, 0.17f, Hex("#FF7043"), true, mats);
            PrimitiveEnemyController ctrl = root.AddComponent<PrimitiveEnemyController>();
            SerializedObject ctrlSo = new SerializedObject(ctrl);
            ctrlSo.FindProperty("Kind").enumValueIndex = (int)PrimitiveEnemyKind.Slinger;
            ctrlSo.FindProperty("_healthBar").objectReferenceValue = hb;
            ctrlSo.ApplyModifiedPropertiesWithoutUndo();

            return SaveAndDestroyPrefab(root, PrefabsDir + "/Enemy_Slinger.prefab");
        }

        private static GameObject BuildPsychicPulseProjectilePrefab(MaterialBank mats)
        {
            GameObject root = new GameObject("Projectile_PsychicPulse");
            root.layer = LayerProjectile;
            root.AddComponent<CombatProjectile>();

            // Enhanced visibility for moving & still combat frames (Onda A5)
            CreatePrim(PrimitiveType.Sphere, "Core", root.transform,
                Vector3.zero, Vector3.zero, new Vector3(0.44f, 0.44f, 1.05f), mats.PsychicPulseCore, false);
            CreatePrim(PrimitiveType.Sphere, "Halo", root.transform,
                Vector3.zero, Vector3.zero, new Vector3(0.96f, 0.96f, 1.60f), mats.PsychicPulseHalo, false);
            CreatePrim(PrimitiveType.Capsule, "Tail", root.transform,
                new Vector3(0f, 0f, -0.76f), new Vector3(90f, 0f, 0f), new Vector3(0.34f, 0.72f, 0.34f), mats.PsychicPulseHalo, false);

            return SaveAndDestroyPrefab(root, PrefabsDir + "/Projectile_PsychicPulse.prefab");
        }

        private static GameObject BuildSlingStoneProjectilePrefab(EnvironmentMeshBank envMeshes, MaterialBank mats)
        {
            GameObject root = new GameObject("Projectile_SlingStone");
            root.layer = LayerProjectile;
            root.AddComponent<CombatProjectile>();

            GameObject stone = CreateMeshGo("StoneMesh", root.transform, envMeshes.RockB, mats.RockWarm,
                Vector3.zero, new Vector3(12f, 28f, 18f), new Vector3(0.34f, 0.30f, 0.34f));
            stone.layer = LayerProjectile;

            return SaveAndDestroyPrefab(root, PrefabsDir + "/Projectile_SlingStone.prefab");
        }

        private static WorldHealthBar CreateWorldHealthBar(
            Transform parent,
            Vector3 localPos,
            float width,
            float height,
            Color fillColor,
            bool hideWhenFull,
            MaterialBank mats)
        {
            GameObject root = new GameObject("WorldHealthBar");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;

            float borderPad = Mathf.Max(0.05f, height * 0.16f);
            float innerW = Mathf.Max(0.1f, width - borderPad * 2f);
            float innerH = Mathf.Max(0.06f, height - borderPad * 2f);

            // Quad faces -Z in Unity: +Z sits behind, -Z sits in front toward the camera
            GameObject border = CreatePrim(PrimitiveType.Quad, "Border", root.transform,
                new Vector3(0f, 0f, 0.01f), Vector3.zero, new Vector3(width, height, 1f), mats.BadgeBorder, false);
            GameObject bg = CreatePrim(PrimitiveType.Quad, "Bg", root.transform,
                new Vector3(0f, 0f, 0f), Vector3.zero, new Vector3(innerW, innerH, 1f), mats.BadgeBg, false);

            GameObject fillPivot = new GameObject("FillPivot");
            fillPivot.transform.SetParent(root.transform, false);
            fillPivot.transform.localPosition = new Vector3(-innerW * 0.5f, 0f, -0.012f);

            Material fillMat = fillColor.b > fillColor.r ? mats.HealthBarFillHero : mats.HealthBarFillEnemy;
            GameObject fill = CreatePrim(PrimitiveType.Quad, "Fill", fillPivot.transform,
                new Vector3(innerW * 0.5f, 0f, 0f), Vector3.zero, new Vector3(innerW, innerH, 1f), fillMat, false);

            Renderer borderR = border.GetComponent<Renderer>();
            Renderer bgR = bg.GetComponent<Renderer>();
            Renderer fillR = fill.GetComponent<Renderer>();
            borderR.shadowCastingMode = ShadowCastingMode.Off;
            bgR.shadowCastingMode = ShadowCastingMode.Off;
            fillR.shadowCastingMode = ShadowCastingMode.Off;

            WorldHealthBar hb = root.AddComponent<WorldHealthBar>();
            SerializedObject so = new SerializedObject(hb);
            so.FindProperty("_fillPivot").objectReferenceValue = fillPivot.transform;
            so.FindProperty("_fillRenderer").objectReferenceValue = fillR;
            SerializedProperty arr = so.FindProperty("_allRenderers");
            arr.arraySize = 3;
            arr.GetArrayElementAtIndex(0).objectReferenceValue = borderR;
            arr.GetArrayElementAtIndex(1).objectReferenceValue = bgR;
            arr.GetArrayElementAtIndex(2).objectReferenceValue = fillR;
            so.FindProperty("_fillColor").colorValue = fillColor;
            so.FindProperty("_hideWhenFull").boolValue = hideWhenFull;
            so.FindProperty("_hideWhenEmpty").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();

            return hb;
        }

        private static void SpawnEventMarkerPair(
            Transform parent,
            string groupName,
            float zPos,
            EnvironmentMeshBank envMeshes,
            MaterialBank mats)
        {
            GameObject group = new GameObject(groupName);
            group.transform.SetParent(parent, false);
            group.transform.position = new Vector3(0f, 0f, zPos);

            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "W" : "E";
                float x = s * 5.4f;
                CreateMeshGo("MarkerStone_" + side, group.transform, envMeshes.RockB, mats.RockWarm,
                    new Vector3(x, -0.02f, 0f), new Vector3(0f, s > 0 ? 35f : 145f, 0f), new Vector3(0.62f, 0.42f, 0.56f));
                CreateMeshGo("MarkerTotem_" + side, group.transform, envMeshes.PalisadePost, mats.WoodLogs,
                    new Vector3(x + s * 0.42f, -0.02f, -0.25f), new Vector3(0f, s > 0 ? 18f : -22f, s * -6f), new Vector3(0.46f, 0.78f, 0.46f));
                CreatePrim(PrimitiveType.Cylinder, "MarkerBand_" + side, group.transform,
                    new Vector3(x + s * 0.42f, 0.54f, -0.25f), new Vector3(0f, 0f, s * -6f), new Vector3(0.28f, 0.05f, 0.28f), mats.RopeGold, false);
            }
        }

        private static GameObject SaveAndDestroyPrefab(GameObject root, string prefabPath)
        {
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        // ===================================================================
        // 8. Scenes
        // ===================================================================
        private static void BuildBootScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateBaseCamera("Main Camera", new Vector3(0f, 0f, -10f), Vector3.zero, Hex(BiblePalette.BgNightHex), 40f);
            new GameObject("GameApp").AddComponent<GameApp>();
            EditorSceneManager.SaveScene(scene, ScenesDir + "/Boot.unity");
        }

        private static void BuildMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateBaseCamera("Main Camera", new Vector3(0f, 0f, -10f), Vector3.zero, Hex(BiblePalette.BgNightHex), 40f);
            CreateEventSystem();
            new GameObject("MainMenuController").AddComponent<MainMenuController>();
            EditorSceneManager.SaveScene(scene, ScenesDir + "/MainMenu.unity");
        }

        private static void BuildCoalitionBaseScene(
            PrefabBank prefabs,
            Mesh[] gemMeshes,
            EnvironmentMeshBank envMeshes,
            MaterialBank mats,
            VolumeProfile profile,
            TMP_FontAsset displayFont)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Lighting — bright sunny daylight with rich diagonal shadows matching 03b-mapa-base-coalizao
            SetupLighting(
                sunEuler: new Vector3(38f, -36f, 0f),
                sunColor: Hex("#FFF4DC"),
                sunIntensity: 1.62f,
                skyAmbient: Hex("#8EC0F0"),
                equatorAmbient: Hex("#7AA874"),
                groundAmbient: Hex("#3D4E3B"),
                fogColor: Hex("#9FD0EC"),
                fogStart: 68f,
                fogEnd: 185f);
            CreateGlobalVolume(profile);

            // 1. Organic island + metallic silver-slate Coalition hub (48x36 m exact BoxCollider, X=-24..+24, Z=-36..0)
            GameObject world = new GameObject("World");
            GameObject deck = CreatePrim(PrimitiveType.Cube, "BaseDeckFloor", world.transform,
                new Vector3(0f, -0.5f, -18f), Vector3.zero, new Vector3(48f, 1.0f, 36f), mats.BaseIslandGround, true);
            deck.layer = LayerGround;

            // Invisible boundary walls (open doorway X=-7..+7 at Z=0 for Portão Zero!)
            GameObject walls = new GameObject("InvisibleWalls");
            CreateInvisibleWall(walls.transform, "Wall_South", new Vector3(0f, 3f, -36.2f), new Vector3(50f, 6f, 0.8f));
            CreateInvisibleWall(walls.transform, "Wall_West", new Vector3(-24.2f, 3f, -18f), new Vector3(0.8f, 6f, 38f));
            CreateInvisibleWall(walls.transform, "Wall_East", new Vector3(24.2f, 3f, -18f), new Vector3(0.8f, 6f, 38f));
            CreateInvisibleWall(walls.transform, "Wall_NW", new Vector3(-15.7f, 3f, 0.2f), new Vector3(17.4f, 6f, 0.8f));
            CreateInvisibleWall(walls.transform, "Wall_NE", new Vector3(15.7f, 3f, 0.2f), new Vector3(17.4f, 6f, 0.8f));

            // Lush organic valley framing all 4 corners of the Coalition Base island with meandering S-river + seamless north dirt trail (03b reference)
            GameObject bg = new GameObject("BackdropValley");
            Mesh baseBankSouth = EnsureBaseRiverBankTerrainMesh("Mesh_BaseBankSouth", false);
            Mesh baseBankNorth = EnsureBaseRiverBankTerrainMesh("Mesh_BaseBankNorth", true);
            CreateMeshGo("ValleyGroundSouth", bg.transform, baseBankSouth, mats.BaseIslandGround,
                Vector3.zero, Vector3.zero, Vector3.one);
            CreateMeshGo("ValleyGroundNorth", bg.transform, baseBankNorth, mats.BaseIslandGround,
                Vector3.zero, Vector3.zero, Vector3.one);
            CreateMeshGo("BackdropRiverBed", bg.transform, envMeshes.OrganicBaseRiverBedRibbon, mats.RiverBedPebbles,
                new Vector3(0f, -1.16f, 0f), Vector3.zero, Vector3.one);
            GameObject bgRiver = CreateMeshGo("BackdropRiver", bg.transform, envMeshes.OrganicBaseRiverRibbon, mats.BaseRiver,
                new Vector3(0f, -1.16f, 0f), Vector3.zero, Vector3.one);
            WaterScroller bgScroll = bgRiver.AddComponent<WaterScroller>();
            bgScroll.TargetRenderer = bgRiver.GetComponent<Renderer>();
            bgScroll.ScrollSpeed = new Vector2(0f, -0.14f);

            System.Random rng = new System.Random(100);
            // Submerged colorful pebbles following the curved Base river channel
            for (int i = 0; i < 42; i++)
            {
                float px = -60f + i * 2.9f + (float)(rng.NextDouble() * 1.4 - 0.7);
                float rCz = ChronoMeshFactory.SampleBaseRiverCenterZ(px);
                float rHw = ChronoMeshFactory.SampleBaseRiverHalfWidth(px);
                float pz = rCz + (float)(rng.NextDouble() * 2.0 - 1.0) * (rHw * 0.72f);
                float ps = 0.45f + (float)rng.NextDouble() * 0.65f;
                CreateMeshGo("BgRiverPebble_" + i, bg.transform, envMeshes.RockB,
                    (i % 2 == 0) ? mats.RockWarm : mats.RockMossy,
                    new Vector3(px, -1.80f + (float)rng.NextDouble() * 0.08f, pz),
                    new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    new Vector3(ps * 1.2f, 0.34f, ps));
            }

            // Scenic prehistoric 3D tunnel cave northwest of Gate Zero seated on smooth south-bank height
            SpawnCaveProp(bg.transform, "BaseBackdropCave_NW",
                new Vector3(-14.8f, SampleBaseSouthBankY(-14.8f, 5.8f) - 0.08f, 5.8f),
                new Vector3(0f, -24f, 0f), new Vector3(1.42f, 1.36f, 1.30f), envMeshes, mats, false, true);

            // Low mossy HillMounds wrapping South, West, East & North edges (leaving Gate Zero X=-8.5..+8.5 & river clear!)
            Vector3[] moundPositions =
            {
                // West border & SW/NW corners
                new Vector3(-27.0f, -0.45f, -33.5f),
                new Vector3(-26.5f, -0.50f, -21.0f),
                new Vector3(-27.2f, -0.45f, -9.5f),
                new Vector3(-25.8f, -0.40f, 3.5f),
                // East border & SE/NE corners
                new Vector3(27.0f, -0.45f, -33.5f),
                new Vector3(26.5f, -0.50f, -21.0f),
                new Vector3(27.2f, -0.45f, -9.5f),
                new Vector3(25.8f, -0.40f, 3.5f),
                // South corners (keeping center spawn sightline open)
                new Vector3(-16.5f, -0.60f, -38.5f),
                new Vector3(16.5f, -0.60f, -38.5f),
                // North framing hills outside Gate Zero opening & rolling relief along meandering river banks
                new Vector3(-22.2f, -0.55f, 7.6f),
                new Vector3(13.8f, -0.55f, 5.8f),
                new Vector3(22.5f, -0.50f, 36.5f),
                new Vector3(-22.5f, -0.50f, 36.5f),
                new Vector3(-12.0f, -0.70f, 34.0f),
                new Vector3(2.0f, -0.70f, 29.0f),
                new Vector3(16.0f, -0.70f, 34.0f),
                new Vector3(30.0f, -0.70f, 27.0f),
                new Vector3(-30.0f, -0.60f, 26.0f),
                new Vector3(34.0f, -0.60f, 4.5f)
            };
            for (int i = 0; i < moundPositions.Length; i++)
            {
                float ms = 0.92f + (float)rng.NextDouble() * 0.55f;
                CreateMeshGo("BaseHillMound_" + i, bg.transform, envMeshes.HillMound,
                    (i % 4 == 0) ? mats.RockMossy : mats.Era1Grass,
                    moundPositions[i],
                    new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    new Vector3(ms * 1.15f, ms * 0.90f, ms * 1.05f));
            }

            List<Vector2> rockSpots = new List<Vector2>();
            // Framing mossy boulder clusters along West/East/South/North edges (X=±21.5..±31, Z=-35..-39, Z=-1.5..+10)
            Vector3[] edgeRockCoords =
            {
                new Vector3(-22.8f, -0.15f, -33.2f), new Vector3(-23.2f, -0.12f, -15.2f), new Vector3(-22.6f, -0.12f, -2.2f),
                new Vector3(22.8f, -0.15f, -33.2f),  new Vector3(23.2f, -0.12f, -15.2f),  new Vector3(22.6f, -0.12f, -2.2f),
                new Vector3(-10.5f, -0.18f, -35.8f), new Vector3(10.5f, -0.18f, -35.8f),
                new Vector3(-12.2f, -0.15f, 3.8f),   new Vector3(12.2f, -0.15f, 3.8f)
            };
            for (int i = 0; i < edgeRockCoords.Length; i++)
            {
                SpawnRockCluster(bg.transform, edgeRockCoords[i], 0.95f + (float)rng.NextDouble() * 0.45f, envMeshes, mats, rng, true);
                rockSpots.Add(new Vector2(edgeRockCoords[i].x, edgeRockCoords[i].z));
            }
            for (int i = 0; i < 16; i++)
            {
                float rx = (i % 2 == 0 ? -1f : 1f) * (27.5f + (float)rng.NextDouble() * 14f);
                float rz = -34f + (float)rng.NextDouble() * 58f;
                float rCz = ChronoMeshFactory.SampleBaseRiverCenterZ(rx);
                float rHw = ChronoMeshFactory.SampleBaseRiverHalfWidth(rx);
                if (Mathf.Abs(rz - rCz) < rHw + 2.4f) continue;
                float rScale = 1.15f + (float)rng.NextDouble() * 0.70f;
                SpawnRockCluster(bg.transform, new Vector3(rx, -1.08f, rz), rScale, envMeshes, mats, rng, i % 2 == 0);
                rockSpots.Add(new Vector2(rx, rz));
            }

            // Organic river bank boulders, bushes & ferns following the exact curved river shoreline
            for (int i = 0; i < 20; i++)
            {
                float bx = -52f + i * 5.4f + (float)(rng.NextDouble() * 1.4 - 0.7);
                float rCz = ChronoMeshFactory.SampleBaseRiverCenterZ(bx);
                float rHw = ChronoMeshFactory.SampleBaseRiverHalfWidth(bx);

                // South bank
                float sbz = rCz - rHw - 0.75f;
                if (!(Mathf.Abs(bx) < 6.8f && sbz < 6.0f) && Vector2.Distance(new Vector2(bx, sbz), new Vector2(-14.8f, 5.8f)) > 5.5f)
                {
                    CreateMeshGo("BgBankRockS_" + i, bg.transform, (i % 2 == 0) ? envMeshes.RockB : envMeshes.RockA, mats.RockMossy,
                        new Vector3(bx, -1.16f, sbz), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                        new Vector3(0.95f + (float)rng.NextDouble() * 0.4f, 0.72f + (float)rng.NextDouble() * 0.35f, 0.90f));
                    CreateMeshGo("BgBankBushS_" + i, bg.transform, envMeshes.BushCluster,
                        (i % 2 == 0) ? mats.BushDeep : mats.BushBright,
                        new Vector3(bx + 1.15f, -1.08f, sbz - 1.15f),
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                        Vector3.one * (0.98f + (float)rng.NextDouble() * 0.45f));
                }

                // North bank
                float nbz = rCz + rHw + 0.85f;
                CreateMeshGo("BgBankRockN_" + i, bg.transform, (i % 2 == 0) ? envMeshes.RockA : envMeshes.RockB, mats.RockMossy,
                    new Vector3(bx + 1.4f, -1.16f, nbz), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    new Vector3(1.0f + (float)rng.NextDouble() * 0.45f, 0.76f + (float)rng.NextDouble() * 0.38f, 0.95f));
                CreateMeshGo("BgBankFernN_" + i, bg.transform, (i % 3 == 0) ? envMeshes.FernCluster : envMeshes.BushCluster,
                    (i % 2 == 0) ? mats.FoliageSunBright : mats.BushDeep,
                    new Vector3(bx + 2.35f, -1.08f, nbz + 1.05f),
                    new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    Vector3.one * (1.05f + (float)rng.NextDouble() * 0.48f));
            }

            // Lush BushClusters & FernClusters hugging all 4 island borders (respecting Gate Zero X=-8.5..+8.5!)
            for (int i = 0; i < 34; i++)
            {
                bool side = (i % 2 == 0);
                float fx = (side ? -1f : 1f) * (21.6f + (float)rng.NextDouble() * 6.8f);
                float fz = -35.5f + (float)rng.NextDouble() * 44f;
                float rCz = ChronoMeshFactory.SampleBaseRiverCenterZ(fx);
                float rHw = ChronoMeshFactory.SampleBaseRiverHalfWidth(fx);
                if (Mathf.Abs(fz - rCz) < rHw + 1.6f) continue;
                float fy = Mathf.Abs(fx) < 24.0f && fz <= 0f ? -0.02f : -1.06f;
                CreateMeshGo("BaseEdgeBush_" + i, bg.transform, envMeshes.BushCluster,
                    (i % 2 == 0) ? mats.BushDeep : mats.BushBright,
                    new Vector3(fx, fy, fz), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    Vector3.one * (0.95f + (float)rng.NextDouble() * 0.65f));
                CreateMeshGo("BaseEdgeFern_" + i, bg.transform, (i % 3 == 0) ? envMeshes.GrassTuft : envMeshes.FernCluster,
                    (i % 2 == 0) ? mats.FoliageSun : mats.FoliageMid,
                    new Vector3(fx + (side ? 1.1f : -1.1f), fy, fz + (float)(rng.NextDouble() * 1.6 - 0.8)),
                    new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    Vector3.one * (1.05f + (float)rng.NextDouble() * 0.55f));
            }
            // South border bushes/ferns (SW/SE corners and low edge tufts)
            for (int i = 0; i < 16; i++)
            {
                float sx = -23.0f + i * 3.05f;
                if (Mathf.Abs(sx) < 5.2f) continue; // Keep south spawn edge cleanly readable
                float sz = -35.6f - (float)rng.NextDouble() * 2.8f;
                float sy = sz >= -36.0f ? -0.02f : -1.05f;
                CreateMeshGo("BaseSouthBush_" + i, bg.transform, (i % 2 == 0) ? envMeshes.BushCluster : envMeshes.FernCluster,
                    (i % 3 == 0) ? mats.BushBright : mats.BushDeep,
                    new Vector3(sx, sy, sz), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    Vector3.one * (Mathf.Abs(sx) > 10f ? 1.25f : 0.78f));
            }

            // Ornamental collider-free rock/bush/fern/grass alcove clusters framing outer hub quadrants & station backs
            Vector3[] alcoveCoords =
            {
                new Vector3(-13.8f, -0.02f, -14.8f),
                new Vector3(13.8f, -0.02f, -14.8f),
                new Vector3(-8.4f, -0.02f, -28.6f),
                new Vector3(8.4f, -0.02f, -28.6f),
                new Vector3(-5.6f, -0.02f, -32.8f),
                new Vector3(5.6f, -0.02f, -32.8f),
                new Vector3(-18.8f, -0.02f, -25.2f),
                new Vector3(18.8f, -0.02f, -25.2f),
                new Vector3(-19.5f, -0.02f, -5.0f),
                new Vector3(19.5f, -0.02f, -5.0f)
            };
            for (int i = 0; i < alcoveCoords.Length; i++)
            {
                Vector3 ap = alcoveCoords[i];
                float aScale = i < 6 ? 0.88f : 0.96f;
                CreateMeshGo("BaseAlcoveRock_" + i, bg.transform, (i % 2 == 0) ? envMeshes.RockB : envMeshes.RockA,
                    (i % 3 == 0) ? mats.RockWarm : mats.RockMossy,
                    ap, new Vector3(0f, i * 67f + 15f, 0f), new Vector3(aScale * 1.05f, aScale * 0.70f, aScale * 0.95f));
                CreateMeshGo("BaseAlcoveBush_" + i, bg.transform, envMeshes.BushCluster,
                    (i % 2 == 0) ? mats.BushDeep : mats.BushBright,
                    ap + new Vector3((ap.x < 0f ? -0.85f : 0.85f), 0f, 0.55f),
                    new Vector3(0f, i * 91f, 0f), Vector3.one * (aScale * 0.92f));
                CreateMeshGo("BaseAlcoveFern_" + i, bg.transform, envMeshes.FernCluster,
                    (i % 2 == 0) ? mats.FoliageSunBright : mats.FoliageMid,
                    ap + new Vector3((ap.x < 0f ? 0.55f : -0.55f), 0f, -0.68f),
                    new Vector3(0f, i * 113f + 20f, 0f), Vector3.one * (aScale * 0.88f));
                CreateMeshGo("BaseAlcoveGrass_" + i, bg.transform, envMeshes.GrassTuft,
                    mats.FoliageSun,
                    ap + new Vector3(0.25f * (i % 2 == 0 ? 1f : -1f), 0f, 0.85f),
                    new Vector3(0f, i * 43f, 0f), Vector3.one * (aScale * 0.82f));
            }

            // Voluminous corner hero trees framing the Coalition Base (1.45x - 2.35x, 82 trees total!)
            int baseTreeCount = 0;
            Vector3[] heroCornerTrees =
            {
                new Vector3(-23.2f, -0.08f, -32.2f), new Vector3(-25.8f, -0.95f, -26.5f),
                new Vector3(-24.2f, -0.10f, -18.5f), new Vector3(-24.6f, -0.10f, -4.2f),
                new Vector3(-27.2f, -0.60f, 5.2f),   new Vector3(-21.5f, -0.55f, 4.2f),
                new Vector3(23.2f, -0.08f, -32.2f),  new Vector3(25.8f, -0.95f, -26.5f),
                new Vector3(24.2f, -0.10f, -18.5f),  new Vector3(24.6f, -0.10f, -4.2f),
                new Vector3(16.5f, -0.25f, 4.8f),    new Vector3(11.2f, -0.35f, 6.2f),
                new Vector3(-18.5f, -0.95f, -37.2f), new Vector3(18.5f, -0.95f, -37.2f)
            };
            for (int i = 0; i < heroCornerTrees.Length; i++)
            {
                float s = 1.45f + (float)rng.NextDouble() * 0.85f;
                SpawnStylizedTreeV3(bg.transform, heroCornerTrees[i], s, envMeshes, mats, rng, baseTreeCount);
                baseTreeCount++;
            }

            // Outer lush forest ring guaranteed to populate 82 trees across all 5 foliage tones
            int treeAttempts = 0;
            while (baseTreeCount < 82 && treeAttempts < 950)
            {
                treeAttempts++;
                float tx = (float)(rng.NextDouble() * 102.0 - 51.0);
                float tz = (float)(rng.NextDouble() * 88.0 - 42.0);
                if (tx > -25.8f && tx < 25.8f && tz > -38.5f && tz < 3.5f) continue;
                if (tz > -2f && tz < 11.5f && Mathf.Abs(tx) < 8.8f) continue; // Keep Gate Zero sightline open
                float rCz = ChronoMeshFactory.SampleBaseRiverCenterZ(tx);
                float rHw = ChronoMeshFactory.SampleBaseRiverHalfWidth(tx);
                if (Mathf.Abs(tz - rCz) < rHw + 2.4f) continue;
                if (Mathf.Abs(tx) < 10f && tz < -30f) continue; // Keep camera sightline clean
                if (Vector2.Distance(new Vector2(tx, tz), new Vector2(-14.8f, 5.8f)) < 8.0f) continue;
                if (IsTooCloseToAny(new Vector2(tx, tz), rockSpots, 3.6f)) continue;
                float ty = (tz > 0f && tz < rCz - rHw) ? (SampleBaseSouthBankY(tx, tz) - 0.05f) : -1.1f;
                float scale = 1.45f + (float)rng.NextDouble() * 0.90f;
                SpawnStylizedTreeV3(bg.transform, new Vector3(tx, ty, tz), scale, envMeshes, mats, rng, baseTreeCount);
                rockSpots.Add(new Vector2(tx, tz));
                baseTreeCount++;
            }

            // 2. Temporal Anchor at (0, 0, -14)
            GameObject anchor = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.TemporalAnchor);
            anchor.transform.position = new Vector3(MapCatalog.BaseAnchor.X, MapCatalog.BaseAnchor.Y, MapCatalog.BaseAnchor.Z);
            BaseStationTrigger anchorTrig = anchor.AddComponent<BaseStationTrigger>();
            anchorTrig.StationId = "ancora_temporal";
            anchorTrig.StationTitle = "Âncora Temporal";
            anchorTrig.StationSubtitle = "Coração da Coalizão. As 6 gemas oficiais giram em ordem 12h → 10h.";
            anchorTrig.ActionType = BaseStationActionType.TemporalAnchor;
            anchorTrig.InteractRadius = 5.0f;
            CreateFramedWorldLabel(anchor.transform, "ÂNCORA TEMPORAL", new Vector3(0f, 0.56f, -6.75f),
                Hex("#00D4FF"), Hex("#00D4FF"), 3.4f, displayFont, mats, 58f, false, true);

            // 3. Gate Zero at (0, 0, 0)
            GameObject gate = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.GateZero);
            gate.transform.position = new Vector3(MapCatalog.BaseGateZero.X, MapCatalog.BaseGateZero.Y, MapCatalog.BaseGateZero.Z);
            CreateFramedWorldLabel(gate.transform, "PORTÃO ZERO · ERA 1", new Vector3(0f, 5.82f, -0.18f),
                Hex("#2CE8C8"), Hex("#2CE8C8"), 3.8f, displayFont, mats, 999f, true, true);

            // 4. Four satellite Base Stations styled after 03b-mapa-base-coalizao (exact mapa-00 coords!)
            SpawnBaseStation(prefabs.BaseStation, "selecao_raca_skins", "Seleção de Raça / Skins",
                "Painel das 6 raças jogáveis (Grey inicial grátis).", BaseStationActionType.RaceSelect,
                new Vector3(-14f, 0f, -22f), mats.Gems[5], Hex(BiblePalette.NordicoHex), displayFont, mats,
                parent => BuildRaceSelectionStationProps(parent, mats));

            SpawnBaseStation(prefabs.BaseStation, "bancada_armas", "Bancada de Armas",
                "Equipamentos e evolução (Fase 2+). Luva de Pulso pronta.", BaseStationActionType.Armory,
                new Vector3(14f, 0f, -22f), mats.GoldTrim, Hex(BiblePalette.AnunakiHex), displayFont, mats,
                parent => BuildArmoryWorkbenchProps(parent, mats));

            SpawnBaseStation(prefabs.BaseStation, "ranking_arquivo", "Ranking / Arquivo",
                "Lore dos Três Atos e registros locais da sessão.", BaseStationActionType.Ranking,
                new Vector3(-15f, 0f, -8f), mats.Gems[2], Hex(BiblePalette.ArcturianoHex), displayFont, mats,
                parent => BuildRankingTerminalProps(parent, mats));

            SpawnBaseStation(prefabs.BaseStation, "boneco_treino", "Boneco de Treino",
                "Alvo holográfico de testes (combate entra na Fase 2).", BaseStationActionType.TrainingDummy,
                new Vector3(15f, 0f, -8f), mats.DangerOrange, Hex(BiblePalette.DangerOrangeHex), displayFont, mats,
                parent => BuildTrainingTargetProps(parent, mats));

            // 5. Player spawn at (0, 0, -28)
            GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.GreyTestCharacter);
            player.transform.position = new Vector3(MapCatalog.BaseSpawn.X, MapCatalog.BaseSpawn.Y, MapCatalog.BaseSpawn.Z);
            player.transform.rotation = Quaternion.identity;

            // 6. Isometric camera rig (sunny sky backdrop matching 03b)
            GameObject camGo = CreateBaseCamera("Main Camera", new Vector3(0f, 14f, -39f), new Vector3(0f, 0f, -28f), Hex("#88C2E8"), MapCatalog.CameraFovDeg);
            IsometricCameraRig rig = camGo.AddComponent<IsometricCameraRig>();
            rig.Target = player.transform;
            rig.UseMobaCloseFraming = true;
            rig.SetBounds(-18f, 18f, -32f, -4f, true);

            // 7. UI
            CreateEventSystem();
            new GameObject("CorridorHud").AddComponent<CorridorHudController>();

            EditorSceneManager.SaveScene(scene, ScenesDir + "/CoalitionBase.unity");
        }

        private static void BuildEra01PrimitivaScene(
            PrefabBank prefabs,
            EnvironmentMeshBank envMeshes,
            MaterialBank mats,
            VolumeProfile profile,
            TMP_FontAsset displayFont)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Crisp sunny valley daylight with rich diagonal shadows matching 01-diorama & 01b-mapa-mestre
            SetupLighting(
                sunEuler: new Vector3(36f, -38f, 0f),
                sunColor: Hex("#FFF3D4"),
                sunIntensity: 1.62f,
                skyAmbient: Hex("#9AD0F5"),
                equatorAmbient: Hex("#89AB6C"),
                groundAmbient: Hex("#4C5638"),
                fogColor: Hex("#A8D4E8"),
                fogStart: 68f,
                fogEnd: 195f);
            CreateGlobalVolume(profile);

            GameObject world = new GameObject("World");

            // Ambient golden valley pollen particles
            AddValleyPollen(world.transform, new Vector3(0f, 3.2f, 92f), new Vector3(56f, 6.5f, 180f), mats.ParticleAdditive);

            // 1. Unified organic Era1Ground terrain (keep BoxCollider exact on Era1_CentralRoad; render seamless sinuous bank meshes!)
            GameObject road = CreatePrim(PrimitiveType.Cube, "Era1_CentralRoad", world.transform,
                new Vector3(0.2f, -0.5f, 93f), Vector3.zero, new Vector3(14.0f, 1.0f, 186f), mats.Era1Ground, true);
            road.layer = LayerGround;
            MeshRenderer roadMr = road.GetComponent<MeshRenderer>();
            if (roadMr != null) roadMr.enabled = false;

            CreateMeshGo("Era1EastTerrain", world.transform, envMeshes.Era1EastTerrainMesh, mats.Era1Ground,
                Vector3.zero, Vector3.zero, Vector3.one);
            CreateMeshGo("Era1WestTerrain", world.transform, envMeshes.Era1WestTerrainMesh, mats.Era1Ground,
                Vector3.zero, Vector3.zero, Vector3.one);

            CreatePrim(PrimitiveType.Cube, "ValleyGroundEast", world.transform,
                new Vector3(48.6f, -0.52f, 110f), Vector3.zero, new Vector3(82.8f, 1.0f, 310f), mats.Era1Ground, false);
            // Era1WestTerrainMesh reaches X = -25.50 m -> flush join east edge at -25.50 m (-58.0 + 32.5 = -25.50)
            CreatePrim(PrimitiveType.Cube, "ValleyGroundWest", world.transform,
                new Vector3(-58.0f, -0.52f, 73.5f), Vector3.zero, new Vector3(65.0f, 1.0f, 237f), mats.Era1Ground, false);
            CreatePrim(PrimitiveType.Cube, "ValleyGroundSouth", world.transform,
                new Vector3(-5.3f, -0.52f, -34.5f), Vector3.zero, new Vector3(25.0f, 1.0f, 21.0f), mats.Era1Ground, false);
            CreatePrim(PrimitiveType.Cube, "ValleyBackdropUnderCurve", world.transform,
                new Vector3(-40f, -1.65f, 228f), Vector3.zero, new Vector3(105f, 0.8f, 78f), mats.Era1Ground, false);
            CreatePrim(PrimitiveType.Cube, "ValleyGroundNWFar", world.transform,
                new Vector3(-66f, -0.52f, 228f), Vector3.zero, new Vector3(52f, 1.0f, 76f), mats.Era1Ground, false);
            CreatePrim(PrimitiveType.Cube, "ValleyGroundArenaNorth", world.transform,
                new Vector3(0.5f, -0.54f, 224f), Vector3.zero, new Vector3(16.0f, 1.0f, 78f), mats.Era1Ground, false);

            // Zona B Base (Z=-24..0, X=-18..+18) — lush grass meadow under Era 1 Anchor dais (zero phantom Base lobes!)
            GameObject zoneB = CreatePrim(PrimitiveType.Cube, "ZoneB_BaseDeck", world.transform,
                new Vector3(0f, -0.49f, -12f), Vector3.zero, new Vector3(36f, 1.0f, 24f), mats.Era1Grass, true);
            zoneB.layer = LayerGround;
            CreatePrim(PrimitiveType.Cube, "ZoneB_BorderS", world.transform, new Vector3(0f, 0.1f, -24f), Vector3.zero, new Vector3(37f, 0.3f, 0.9f), mats.BrushedSilver, false);

            GameObject anchor = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.TemporalAnchor);
            anchor.transform.position = new Vector3(MapCatalog.Era1Anchor.X, MapCatalog.Era1Anchor.Y, MapCatalog.Era1Anchor.Z);
            CreateFramedWorldLabel(anchor.transform, "ÂNCORA · ZONA B", new Vector3(0f, 0.56f, -6.75f),
                Hex("#00D4FF"), Hex("#00D4FF"), 3.4f, displayFont, mats, 58f, false, true);

            // Decorative sleek Gate Zero marker at Z=0 (visual only, no exit trigger!)
            BuildDecorativeGateArch(world.transform, new Vector3(0f, 0f, 0f), envMeshes, mats);

            // Chokepoint Z3 (Z=115..160): wooden tribal palisades + mossy rocks at X=±6.1 (clean 10 m corridor X=-5..+5!)
            SpawnPalisadeRun(world.transform, "ChokePalisade_W", -6.1f, 115f, 160f, 0.95f, envMeshes, mats, 101);
            SpawnPalisadeRun(world.transform, "ChokePalisade_E_A", 6.1f, 115f, 131.2f, 0.95f, envMeshes, mats, 202);
            SpawnPalisadeRun(world.transform, "ChokePalisade_E_B", 6.1f, 138.8f, 160f, 0.95f, envMeshes, mats, 303);

            // 2. Sinuous Organic River Ribbon (Z=-2..196) & matching pebbled bed ribbon (synced with ChronoEra1Ground.shader!)
            CreateMeshGo("RiverBed", world.transform, envMeshes.OrganicRiverBedRibbon, mats.RiverBedPebbles,
                Vector3.zero, Vector3.zero, Vector3.one);
            GameObject river = CreateMeshGo("Era1_River", world.transform, envMeshes.OrganicRiverRibbon, mats.Era1River,
                new Vector3(0f, -0.31f, 0f), Vector3.zero, Vector3.one);
            WaterScroller waterScroller = river.AddComponent<WaterScroller>();
            waterScroller.TargetRenderer = river.GetComponent<Renderer>();
            waterScroller.ScrollSpeed = new Vector2(0f, -0.18f);

            System.Random rng = new System.Random(2026);
            // Abundant colorful submerged river pebbles following the real sinuous river channel
            for (int i = 0; i < 72; i++)
            {
                float pz = 3f + i * 2.66f + (float)(rng.NextDouble() * 1.4 - 0.7);
                float rCx = ChronoMeshFactory.SampleEra1RiverCenterX(pz);
                float rHw = ChronoMeshFactory.SampleEra1RiverHalfWidth(pz);
                float px = rCx + (float)(rng.NextDouble() * 2.0 - 1.0) * (rHw * 0.76f);
                float ps = 0.42f + (float)rng.NextDouble() * 0.68f;
                CreateMeshGo("RiverPebble_" + i, world.transform, envMeshes.RockB,
                    (i % 3 == 0) ? mats.RockMossy : mats.RockWarm,
                    new Vector3(px, -0.74f + (float)rng.NextDouble() * 0.10f, pz),
                    new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    new Vector3(ps * 1.15f, 0.30f + (float)rng.NextDouble() * 0.18f, ps));
            }

            // Mossy rocky peninsulas & emergent boulders jutting organically into wide curves (avoiding bridge Z=14..24 & Wall_River)
            float[] peninsulaZs = { 44f, 88f, 140f, 174f };
            for (int p = 0; p < peninsulaZs.Length; p++)
            {
                float pz = peninsulaZs[p];
                float rCx = ChronoMeshFactory.SampleEra1RiverCenterX(pz);
                float rHw = ChronoMeshFactory.SampleEra1RiverHalfWidth(pz);
                bool westEdge = (p % 2 == 0);
                float px = westEdge ? (rCx - rHw * 0.62f) : (rCx + rHw * 0.56f);
                if (!westEdge && px > -8.6f) px = -12.6f; // stay clearly inside river channel west of Wall_River
                CreateMeshGo("RiverPeninsulaA_" + p, world.transform, envMeshes.RockA, mats.RockMossy,
                    new Vector3(px, -0.34f, pz), new Vector3(0f, p * 73f, 0f), new Vector3(1.55f, 0.92f, 1.35f));
                CreateMeshGo("RiverPeninsulaB_" + p, world.transform, envMeshes.RockB, mats.RockWarm,
                    new Vector3(px + (westEdge ? 1.15f : -1.05f), -0.44f, pz + 1.1f),
                    new Vector3(0f, p * 124f + 22f, 0f), new Vector3(1.15f, 0.68f, 1.05f));
            }

            // Organic mossy boulders, bushes, ferns & grass tufts hugging EVERY curve of both banks
            List<Vector2> rockSpots = new List<Vector2>();
            int foliageCount = 0;
            for (float z = 4f; z < 194f; z += 5.2f)
            {
                float rCx = ChronoMeshFactory.SampleEra1RiverCenterX(z);
                float rHw = ChronoMeshFactory.SampleEra1RiverHalfWidth(z);

                // East bank hugging real curve, respecting bridge (Z=14.5..21.5) and R1 pocket (Z=56.5..67.5)
                if (!(z > 14.5f && z < 21.5f) && !(z > 56.5f && z < 67.5f))
                {
                    float ex = rCx + rHw + 0.15f + (float)(rng.NextDouble() * 0.40 - 0.15);
                    CreateMeshGo("EastBankRock_" + (int)z, world.transform, (rng.NextDouble() > 0.45) ? envMeshes.RockB : envMeshes.RockA, mats.RockMossy,
                        new Vector3(ex, -0.35f, z), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                        new Vector3(0.75f + (float)rng.NextDouble() * 0.38f, 0.52f + (float)rng.NextDouble() * 0.28f, 0.75f));
                    if (rng.NextDouble() > 0.20)
                    {
                        bool isBush = rng.NextDouble() > 0.46;
                        CreateMeshGo((isBush ? "EastBankBush_" : "EastBankFern_") + foliageCount, world.transform,
                            isBush ? envMeshes.BushCluster : ((rng.NextDouble() > 0.35) ? envMeshes.FernCluster : envMeshes.GrassTuft),
                            isBush ? ((rng.NextDouble() > 0.45) ? mats.BushBright : mats.BushDeep) : ((rng.NextDouble() > 0.45) ? mats.FoliageSunBright : mats.FoliageMid),
                            new Vector3(ex + 0.72f, -0.02f, z + (float)(rng.NextDouble() * 1.4 - 0.7)),
                            new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                            Vector3.one * (isBush ? (0.68f + (float)rng.NextDouble() * 0.36f) : (0.90f + (float)rng.NextDouble() * 0.48f)));
                        foliageCount++;
                    }
                }
                // West bank hugging real curve, respecting bridge
                if (!(z > 14.5f && z < 21.5f))
                {
                    float wx = rCx - rHw - 0.25f + (float)(rng.NextDouble() * 0.45 - 0.25);
                    CreateMeshGo("WestBankRock_" + (int)z, world.transform, (rng.NextDouble() > 0.4) ? envMeshes.RockB : envMeshes.RockA, mats.RockMossy,
                        new Vector3(wx, -0.42f, z + 1.8f), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                        new Vector3(0.95f + (float)rng.NextDouble() * 0.45f, 0.70f + (float)rng.NextDouble() * 0.35f, 0.92f));
                    if (rng.NextDouble() > 0.16)
                    {
                        bool isBush = rng.NextDouble() > 0.40;
                        CreateMeshGo((isBush ? "WestBankBush_" : "WestBankFern_") + foliageCount, world.transform,
                            isBush ? envMeshes.BushCluster : envMeshes.FernCluster,
                            isBush ? ((rng.NextDouble() > 0.45) ? mats.BushDeep : mats.BushBright) : ((rng.NextDouble() > 0.45) ? mats.FoliageMid : mats.FoliageSunBright),
                            new Vector3(wx - 1.05f, -0.02f, z + 1.2f),
                            new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                            Vector3.one * (isBush ? (0.92f + (float)rng.NextDouble() * 0.55f) : (0.98f + (float)rng.NextDouble() * 0.48f)));
                        foliageCount++;
                    }
                }
            }

            // 3 smooth curved river extension segments fading organically into forest horizon (Z=192 -> 246)
            float endRibbonCx = ChronoMeshFactory.SampleEra1RiverCenterX(194f);
            Vector2[] riverCurve =
            {
                new Vector2(endRibbonCx, 194f),
                new Vector2(endRibbonCx - 3.6f, 211f),
                new Vector2(endRibbonCx - 9.4f, 228f),
                new Vector2(endRibbonCx - 16.5f, 246f)
            };
            for (int seg = 0; seg < riverCurve.Length - 1; seg++)
            {
                Vector2 pA = riverCurve[seg];
                Vector2 pB = riverCurve[seg + 1];
                Vector2 mid = (pA + pB) * 0.5f;
                Vector2 dir = pB - pA;
                float segLen = dir.magnitude + 4.2f;
                float yaw = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
                Vector2 rightNormal = new Vector2(dir.y, -dir.x).normalized;

                CreatePrim(PrimitiveType.Cube, "RiverBedExt_" + seg, world.transform,
                    new Vector3(mid.x, -1.10f, mid.y), new Vector3(0f, yaw, 0f), new Vector3(11.4f, 0.50f, segLen), mats.RiverBedPebbles, false);
                GameObject extWater = CreatePrim(PrimitiveType.Cube, "Era1_RiverExt_" + seg, world.transform,
                    new Vector3(mid.x, -0.31f, mid.y), new Vector3(0f, yaw, 0f), new Vector3(10.6f, 0.14f, segLen), mats.Era1River, false);
                WaterScroller extScroller = extWater.AddComponent<WaterScroller>();
                extScroller.TargetRenderer = extWater.GetComponent<Renderer>();
                extScroller.ScrollSpeed = new Vector2(0f, -0.18f);

                for (int p = 0; p < 4; p++)
                {
                    float pt = (p + 0.5f) / 4f;
                    Vector2 pc = Vector2.Lerp(pA, pB, pt) + rightNormal * ((float)(rng.NextDouble() * 7.2 - 3.6));
                    CreateMeshGo("CurvePebble_" + seg + "_" + p, world.transform, envMeshes.RockB, mats.RockWarm,
                        new Vector3(pc.x, -0.78f, pc.y), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                        new Vector3(0.62f, 0.30f, 0.56f));
                }

                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = 0; k < 2; k++)
                    {
                        float t = 0.25f + k * 0.5f;
                        Vector2 bankPos2 = Vector2.Lerp(pA, pB, t) + rightNormal * (side * (6.2f + (float)rng.NextDouble() * 1.1f));
                        SpawnRockCluster(world.transform, new Vector3(bankPos2.x, -0.95f, bankPos2.y), 1.0f + (float)rng.NextDouble() * 0.55f, envMeshes, mats, rng, (seg + k) % 2 == 0);
                        rockSpots.Add(bankPos2);
                    }
                }
            }

            // Scenic wooden lashed-log bridge at Z=18 + 4 flat stepping stones just north following exact sinuous center
            BuildScenicBridge(world.transform, MapCatalog.ScenicBridgeZ, envMeshes, mats);
            float stepCx = ChronoMeshFactory.SampleEra1RiverCenterX(23f);
            float stepHw = ChronoMeshFactory.SampleEra1RiverHalfWidth(23f);
            for (int i = 0; i < 4; i++)
            {
                float sx = Mathf.Lerp(stepCx - stepHw * 0.70f, stepCx + stepHw * 0.70f, i / 3f);
                float sz = 22.4f + (i % 2) * 0.9f;
                float sScale = 0.80f + (i % 2) * 0.12f;
                CreateMeshGo("SteppingStone_" + i, world.transform, envMeshes.RockB, mats.RockMossy,
                    new Vector3(sx, -0.44f, sz),
                    new Vector3(0f, i * 52f, 0f),
                    new Vector3(sScale * 1.05f, 0.44f, sScale * 0.90f));
            }

            // Organic mossy stone alcove for R1(-8, 0, 62) reaching smoothly to real east bank (Z=62: cx=-15.95, hw=4.67, E=-11.28)
            GameObject r1Pad = CreatePrim(PrimitiveType.Cube, "R1_PocketDeck", world.transform,
                new Vector3(-9.0f, -0.5f, 62f), Vector3.zero, new Vector3(4.8f, 1.0f, 8.0f), mats.RockMossy, true);
            r1Pad.layer = LayerGround;
            MeshRenderer r1Mr = r1Pad.GetComponent<MeshRenderer>();
            if (r1Mr != null) r1Mr.enabled = false;
            CreatePrim(PrimitiveType.Cylinder, "R1_StoneSlab", world.transform,
                new Vector3(-8.6f, 0.01f, 62f), Vector3.zero, new Vector3(4.4f, 0.045f, 7.6f), mats.ArenaStone, false);
            for (int r = 0; r < 6; r++)
            {
                float ang = Mathf.Lerp(-80f, 80f, r / 5f) * Mathf.Deg2Rad;
                CreateMeshGo("R1_BankStone_" + r, world.transform, (r % 2 == 0) ? envMeshes.RockB : envMeshes.RockA, mats.RockMossy,
                    new Vector3(-8.8f - Mathf.Cos(ang) * 2.4f, -0.18f, 62f + Mathf.Sin(ang) * 3.8f),
                    new Vector3(0f, r * 58f, 0f),
                    new Vector3(0.95f, 0.46f + (r % 2) * 0.14f, 0.85f));
            }
            CreateMeshGo("R1_BushN", world.transform, envMeshes.BushCluster, mats.BushDeep,
                new Vector3(-9.9f, -0.04f, 66.2f), new Vector3(0f, 25f, 0f), Vector3.one * 0.78f);
            CreateMeshGo("R1_BushS", world.transform, envMeshes.BushCluster, mats.BushBright,
                new Vector3(-9.9f, -0.04f, 57.8f), new Vector3(0f, 145f, 0f), Vector3.one * 0.76f);

            // 4. Elevated South Flank (X=+7..+18, Y=+1.5 m!) with exact colliders + deeper OrganicCliffSkirt + organic dirt ramps (01b)
            float rampHalfZ = 3.5f;
            float rampStartX = 6.95f;
            float rampEndX = 10.65f;
            float flankTopY = MapCatalog.FlankElevationY;

            float[] rampZs = MapCatalog.Era1RampZs;
            float cursorZ = 0f;
            float skirtCursorZ = 0f;
            for (int i = 0; i < rampZs.Length; i++)
            {
                float rz = rampZs[i];
                float segEndZ = rz - rampHalfZ;
                if (segEndZ > cursorZ)
                {
                    CreateFlankSegment(world.transform, "FlankSeg_" + i, 7f, 18f, cursorZ, segEndZ, flankTopY, mats.Era1Cliff, mats.Era1Ground, false);
                }
                CreateFlankSegment(world.transform, "FlankBack_" + i, rampEndX, 18f, rz - rampHalfZ, rz + rampHalfZ, flankTopY, mats.Era1Cliff, mats.Era1Ground, true);
                CreateRampWedge(world.transform, "Ramp_RP" + (i + 1), rampStartX, rampEndX, rz - rampHalfZ, rz + rampHalfZ, flankTopY, mats.Era1Ground);

                // Dress cliff face cleanly stopped at rz ± 3.45 m so ramps stay open without raw box corners (Onda A6)
                float skirtStopZ = rz - 3.45f;
                if (skirtStopZ > skirtCursorZ + 0.5f)
                {
                    SpawnCliffSkirtRun(world.transform, "CliffSkirt_" + i, 7.05f, skirtCursorZ, skirtStopZ, envMeshes, mats, 700 + i);
                }
                skirtCursorZ = rz + 3.45f;

                // Organic stacked boulders + tilted side logs + lush bushes visibly framing each dirt ramp (outside FlankSeg!)
                for (int s = -1; s <= 1; s += 2)
                {
                    string side = s < 0 ? "S" : "N";
                    float lipZ = rz + s * (rampHalfZ - 0.22f);
                    float slopePitch = 21.8f; // matches atan2(1.5, 3.7)

                    // Low stone curb edging the dirt slope (strictly inside ramp slot, matching RockLow/Mid/Top!)
                    CreatePrim(PrimitiveType.Cylinder, "RampSideLog_" + i + "_" + side, world.transform,
                        new Vector3((rampStartX + rampEndX) * 0.5f, flankTopY * 0.5f - 0.14f, lipZ),
                        new Vector3(0f, 0f, 90f + slopePitch),
                        new Vector3(0.30f, 1.68f, 0.30f), mats.RockWarm, false);

                    // Stacked organic mossy/warm boulders grounding both bottom and top corners of ramp
                    CreateMeshGo("RampLowRockA_" + i + "_" + side, world.transform, envMeshes.RockA, mats.RockMossy,
                        new Vector3(rampStartX - 0.12f, -0.04f, rz + s * (rampHalfZ - 0.35f)),
                        new Vector3(0f, i * 65f + s * 40f, 0f), new Vector3(0.92f, 0.78f, 0.85f));
                    CreateMeshGo("RampLowRockB_" + i + "_" + side, world.transform, envMeshes.RockB, mats.RockWarm,
                        new Vector3(rampStartX + 0.72f, 0.20f, rz + s * (rampHalfZ - 0.28f)),
                        new Vector3(0f, i * 110f + s * 18f, 0f), new Vector3(0.76f, 0.66f, 0.70f));
                    CreateMeshGo("RampMidRock_" + i + "_" + side, world.transform, envMeshes.RockB, mats.RockMossy,
                        new Vector3(rampStartX + 1.95f, 0.64f, rz + s * (rampHalfZ - 0.24f)),
                        new Vector3(0f, i * 48f - s * 32f, 0f), new Vector3(0.82f, 0.74f, 0.74f));
                    CreateMeshGo("RampTopRock_" + i + "_" + side, world.transform, envMeshes.RockA, mats.RockMossy,
                        new Vector3(rampEndX - 0.15f, flankTopY - 0.08f, rz + s * (rampHalfZ + 0.32f)),
                        new Vector3(0f, i * 92f + s * 55f, 0f), new Vector3(0.88f, 0.70f, 0.80f));
                    CreateMeshGo("RampEdgeBush_" + i + "_" + side, world.transform, envMeshes.BushCluster,
                        (s < 0) ? mats.BushDeep : mats.BushBright,
                        new Vector3(8.95f, flankTopY - 0.04f, rz + s * (rampHalfZ + 0.95f)), new Vector3(0f, i * 60f + s * 25f, 0f), Vector3.one * 0.92f);
                    // Camouflage horizontal south/north wedge seam externally (zero collider, ramp corridor clear!)
                    CreateMeshGo("RampSeamRock_" + i + "_" + side, world.transform, envMeshes.RockB, mats.RockMossy,
                        new Vector3(rampStartX + 0.65f, -0.02f, rz + s * (rampHalfZ + 0.25f)),
                        new Vector3(0f, i * 83f + s * 27f, 0f), new Vector3(0.62f, 0.36f, 0.56f));
                    CreateMeshGo("RampSeamFern_" + i + "_" + side, world.transform, envMeshes.FernCluster,
                        (s < 0) ? mats.FoliageSunBright : mats.FoliageMid,
                        new Vector3(rampStartX + 1.45f, 0.14f, rz + s * (rampHalfZ + 0.32f)),
                        new Vector3(0f, i * 47f + s * 62f, 0f), Vector3.one * 0.62f);
                    CreateMeshGo("RampSeamGrass_" + i + "_" + side, world.transform, envMeshes.GrassTuft,
                        mats.FoliageSun,
                        new Vector3(rampStartX + 2.35f, 0.42f, rz + s * (rampHalfZ + 0.28f)),
                        new Vector3(0f, i * 119f + s * 34f, 0f), Vector3.one * 0.64f);
                    foliageCount++;
                }
                cursorZ = rz + rampHalfZ;
            }
            if (cursorZ < MapCatalog.Era1MaxZ)
            {
                CreateFlankSegment(world.transform, "FlankSeg_End", 7f, 18f, cursorZ, MapCatalog.Era1MaxZ, flankTopY, mats.Era1Cliff, mats.Era1Ground, false);
            }
            if (skirtCursorZ < MapCatalog.Era1MaxZ)
            {
                SpawnCliffSkirtRun(world.transform, "CliffSkirt_End", 7.05f, skirtCursorZ, MapCatalog.Era1MaxZ, envMeshes, mats, 799);
            }

            // Close north end of elevated flank (Z=174..186) with mossy outcrop + palisade (zero square cliff cut!)
            SpawnRockCluster(world.transform, new Vector3(12.2f, flankTopY - 0.12f, 180.5f), 1.65f, envMeshes, mats, rng, true);
            SpawnRockCluster(world.transform, new Vector3(16.2f, flankTopY - 0.15f, 176.8f), 1.50f, envMeshes, mats, rng, true);
            SpawnPalisadeRun(world.transform, "ArenaFlankClosePalisade", 10.6f, 174f, 184f, 1.0f, envMeshes, mats, 404, flankTopY);

            // 5. Three Enemy Generator Towers (T1 1.08x -> T2 1.18x -> T3 1.30x visual presence, exact world collider r = 2.95 m!)
            float[] towerScales = { 1.08f, 1.18f, 1.30f };
            GeneratorTowerBehaviour[] era1Towers = new GeneratorTowerBehaviour[MapCatalog.Era1Towers.Length];
            for (int i = 0; i < MapCatalog.Era1Towers.Length; i++)
            {
                TowerSpec spec = MapCatalog.Era1Towers[i];
                GameObject tower = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.GeneratorTowerBonfire);
                tower.name = "Tower_" + spec.Id;
                tower.transform.position = new Vector3(spec.X, spec.Y, spec.Z);
                float tScale = (i < towerScales.Length) ? towerScales[i] : 1.18f;
                tower.transform.localScale = Vector3.one * tScale;

                // Keep exact world-space CapsuleCollider radius = 2.95 m regardless of visual presence scale
                CapsuleCollider tCol = tower.GetComponent<CapsuleCollider>();
                if (tCol != null)
                {
                    tCol.radius = 2.95f / tScale;
                    tCol.height = 8.0f / tScale;
                    tCol.center = new Vector3(0f, 4.0f / tScale, 0f);
                }

                GeneratorTowerBehaviour tb = tower.GetComponent<GeneratorTowerBehaviour>();
                if (tb != null)
                {
                    SerializedObject tbSo = new SerializedObject(tb);
                    tbSo.FindProperty("TowerId").stringValue = spec.Id;
                    tbSo.FindProperty("TowerIndex").intValue = i;
                    tbSo.FindProperty("MaxHp").floatValue = spec.MaxHp;
                    tbSo.ApplyModifiedPropertiesWithoutUndo();
                    era1Towers[i] = tb;
                }

                SpawnTowerUpgrades(tower.transform, spec.Id, envMeshes, mats);

                // Raised cleanly onto the front stone stair step above enemy torsos while staying below flames (Onda A7)
                CreateFramedWorldLabel(tower.transform, spec.Id + " · GRANDE FOGUEIRA", new Vector3(0f, 1.32f / tScale, -3.55f / tScale),
                    Hex(BiblePalette.GoldRewardHex), Hex("#FF7043"), (spec.Id == "T3" ? 3.8f : 3.5f) / tScale, displayFont, mats, 64f, false, true);
            }

            // 6. Boss Arena Ø 22 m at (0, 0, 172) in worn ArenaStone + rustic ring + Uga (04-lider-uga.png)
            GameObject arenaRing = CreatePrim(PrimitiveType.Cylinder, "BossArenaFloor", world.transform,
                new Vector3(0f, 0.025f, 172f), Vector3.zero, new Vector3(22f, 0.04f, 22f), mats.ArenaStone, false);
            arenaRing.layer = LayerGround;
            CreatePrim(PrimitiveType.Cylinder, "BossArenaOuterTrim", world.transform,
                new Vector3(0f, 0.015f, 172f), Vector3.zero, new Vector3(23.2f, 0.028f, 23.2f), mats.RockMossy, false);
            for (int i = 0; i < 12; i++)
            {
                float angDeg = i * 30f;
                if (angDeg > 135f && angDeg < 225f) continue; // Keep south entrance clear!
                if (angDeg < 25f || angDeg > 335f) continue;   // Keep north cave mouth clear!
                float rad = angDeg * Mathf.Deg2Rad;
                Vector3 rp = new Vector3(Mathf.Sin(rad) * 10.6f, -0.05f, 172f + Mathf.Cos(rad) * 10.6f);
                CreateMeshGo("ArenaPerimeterRock_" + i, world.transform, (i % 2 == 0) ? envMeshes.RockB : envMeshes.RockA, mats.RockMossy,
                    rp, new Vector3(0f, angDeg + 15f, 0f), new Vector3(0.85f, 0.72f + (i % 3) * 0.22f, 0.80f));
            }
            SpawnPalisadeRun(world.transform, "ArenaPalisadeW", -10.8f, 162f, 176f, 0.95f, envMeshes, mats, 505);
            SpawnPalisadeRun(world.transform, "ArenaPalisadeE", 10.4f, 162f, 174f, 0.95f, envMeshes, mats, 606, flankTopY);

            // 5 Prehistoric Caves placed cleanly on dry banks (more prominent mid-valley presence per 01-diorama / 01b — Onda A5)
            SpawnCaveProp(world.transform, "Cave_NorthPostBridge", new Vector3(-22.2f, -0.10f, 32f),
                new Vector3(0f, -74f, 0f), Vector3.one * 1.06f, envMeshes, mats, true);
            SpawnCaveProp(world.transform, "Cave_SouthFlankEntrance", new Vector3(17.2f, 1.4f, 48f),
                new Vector3(0f, 90f, 0f), Vector3.one * 0.94f, envMeshes, mats, true);
            SpawnCaveProp(world.transform, "Cave_MidValley", new Vector3(-22.4f, -0.10f, 94f),
                new Vector3(0f, -78f, 0f), Vector3.one * 1.12f, envMeshes, mats, true);
            SpawnCaveProp(world.transform, "Cave_MidValleyEast", new Vector3(17.4f, 1.40f, 105f),
                new Vector3(0f, 76f, 0f), Vector3.one * 1.05f, envMeshes, mats, true);
            SpawnCaveProp(world.transform, "Cave_BossArenaMonument", new Vector3(0f, 0f, 185f),
                new Vector3(0f, 0f, 0f), new Vector3(1.35f, 1.30f, 1.20f), envMeshes, mats, false);

            // Stylized ambient fauna referenced in 01-diorama (2 deer, 2 rabbits, 7 submerged fish — zero colliders)
            SpawnEra1AmbientFauna(world.transform, mats);

            // BossPlaceholder_Uga faithful to 04-lider-uga.png
            BuildUgaBossPlaceholder(world.transform, new Vector3(0f, 0f, 176.5f), envMeshes, mats, displayFont);

            // 7. 8 Build Slots C1..C8 directly from MapCatalog (ZERO individual 3D text labels!)
            for (int i = 0; i < MapCatalog.Era1BuildSlots.Length; i++)
            {
                MapPoint3 slotPt = MapCatalog.Era1BuildSlots[i];
                GameObject slot = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.BuildSlot);
                slot.name = "BuildSlot_" + slotPt.Id;
                slot.transform.position = new Vector3(slotPt.X, slotPt.Y, slotPt.Z);
            }

            // 8. 2 Shelter Pockets R1(-8,0,62) & R2(8.9, FlankElevationY, 122) — R2 elevated cleanly onto south flank!
            for (int i = 0; i < MapCatalog.Era1ShelterPockets.Length; i++)
            {
                MapPoint3 p = MapCatalog.Era1ShelterPockets[i];
                GameObject pocket = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.ShelterPocket);
                pocket.name = "ShelterPocket_" + p.Id;
                if (p.Id == "R2")
                {
                    pocket.transform.position = new Vector3(8.9f, MapCatalog.FlankElevationY, 122f);
                }
                else
                {
                    pocket.transform.position = new Vector3(p.X - 0.8f, p.Y, p.Z);
                }
            }

            // 9. Low rustic stone/totem roadside pairs marking Event Zone Z=65..105 (zero straight dark strip across road!)
            SpawnEventMarkerPair(world.transform, "EventStartMarkers", MapCatalog.EventStartZ, envMeshes, mats);
            SpawnEventMarkerPair(world.transform, "EventEndMarkers", MapCatalog.EventEndZ, envMeshes, mats);

            // 9b. Alive road shoulder dressing (X ≈ ±5.2..±6.8, strictly avoiding C1..C8, T1..T3, RP1..RP3, bridge, R1 & chokepoint!)
            GameObject roadProps = new GameObject("RoadShoulderProps");
            int shoulderIdx = 0;
            for (float z = 6f; z <= 112f; z += 5.5f)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float sx = s * (5.25f + (float)rng.NextDouble() * 1.15f);
                    float sz = z + (float)(rng.NextDouble() * 1.8 - 0.9);
                    Vector2 sp = new Vector2(sx, sz);

                    // Skip bridge & R1 approaches on west side
                    if (s < 0 && ((sz > 13.5f && sz < 22.8f) || (sz > 56.5f && sz < 67.5f))) continue;
                    // Skip ramps RP1/RP2/RP3 on east side
                    if (s > 0 && (Mathf.Abs(sz - 30f) < 6.0f || Mathf.Abs(sz - 85f) < 6.0f || Mathf.Abs(sz - 135f) < 6.0f)) continue;
                    // Skip towers T1/T2/T3
                    if (Mathf.Abs(sz - 55f) < 5.5f || Mathf.Abs(sz - 115f) < 5.5f || Mathf.Abs(sz - 160f) < 5.5f) continue;
                    // Skip all BuildSlots C1..C8 (generous 3.4 m clearance, keeping C6 completely clean!)
                    bool nearSlot = false;
                    for (int k = 0; k < MapCatalog.Era1BuildSlots.Length; k++)
                    {
                        MapPoint3 bp = MapCatalog.Era1BuildSlots[k];
                        if (Mathf.Abs(bp.Y) < 0.5f && Vector2.Distance(sp, new Vector2(bp.X, bp.Z)) < 3.4f)
                        {
                            nearSlot = true;
                            break;
                        }
                    }
                    if (nearSlot) continue;

                    int kind = shoulderIdx % 5;
                    if (kind == 0 || kind == 1)
                    {
                        CreateMeshGo("ShoulderGrass_" + shoulderIdx, roadProps.transform, envMeshes.GrassTuft,
                            (shoulderIdx % 2 == 0) ? mats.FoliageSunBright : mats.FoliageMid,
                            new Vector3(sx, -0.01f, sz), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                            Vector3.one * (0.72f + (float)rng.NextDouble() * 0.34f));
                    }
                    else if (kind == 2)
                    {
                        CreateMeshGo("ShoulderBush_" + shoulderIdx, roadProps.transform, envMeshes.BushCluster,
                            (shoulderIdx % 2 == 0) ? mats.BushDeep : mats.BushBright,
                            new Vector3(sx + s * 0.25f, -0.03f, sz), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                            Vector3.one * (0.58f + (float)rng.NextDouble() * 0.24f));
                    }
                    else if (kind == 3)
                    {
                        CreateMeshGo("ShoulderRock_" + shoulderIdx, roadProps.transform, envMeshes.RockB, mats.RockMossy,
                            new Vector3(sx + s * 0.20f, -0.04f, sz), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                            new Vector3(0.46f + (float)rng.NextDouble() * 0.24f, 0.34f + (float)rng.NextDouble() * 0.16f, 0.44f));
                    }
                    else
                    {
                        if (shoulderIdx % 10 == 4)
                        {
                            CreatePrim(PrimitiveType.Cylinder, "ShoulderLog_" + shoulderIdx, roadProps.transform,
                                new Vector3(sx + s * 0.25f, 0.16f, sz),
                                new Vector3(90f, (float)rng.NextDouble() * 35f - 17f, 0f),
                                new Vector3(0.30f, 0.85f + (float)rng.NextDouble() * 0.35f, 0.30f), mats.WoodLogs, false);
                        }
                        else
                        {
                            CreateMeshGo("ShoulderStake_" + shoulderIdx, roadProps.transform, envMeshes.PalisadePost, mats.WoodLogs,
                                new Vector3(sx + s * 0.40f, -0.04f, sz),
                                new Vector3((float)rng.NextDouble() * 8f - 4f, (float)rng.NextDouble() * 360f, s * -6f),
                                new Vector3(0.55f, 0.92f + (float)rng.NextDouble() * 0.35f, 0.55f));
                        }
                    }
                    shoulderIdx++;
                }
            }

            // 10. Rich organic relief & dense forest (~130 trees 1.35-2.1x, ~140 bushes/ferns, ~24 HillMounds, keeping X=+9..+14 clear!)
            GameObject deco = new GameObject("Decorations");

            // ~24 asymmetric low-poly HillMounds sculpting valley slopes & horizon
            int hillCount = 0;
            for (float z = 8f; z <= 184f && hillCount < 10; z += 18.5f)
            {
                if (Mathf.Abs(z - 34f) < 10f || Mathf.Abs(z - 98f) < 10f) continue;
                float hx = -26.5f - (float)rng.NextDouble() * 8.0f;
                float hs = 1.0f + (float)rng.NextDouble() * 0.65f;
                CreateMeshGo("WestHillMound_" + hillCount, deco.transform, envMeshes.HillMound,
                    (hillCount % 3 == 0) ? mats.RockMossy : mats.Era1Grass,
                    new Vector3(hx, -0.55f, z), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    new Vector3(hs * 1.15f, hs * 0.95f, hs * 1.25f));
                hillCount++;
            }
            for (float z = 14f; z <= 176f && hillCount < 18; z += 21.5f)
            {
                if (Mathf.Abs(z - 48f) < 10f || Mathf.Abs(z - 105f) < 10f) continue;
                float hx = 21.5f + (float)rng.NextDouble() * 6.5f;
                float hs = 0.95f + (float)rng.NextDouble() * 0.60f;
                CreateMeshGo("EastHillMound_" + hillCount, deco.transform, envMeshes.HillMound,
                    (hillCount % 3 == 0) ? mats.RockMossy : mats.Era1Grass,
                    new Vector3(hx, flankTopY - 0.35f, z), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    new Vector3(hs * 1.15f, hs * 0.90f, hs * 1.20f));
                hillCount++;
            }
            float[] horizonHillXs = { -34f, -12f, 10f, 24f, 34f, -26f };
            float[] horizonHillZs = { 198f, 204f, 198f, 208f, 224f, 232f };
            for (int i = 0; i < horizonHillXs.Length && hillCount < 24; i++)
            {
                float hs = 1.25f + (float)rng.NextDouble() * 0.70f;
                CreateMeshGo("HorizonHillMound_" + i, deco.transform, envMeshes.HillMound,
                    (i % 2 == 0) ? mats.Era1Grass : mats.RockMossy,
                    new Vector3(horizonHillXs[i], -0.55f, horizonHillZs[i]),
                    new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    new Vector3(hs * 1.35f, hs * 1.15f, hs * 1.10f));
                hillCount++;
            }

            // Mossy rocky outcrops along outer valley ridges
            for (int i = 0; i < 20; i++)
            {
                float rz = 6f + i * 9.2f;
                if (Mathf.Abs(rz - 34f) < 9f || Mathf.Abs(rz - 98f) < 9f) continue;
                float rx = -21.5f - (float)rng.NextDouble() * 5.5f;
                SpawnRockCluster(deco.transform, new Vector3(rx, -0.75f, rz), 1.05f + (float)rng.NextDouble() * 0.60f, envMeshes, mats, rng, true);
                rockSpots.Add(new Vector2(rx, rz));
            }
            for (int i = 0; i < 12; i++)
            {
                float rz = 12f + i * 14.5f;
                if (Mathf.Abs(rz - 48f) < 9f || Mathf.Abs(rz - 105f) < 9f) continue;
                float rx = 18.2f + (float)rng.NextDouble() * 5.0f;
                SpawnRockCluster(deco.transform, new Vector3(rx, flankTopY - 0.15f, rz), 1.0f + (float)rng.NextDouble() * 0.55f, envMeshes, mats, rng, i % 2 == 0);
                rockSpots.Add(new Vector2(rx, rz));
            }

            // ~130 voluminous trees (scale 1.35 - 2.1x)
            int treeCount = 0;
            // Dense forest along west bank (X = -19..-38), clearing cave mouths at (-20.5, 34) and (-21.0, 98)
            for (float z = 2f; z <= 192f && treeCount < 58; z += 6.2f)
            {
                int colMax = (z % 12.4f < 6.2f) ? 2 : 1;
                for (int c = 0; c < colMax && treeCount < 58; c++)
                {
                    float ntx = (c == 0)
                        ? (-20.2f - (float)rng.NextDouble() * 5.5f)
                        : (-27.0f - (float)rng.NextDouble() * 11.0f);
                    float ntz = z + (float)(rng.NextDouble() * 2.8 - 1.4);
                    if (Mathf.Abs(ntx - ChronoMeshFactory.SampleEra1RiverCenterX(ntz)) < ChronoMeshFactory.SampleEra1RiverHalfWidth(ntz) + 2.2f) continue;
                    if (Vector2.Distance(new Vector2(ntx, ntz), new Vector2(-22.2f, 32f)) < 8.4f) continue;
                    if (Vector2.Distance(new Vector2(ntx, ntz), new Vector2(-22.4f, 94f)) < 8.4f) continue;
                    if (IsTooCloseToAny(new Vector2(ntx, ntz), rockSpots, 3.2f)) continue;
                    SpawnStylizedTreeV3(deco.transform, new Vector3(ntx, -0.52f, ntz), 1.35f + (float)rng.NextDouble() * 0.75f, envMeshes, mats, rng, treeCount);
                    treeCount++;
                }
            }
            // Dense forest atop south flank ridge (X = +14.8..+28, keeping walkable flank X = +9..+14 completely clear!)
            for (float z = 4f; z <= 182f && treeCount < 96; z += 7.2f)
            {
                int colMax = (treeCount % 3 == 0) ? 2 : 1;
                for (int c = 0; c < colMax && treeCount < 96; c++)
                {
                    float stx = (c == 0)
                        ? (14.8f + (float)rng.NextDouble() * 4.5f)
                        : (20.2f + (float)rng.NextDouble() * 7.8f);
                    float stz = z + (float)(rng.NextDouble() * 2.6 - 1.3);
                    if (Vector2.Distance(new Vector2(stx, stz), new Vector2(17.2f, 48f)) < 7.6f) continue;
                    if (Vector2.Distance(new Vector2(stx, stz), new Vector2(17.4f, 105f)) < 8.2f) continue;
                    if (IsTooCloseToAny(new Vector2(stx, stz), rockSpots, 3.0f)) continue;
                    SpawnStylizedTreeV3(deco.transform, new Vector3(stx, flankTopY - 0.10f, stz), 1.35f + (float)rng.NextDouble() * 0.72f, envMeshes, mats, rng, treeCount);
                    treeCount++;
                }
            }
            // Horizon forest behind Boss Arena & curving river (Z = 186..242) up to ~130 trees total
            for (float z = 188f; z <= 242f && treeCount < 130; z += 8.5f)
            {
                for (float x = -44f; x <= 40f && treeCount < 130; x += 8.5f)
                {
                    float jx = x + (float)(rng.NextDouble() * 3.0 - 1.5);
                    float jz = z + (float)(rng.NextDouble() * 2.8 - 1.4);
                    if (Mathf.Abs(jx - SampleRiverCenterX(jz)) < 8.4f) continue;
                    if (jz < 194f && jx > -12f && jx < 12f) continue;
                    if (IsTooCloseToAny(new Vector2(jx, jz), rockSpots, 3.4f)) continue;
                    SpawnStylizedTreeV3(deco.transform, new Vector3(jx, -0.52f, jz), 1.42f + (float)rng.NextDouble() * 0.68f, envMeshes, mats, rng, treeCount);
                    treeCount++;
                }
            }

            // Fill remaining lush BushCluster/FernCluster/GrassTuft budget up to ~140 total
            while (foliageCount < 140)
            {
                bool southEdge = (foliageCount % 2 == 0);
                float fx = southEdge ? (14.4f + (float)rng.NextDouble() * 6.5f) : (-19.8f - (float)rng.NextDouble() * 8.5f);
                float fy = southEdge ? flankTopY : -0.04f;
                float fz = 4f + (float)rng.NextDouble() * 182f;
                if (southEdge && Vector2.Distance(new Vector2(fx, fz), new Vector2(17.2f, 48f)) < 5.0f) continue;
                if (!southEdge && Vector2.Distance(new Vector2(fx, fz), new Vector2(-20.5f, 34f)) < 5.0f) continue;
                if (!southEdge && Vector2.Distance(new Vector2(fx, fz), new Vector2(-21.0f, 98f)) < 5.0f) continue;
                int pick = foliageCount % 3;
                Mesh fm = pick == 0 ? envMeshes.BushCluster : (pick == 1 ? envMeshes.FernCluster : envMeshes.GrassTuft);
                Material fMat = pick == 0
                    ? ((foliageCount % 2 == 0) ? mats.BushDeep : mats.BushBright)
                    : ((foliageCount % 2 == 0) ? mats.FoliageSun : mats.FoliageMid);
                CreateMeshGo("SlopeFoliage_" + foliageCount, deco.transform, fm, fMat,
                    new Vector3(fx, fy, fz), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    Vector3.one * (pick == 0 ? (0.88f + (float)rng.NextDouble() * 0.52f) : (0.92f + (float)rng.NextDouble() * 0.48f)));
                foliageCount++;
            }

            // 11. Invisible Perimeter Walls (including exact 10 m Z3 chokepoint X=-5..+5 split around RP3!)
            GameObject walls = new GameObject("InvisibleWalls");
            CreateInvisibleWall(walls.transform, "Wall_BaseSouth", new Vector3(0f, 3f, -23.8f), new Vector3(38f, 6f, 0.8f));
            CreateInvisibleWall(walls.transform, "Wall_BaseWest", new Vector3(-17.8f, 3f, -12f), new Vector3(0.8f, 6f, 24f));
            CreateInvisibleWall(walls.transform, "Wall_BaseEast", new Vector3(17.8f, 3f, -12f), new Vector3(0.8f, 6f, 24f));
            // River bank wall split around R1 pocket (Z=58..66)
            CreateInvisibleWall(walls.transform, "Wall_River_A", new Vector3(-7.2f, 3f, 29f), new Vector3(0.8f, 6f, 58f));
            CreateInvisibleWall(walls.transform, "Wall_River_R1_S", new Vector3(-8.5f, 3f, 57.8f), new Vector3(3.4f, 6f, 0.8f));
            CreateInvisibleWall(walls.transform, "Wall_River_R1", new Vector3(-9.8f, 3f, 62f), new Vector3(0.8f, 6f, 8.6f));
            CreateInvisibleWall(walls.transform, "Wall_River_R1_N", new Vector3(-8.5f, 3f, 66.2f), new Vector3(3.4f, 6f, 0.8f));
            CreateInvisibleWall(walls.transform, "Wall_River_B", new Vector3(-7.2f, 3f, 124.5f), new Vector3(0.8f, 6f, 117f));
            // Clean 10 m chokepoint colliders at Z=115..160 (inner faces exactly X=-5.0 and X=+5.0, east split around RP3 Z=131.5..138.5!)
            CreateInvisibleWall(walls.transform, "ChokeWall_W", new Vector3(-5.4f, 3f, 137.5f), new Vector3(0.8f, 6f, 45f));
            CreateInvisibleWall(walls.transform, "ChokeWall_E_A", new Vector3(5.4f, 3f, 123.25f), new Vector3(0.8f, 6f, 16.5f));
            CreateInvisibleWall(walls.transform, "ChokeWall_E_B", new Vector3(5.4f, 3f, 149.25f), new Vector3(0.8f, 6f, 21.5f));
            // East upper flank edge & north arena end wall
            CreateInvisibleWall(walls.transform, "Wall_EastOuter", new Vector3(17.6f, 4f, 91.5f), new Vector3(0.8f, 8f, 184f));
            CreateInvisibleWall(walls.transform, "Wall_ArenaNorth", new Vector3(0f, 4f, 182.8f), new Vector3(38f, 8f, 0.8f));

            // 12. Player Spawn at (0, 0, -18) + Era 1 combat controllers (ONLY on Era01_Primitiva!)
            GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.GreyTestCharacter);
            player.transform.position = new Vector3(MapCatalog.Era1Spawn.X, MapCatalog.Era1Spawn.Y, MapCatalog.Era1Spawn.Z);
            player.transform.rotation = Quaternion.identity;
            HeroCombatController heroCombat = player.AddComponent<HeroCombatController>();

            TemporalAnchorHealth anchorHealth = anchor.AddComponent<TemporalAnchorHealth>();
            Transform ugaRootTransform = world.transform.Find("BossPlaceholder_Uga");

            GameObject runMgrGo = new GameObject("Era1RunManager");
            Era1RunManager runMgr = runMgrGo.AddComponent<Era1RunManager>();
            SerializedObject runSo = new SerializedObject(runMgr);
            runSo.FindProperty("EnemyClubmanPrefab").objectReferenceValue = prefabs.EnemyClubman;
            runSo.FindProperty("EnemySlingerPrefab").objectReferenceValue = prefabs.EnemySlinger;
            runSo.FindProperty("PsychicPulsePrefab").objectReferenceValue = prefabs.PsychicPulseProjectile;
            runSo.FindProperty("SlingStonePrefab").objectReferenceValue = prefabs.SlingStoneProjectile;
            runSo.FindProperty("Hero").objectReferenceValue = heroCombat;
            runSo.FindProperty("Anchor").objectReferenceValue = anchorHealth;
            SerializedProperty towersProp = runSo.FindProperty("Towers");
            towersProp.arraySize = era1Towers.Length;
            for (int i = 0; i < era1Towers.Length; i++)
            {
                towersProp.GetArrayElementAtIndex(i).objectReferenceValue = era1Towers[i];
            }
            if (ugaRootTransform != null)
            {
                runSo.FindProperty("BossUgaRoot").objectReferenceValue = ugaRootTransform.gameObject;
            }
            runSo.ApplyModifiedPropertiesWithoutUndo();

            // 13. Isometric Camera Rig (sunny sky blue backdrop matching 01-diorama)
            GameObject camGo = CreateBaseCamera("Main Camera", new Vector3(0f, 14f, -29f), new Vector3(0f, 0f, -18f), Hex("#8EC6E6"), MapCatalog.CameraFovDeg);
            IsometricCameraRig rig = camGo.AddComponent<IsometricCameraRig>();
            rig.Target = player.transform;
            rig.UseMobaCloseFraming = true;
            rig.SetBounds(-10f, 12f, -16f, 182f, true);

            // 14. UI
            CreateEventSystem();
            new GameObject("CorridorHud").AddComponent<CorridorHudController>();

            EditorSceneManager.SaveScene(scene, ScenesDir + "/Era01_Primitiva.unity");
        }

        private static void SpawnEra1AmbientFauna(Transform parent, MaterialBank mats)
        {
            GameObject faunaRoot = new GameObject("AmbientFauna_Era1");
            faunaRoot.transform.SetParent(parent, false);

            // 2 stylized deer on dry west bank near bridge (01-diorama reference, zero colliders)
            BuildStylizedDeer(faunaRoot.transform, "AmbientDeer_Stag", new Vector3(-19.2f, 0.0f, 22.6f), 118f, 1.0f, true, mats);
            BuildStylizedDeer(faunaRoot.transform, "AmbientDeer_Doe", new Vector3(-18.3f, 0.0f, 25.0f), 142f, 0.86f, false, mats);

            // 2 stylized rabbits on dry east bank meadow past bridge (clear of C1, road & water)
            BuildStylizedRabbit(faunaRoot.transform, "AmbientRabbit_0", new Vector3(-6.5f, 0.0f, 25.6f), 58f, mats);
            BuildStylizedRabbit(faunaRoot.transform, "AmbientRabbit_1", new Vector3(-5.8f, 0.0f, 26.8f), 112f, mats);

            // 7 subtle submerged fish gliding gently in crystal river channel (no colliders)
            float[] fishZs = { 16f, 25f, 42f, 74f, 96f, 126f, 148f };
            float[] fishOffX = { -0.8f, 0.9f, -1.1f, 0.6f, -0.7f, 1.0f, -0.5f };
            for (int i = 0; i < fishZs.Length; i++)
            {
                float fz = fishZs[i];
                float fx = ChronoMeshFactory.SampleEra1RiverCenterX(fz) + fishOffX[i];
                GameObject fish = new GameObject("AmbientFish_" + i);
                fish.transform.SetParent(faunaRoot.transform, false);
                fish.transform.position = new Vector3(fx, -0.68f, fz);
                fish.transform.localEulerAngles = new Vector3(0f, (i % 2 == 0) ? 14f : 196f, 0f);
                Material fishMat = (i % 3 == 0) ? mats.BannerOrange : ((i % 3 == 1) ? mats.ShelterCyan : mats.UgaPelt);
                CreatePrim(PrimitiveType.Capsule, "Body", fish.transform, Vector3.zero, new Vector3(90f, 0f, 0f), new Vector3(0.24f, 0.42f, 0.14f), fishMat, false);
                CreatePrim(PrimitiveType.Cube, "Tail", fish.transform, new Vector3(0f, 0f, -0.44f), new Vector3(0f, 45f, 0f), new Vector3(0.24f, 0.18f, 0.06f), fishMat, false);
                AmbientFloatSpin bob = fish.AddComponent<AmbientFloatSpin>();
                bob.SpinSpeedDegPerSec = 0f;
                bob.BobAmplitude = 0.04f;
                bob.BobSpeed = 1.8f + (i % 3) * 0.25f;
            }
        }

        private static void BuildStylizedDeer(Transform parent, string name, Vector3 pos, float yaw, float scale, bool antlers, MaterialBank mats)
        {
            GameObject deer = new GameObject(name);
            deer.transform.SetParent(parent, false);
            deer.transform.position = pos;
            deer.transform.localEulerAngles = new Vector3(0f, yaw, 0f);
            deer.transform.localScale = Vector3.one * scale;

            CreatePrim(PrimitiveType.Capsule, "Torso", deer.transform, new Vector3(0f, 0.86f, 0f), new Vector3(90f, 0f, 0f), new Vector3(0.46f, 0.62f, 0.48f), mats.WoodBench, false);
            CreatePrim(PrimitiveType.Capsule, "Neck", deer.transform, new Vector3(0f, 1.24f, 0.42f), new Vector3(24f, 0f, 0f), new Vector3(0.20f, 0.36f, 0.22f), mats.WoodBench, false);
            CreatePrim(PrimitiveType.Sphere, "Head", deer.transform, new Vector3(0f, 1.54f, 0.60f), Vector3.zero, new Vector3(0.28f, 0.24f, 0.38f), mats.UgaPelt, false);
            CreatePrim(PrimitiveType.Sphere, "Nose", deer.transform, new Vector3(0f, 1.50f, 0.78f), Vector3.zero, new Vector3(0.10f, 0.08f, 0.08f), mats.GreyEye, false);
            CreatePrim(PrimitiveType.Sphere, "Tail", deer.transform, new Vector3(0f, 0.92f, -0.56f), Vector3.zero, new Vector3(0.14f, 0.16f, 0.14f), mats.BoneWhite, false);
            float[] lx = { -0.15f, 0.15f, -0.15f, 0.15f };
            float[] lz = { 0.34f, 0.34f, -0.34f, -0.34f };
            for (int i = 0; i < 4; i++)
            {
                CreatePrim(PrimitiveType.Capsule, "Leg_" + i, deer.transform, new Vector3(lx[i], 0.36f, lz[i]), Vector3.zero, new Vector3(0.09f, 0.38f, 0.09f), mats.WoodBench, false);
            }
            if (antlers)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    CreatePrim(PrimitiveType.Cylinder, "AntlerMain_" + s, deer.transform, new Vector3(s * 0.16f, 1.82f, 0.56f), new Vector3(-12f, 0f, -s * 24f), new Vector3(0.045f, 0.28f, 0.045f), mats.BoneWhite, false);
                    CreatePrim(PrimitiveType.Cylinder, "AntlerTip_" + s, deer.transform, new Vector3(s * 0.28f, 1.98f, 0.62f), new Vector3(16f, 0f, -s * 8f), new Vector3(0.035f, 0.14f, 0.035f), mats.BoneWhite, false);
                }
            }
        }

        private static void BuildStylizedRabbit(Transform parent, string name, Vector3 pos, float yaw, MaterialBank mats)
        {
            GameObject r = new GameObject(name);
            r.transform.SetParent(parent, false);
            r.transform.position = pos;
            r.transform.localEulerAngles = new Vector3(0f, yaw, 0f);
            CreatePrim(PrimitiveType.Sphere, "Body", r.transform, new Vector3(0f, 0.20f, 0f), Vector3.zero, new Vector3(0.30f, 0.26f, 0.38f), mats.UgaPelt, false);
            CreatePrim(PrimitiveType.Sphere, "Head", r.transform, new Vector3(0f, 0.34f, 0.18f), Vector3.zero, new Vector3(0.20f, 0.20f, 0.22f), mats.BoneWhite, false);
            CreatePrim(PrimitiveType.Sphere, "Tail", r.transform, new Vector3(0f, 0.18f, -0.20f), Vector3.zero, new Vector3(0.11f, 0.11f, 0.11f), mats.BoneWhite, false);
            CreatePrim(PrimitiveType.Capsule, "EarL", r.transform, new Vector3(-0.06f, 0.52f, 0.14f), new Vector3(-12f, 0f, 10f), new Vector3(0.055f, 0.16f, 0.045f), mats.BoneWhite, false);
            CreatePrim(PrimitiveType.Capsule, "EarR", r.transform, new Vector3(0.06f, 0.52f, 0.14f), new Vector3(-12f, 0f, -10f), new Vector3(0.055f, 0.16f, 0.045f), mats.BoneWhite, false);
        }

        private static void UpdateBuildSettingsScenes()
        {
            EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[ChronoBuildTools.BuildScenes.Length];
            for (int i = 0; i < ChronoBuildTools.BuildScenes.Length; i++)
            {
                scenes[i] = new EditorBuildSettingsScene(ChronoBuildTools.BuildScenes[i], true);
            }
            EditorBuildSettings.scenes = scenes;
        }

        // ===================================================================
        // Helpers
        // ===================================================================
        private static void SpawnBaseStation(
            GameObject stationPrefab,
            string id,
            string title,
            string subtitle,
            BaseStationActionType actionType,
            Vector3 pos,
            Material ringMat,
            Color borderColor,
            TMP_FontAsset font,
            MaterialBank mats,
            Action<Transform> buildProp)
        {
            GameObject st = (GameObject)PrefabUtility.InstantiatePrefab(stationPrefab);
            st.name = "Station_" + id;
            st.transform.position = pos;

            BaseStationTrigger trig = st.GetComponent<BaseStationTrigger>();
            trig.StationId = id;
            trig.StationTitle = title;
            trig.StationSubtitle = subtitle;
            trig.ActionType = actionType;
            trig.InteractRadius = 4.2f;

            Transform ring = st.transform.Find("HighlightRing");
            if (ring != null && ringMat != null)
            {
                Renderer r = ring.GetComponent<Renderer>();
                r.sharedMaterial = ringMat;
                trig.HighlightRenderer = r;
            }

            if (buildProp != null)
            {
                buildProp(st.transform);
            }

            CreateFramedWorldLabel(st.transform, title.ToUpperInvariant(), new Vector3(0f, 0.45f, -2.85f),
                Hex(BiblePalette.TextPrimaryHex), borderColor, 3.2f, font, mats, 58f, false, true);
        }

        private static void BuildRaceSelectionStationProps(Transform parent, MaterialBank mats)
        {
            // Curved brushed-silver podium + violet #8B7CFF rim + 3 tall holograms (2.3-2.6 m) + violet light (03b reference)
            CreatePrim(PrimitiveType.Cylinder, "RacePodiumBase", parent,
                new Vector3(0f, 0.22f, 0.15f), Vector3.zero, new Vector3(4.3f, 0.22f, 2.75f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cylinder, "RacePodiumSilver", parent,
                new Vector3(0f, 0.44f, 0.15f), Vector3.zero, new Vector3(4.0f, 0.12f, 2.45f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cylinder, "RacePodiumVioletRim", parent,
                new Vector3(0f, 0.51f, 0.15f), Vector3.zero, new Vector3(4.12f, 0.032f, 2.58f), mats.SteelDark, false);

            CreatePrim(PrimitiveType.Cube, "RaceConsoleCenter", parent,
                new Vector3(0f, 1.02f, 0.35f), Vector3.zero, new Vector3(2.9f, 0.92f, 0.95f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cube, "RaceConsoleL", parent,
                new Vector3(-1.60f, 0.98f, -0.08f), new Vector3(0f, 28f, 0f), new Vector3(1.25f, 0.88f, 0.85f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "RaceConsoleR", parent,
                new Vector3(1.60f, 0.98f, -0.08f), new Vector3(0f, -28f, 0f), new Vector3(1.25f, 0.88f, 0.85f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "RaceTrimTop", parent,
                new Vector3(0f, 1.50f, 0.35f), Vector3.zero, new Vector3(3.02f, 0.09f, 1.02f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "RaceTrimL", parent,
                new Vector3(-1.60f, 1.44f, -0.08f), new Vector3(0f, 28f, 0f), new Vector3(1.32f, 0.09f, 0.90f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "RaceTrimR", parent,
                new Vector3(1.60f, 1.44f, -0.08f), new Vector3(0f, -28f, 0f), new Vector3(1.32f, 0.09f, 0.90f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cylinder, "RaceHoloPadC", parent,
                new Vector3(0f, 1.56f, 0.35f), Vector3.zero, new Vector3(0.86f, 0.02f, 0.86f), mats.Gems[5], false);
            CreatePrim(PrimitiveType.Cylinder, "RaceHoloPadL", parent,
                new Vector3(-1.42f, 1.50f, 0.10f), Vector3.zero, new Vector3(0.76f, 0.02f, 0.76f), mats.Gems[5], false);
            CreatePrim(PrimitiveType.Cylinder, "RaceHoloPadR", parent,
                new Vector3(1.42f, 1.50f, 0.10f), Vector3.zero, new Vector3(0.76f, 0.02f, 0.76f), mats.Gems[5], false);

            // Soft violet station point light (intensity 2.4, range 7 m)
            GameObject lightGo = new GameObject("RaceStationLight");
            lightGo.transform.SetParent(parent, false);
            lightGo.transform.localPosition = new Vector3(0f, 2.75f, -0.45f);
            Light pl = lightGo.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.color = Hex(BiblePalette.NordicoHex);
            pl.intensity = 2.4f;
            pl.range = 7.0f;
            pl.shadows = LightShadows.None;

            // Hologram 1: Reptiliano (left — tall ~2.35 m violet holo)
            GameObject rep = new GameObject("Holo_Reptiliano");
            rep.transform.SetParent(parent, false);
            rep.transform.localPosition = new Vector3(-1.42f, 1.58f, 0.10f);
            rep.transform.localEulerAngles = new Vector3(0f, 20f, 0f);
            rep.transform.localScale = Vector3.one * 1.48f;
            CreatePrim(PrimitiveType.Capsule, "Body", rep.transform, new Vector3(0f, 0.56f, 0f), Vector3.zero, new Vector3(0.46f, 0.48f, 0.36f), mats.HoloPurple, false);
            CreatePrim(PrimitiveType.Sphere, "SnoutHead", rep.transform, new Vector3(0f, 1.18f, -0.06f), new Vector3(12f, 0f, 0f), new Vector3(0.32f, 0.28f, 0.42f), mats.HoloPurple, false);
            CreatePrim(PrimitiveType.Cube, "Crest", rep.transform, new Vector3(0f, 1.38f, 0.04f), new Vector3(-25f, 0f, 0f), new Vector3(0.08f, 0.26f, 0.22f), mats.HoloPurple, false);
            CreatePrim(PrimitiveType.Cube, "Tail", rep.transform, new Vector3(0f, 0.26f, 0.30f), new Vector3(58f, 0f, 0f), new Vector3(0.14f, 0.52f, 0.16f), mats.HoloPurple, false);
            AmbientFloatSpin rs = rep.AddComponent<AmbientFloatSpin>();
            rs.SpinSpeedDegPerSec = 18f; rs.BobAmplitude = 0.07f; rs.PhaseOffset = 0.4f;

            // Hologram 2: Grey (center — tall ~2.60 m cyan holo)
            GameObject grey = new GameObject("Holo_Grey");
            grey.transform.SetParent(parent, false);
            grey.transform.localPosition = new Vector3(0f, 1.62f, 0.36f);
            grey.transform.localScale = Vector3.one * 1.64f;
            CreatePrim(PrimitiveType.Cylinder, "Mantle", grey.transform, new Vector3(0f, 0.54f, 0f), Vector3.zero, new Vector3(0.44f, 0.46f, 0.32f), mats.HoloCyan, false);
            CreatePrim(PrimitiveType.Sphere, "OvalHead", grey.transform, new Vector3(0f, 1.14f, 0f), Vector3.zero, new Vector3(0.38f, 0.48f, 0.40f), mats.HoloCyan, false);
            CreatePrim(PrimitiveType.Cylinder, "HaloRing", grey.transform, new Vector3(0f, 1.24f, 0.10f), Vector3.zero, new Vector3(0.76f, 0.03f, 0.76f), mats.HoloCyan, false);
            AmbientFloatSpin gs = grey.AddComponent<AmbientFloatSpin>();
            gs.SpinSpeedDegPerSec = 22f; gs.BobAmplitude = 0.08f; gs.PhaseOffset = 1.2f;

            // Hologram 3: Mantis (right — tall ~2.35 m lime holo)
            GameObject mantis = new GameObject("Holo_Mantis");
            mantis.transform.SetParent(parent, false);
            mantis.transform.localPosition = new Vector3(1.42f, 1.58f, 0.10f);
            mantis.transform.localEulerAngles = new Vector3(0f, -20f, 0f);
            mantis.transform.localScale = Vector3.one * 1.48f;
            CreatePrim(PrimitiveType.Capsule, "Thorax", mantis.transform, new Vector3(0f, 0.54f, 0f), Vector3.zero, new Vector3(0.24f, 0.48f, 0.22f), mats.HoloGreen, false);
            CreatePrim(PrimitiveType.Cube, "ScytheL", mantis.transform, new Vector3(-0.28f, 0.72f, -0.06f), new Vector3(18f, 0f, 38f), new Vector3(0.08f, 0.54f, 0.12f), mats.HoloGreen, false);
            CreatePrim(PrimitiveType.Cube, "ScytheR", mantis.transform, new Vector3(0.28f, 0.72f, -0.06f), new Vector3(18f, 0f, -38f), new Vector3(0.08f, 0.54f, 0.12f), mats.HoloGreen, false);
            CreatePrim(PrimitiveType.Sphere, "TriHead", mantis.transform, new Vector3(0f, 1.12f, -0.02f), Vector3.zero, new Vector3(0.26f, 0.20f, 0.22f), mats.HoloGreen, false);
            CreatePrim(PrimitiveType.Cylinder, "AntL", mantis.transform, new Vector3(-0.10f, 1.32f, 0f), new Vector3(10f, 0f, 22f), new Vector3(0.03f, 0.22f, 0.03f), mats.HoloGreen, false);
            CreatePrim(PrimitiveType.Cylinder, "AntR", mantis.transform, new Vector3(0.10f, 1.32f, 0f), new Vector3(10f, 0f, -22f), new Vector3(0.03f, 0.22f, 0.03f), mats.HoloGreen, false);
            AmbientFloatSpin ms = mantis.AddComponent<AmbientFloatSpin>();
            ms.SpinSpeedDegPerSec = 20f; ms.BobAmplitude = 0.07f; ms.PhaseOffset = 2.0f;
        }

        private static void BuildArmoryWorkbenchProps(Transform parent, MaterialBank mats)
        {
            // Robust workshop table (WoodBench + BrushedSilver top + 4 corner SteelDark legs + BrassTrim brackets),
            // OPEN vertical frame weapon rack (ZERO solid flat slab / "notebook aberto"!),
            // 2 glowing amber shop lamps (#FFC94D + warm PointLight 3.8 / 9 m), 3 crisp 3D weapons, forge hammer, 2 brass-strapped wood crates!
            CreatePrim(PrimitiveType.Cylinder, "ArmoryPodium", parent,
                new Vector3(0f, 0.14f, 0.18f), Vector3.zero, new Vector3(4.65f, 0.14f, 3.05f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cylinder, "ArmoryPodiumBrassRim", parent,
                new Vector3(0f, 0.27f, 0.18f), Vector3.zero, new Vector3(4.78f, 0.04f, 3.16f), mats.BrassTrim, false);

            GameObject lightGo = new GameObject("ArmoryWarmLight");
            lightGo.transform.SetParent(parent, false);
            lightGo.transform.localPosition = new Vector3(0f, 3.35f, -0.55f);
            Light pl = lightGo.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.color = Hex("#FFC94D");
            pl.intensity = 3.8f;
            pl.range = 9.0f;
            pl.shadows = LightShadows.None;

            // 4 thick corner SteelDark legs + brass corner feet/brackets
            float[] legXs = { -1.52f, 1.52f };
            float[] legZs = { -0.38f, 0.86f };
            for (int ix = 0; ix < 2; ix++)
            {
                for (int iz = 0; iz < 2; iz++)
                {
                    string tag = (ix == 0 ? "L" : "R") + (iz == 0 ? "F" : "B");
                    float lx = legXs[ix];
                    float lz = legZs[iz];
                    CreatePrim(PrimitiveType.Cube, "BenchLeg_" + tag, parent,
                        new Vector3(lx, 0.78f, lz), Vector3.zero, new Vector3(0.20f, 1.12f, 0.20f), mats.SteelDark, false);
                    CreatePrim(PrimitiveType.Cube, "BenchFootBrass_" + tag, parent,
                        new Vector3(lx, 0.30f, lz), Vector3.zero, new Vector3(0.24f, 0.10f, 0.24f), mats.BrassTrim, false);
                    CreatePrim(PrimitiveType.Cube, "BenchTopBracket_" + tag, parent,
                        new Vector3(lx, 1.24f, lz), Vector3.zero, new Vector3(0.25f, 0.12f, 0.25f), mats.BrassTrim, false);
                }
            }

            // Lower wooden shelf + wooden apron skirt + brushed silver workbench tabletop
            CreatePrim(PrimitiveType.Cube, "BenchLowerShelf", parent,
                new Vector3(0f, 0.44f, 0.24f), Vector3.zero, new Vector3(3.04f, 0.10f, 1.16f), mats.WoodBench, false);
            CreatePrim(PrimitiveType.Cube, "BenchApronWood", parent,
                new Vector3(0f, 1.08f, 0.24f), Vector3.zero, new Vector3(3.06f, 0.36f, 1.24f), mats.WoodBench, false);
            CreatePrim(PrimitiveType.Cube, "BenchDrawerLine", parent,
                new Vector3(0f, 1.08f, -0.39f), Vector3.zero, new Vector3(2.55f, 0.04f, 0.04f), mats.BrassTrim, false);
            CreatePrim(PrimitiveType.Cube, "BenchHandleL", parent,
                new Vector3(-0.68f, 1.12f, -0.43f), Vector3.zero, new Vector3(0.26f, 0.06f, 0.06f), mats.BrassTrim, false);
            CreatePrim(PrimitiveType.Cube, "BenchHandleR", parent,
                new Vector3(0.68f, 1.12f, -0.43f), Vector3.zero, new Vector3(0.26f, 0.06f, 0.06f), mats.BrassTrim, false);
            CreatePrim(PrimitiveType.Cube, "BenchTopSilver", parent,
                new Vector3(0f, 1.36f, 0.24f), Vector3.zero, new Vector3(3.48f, 0.14f, 1.56f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cube, "BenchEdgeBrassF", parent,
                new Vector3(0f, 1.36f, -0.55f), Vector3.zero, new Vector3(3.52f, 0.12f, 0.06f), mats.BrassTrim, false);

            // Forge hammer resting diagonally on the silver tabletop
            GameObject hammer = new GameObject("ForgeHammer");
            hammer.transform.SetParent(parent, false);
            hammer.transform.localPosition = new Vector3(-0.45f, 1.47f, -0.05f);
            hammer.transform.localEulerAngles = new Vector3(0f, 28f, 0f);
            CreatePrim(PrimitiveType.Cylinder, "HammerHandle", hammer.transform,
                Vector3.zero, new Vector3(0f, 0f, 90f), new Vector3(0.08f, 0.42f, 0.08f), mats.WoodBench, false);
            CreatePrim(PrimitiveType.Cube, "HammerHead", hammer.transform,
                new Vector3(0.38f, 0.04f, 0f), Vector3.zero, new Vector3(0.24f, 0.22f, 0.44f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "HammerCollar", hammer.transform,
                new Vector3(0.24f, 0.01f, 0f), Vector3.zero, new Vector3(0.06f, 0.12f, 0.12f), mats.BrassTrim, false);

            // OPEN vertical frame weapon rack behind bench (NO solid flat grey slab!)
            CreatePrim(PrimitiveType.Cube, "RackPostL", parent,
                new Vector3(-1.52f, 2.58f, 0.86f), Vector3.zero, new Vector3(0.18f, 2.48f, 0.18f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "RackPostR", parent,
                new Vector3(1.52f, 2.58f, 0.86f), Vector3.zero, new Vector3(0.18f, 2.48f, 0.18f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "RackTopBeamWood", parent,
                new Vector3(0f, 3.80f, 0.80f), Vector3.zero, new Vector3(3.46f, 0.20f, 0.36f), mats.WoodBench, false);
            CreatePrim(PrimitiveType.Cube, "RackTopBeamCap", parent,
                new Vector3(0f, 3.92f, 0.80f), Vector3.zero, new Vector3(3.54f, 0.07f, 0.40f), mats.SteelDark, false);
            // Horizontal steel mounting rails (see-through open frame!)
            CreatePrim(PrimitiveType.Cube, "RackRailUpper", parent,
                new Vector3(0f, 2.98f, 0.86f), Vector3.zero, new Vector3(3.04f, 0.09f, 0.10f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "RackRailLower", parent,
                new Vector3(0f, 2.26f, 0.86f), Vector3.zero, new Vector3(3.04f, 0.09f, 0.10f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "RackCenterBrace", parent,
                new Vector3(0f, 2.58f, 0.88f), Vector3.zero, new Vector3(0.10f, 2.42f, 0.08f), mats.BrassTrim, false);

            // 2 glowing amber shop lamps (#FFC94D) hanging from the upper beam
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "L" : "R";
                float lx = s * 1.02f;
                CreatePrim(PrimitiveType.Cylinder, "LampArm_" + side, parent,
                    new Vector3(lx, 3.74f, 0.56f), new Vector3(90f, 0f, 0f), new Vector3(0.055f, 0.24f, 0.055f), mats.BrassTrim, false);
                CreatePrim(PrimitiveType.Cylinder, "LampShade_" + side, parent,
                    new Vector3(lx, 3.62f, 0.36f), Vector3.zero, new Vector3(0.38f, 0.09f, 0.38f), mats.BrassTrim, false);
                CreatePrim(PrimitiveType.Sphere, "LampGlobe_" + side, parent,
                    new Vector3(lx, 3.48f, 0.36f), Vector3.zero, new Vector3(0.28f, 0.28f, 0.28f), mats.FireCore, false);
            }

            // Weapon 1: Luva de Pulso (gold + glowing cyan core on left rack stand)
            CreatePrim(PrimitiveType.Cube, "GloveStandPeg", parent,
                new Vector3(-1.00f, 2.74f, 0.72f), Vector3.zero, new Vector3(0.14f, 0.32f, 0.24f), mats.BrassTrim, false);
            CreatePrim(PrimitiveType.Cube, "PulseGloveGauntlet", parent,
                new Vector3(-1.00f, 2.98f, 0.62f), new Vector3(0f, 0f, -14f), new Vector3(0.76f, 0.32f, 0.28f), mats.BrassTrim, false);
            CreatePrim(PrimitiveType.Cube, "PulseGloveCuff", parent,
                new Vector3(-1.32f, 2.90f, 0.62f), new Vector3(0f, 0f, -14f), new Vector3(0.22f, 0.36f, 0.30f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Sphere, "PulseGloveCore", parent,
                new Vector3(-0.88f, 3.00f, 0.44f), Vector3.zero, new Vector3(0.26f, 0.26f, 0.18f), mats.CyanEnergy, false);

            // Weapon 2: Rifle de Energia (horizontal center rack, silver receiver + dark barrel + gold stock + cyan core)
            CreatePrim(PrimitiveType.Cube, "RifleBody", parent,
                new Vector3(-0.08f, 2.34f, 0.60f), new Vector3(0f, 0f, 3f), new Vector3(1.52f, 0.24f, 0.18f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cube, "RifleStock", parent,
                new Vector3(-0.92f, 2.24f, 0.60f), new Vector3(0f, 0f, -8f), new Vector3(0.56f, 0.26f, 0.15f), mats.WoodBench, false);
            CreatePrim(PrimitiveType.Cube, "RifleEnergyStrip", parent,
                new Vector3(0.08f, 2.36f, 0.48f), new Vector3(0f, 0f, 3f), new Vector3(0.86f, 0.08f, 0.05f), mats.CyanEnergy, false);
            CreatePrim(PrimitiveType.Cylinder, "RifleBarrel", parent,
                new Vector3(0.92f, 2.40f, 0.60f), new Vector3(0f, 0f, 93f), new Vector3(0.11f, 0.54f, 0.11f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "RifleScope", parent,
                new Vector3(-0.04f, 2.54f, 0.60f), new Vector3(0f, 0f, 3f), new Vector3(0.48f, 0.11f, 0.12f), mats.BrassTrim, false);

            // Weapon 3: Lança Neural (right vertical-diagonal, gold shaft + glowing cyan-opal tip)
            CreatePrim(PrimitiveType.Cylinder, "NeuralSpearShaft", parent,
                new Vector3(1.06f, 2.58f, 0.58f), new Vector3(0f, 0f, -14f), new Vector3(0.095f, 1.32f, 0.095f), mats.BrassTrim, false);
            CreatePrim(PrimitiveType.Cylinder, "NeuralSpearCollar", parent,
                new Vector3(1.30f, 3.55f, 0.58f), new Vector3(0f, 0f, -14f), new Vector3(0.16f, 0.08f, 0.16f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "NeuralSpearTip", parent,
                new Vector3(1.37f, 3.84f, 0.58f), new Vector3(0f, 0f, -14f), new Vector3(0.24f, 0.54f, 0.09f), mats.TealEnergy, false);

            // 2 wooden supply crates strapped in brass flanking left & right
            for (int s = -1; s <= 1; s += 2)
            {
                float cx = s * 2.24f;
                float yaw = s > 0 ? -14f : 18f;
                string suf = s < 0 ? "L" : "R";
                CreatePrim(PrimitiveType.Cube, "SupplyCrate_" + suf, parent,
                    new Vector3(cx, 0.44f, 0.08f), new Vector3(0f, yaw, 0f), new Vector3(0.92f, 0.88f, 0.88f), mats.WoodBench, false);
                CreatePrim(PrimitiveType.Cube, "SupplyCrateBandH_" + suf, parent,
                    new Vector3(cx, 0.44f, 0.08f), new Vector3(0f, yaw, 0f), new Vector3(0.97f, 0.14f, 0.93f), mats.BrassTrim, false);
                CreatePrim(PrimitiveType.Cube, "SupplyCrateBandV_" + suf, parent,
                    new Vector3(cx, 0.44f, 0.08f), new Vector3(0f, yaw, 0f), new Vector3(0.16f, 0.92f, 0.93f), mats.BrassTrim, false);
            }
        }

        private static void BuildRankingTerminalProps(Transform parent, MaterialBank mats)
        {
            // Silver pedestal + tall vertical cyan holographic monolith (3.3 m) with glowing bars & projector beam (03b reference)
            CreatePrim(PrimitiveType.Cube, "TerminalBase", parent,
                new Vector3(0f, 0.72f, 0.1f), Vector3.zero, new Vector3(2.35f, 0.88f, 1.05f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cube, "TerminalTrim", parent,
                new Vector3(0f, 1.18f, 0.1f), Vector3.zero, new Vector3(2.45f, 0.10f, 1.12f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cube, "TerminalLip", parent,
                new Vector3(0f, 1.25f, 0.1f), Vector3.zero, new Vector3(2.25f, 0.06f, 0.92f), mats.Gems[2], false);
            // Upward projector beam connecting console to monolith
            CreatePrim(PrimitiveType.Cube, "ProjectorBeam", parent,
                new Vector3(0f, 1.62f, 0.12f), Vector3.zero, new Vector3(1.85f, 0.72f, 0.28f), mats.HoloCyan, false);

            GameObject screen = new GameObject("HoloDataScreen");
            screen.transform.SetParent(parent, false);
            screen.transform.localPosition = new Vector3(0f, 3.05f, 0.12f);
            screen.transform.localEulerAngles = new Vector3(-6f, 0f, 0f);
            CreatePrim(PrimitiveType.Cube, "ScreenGlass", screen.transform,
                Vector3.zero, Vector3.zero, new Vector3(2.28f, 3.30f, 0.07f), mats.HoloCyan, false);
            CreatePrim(PrimitiveType.Cube, "ScreenFrameTop", screen.transform,
                new Vector3(0f, 1.62f, -0.02f), Vector3.zero, new Vector3(2.38f, 0.10f, 0.10f), mats.TealEnergy, false);
            CreatePrim(PrimitiveType.Cube, "ScreenFrameBot", screen.transform,
                new Vector3(0f, -1.62f, -0.02f), Vector3.zero, new Vector3(2.38f, 0.10f, 0.10f), mats.TealEnergy, false);
            CreatePrim(PrimitiveType.Cube, "ScreenHeaderBar", screen.transform,
                new Vector3(0f, 1.18f, -0.05f), Vector3.zero, new Vector3(1.78f, 0.22f, 0.05f), mats.Gems[2], false);
            for (int b = 0; b < 6; b++)
            {
                float w = 1.72f - b * 0.20f;
                CreatePrim(PrimitiveType.Cube, "DataBar_" + b, screen.transform,
                    new Vector3((w - 1.78f) * 0.5f, 0.72f - b * 0.36f, -0.05f), Vector3.zero,
                    new Vector3(w, 0.15f, 0.05f), (b % 2 == 0) ? mats.Gems[0] : mats.TealEnergy, false);
            }
            AmbientFloatSpin spin = screen.AddComponent<AmbientFloatSpin>();
            spin.SpinSpeedDegPerSec = 0f;
            spin.BobAmplitude = 0.07f;
            spin.BobSpeed = 1.8f;
        }

        private static void BuildTrainingTargetProps(Transform parent, MaterialBank mats)
        {
            // Circular silver emitter pad + tall 3D holographic training dummy (3.1 m tall) with orange-gold torso & chest bullseye rings (03b reference)
            CreatePrim(PrimitiveType.Cylinder, "EmitterBaseSilver", parent,
                new Vector3(0f, 0.45f, 0f), Vector3.zero, new Vector3(2.25f, 0.35f, 2.25f), mats.BrushedSilver, false);
            CreatePrim(PrimitiveType.Cylinder, "EmitterRingSteel", parent,
                new Vector3(0f, 0.84f, 0f), Vector3.zero, new Vector3(1.92f, 0.10f, 1.92f), mats.SteelDark, false);
            CreatePrim(PrimitiveType.Cylinder, "EmitterCore", parent,
                new Vector3(0f, 0.94f, 0f), Vector3.zero, new Vector3(1.42f, 0.055f, 1.42f), mats.HoloOrange, false);

            GameObject dummy = new GameObject("HoloTrainingDummy");
            dummy.transform.SetParent(parent, false);
            dummy.transform.localPosition = new Vector3(0f, 1.12f, 0f);

            // Hover cone tapering up from emitter (total height reaching ~3.1 m above ground!)
            CreatePrim(PrimitiveType.Cylinder, "DummyHoverCone", dummy.transform,
                new Vector3(0f, 0.52f, 0f), Vector3.zero, new Vector3(0.55f, 0.52f, 0.55f), mats.HoloCyan, false);
            CreatePrim(PrimitiveType.Cylinder, "DummyWaistRing", dummy.transform,
                new Vector3(0f, 1.02f, 0f), Vector3.zero, new Vector3(1.10f, 0.06f, 1.10f), mats.HoloOrange, false);

            // Broad orange-gold emissive torso + shoulder pads + head
            CreatePrim(PrimitiveType.Capsule, "DummyTorso", dummy.transform,
                new Vector3(0f, 1.56f, 0f), Vector3.zero, new Vector3(1.18f, 0.62f, 0.72f), mats.HoloOrange, false);
            CreatePrim(PrimitiveType.Sphere, "DummyShoulderL", dummy.transform,
                new Vector3(-0.78f, 1.88f, 0f), Vector3.zero, new Vector3(0.48f, 0.44f, 0.48f), mats.DangerOrange, false);
            CreatePrim(PrimitiveType.Sphere, "DummyShoulderR", dummy.transform,
                new Vector3(0.78f, 1.88f, 0f), Vector3.zero, new Vector3(0.48f, 0.44f, 0.48f), mats.DangerOrange, false);
            CreatePrim(PrimitiveType.Sphere, "DummyHead", dummy.transform,
                new Vector3(0f, 2.48f, 0f), Vector3.zero, new Vector3(0.68f, 0.72f, 0.64f), mats.HoloOrange, false);
            CreatePrim(PrimitiveType.Cylinder, "DummyHeadHalo", dummy.transform,
                new Vector3(0f, 2.52f, 0f), Vector3.zero, new Vector3(0.92f, 0.03f, 0.92f), mats.DangerOrange, false);

            // Concentric bright bullseye rings on front (-Z) & rear (+Z) chest
            for (int side = -1; side <= 1; side += 2)
            {
                float cz = side * 0.40f;
                string suf = side < 0 ? "F" : "B";
                CreatePrim(PrimitiveType.Cylinder, "TargetOuter_" + suf, dummy.transform,
                    new Vector3(0f, 1.62f, cz), new Vector3(90f, 0f, 0f), new Vector3(1.12f, 0.03f, 1.12f), mats.DangerOrange, false);
                CreatePrim(PrimitiveType.Cylinder, "TargetMid_" + suf, dummy.transform,
                    new Vector3(0f, 1.62f, cz + side * 0.03f), new Vector3(90f, 0f, 0f), new Vector3(0.74f, 0.03f, 0.74f), mats.FlameMid, false);
                CreatePrim(PrimitiveType.Cylinder, "TargetBullseye_" + suf, dummy.transform,
                    new Vector3(0f, 1.62f, cz + side * 0.06f), new Vector3(90f, 0f, 0f), new Vector3(0.36f, 0.035f, 0.36f), mats.FireCore, false);
            }

            AmbientFloatSpin spin = dummy.AddComponent<AmbientFloatSpin>();
            spin.SpinSpeedDegPerSec = 24f;
            spin.BobAmplitude = 0.09f;
            spin.BobSpeed = 2.0f;
        }

        private static void BuildDecorativeGateArch(Transform parent, Vector3 pos, EnvironmentMeshBank envMeshes, MaterialBank mats)
        {
            GameObject arch = new GameObject("DecorativeGateMarker_Z0");
            arch.transform.SetParent(parent, false);
            arch.transform.position = pos;

            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "L" : "R";
                float px = s * 4.55f;
                CreatePrim(PrimitiveType.Cube, "PillarBaseSteel_" + side, arch.transform,
                    new Vector3(px, 0.28f, 0f), new Vector3(0f, 0f, -s * 4f), new Vector3(1.22f, 0.62f, 1.38f), mats.SteelDark, false);
                CreatePrim(PrimitiveType.Cube, "PillarBaseSilver_" + side, arch.transform,
                    new Vector3(px, 0.62f, 0f), new Vector3(0f, 0f, -s * 4f), new Vector3(1.08f, 0.24f, 1.22f), mats.BrushedSilver, false);
                CreatePrim(PrimitiveType.Cube, "GateMarkerPost_" + side, arch.transform,
                    new Vector3(s * 6.80f, 0.52f, 0f), new Vector3(0f, 0f, -s * 6f), new Vector3(0.54f, 1.04f, 0.66f), mats.BrushedSilver, false);
            }
            CreateMeshGo("SleekDecoArchBody", arch.transform, envMeshes.SleekGateArch, mats.BrushedSilver,
                Vector3.zero, Vector3.zero, Vector3.one);
            CreateMeshGo("SleekDecoArchTeal", arch.transform, envMeshes.SleekGateArch, mats.TealEnergy,
                new Vector3(0f, -0.06f, 0f), Vector3.zero, new Vector3(0.962f, 0.962f, 1.18f));
            CreatePrim(PrimitiveType.Cube, "ThresholdGlow", arch.transform, new Vector3(0f, 0.03f, 0f), Vector3.zero, new Vector3(8.4f, 0.05f, 0.8f), mats.TealEnergy, false);
        }

        private static void BuildScenicBridge(Transform parent, float z, EnvironmentMeshBank envMeshes, MaterialBank mats)
        {
            float cx = ChronoMeshFactory.SampleEra1RiverCenterX(z);
            float hw = ChronoMeshFactory.SampleEra1RiverHalfWidth(z);
            float halfSpan = hw + 1.15f;

            GameObject bridge = new GameObject("ScenicWoodBridge_Z18");
            bridge.transform.SetParent(parent, false);
            bridge.transform.position = new Vector3(cx, 0.08f, z);

            // 8 parallel lashed cylindrical logs (Mat_WoodLogs) spanning exact sinuous river channel
            const int logCount = 8;
            for (int i = 0; i < logCount; i++)
            {
                float lz = Mathf.Lerp(-2.1f, 2.1f, i / (float)(logCount - 1));
                CreatePrim(PrimitiveType.Cylinder, "BridgeLog_" + i, bridge.transform,
                    new Vector3(0f, 0f, lz), new Vector3(0f, 0f, 90f),
                    new Vector3(0.52f, halfSpan, 0.52f), mats.WoodLogs, false);
            }
            // Cross stringers & rope lashings binding the 8 logs
            for (float x = -halfSpan * 0.72f; x <= halfSpan * 0.72f + 0.01f; x += halfSpan * 0.48f)
            {
                CreatePrim(PrimitiveType.Cube, "LashRopeTop_" + x.ToString("F1"), bridge.transform,
                    new Vector3(x, 0.25f, 0f), Vector3.zero, new Vector3(0.18f, 0.10f, 4.75f), mats.RopeGold, false);
                CreatePrim(PrimitiveType.Cylinder, "SupportLog_" + x.ToString("F1"), bridge.transform,
                    new Vector3(x, -0.32f, 0f), new Vector3(90f, 0f, 0f), new Vector3(0.42f, 2.5f, 0.42f), mats.WoodLogs, false);
            }
            // Rustic wooden handrail + palisade posts
            CreatePrim(PrimitiveType.Cylinder, "RailN", bridge.transform, new Vector3(0f, 0.88f, 2.25f), new Vector3(0f, 0f, 90f), new Vector3(0.22f, halfSpan - 0.1f, 0.22f), mats.WoodLogs, false);
            CreatePrim(PrimitiveType.Cylinder, "RailS", bridge.transform, new Vector3(0f, 0.88f, -2.25f), new Vector3(0f, 0f, 90f), new Vector3(0.22f, halfSpan - 0.1f, 0.22f), mats.WoodLogs, false);
            for (int p = 0; p < 5; p++)
            {
                float x = Mathf.Lerp(-halfSpan * 0.86f, halfSpan * 0.86f, p / 4f);
                CreateMeshGo("PostN_" + p, bridge.transform, envMeshes.PalisadePost, mats.WoodLogs,
                    new Vector3(x, -0.10f, 2.25f), new Vector3(0f, x * 24f, 0f), new Vector3(1.1f, 1.35f, 1.1f));
                CreateMeshGo("PostS_" + p, bridge.transform, envMeshes.PalisadePost, mats.WoodLogs,
                    new Vector3(x, -0.10f, -2.25f), new Vector3(0f, x * 24f, 0f), new Vector3(1.1f, 1.35f, 1.1f));
                CreatePrim(PrimitiveType.Cylinder, "PostRopeN_" + p, bridge.transform,
                    new Vector3(x, 0.88f, 2.25f), Vector3.zero, new Vector3(0.36f, 0.09f, 0.36f), mats.RopeGold, false);
                CreatePrim(PrimitiveType.Cylinder, "PostRopeS_" + p, bridge.transform,
                    new Vector3(x, 0.88f, -2.25f), Vector3.zero, new Vector3(0.36f, 0.09f, 0.36f), mats.RopeGold, false);
            }
            // Bank abutment rocks grounding both ends cleanly onto the real sinuous river banks (E=-7.09, W=-16.16)
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "W" : "E";
                CreateMeshGo("BridgeAbutRockN_" + side, bridge.transform, envMeshes.RockB, mats.RockMossy,
                    new Vector3(s * (hw + 0.85f), -0.22f, 2.55f), new Vector3(0f, s > 0 ? 40f : 210f, 0f), new Vector3(0.95f, 0.56f, 0.88f));
                CreateMeshGo("BridgeAbutRockS_" + side, bridge.transform, envMeshes.RockA, mats.RockMossy,
                    new Vector3(s * (hw + 0.90f), -0.24f, -2.55f), new Vector3(0f, s > 0 ? 125f : 310f, 0f), new Vector3(0.88f, 0.62f, 0.84f));
            }
        }

        private static void SpawnCliffSkirtRun(
            Transform parent,
            string name,
            float xPos,
            float zStart,
            float zEnd,
            EnvironmentMeshBank envMeshes,
            MaterialBank mats,
            int seed)
        {
            float span = zEnd - zStart;
            if (span <= 0.4f) return;

            GameObject group = new GameObject(name);
            group.transform.SetParent(parent, false);
            System.Random sRng = new System.Random(seed);

            // OrganicCliffSkirt spans Z in [-5, +5] (10 m); denser overlap + zero jitterX closes vertical shadow seams (Onda A6)
            const float moduleLen = 10f;
            int count = Mathf.Max(1, Mathf.CeilToInt(span / 6.5f));
            float segLen = span / count;
            float zScale = (segLen + (count > 1 ? 1.10f : 0f)) / moduleLen;
            for (int i = 0; i < count; i++)
            {
                float cz = zStart + (i + 0.5f) * segLen;
                float centerZ = cz;
                float clampedScale = zScale;
                // Keep exact [zStart, zEnd] outer bounds clear of ramps while overlapping neighboring cliff modules (+0.65 m)
                if (count == 1)
                {
                    clampedScale = Mathf.Max(0.1f, span / moduleLen);
                }
                else if (i == 0)
                {
                    float modHalf = Mathf.Min((segLen + 0.65f) * 0.5f, span * 0.5f);
                    centerZ = zStart + modHalf;
                    clampedScale = Mathf.Max(0.1f, (modHalf * 2f) / moduleLen);
                }
                else if (i == count - 1)
                {
                    float modHalf = Mathf.Min((segLen + 0.65f) * 0.5f, span * 0.5f);
                    centerZ = zEnd - modHalf;
                    clampedScale = Mathf.Max(0.1f, (modHalf * 2f) / moduleLen);
                }
                float c2Dist = Mathf.Abs(centerZ - 38f);
                float c2Factor = c2Dist < 11.0f ? (0.5f + 0.5f * Mathf.Cos((c2Dist / 11.0f) * Mathf.PI)) : 0f;
                float segX = Mathf.Lerp(xPos, 7.28f, c2Factor);
                float segScaleX = Mathf.Lerp(1.02f, 0.68f, c2Factor);
                CreateMeshGo("SkirtMod_" + i, group.transform, envMeshes.OrganicCliffSkirt, mats.Era1Cliff,
                    new Vector3(segX, 0f, centerZ),
                    Vector3.zero,
                    new Vector3(segScaleX, 1.04f, clampedScale));
            }

            if (zStart < 38f && zEnd > 38f)
            {
                // Soften both shoulders of the C2 cliff cove (~4.1 m > 2.5 m from C2 center)
                CreateMeshGo("C2CoveStone_S", group.transform, envMeshes.RockB, mats.RockMossy,
                    new Vector3(6.65f, -0.04f, 34.6f), new Vector3(0f, 32f, 0f), new Vector3(0.58f, 0.42f, 0.58f));
                CreateMeshGo("C2CoveFern_S", group.transform, envMeshes.FernCluster, mats.FoliageSunBright,
                    new Vector3(6.48f, -0.02f, 34.2f), new Vector3(0f, 118f, 0f), Vector3.one * 0.52f);
                CreateMeshGo("C2CoveStone_N", group.transform, envMeshes.RockA, mats.RockMossy,
                    new Vector3(6.58f, -0.04f, 41.3f), new Vector3(0f, 165f, 0f), new Vector3(0.56f, 0.40f, 0.56f));
                CreateMeshGo("C2CoveFern_N", group.transform, envMeshes.FernCluster, mats.FoliageMid,
                    new Vector3(6.42f, -0.02f, 41.7f), new Vector3(0f, 240f, 0f), Vector3.one * 0.50f);
            }

            // Stratified cliff buttresses & ledge foliage reinforcing +1.5 m volume (skipping C2 window Z=34.5..41.5!)
            for (float bz = zStart + 2.2f; bz <= zEnd - 2.0f; bz += 4.4f)
            {
                if (bz > 34.5f && bz < 41.5f) continue;
                CreateMeshGo("CliffButtress_" + (int)bz, group.transform, (sRng.NextDouble() > 0.5) ? envMeshes.RockA : envMeshes.RockB, mats.Era1Cliff,
                    new Vector3(xPos - 0.56f + (float)(sRng.NextDouble() * 0.16 - 0.08), -0.08f, bz),
                    new Vector3(0f, (float)sRng.NextDouble() * 360f, (float)(sRng.NextDouble() * 8.0 - 4.0)),
                    new Vector3(0.76f + (float)sRng.NextDouble() * 0.24f, 0.92f + (float)sRng.NextDouble() * 0.42f, 1.05f + (float)sRng.NextDouble() * 0.35f));
                if (sRng.NextDouble() > 0.40)
                {
                    CreateMeshGo("CliffMidFern_" + (int)bz, group.transform, envMeshes.FernCluster,
                        (sRng.NextDouble() > 0.5) ? mats.FoliageSunBright : mats.FoliageMid,
                        new Vector3(xPos - 0.42f, 0.88f, bz + 0.9f),
                        new Vector3(0f, (float)sRng.NextDouble() * 360f, 0f),
                        Vector3.one * (0.48f + (float)sRng.NextDouble() * 0.18f));
                }
            }

            // Reinforce cliff base & crest with organic boulders, bushes & ferns (avoiding C2 at Z=34..42!)
            for (float rz = zStart + 2.4f; rz <= zEnd - 2.0f; rz += 5.4f)
            {
                bool nearC2 = (rz > 34.0f && rz < 42.0f);
                if (!nearC2)
                {
                    CreateMeshGo("CliffBaseRock_" + (int)rz, group.transform, (sRng.NextDouble() > 0.45) ? envMeshes.RockB : envMeshes.RockA, mats.RockMossy,
                        new Vector3(xPos - 1.05f + (float)(sRng.NextDouble() * 0.32 - 0.16), -0.08f, rz),
                        new Vector3(0f, (float)sRng.NextDouble() * 360f, 0f),
                        new Vector3(0.72f + (float)sRng.NextDouble() * 0.30f, 0.48f + (float)sRng.NextDouble() * 0.24f, 0.68f));
                    if (sRng.NextDouble() > 0.35)
                    {
                        CreateMeshGo("CliffBaseFern_" + (int)rz, group.transform, (sRng.NextDouble() > 0.5) ? envMeshes.FernCluster : envMeshes.BushCluster,
                            (sRng.NextDouble() > 0.5) ? mats.FoliageSunBright : mats.BushDeep,
                            new Vector3(xPos - 1.18f, -0.02f, rz + 1.4f),
                            new Vector3(0f, (float)sRng.NextDouble() * 360f, 0f),
                            Vector3.one * (0.64f + (float)sRng.NextDouble() * 0.28f));
                    }
                }
                if (sRng.NextDouble() > 0.30)
                {
                    CreateMeshGo("CliffTopBush_" + (int)rz, group.transform, (sRng.NextDouble() > 0.4) ? envMeshes.BushCluster : envMeshes.FernCluster,
                        (sRng.NextDouble() > 0.5) ? mats.BushBright : mats.FoliageMid,
                        new Vector3(xPos + 0.15f + (float)(sRng.NextDouble() * 0.45), 1.44f, rz + 0.8f),
                        new Vector3(0f, (float)sRng.NextDouble() * 360f, 0f),
                        Vector3.one * (0.68f + (float)sRng.NextDouble() * 0.32f));
                }
            }
        }

        private static void SpawnPalisadeRun(
            Transform parent,
            string name,
            float xPos,
            float zStart,
            float zEnd,
            float spacing,
            EnvironmentMeshBank envMeshes,
            MaterialBank mats,
            int seed,
            float baseY = 0f)
        {
            GameObject group = new GameObject(name);
            group.transform.SetParent(parent, false);
            System.Random pRng = new System.Random(seed);

            float len = zEnd - zStart;
            int count = Mathf.Max(2, Mathf.FloorToInt(len / spacing) + 1);
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)(count - 1);
                float z = Mathf.Lerp(zStart, zEnd, t);
                float h = 1.65f + (float)pRng.NextDouble() * 0.65f;
                float tiltX = (float)(pRng.NextDouble() * 8.0 - 4.0);
                float tiltZ = (float)(pRng.NextDouble() * 8.0 - 4.0);
                CreateMeshGo("Stake_" + i, group.transform, envMeshes.PalisadePost, mats.WoodLogs,
                    new Vector3(xPos + (float)(pRng.NextDouble() * 0.16 - 0.08), baseY - 0.05f, z),
                    new Vector3(tiltX, (float)pRng.NextDouble() * 360f, tiltZ),
                    new Vector3(1.12f, h, 1.12f));

                if (i % 6 == 2)
                {
                    CreateMeshGo("BaseBoulder_" + i, group.transform, envMeshes.RockB, mats.RockMossy,
                        new Vector3(xPos + (xPos < 0f ? -0.35f : 0.35f), baseY - 0.08f, z),
                        new Vector3(0f, (float)pRng.NextDouble() * 360f, 0f),
                        new Vector3(0.76f, 0.72f, 0.72f));
                }
            }

            // Horizontal rope lashings tying the stakes together
            CreatePrim(PrimitiveType.Cube, "RopeTop", group.transform,
                new Vector3(xPos, baseY + 1.12f, (zStart + zEnd) * 0.5f), Vector3.zero,
                new Vector3(0.32f, 0.10f, len), mats.RopeGold, false);
            CreatePrim(PrimitiveType.Cube, "RopeLow", group.transform,
                new Vector3(xPos, baseY + 0.56f, (zStart + zEnd) * 0.5f), Vector3.zero,
                new Vector3(0.32f, 0.10f, len), mats.RopeGold, false);
        }

        private static void SpawnCaveProp(
            Transform parent,
            string name,
            Vector3 pos,
            Vector3 euler,
            Vector3 scale,
            EnvironmentMeshBank envMeshes,
            MaterialBank mats,
            bool withCampfire,
            bool withInteriorLight = false)
        {
            GameObject cave = new GameObject(name);
            cave.transform.SetParent(parent, false);
            cave.transform.position = pos;
            cave.transform.localEulerAngles = euler;
            cave.transform.localScale = scale;

            // True 3D vaulted rock cave tunnel (4.5 m deep, closed rocky dome rear — deep recessed contrast!)
            CreateMeshGo("CaveArchMesh", cave.transform, envMeshes.CaveArch, mats.Era1Cliff,
                Vector3.zero, Vector3.zero, Vector3.one);
            // Deep recessed interior dark vault shell for crisp readable silhouette contrast against sunlit limestone
            CreateMeshGo("CaveInteriorShadow", cave.transform, envMeshes.CaveArch, mats.CaveDark,
                new Vector3(0f, -0.05f, 1.35f), Vector3.zero, new Vector3(0.76f, 0.78f, 0.68f));
            // Compacted dirt apron drawing the eye into the cave mouth
            CreatePrim(PrimitiveType.Cylinder, "CaveMouthApron", cave.transform,
                new Vector3(0f, 0.04f, -1.85f), Vector3.zero, new Vector3(5.8f, 0.08f, 3.6f), mats.DirtRamp, false);

            // Organic mossy boulders, crown shrubs & ferns framing cave entrance
            CreateMeshGo("CaveMouthRockL", cave.transform, envMeshes.RockA, mats.RockMossy,
                new Vector3(-3.85f, -0.10f, -1.65f), new Vector3(0f, 28f, 0f), new Vector3(1.18f, 1.08f, 1.12f));
            CreateMeshGo("CaveMouthRockR", cave.transform, envMeshes.RockB, mats.RockMossy,
                new Vector3(3.95f, -0.08f, -1.55f), new Vector3(0f, 195f, 0f), new Vector3(1.24f, 0.92f, 1.10f));
            CreateMeshGo("CaveCrownBushL", cave.transform, envMeshes.BushCluster, mats.BushDeep,
                new Vector3(-2.1f, 4.35f, 0.8f), new Vector3(0f, 35f, 0f), Vector3.one * 0.92f);
            CreateMeshGo("CaveCrownBushR", cave.transform, envMeshes.BushCluster, mats.BushBright,
                new Vector3(2.2f, 4.25f, 1.0f), new Vector3(0f, 205f, 0f), Vector3.one * 0.86f);
            CreateMeshGo("CaveMouthFernL", cave.transform, envMeshes.FernCluster, mats.FoliageSunBright,
                new Vector3(-3.25f, -0.02f, -2.55f), new Vector3(0f, 45f, 0f), Vector3.one * 0.98f);
            CreateMeshGo("CaveMouthFernR", cave.transform, envMeshes.FernCluster, mats.FoliageMid,
                new Vector3(3.35f, -0.02f, -2.35f), new Vector3(0f, 140f, 0f), Vector3.one * 0.95f);

            if (withInteriorLight)
            {
                // Soft deep amber ember accent far inside the tunnel so cave mouth stays richly shadowed
                GameObject caveLightGo = new GameObject("CaveInteriorGlow");
                caveLightGo.transform.SetParent(cave.transform, false);
                caveLightGo.transform.localPosition = new Vector3(0f, 1.55f, 3.10f);
                Light cl = caveLightGo.AddComponent<Light>();
                cl.type = LightType.Point;
                cl.color = Hex("#FF8E32");
                cl.intensity = 0.55f;
                cl.range = 5.5f;
                cl.shadows = LightShadows.None;
            }

            if (withCampfire)
            {
                // Small welcoming prehistoric campfire outside cave mouth using StylizedFire shader
                GameObject fire = new GameObject("CaveCampfire");
                fire.transform.SetParent(cave.transform, false);
                fire.transform.localPosition = new Vector3(0f, 0.05f, -3.55f);
                // Ring of 8 warm limestone rocks + 3 crossed logs (no flat mossy green cylinder under fire!)
                for (int ri = 0; ri < 8; ri++)
                {
                    float ang = (ri / 8f) * Mathf.PI * 2f + 0.18f;
                    float rx = Mathf.Cos(ang) * 0.86f;
                    float rz = Mathf.Sin(ang) * 0.86f;
                    float sVar = (ri % 3 == 0) ? 0.52f : ((ri % 2 == 0) ? 0.46f : 0.42f);
                    float yVar = (ri % 3 == 0) ? 0.34f : ((ri % 2 == 0) ? 0.28f : 0.24f);
                    CreateMeshGo("FireRingStone_" + ri, fire.transform,
                        (ri % 2 == 0) ? envMeshes.RockB : envMeshes.RockA, mats.RockWarm,
                        new Vector3(rx, 0.04f, rz),
                        new Vector3(0f, ang * Mathf.Rad2Deg + ri * 37f, 0f),
                        new Vector3(sVar, yVar, sVar * 0.92f));
                }
                for (int li = 0; li < 3; li++)
                {
                    float lAng = li * 120f + 18f;
                    float rad = lAng * Mathf.Deg2Rad;
                    CreatePrim(PrimitiveType.Cylinder, "FireCrossLog_" + li, fire.transform,
                        new Vector3(Mathf.Cos(rad) * 0.18f, 0.26f, Mathf.Sin(rad) * 0.18f),
                        new Vector3(62f, -lAng + 90f, 0f),
                        new Vector3(0.14f, 0.56f, 0.14f), mats.WoodLogs, false);
                }
                CreatePrim(PrimitiveType.Cylinder, "EmberBed", fire.transform,
                    new Vector3(0f, 0.18f, 0f), Vector3.zero, new Vector3(1.18f, 0.07f, 1.18f), mats.EmberPit, false);
                CreateMeshGo("FlameOuter", fire.transform, envMeshes.FlameTongue, mats.FlameStylizedOuter,
                    new Vector3(0f, 0.16f, 0f), Vector3.zero, new Vector3(0.72f, 1.48f, 0.72f));
                CreateMeshGo("FlameInner", fire.transform, envMeshes.FlameTongue, mats.FlameStylizedMain,
                    new Vector3(0f, 0.20f, 0f), new Vector3(0f, 55f, 0f), new Vector3(0.42f, 0.96f, 0.42f));
                AddBonfireParticles(fire.transform, new Vector3(0f, 0.48f, 0f), mats.ParticleAdditive, mats.ParticleAlpha);

                // Short wooden palisade fences flanking cave approach
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int k = 0; k < 4; k++)
                    {
                        CreateMeshGo("CaveStake_" + s + "_" + k, cave.transform, envMeshes.PalisadePost, mats.WoodLogs,
                            new Vector3(s * (3.6f + k * 0.55f), 0f, -2.5f - k * 0.32f),
                            new Vector3(0f, k * 45f, s * 4f), new Vector3(1.05f, 1.65f + (k % 2) * 0.28f, 1.05f));
                    }
                }
            }
        }

        private static void SpawnTowerUpgrades(Transform towerRoot, string towerId, EnvironmentMeshBank envMeshes, MaterialBank mats)
        {
            if (towerId == "T2" || towerId == "T3")
            {
                // Secondary torch stakes flanking the tower front
                for (int s = -1; s <= 1; s += 2)
                {
                    GameObject torch = new GameObject("TorchStake_" + (s < 0 ? "L" : "R"));
                    torch.transform.SetParent(towerRoot, false);
                    torch.transform.localPosition = new Vector3(s * 2.95f, 0f, -2.65f);
                    CreateMeshGo("Post", torch.transform, envMeshes.PalisadePost, mats.WoodLogs,
                        Vector3.zero, Vector3.zero, new Vector3(0.85f, 2.25f, 0.85f));
                    CreatePrim(PrimitiveType.Cylinder, "Bowl", torch.transform,
                        new Vector3(0f, 2.18f, 0f), Vector3.zero, new Vector3(0.55f, 0.16f, 0.55f), mats.EmberPit, false);
                    CreateMeshGo("Flame", torch.transform, envMeshes.FlameTongue, mats.FlameStylizedMain,
                        new Vector3(0f, 2.22f, 0f), new Vector3(0f, s * 35f, 0f), new Vector3(0.45f, 0.98f, 0.45f));
                }
            }

            if (towerId == "T3")
            {
                // 2 iconic orange/gold tribal banners flanking T3 front (01b reference)
                for (int s = -1; s <= 1; s += 2)
                {
                    GameObject banner = new GameObject("TribalBanner_" + (s < 0 ? "L" : "R"));
                    banner.transform.SetParent(towerRoot, false);
                    banner.transform.localPosition = new Vector3(s * 3.35f, 0f, -2.25f);
                    banner.transform.localEulerAngles = new Vector3(0f, s * 16f, 0f);
                    CreateMeshGo("Mast", banner.transform, envMeshes.PalisadePost, mats.WoodLogs,
                        Vector3.zero, Vector3.zero, new Vector3(0.75f, 4.35f, 0.75f));
                    CreatePrim(PrimitiveType.Cylinder, "CrossBar", banner.transform,
                        new Vector3(0f, 3.65f, -0.18f), new Vector3(0f, 0f, 90f), new Vector3(0.14f, 0.68f, 0.14f), mats.WoodLogs, false);
                    CreatePrim(PrimitiveType.Cube, "Cloth", banner.transform,
                        new Vector3(0f, 2.75f, -0.22f), Vector3.zero, new Vector3(1.12f, 1.72f, 0.08f), mats.BannerOrange, false);
                    CreatePrim(PrimitiveType.Cube, "GoldBandTop", banner.transform,
                        new Vector3(0f, 3.45f, -0.27f), Vector3.zero, new Vector3(1.14f, 0.16f, 0.04f), mats.GoldTrim, false);
                    CreatePrim(PrimitiveType.Cube, "GoldEmblem", banner.transform,
                        new Vector3(0f, 2.78f, -0.27f), new Vector3(0f, 0f, 45f), new Vector3(0.46f, 0.46f, 0.04f), mats.GoldTrim, false);
                    CreatePrim(PrimitiveType.Cube, "GoldBandBot", banner.transform,
                        new Vector3(0f, 2.02f, -0.27f), Vector3.zero, new Vector3(1.14f, 0.18f, 0.04f), mats.GoldTrim, false);
                }
            }
        }

        private static void BuildUgaBossPlaceholder(
            Transform parent,
            Vector3 pos,
            EnvironmentMeshBank envMeshes,
            MaterialBank mats,
            TMP_FontAsset displayFont)
        {
            GameObject uga = new GameObject("BossPlaceholder_Uga");
            uga.transform.SetParent(parent, false);
            uga.transform.position = pos;

            // Grounded stone dais pad under Uga
            CreatePrim(PrimitiveType.Cylinder, "UgaDais", uga.transform,
                new Vector3(0f, 0.18f, 0f), Vector3.zero, new Vector3(4.2f, 0.18f, 3.8f), mats.ArenaStone, true);

            // Broad bronzed build matching 04-lider-uga.png (#B87D52)
            CreatePrim(PrimitiveType.Capsule, "UgaLegL", uga.transform, new Vector3(-0.62f, 1.15f, 0f), Vector3.zero, new Vector3(0.72f, 0.85f, 0.72f), mats.SkinUga, false);
            CreatePrim(PrimitiveType.Capsule, "UgaLegR", uga.transform, new Vector3(0.62f, 1.15f, 0f), Vector3.zero, new Vector3(0.72f, 0.85f, 0.72f), mats.SkinUga, false);
            // Dark fur loin skirt + rope belt
            CreatePrim(PrimitiveType.Cylinder, "UgaFurSkirt", uga.transform, new Vector3(0f, 1.85f, 0f), Vector3.zero, new Vector3(2.15f, 0.52f, 1.72f), mats.UgaFurDark, false);
            CreatePrim(PrimitiveType.Cylinder, "UgaRopeBelt", uga.transform, new Vector3(0f, 2.30f, 0f), Vector3.zero, new Vector3(2.05f, 0.12f, 1.62f), mats.RopeGold, false);
            // Broad muscular chest & arms
            CreatePrim(PrimitiveType.Capsule, "UgaTorso", uga.transform, new Vector3(0f, 3.35f, 0f), Vector3.zero, new Vector3(2.25f, 1.35f, 1.65f), mats.SkinUga, true);
            CreatePrim(PrimitiveType.Capsule, "UgaArmL", uga.transform, new Vector3(-1.42f, 3.25f, -0.18f), new Vector3(22f, 0f, 24f), new Vector3(0.68f, 1.05f, 0.68f), mats.SkinUga, false);
            CreatePrim(PrimitiveType.Capsule, "UgaArmR", uga.transform, new Vector3(1.42f, 3.15f, -0.22f), new Vector3(-18f, 0f, -20f), new Vector3(0.68f, 1.05f, 0.68f), mats.SkinUga, false);
            CreatePrim(PrimitiveType.Cylinder, "WristWrapL", uga.transform, new Vector3(-1.62f, 2.68f, -0.36f), new Vector3(22f, 0f, 24f), new Vector3(0.56f, 0.24f, 0.56f), mats.RopeGold, false);
            CreatePrim(PrimitiveType.Cylinder, "WristWrapR", uga.transform, new Vector3(1.62f, 2.55f, -0.12f), new Vector3(-18f, 0f, -20f), new Vector3(0.56f, 0.24f, 0.56f), mats.RopeGold, false);

            // Spotted/painted fur pelt draped across right shoulder (viewer's left/right per 04-lider-uga)
            CreatePrim(PrimitiveType.Sphere, "UgaShoulderPelt", uga.transform, new Vector3(1.05f, 4.18f, 0.08f), new Vector3(8f, 0f, -26f), new Vector3(1.38f, 0.72f, 1.48f), mats.UgaPelt, false);
            CreatePrim(PrimitiveType.Cube, "UgaPeltBackDrape", uga.transform, new Vector3(0.88f, 3.55f, 0.68f), new Vector3(16f, 0f, -14f), new Vector3(1.25f, 1.45f, 0.36f), mats.UgaPelt, false);

            // Fang necklace across chest
            for (int f = -2; f <= 2; f++)
            {
                float ang = f * 22f * Mathf.Deg2Rad;
                CreatePrim(PrimitiveType.Cylinder, "NeckFang_" + f, uga.transform,
                    new Vector3(Mathf.Sin(ang) * 0.76f, 4.02f - Mathf.Abs(f) * 0.06f, -Mathf.Cos(ang) * 0.84f),
                    new Vector3(26f, 0f, -f * 18f), new Vector3(0.11f, 0.22f, 0.11f), mats.BoneWhite, false);
            }

            // Head, fierce dark beard, hair mane & top bun with white bone pin!
            CreatePrim(PrimitiveType.Sphere, "UgaHead", uga.transform, new Vector3(0f, 4.92f, -0.08f), Vector3.zero, new Vector3(1.36f, 1.38f, 1.30f), mats.SkinUga, false);
            CreatePrim(PrimitiveType.Sphere, "UgaHairBack", uga.transform, new Vector3(0f, 5.02f, 0.34f), Vector3.zero, new Vector3(1.52f, 1.50f, 1.15f), mats.UgaHair, false);
            CreatePrim(PrimitiveType.Sphere, "UgaBeard", uga.transform, new Vector3(0f, 4.48f, -0.45f), Vector3.zero, new Vector3(1.18f, 0.78f, 0.82f), mats.UgaHair, false);
            CreatePrim(PrimitiveType.Cube, "UgaBrow", uga.transform, new Vector3(0f, 5.18f, -0.66f), Vector3.zero, new Vector3(0.92f, 0.16f, 0.24f), mats.UgaHair, false);
            CreatePrim(PrimitiveType.Sphere, "UgaHairBun", uga.transform, new Vector3(0f, 5.68f, 0.22f), Vector3.zero, new Vector3(0.62f, 0.52f, 0.62f), mats.UgaHair, false);
            // Iconic white bone stuck through the bun!
            CreatePrim(PrimitiveType.Cylinder, "UgaBunBone", uga.transform, new Vector3(0f, 5.72f, 0.22f), new Vector3(0f, 0f, 76f), new Vector3(0.14f, 0.62f, 0.14f), mats.BoneWhite, false);
            CreatePrim(PrimitiveType.Sphere, "UgaBunBoneEndL", uga.transform, new Vector3(-0.62f, 5.87f, 0.22f), Vector3.zero, new Vector3(0.24f, 0.24f, 0.24f), mats.BoneWhite, false);
            CreatePrim(PrimitiveType.Sphere, "UgaBunBoneEndR", uga.transform, new Vector3(0.62f, 5.57f, 0.22f), Vector3.zero, new Vector3(0.24f, 0.24f, 0.24f), mats.BoneWhite, false);

            // Multi-submesh tribal club (envMeshes.UgaClub: wood, stone blade, rope lashings) in right hand!
            GameObject clubGo = new GameObject("UgaClub");
            clubGo.transform.SetParent(uga.transform, false);
            clubGo.transform.localPosition = new Vector3(1.88f, 2.35f, -0.35f);
            clubGo.transform.localEulerAngles = new Vector3(24f, -12f, -26f);
            clubGo.transform.localScale = Vector3.one * 1.48f;
            MeshFilter cf = clubGo.AddComponent<MeshFilter>();
            cf.sharedMesh = envMeshes.UgaClub;
            MeshRenderer cr = clubGo.AddComponent<MeshRenderer>();
            cr.sharedMaterials = new[] { mats.WoodLogs, mats.RockWarm, mats.RopeGold };

            // Stone thrown in left hand (04-lider-uga signature!)
            CreateMeshGo("UgaThrownStone", uga.transform, envMeshes.RockB, mats.RockWarm,
                new Vector3(-1.82f, 2.35f, -0.62f), new Vector3(15f, 30f, 20f), new Vector3(0.42f, 0.62f, 0.44f));

            CreateFramedWorldLabel(uga.transform, "UGA · CHEFE", new Vector3(3.85f, 2.85f, -0.40f),
                Hex("#FF8A4C"), Hex("#FFD56B"), 4.6f, displayFont, mats, 84f, false, true);
        }

        private static void CreateFlankSegment(Transform parent, string name, float xMin, float xMax, float zMin, float zMax, float topY, Material mat, Material topCapMat = null, bool isRampBack = false)
        {
            float sx = xMax - xMin;
            float sz = zMax - zMin;
            float height = topY + 0.5f; // extends cleanly down to Y=-0.5
            GameObject seg = CreatePrim(PrimitiveType.Cube, name, parent,
                new Vector3((xMin + xMax) * 0.5f, topY - height * 0.5f, (zMin + zMax) * 0.5f),
                Vector3.zero,
                new Vector3(sx, height, sz),
                mat, true);
            seg.layer = LayerElevatedFlank;

            // Seamless sibling Quad (never child of scaled cube!) matching Ramp_RP1..3 world-space Era1Ground shader (Onda A6)
            if (topCapMat != null)
            {
                float capMinX = isRampBack ? (xMin - 0.04f) : (xMin + 0.12f);
                float capMaxX = xMax;
                GameObject cap = CreatePrim(PrimitiveType.Quad, name + "_TopCap", parent,
                    new Vector3((capMinX + capMaxX) * 0.5f, topY + 0.004f, (zMin + zMax) * 0.5f),
                    new Vector3(90f, 0f, 0f),
                    new Vector3(capMaxX - capMinX, zMax - zMin, 1f),
                    topCapMat, false);
                MeshRenderer capMr = cap.GetComponent<MeshRenderer>();
                if (capMr != null)
                {
                    capMr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }
        }

        private static void CreateRampWedge(Transform parent, string name, float xStart, float xEnd, float zMin, float zMax, float topY, Material mat)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.layer = LayerElevatedFlank;

            float hz = (zMax - zMin) * 0.5f;
            float cz = (zMin + zMax) * 0.5f;
            go.transform.position = new Vector3(0f, 0f, cz);

            // Right-triangular prism ramp sloping smoothly from (xStart, 0) up to (xEnd, topY)
            Vector3 p0 = new Vector3(xStart, 0f, -hz);
            Vector3 p1 = new Vector3(xEnd, 0f, -hz);
            Vector3 p2 = new Vector3(xEnd, topY, -hz);
            Vector3 p3 = new Vector3(xStart, 0f, hz);
            Vector3 p4 = new Vector3(xEnd, 0f, hz);
            Vector3 p5 = new Vector3(xEnd, topY, hz);

            List<Vector3> verts = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> tris = new List<int>();

            Vector3 slopeNormal = new Vector3(-topY, xEnd - xStart, 0f).normalized;
            // Sloped walking surface
            AddQuad(verts, uvs, tris, p0, p3, p5, p2, slopeNormal);
            // Bottom
            AddQuad(verts, uvs, tris, p0, p1, p4, p3, Vector3.down);
            // Back vertical face at xEnd
            AddQuad(verts, uvs, tris, p1, p2, p5, p4, Vector3.right);
            // Side triangles
            AddTri(verts, uvs, tris, p0, p2, p1, Vector3.back);
            AddTri(verts, uvs, tris, p3, p4, p5, Vector3.forward);

            Mesh mesh = new Mesh();
            mesh.name = name + "_Mesh";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            ChronoMeshFactory.EnsureFolder(ChronoMeshFactory.MeshesFolder);
            string meshPath = ChronoMeshFactory.MeshesFolder + "/" + name + ".asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (existing != null)
            {
                EditorUtility.CopySerialized(mesh, existing);
                UnityEngine.Object.DestroyImmediate(mesh);
                mesh = existing;
            }
            else
            {
                AssetDatabase.CreateAsset(mesh, meshPath);
            }

            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            MeshCollider mc = go.AddComponent<MeshCollider>();
            mc.sharedMesh = mesh;
            mc.convex = true;
        }

        private static void AddQuad(List<Vector3> verts, List<Vector2> uvs, List<int> tris, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 expectedOut)
        {
            AddTri(verts, uvs, tris, a, b, c, expectedOut);
            AddTri(verts, uvs, tris, a, c, d, expectedOut);
        }

        private static void AddTri(List<Vector3> verts, List<Vector2> uvs, List<int> tris, Vector3 a, Vector3 b, Vector3 c, Vector3 expectedOut)
        {
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), expectedOut) < 0f)
            {
                Vector3 tmp = b;
                b = c;
                c = tmp;
            }
            int s = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            uvs.Add(new Vector2(a.x * 0.25f, a.z * 0.25f));
            uvs.Add(new Vector2(b.x * 0.25f, b.z * 0.25f));
            uvs.Add(new Vector2(c.x * 0.25f, c.z * 0.25f));
            tris.Add(s); tris.Add(s + 1); tris.Add(s + 2);
        }

        private static void SpawnStylizedTreeV3(
            Transform parent,
            Vector3 pos,
            float scale,
            EnvironmentMeshBank envMeshes,
            MaterialBank mats,
            System.Random rng,
            int variant)
        {
            GameObject tree = new GameObject("Tree_" + variant);
            tree.transform.SetParent(parent, false);
            tree.transform.position = pos;
            tree.transform.localEulerAngles = new Vector3(0f, (float)rng.NextDouble() * 360f, 0f);
            tree.transform.localScale = Vector3.one * scale;

            float trunkH = 2.75f + (float)rng.NextDouble() * 0.65f;
            CreateMeshGo("Trunk", tree.transform, envMeshes.TrunkTapered, mats.WoodLogs,
                Vector3.zero, Vector3.zero, new Vector3(1.08f, trunkH, 1.08f));

            // Rich 5-tone canopy variety (FoliageDarkPine, FoliageDeep, FoliageMid, FoliageSun, FoliageSunBright)
            Material baseTone = (variant % 3 == 0) ? mats.FoliageDarkPine : mats.FoliageDeep;
            Material midTone = (variant % 4 == 0) ? mats.FoliageDeep : mats.FoliageMid;
            Material topTone = (variant % 2 == 0) ? mats.FoliageSunBright : mats.FoliageSun;

            CreateMeshGo("CanopyDeepA", tree.transform, envMeshes.CanopyCluster, baseTone,
                new Vector3(-0.48f, trunkH * 0.88f, 0.32f),
                new Vector3(4f, (float)rng.NextDouble() * 360f, -5f),
                new Vector3(1.42f, 0.96f, 1.32f));
            CreateMeshGo("CanopyDeepB", tree.transform, envMeshes.CanopyCluster, mats.FoliageDeep,
                new Vector3(0.45f, trunkH * 0.86f, 0.48f),
                new Vector3(-4f, (float)rng.NextDouble() * 360f, 4f),
                new Vector3(1.18f, 0.86f, 1.12f));
            CreateMeshGo("CanopyMidA", tree.transform, envMeshes.CanopyCluster, midTone,
                new Vector3(0.72f, trunkH * 1.02f, -0.34f),
                new Vector3(-6f, (float)rng.NextDouble() * 360f, 6f),
                new Vector3(1.24f, 0.92f, 1.18f));
            CreateMeshGo("CanopyMidB", tree.transform, envMeshes.CanopyCluster, mats.FoliageMid,
                new Vector3(-0.56f, trunkH * 1.16f, -0.44f),
                new Vector3(5f, (float)rng.NextDouble() * 360f, 4f),
                new Vector3(1.18f, 0.92f, 1.12f));
            CreateMeshGo("CanopySunTop", tree.transform, envMeshes.CanopyCluster, topTone,
                new Vector3(0.10f, trunkH * 1.40f, 0.04f),
                new Vector3(-3f, (float)rng.NextDouble() * 360f, -4f),
                new Vector3(1.12f, 0.90f, 1.06f));
            if (variant % 2 == 0)
            {
                CreateMeshGo("CanopySunAccent", tree.transform, envMeshes.CanopyCluster,
                    (variant % 4 == 0) ? mats.FoliageSunBright : mats.FoliageSun,
                    new Vector3(-0.36f, trunkH * 1.28f, 0.34f),
                    new Vector3(4f, (float)rng.NextDouble() * 360f, -3f),
                    new Vector3(0.88f, 0.78f, 0.88f));
            }
        }

        private static void AddBonfireParticles(Transform parent, Vector3 localPos, Material emberMat, Material smokeMat)
        {
            if (emberMat != null)
            {
                GameObject embersGo = new GameObject("BonfireEmbers");
                embersGo.transform.SetParent(parent, false);
                embersGo.transform.localPosition = localPos;

                ParticleSystem ps = embersGo.AddComponent<ParticleSystem>();
                var main = ps.main;
                main.maxParticles = 18;
                main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.8f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(1.6f, 3.2f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.24f);
                main.simulationSpace = ParticleSystemSimulationSpace.Local;
                main.gravityModifier = -0.08f;

                var emission = ps.emission;
                emission.rateOverTime = 6f;

                var shape = ps.shape;
                shape.shapeType = ParticleSystemShapeType.Cone;
                shape.radius = 0.85f;
                shape.angle = 16f;
                shape.rotation = new Vector3(-90f, 0f, 0f);

                var col = ps.colorOverLifetime;
                col.enabled = true;
                Gradient g = new Gradient();
                g.SetKeys(
                    new[] { new GradientColorKey(Hex("#FFE580"), 0f), new GradientColorKey(Hex("#FF5A1A"), 0.55f), new GradientColorKey(Hex("#FF3B0A"), 1f) },
                    new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.95f, 0.15f), new GradientAlphaKey(0.75f, 0.65f), new GradientAlphaKey(0f, 1f) });
                col.color = g;

                var sol = ps.sizeOverLifetime;
                sol.enabled = true;
                sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.15f));

                ParticleSystemRenderer r = embersGo.GetComponent<ParticleSystemRenderer>();
                r.sharedMaterial = emberMat;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = false;
            }

            if (smokeMat != null)
            {
                GameObject smokeGo = new GameObject("BonfireSmoke");
                smokeGo.transform.SetParent(parent, false);
                smokeGo.transform.localPosition = localPos + new Vector3(0f, 1.35f, 0f);

                ParticleSystem ps = smokeGo.AddComponent<ParticleSystem>();
                var main = ps.main;
                main.maxParticles = 10;
                main.startLifetime = new ParticleSystem.MinMaxCurve(2.8f, 4.2f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.9f, 1.45f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.7f, 2.2f);
                main.simulationSpace = ParticleSystemSimulationSpace.Local;

                var emission = ps.emission;
                emission.rateOverTime = 2.5f;

                var shape = ps.shape;
                shape.shapeType = ParticleSystemShapeType.Cone;
                shape.radius = 0.65f;
                shape.angle = 12f;
                shape.rotation = new Vector3(-90f, 0f, 0f);

                var col = ps.colorOverLifetime;
                col.enabled = true;
                Gradient g = new Gradient();
                Color smokeC = Hex("#DFDFD8");
                g.SetKeys(
                    new[] { new GradientColorKey(smokeC, 0f), new GradientColorKey(smokeC, 1f) },
                    new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.26f, 0.25f), new GradientAlphaKey(0.18f, 0.70f), new GradientAlphaKey(0f, 1f) });
                col.color = g;

                var sol = ps.sizeOverLifetime;
                sol.enabled = true;
                sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.48f, 1f, 1.0f));

                ParticleSystemRenderer r = smokeGo.GetComponent<ParticleSystemRenderer>();
                r.sharedMaterial = smokeMat;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
        }

        private static void AddTemporalMotes(Transform parent, Vector3 localPos, float radius, Color color, Material mat)
        {
            if (mat == null) return;
            GameObject go = new GameObject("TemporalMotes");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.maxParticles = 20;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.8f, 3.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.20f);
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            var emission = ps.emission;
            emission.rateOverTime = 7f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius;

            var vol = ps.velocityOverLifetime;
            vol.enabled = true;
            vol.x = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);
            vol.y = new ParticleSystem.MinMaxCurve(0.35f, 0.75f);
            vol.z = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);

            var col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(color, 0f), new GradientColorKey(Color.Lerp(color, Color.white, 0.35f), 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.82f, 0.25f), new GradientAlphaKey(0.65f, 0.75f), new GradientAlphaKey(0f, 1f) });
            col.color = g;

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        private static void AddValleyPollen(Transform parent, Vector3 center, Vector3 boxSize, Material mat)
        {
            if (mat == null) return;
            GameObject go = new GameObject("ValleyPollen");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.maxParticles = 35;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 7.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.18f);
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            var emission = ps.emission;
            emission.rateOverTime = 6f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = boxSize;

            var vol = ps.velocityOverLifetime;
            vol.enabled = true;
            vol.x = new ParticleSystem.MinMaxCurve(0.10f, 0.28f);
            vol.y = new ParticleSystem.MinMaxCurve(0.04f, 0.16f);
            vol.z = new ParticleSystem.MinMaxCurve(-0.10f, 0.15f);

            var col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient g = new Gradient();
            Color pollen = Hex("#FFF0A8");
            g.SetKeys(
                new[] { new GradientColorKey(pollen, 0f), new GradientColorKey(pollen, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.55f, 0.28f), new GradientAlphaKey(0.45f, 0.72f), new GradientAlphaKey(0f, 1f) });
            col.color = g;

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        private static float Smooth01(float edge0, float edge1, float x)
        {
            float denom = Mathf.Max(edge1 - edge0, 1e-5f);
            float t = Mathf.Clamp01((x - edge0) / denom);
            return t * t * (3f - 2f * t);
        }

        private static float SampleBaseSouthBankY(float x, float z)
        {
            if (z < -0.05f)
            {
                return -1.10f;
            }
            float deckMask = 1f - Smooth01(23.2f, 26.8f, Mathf.Abs(x));
            float zFade = 1f - Smooth01(0.0f, 8.5f, z);
            return Mathf.Lerp(-1.10f, -0.02f, deckMask * zFade);
        }

        private static Mesh EnsureBaseRiverBankTerrainMesh(string meshName, bool northSide)
        {
            ChronoMeshFactory.EnsureFolder(ChronoMeshFactory.MeshesFolder);
            string path = ChronoMeshFactory.MeshesFolder + "/" + meshName + ".asset";

            const float xStart = -68f;
            const float xEnd = 68f;
            const int segsX = 96;
            int cols = northSide ? 5 : 9;
            int stripsZ = cols - 1;

            int rows = segsX + 1;
            Vector3[] verts = new Vector3[rows * cols];
            Vector2[] uvs = new Vector2[rows * cols];
            int[] tris = new int[segsX * stripsZ * 6];

            for (int rx = 0; rx < rows; rx++)
            {
                float tx = rx / (float)segsX;
                float x = Mathf.Lerp(xStart, xEnd, tx);
                float cz = ChronoMeshFactory.SampleBaseRiverCenterZ(x);
                float hw = ChronoMeshFactory.SampleBaseRiverHalfWidth(x);
                int rowBase = rx * cols;

                if (!northSide)
                {
                    float bankInner = cz - hw - 1.55f;
                    float zMid1 = Mathf.Lerp(0f, bankInner, 0.36f);
                    float zMid2 = Mathf.Lerp(0f, bankInner, 0.72f);
                    verts[rowBase + 0] = new Vector3(x, -1.10f, -56f);
                    verts[rowBase + 1] = new Vector3(x, -1.10f, -0.08f);
                    verts[rowBase + 2] = new Vector3(x, SampleBaseSouthBankY(x, 0.0f), 0.0f);
                    verts[rowBase + 3] = new Vector3(x, SampleBaseSouthBankY(x, zMid1), zMid1);
                    verts[rowBase + 4] = new Vector3(x, SampleBaseSouthBankY(x, zMid2), zMid2);
                    verts[rowBase + 5] = new Vector3(x, -1.10f, bankInner);
                    verts[rowBase + 6] = new Vector3(x, -1.14f, cz - hw - 0.68f);
                    verts[rowBase + 7] = new Vector3(x, -1.40f, cz - hw - 0.06f);
                    verts[rowBase + 8] = new Vector3(x, -1.66f, cz - hw + 0.35f);
                }
                else
                {
                    verts[rowBase + 0] = new Vector3(x, -1.66f, cz + hw - 0.35f);
                    verts[rowBase + 1] = new Vector3(x, -1.40f, cz + hw + 0.06f);
                    verts[rowBase + 2] = new Vector3(x, -1.14f, cz + hw + 0.68f);
                    verts[rowBase + 3] = new Vector3(x, -1.10f, cz + hw + 1.55f);
                    verts[rowBase + 4] = new Vector3(x, -1.10f, 80f);
                }

                for (int iz = 0; iz < cols; iz++)
                {
                    Vector3 vp = verts[rowBase + iz];
                    uvs[rowBase + iz] = new Vector2(vp.x * 0.14f, vp.z * 0.14f);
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

            Mesh generated = new Mesh();
            generated.name = meshName;
            generated.SetVertices(verts);
            generated.SetUVs(0, uvs);
            generated.SetTriangles(tris, 0);
            generated.RecalculateNormals();
            generated.RecalculateBounds();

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

        private static Mesh EnsureHalfEllipseCurtainMesh(string meshName, float radiusX, float radiusY, int segments)
        {
            ChronoMeshFactory.EnsureFolder(ChronoMeshFactory.MeshesFolder);
            string path = ChronoMeshFactory.MeshesFolder + "/" + meshName + ".asset";

            List<Vector3> verts = new List<Vector3>(segments * 6);
            List<Vector2> uvs = new List<Vector2>(segments * 6);
            List<int> tris = new List<int>(segments * 6);

            Vector3 origin = Vector3.zero;
            for (int i = 0; i < segments; i++)
            {
                float a0 = Mathf.Lerp(Mathf.PI, 0f, i / (float)segments);
                float a1 = Mathf.Lerp(Mathf.PI, 0f, (i + 1) / (float)segments);
                Vector3 p0 = new Vector3(Mathf.Cos(a0) * radiusX, Mathf.Sin(a0) * radiusY, 0f);
                Vector3 p1 = new Vector3(Mathf.Cos(a1) * radiusX, Mathf.Sin(a1) * radiusY, 0f);

                // Double-sided so portal curtain reads cleanly from both sides
                int s = verts.Count;
                verts.Add(origin); verts.Add(p0); verts.Add(p1);
                uvs.Add(new Vector2(0.5f, 0f)); uvs.Add(new Vector2(0.5f + Mathf.Cos(a0) * 0.5f, Mathf.Sin(a0))); uvs.Add(new Vector2(0.5f + Mathf.Cos(a1) * 0.5f, Mathf.Sin(a1)));
                tris.Add(s); tris.Add(s + 1); tris.Add(s + 2);

                int sb = verts.Count;
                verts.Add(origin); verts.Add(p1); verts.Add(p0);
                uvs.Add(new Vector2(0.5f, 0f)); uvs.Add(new Vector2(0.5f + Mathf.Cos(a1) * 0.5f, Mathf.Sin(a1))); uvs.Add(new Vector2(0.5f + Mathf.Cos(a0) * 0.5f, Mathf.Sin(a0)));
                tris.Add(sb); tris.Add(sb + 1); tris.Add(sb + 2);
            }

            Mesh generated = new Mesh();
            generated.name = meshName;
            generated.SetVertices(verts);
            generated.SetUVs(0, uvs);
            generated.SetTriangles(tris, 0);
            generated.RecalculateNormals();
            generated.RecalculateBounds();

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

        private static void SpawnRockCluster(
            Transform parent,
            Vector3 pos,
            float scale,
            EnvironmentMeshBank envMeshes,
            MaterialBank mats,
            System.Random rng,
            bool mossyPreferred)
        {
            GameObject cluster = new GameObject("RockCluster");
            cluster.transform.SetParent(parent, false);
            cluster.transform.position = pos;
            cluster.transform.localEulerAngles = new Vector3(0f, (float)rng.NextDouble() * 360f, 0f);
            cluster.transform.localScale = Vector3.one * scale;

            Material primary = mossyPreferred ? mats.RockMossy : mats.RockWarm;
            Material secondary = mossyPreferred ? mats.RockWarm : mats.RockMossy;

            CreateMeshGo("RockHeroA", cluster.transform, envMeshes.RockA, primary,
                new Vector3(0f, -0.04f, 0f),
                new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                new Vector3(1.25f, 1.35f + (float)rng.NextDouble() * 0.45f, 1.15f));
            CreateMeshGo("RockOutcropB", cluster.transform, envMeshes.RockB, secondary,
                new Vector3(0.95f, -0.04f, -0.45f),
                new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                new Vector3(0.95f, 0.85f + (float)rng.NextDouble() * 0.3f, 0.90f));
            if (rng.NextDouble() > 0.25)
            {
                CreateMeshGo("RockAccent", cluster.transform, (rng.NextDouble() > 0.5) ? envMeshes.RockA : envMeshes.RockB, primary,
                    new Vector3(-0.85f, -0.04f, 0.55f),
                    new Vector3(0f, (float)rng.NextDouble() * 360f, 0f),
                    new Vector3(0.62f, 0.58f, 0.62f));
            }
        }

        private static bool IsTooCloseToAny(Vector2 p, List<Vector2> spots, float minDist)
        {
            float minSq = minDist * minDist;
            for (int i = 0; i < spots.Count; i++)
            {
                if ((p - spots[i]).sqrMagnitude < minSq)
                {
                    return true;
                }
            }
            return false;
        }

        private static float SampleRiverCenterX(float z)
        {
            if (z <= 194f) return ChronoMeshFactory.SampleEra1RiverCenterX(z);
            float startCx = ChronoMeshFactory.SampleEra1RiverCenterX(194f);
            if (z <= 211f) return Mathf.Lerp(startCx, startCx - 3.6f, (z - 194f) / 17f);
            if (z <= 228f) return Mathf.Lerp(startCx - 3.6f, startCx - 9.4f, (z - 211f) / 17f);
            return Mathf.Lerp(startCx - 9.4f, startCx - 16.5f, Mathf.Clamp01((z - 228f) / 18f));
        }

        private static void CreateRopeSegment(Transform parent, string name, Vector3 a, Vector3 b, float radius, Material mat)
        {
            Vector3 d = b - a;
            float len = d.magnitude;
            if (len < 0.01f) return;
            GameObject go = CreatePrim(PrimitiveType.Cylinder, name, parent, (a + b) * 0.5f, Vector3.zero,
                new Vector3(radius * 2f, len * 0.5f, radius * 2f), mat, false);
            go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, d.normalized);
        }

        private static void CreateDeckStripFromRing(
            Transform parent,
            string name,
            Vector3 ringCenter,
            Vector3 targetPos,
            float ringRadius,
            float coreWidth,
            MaterialBank mats)
        {
            Vector3 delta = targetPos - ringCenter;
            delta.y = 0f;
            if (delta.sqrMagnitude <= ringRadius * ringRadius) return;
            Vector3 start = ringCenter + delta.normalized * ringRadius;
            CreateDeckStrip(parent, name, start, targetPos, coreWidth, mats);
        }

        private static void CreateDeckStrip(Transform parent, string name, Vector3 a, Vector3 b, float coreWidth, MaterialBank mats)
        {
            Vector3 d = b - a;
            d.y = 0f;
            float len = d.magnitude;
            if (len < 0.05f) return;
            Vector3 mid = (a + b) * 0.5f;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            Vector3 right = new Vector3(d.z, 0f, -d.x).normalized;
            float railWidth = 0.10f;
            float railOffset = coreWidth * 0.5f + railWidth * 0.5f + 0.01f;

            CreatePrim(PrimitiveType.Cube, name + "_Core", parent,
                new Vector3(mid.x, 0.015f, mid.z), new Vector3(0f, yaw, 0f), new Vector3(coreWidth, 0.022f, len), mats.TrailGlow, false);
            CreatePrim(PrimitiveType.Cube, name + "_RailL", parent,
                new Vector3(mid.x - right.x * railOffset, 0.018f, mid.z - right.z * railOffset), new Vector3(0f, yaw, 0f), new Vector3(railWidth, 0.028f, len), mats.GoldTrim, false);
            CreatePrim(PrimitiveType.Cube, name + "_RailR", parent,
                new Vector3(mid.x + right.x * railOffset, 0.018f, mid.z + right.z * railOffset), new Vector3(0f, yaw, 0f), new Vector3(railWidth, 0.028f, len), mats.GoldTrim, false);
        }

        private static Mesh EnsureHaloLinkRingMesh()
        {
            ChronoMeshFactory.EnsureFolder(ChronoMeshFactory.MeshesFolder);
            const string meshName = "Mesh_HaloLinkRing";
            string path = ChronoMeshFactory.MeshesFolder + "/" + meshName + ".asset";

            const int radialSegs = 28;
            const int tubeSegs = 8;
            const float majorRadius = 0.56f;
            const float tubeRadius = 0.022f;

            List<Vector3> verts = new List<Vector3>(radialSegs * tubeSegs);
            List<Vector2> uvs = new List<Vector2>(radialSegs * tubeSegs);
            List<int> tris = new List<int>(radialSegs * tubeSegs * 6);

            for (int r = 0; r < radialSegs; r++)
            {
                float u = (r / (float)radialSegs) * Mathf.PI * 2f;
                float cu = Mathf.Cos(u);
                float su = Mathf.Sin(u);
                for (int t = 0; t < tubeSegs; t++)
                {
                    float v = (t / (float)tubeSegs) * Mathf.PI * 2f;
                    float cv = Mathf.Cos(v);
                    float sv = Mathf.Sin(v);
                    float rad = majorRadius + tubeRadius * cv;
                    verts.Add(new Vector3(cu * rad, tubeRadius * sv, su * rad));
                    uvs.Add(new Vector2(r / (float)radialSegs, t / (float)tubeSegs));
                }
            }

            for (int r = 0; r < radialSegs; r++)
            {
                int rn = (r + 1) % radialSegs;
                for (int t = 0; t < tubeSegs; t++)
                {
                    int tn = (t + 1) % tubeSegs;
                    int a = r * tubeSegs + t;
                    int b = rn * tubeSegs + t;
                    int c = rn * tubeSegs + tn;
                    int d = r * tubeSegs + tn;
                    tris.Add(a); tris.Add(c); tris.Add(b);
                    tris.Add(a); tris.Add(d); tris.Add(c);
                }
            }

            Mesh generated = new Mesh();
            generated.name = meshName;
            generated.SetVertices(verts);
            generated.SetUVs(0, uvs);
            generated.SetTriangles(tris, 0);
            generated.RecalculateNormals();
            generated.RecalculateBounds();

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

        private static void CreateInvisibleWall(Transform parent, string name, Vector3 pos, Vector3 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.layer = LayerInvisibleWall;
            BoxCollider bc = go.AddComponent<BoxCollider>();
            bc.size = size;
        }

        private static void CreateFramedWorldLabel(
            Transform parent,
            string text,
            Vector3 localPos,
            Color textColor,
            Color borderColor,
            float fontSize,
            TMP_FontAsset font,
            MaterialBank mats,
            float maxDist = 52f,
            bool ignoreDist = false,
            bool hideBehindHud = true)
        {
            GameObject go = new GameObject("WorldLabel");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(MapCatalog.CameraPitchDeg, 0f, 0f);

            WorldLabelFade fade = go.AddComponent<WorldLabelFade>();
            fade.MaxVisibleDistance = maxDist;
            fade.IgnoreDistanceLimit = ignoreDist;
            fade.AlignToCameraPitch = true;
            fade.HideBehindHudZones = hideBehindHud;

            float width = Mathf.Max(2.2f, text.Length * fontSize * 0.064f + 0.85f);
            float height = fontSize * 0.165f + 0.36f;

            // Both Quad and TextMeshPro face -Z by default -> positive local Z sits cleanly behind text for south camera!
            CreatePrim(PrimitiveType.Quad, "BadgeBg", go.transform,
                new Vector3(0f, 0f, 0.04f), Vector3.zero, new Vector3(width, height, 1f), mats.BadgeBg, false);

            borderColor.a = 1f;
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            mpb.SetColor("_BaseColor", borderColor);
            mpb.SetColor("_Color", borderColor);

            GameObject topBorder = CreatePrim(PrimitiveType.Quad, "BadgeBorderTop", go.transform,
                new Vector3(0f, height * 0.5f - 0.0275f, 0.032f), Vector3.zero, new Vector3(width, 0.055f, 1f), mats.BadgeBorder, false);
            topBorder.GetComponent<Renderer>().SetPropertyBlock(mpb);

            GameObject bottomBorder = CreatePrim(PrimitiveType.Quad, "BadgeBorderBottom", go.transform,
                new Vector3(0f, -height * 0.5f + 0.0275f, 0.032f), Vector3.zero, new Vector3(width, 0.055f, 1f), mats.BadgeBorder, false);
            bottomBorder.GetComponent<Renderer>().SetPropertyBlock(mpb);

            GameObject textGo = new GameObject("LabelText");
            textGo.transform.SetParent(go.transform, false);
            textGo.transform.localPosition = Vector3.zero;
            textGo.transform.localRotation = Quaternion.identity;

            TextMeshPro tmp = textGo.AddComponent<TextMeshPro>();
            if (font != null) tmp.font = font;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = textColor;
            tmp.outlineWidth = 0.22f;
            tmp.outlineColor = Hex("#0B1026");
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.rectTransform.sizeDelta = new Vector2(width + 0.4f, height + 0.2f);
        }

        private static GameObject CreateBaseCamera(string name, Vector3 pos, Vector3 lookAt, Color bgColor, float fov)
        {
            GameObject go = new GameObject(name);
            go.tag = "MainCamera";
            go.transform.position = pos;
            go.transform.LookAt(lookAt);

            Camera cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
            cam.fieldOfView = fov;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 260f;
            cam.allowHDR = true;

            go.AddComponent<AudioListener>();
            UniversalAdditionalCameraData camData = go.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.None;
            return go;
        }

        private static void CreateEventSystem()
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            // Unity 6.7 activeInputHandler=1: ALWAYS InputSystemUIInputModule!
            es.AddComponent<InputSystemUIInputModule>();
        }

        private static void SetupLighting(
            Vector3 sunEuler,
            Color sunColor,
            float sunIntensity,
            Color skyAmbient,
            Color equatorAmbient,
            Color groundAmbient,
            Color fogColor,
            float fogStart,
            float fogEnd)
        {
            GameObject sunGo = new GameObject("Directional Light");
            sunGo.transform.rotation = Quaternion.Euler(sunEuler);
            Light sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = sunColor;
            sun.intensity = sunIntensity;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.72f;
            RenderSettings.sun = sun;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = skyAmbient;
            RenderSettings.ambientEquatorColor = equatorAmbient;
            RenderSettings.ambientGroundColor = groundAmbient;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogStartDistance = fogStart;
            RenderSettings.fogEndDistance = fogEnd;
        }

        private static void CreateGlobalVolume(VolumeProfile profile)
        {
            if (profile == null) return;
            GameObject go = new GameObject("Global Volume");
            Volume vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 1f;
            vol.sharedProfile = profile;
        }

        private static GameObject CreatePrim(
            PrimitiveType type,
            string name,
            Transform parent,
            Vector3 localPos,
            Vector3 localEuler,
            Vector3 localScale,
            Material mat,
            bool keepCollider)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = localScale;
            if (!keepCollider)
            {
                Collider col = go.GetComponent<Collider>();
                if (col != null) UnityEngine.Object.DestroyImmediate(col);
            }
            if (mat != null)
            {
                go.GetComponent<Renderer>().sharedMaterial = mat;
            }
            return go;
        }

        private static GameObject CreateMeshGo(
            string name,
            Transform parent,
            Mesh mesh,
            Material mat,
            Vector3 localPos,
            Vector3 localEuler,
            Vector3 localScale)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = localScale;

            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            return go;
        }

        private static int LayerDefaultSafe() => 0;

        private static Color Hex(string hex)
        {
            float r;
            float g;
            float b;
            BiblePalette.HexToRgb(hex, out r, out g, out b);
            return new Color(r, g, b, 1f);
        }
    }
}
