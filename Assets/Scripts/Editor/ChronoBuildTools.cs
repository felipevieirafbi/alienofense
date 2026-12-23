using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ChronoCoalition.Editor
{
    public static class ChronoBuildTools
    {
        public static readonly string[] BuildScenes =
        {
            "Assets/Scenes/Boot.unity",
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/CoalitionBase.unity",
            "Assets/Scenes/Era01_Primitiva.unity"
        };

        public const string WindowsOutputPath = "Builds/Windows/ChronoCoalition.exe";
        public const string AndroidSmokeOutputPath = "Builds/Android/ChronoCoalition-smoke.apk";
        public const string AndroidPackageId = "com.chronocoalition.game";

        [MenuItem("Chrono Coalition/Build Windows Standalone")]
        public static void BuildWindowsStandalone()
        {
            ValidateBuildScenes();
            EnsureParentDir(WindowsOutputPath);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = BuildScenes,
                locationPathName = WindowsOutputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            Debug.Log("[ChronoBuildTools] Iniciando build StandaloneWindows64 -> " + WindowsOutputPath);
            BuildReport report = BuildPipeline.BuildPlayer(options);
            ValidateBuildResult(report, "Windows");
        }

        [MenuItem("Chrono Coalition/Build Android Smoke (APK)")]
        public static void BuildAndroidSmoke()
        {
            ValidateBuildScenes();
            EnsureParentDir(AndroidSmokeOutputPath);

            // Configure mobile-first Android settings cleanly without committing secrets/keystores
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AndroidPackageId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = BuildScenes,
                locationPathName = AndroidSmokeOutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development
            };

            Debug.Log("[ChronoBuildTools] Iniciando build Android smoke APK -> " + AndroidSmokeOutputPath);
            BuildReport report = BuildPipeline.BuildPlayer(options);
            ValidateBuildResult(report, "Android Smoke APK");
        }

        private static void ValidateBuildScenes()
        {
            for (int i = 0; i < BuildScenes.Length; i++)
            {
                if (!File.Exists(BuildScenes[i]))
                {
                    string msg = "[ChronoBuildTools] Cena ausente antes do build: " + BuildScenes[i];
                    Debug.LogError(msg);
                    throw new FileNotFoundException(msg, BuildScenes[i]);
                }
            }
        }

        private static void EnsureParentDir(string path)
        {
            string outDir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
            {
                Directory.CreateDirectory(outDir);
            }
        }

        private static void ValidateBuildResult(BuildReport report, string label)
        {
            BuildSummary summary = report.summary;
            if (summary.result != BuildResult.Succeeded)
            {
                string err = "[ChronoBuildTools] Build " + label + " FALHOU: " + summary.result +
                             " (errors=" + summary.totalErrors + ", warnings=" + summary.totalWarnings + ")";
                Debug.LogError(err);
                throw new InvalidOperationException(err);
            }

            Debug.Log("[ChronoBuildTools] Build " + label + " OK: " + summary.outputPath +
                      " | " + (summary.totalSize / (1024f * 1024f)).ToString("F2") + " MB" +
                      " | " + summary.totalTime.TotalSeconds.ToString("F1") + " s");
        }
    }
}
