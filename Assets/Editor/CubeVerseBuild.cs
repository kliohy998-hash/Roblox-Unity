using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// CubeVerse Android configuration + headless build entry point.
// Base project: KazuOfficial/Roblox-Unity @ 65e9196 (GPL-3.0, preserved).
// Run headless with: -executeMethod CubeVerseBuild.BuildAndroid
public static class CubeVerseBuild
{
    public const string AndroidAppId = "com.cubeverse.robloxunity";
    public const string IconPath = "Assets/CubeVerse/icon.png";

    static readonly string[] BuildScenes = new[]
    {
        "Assets/Scenes/SampleScene.unity",
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/Play.unity",
        "Assets/Scenes/Crossroads.unity",
        "Assets/Scenes/Yorick's Resting Place.unity",
    };

    [MenuItem("CubeVerse/Configure Android for A32")]
    public static void Configure()
    {
        PlayerSettings.companyName = "CubeVerse";
        PlayerSettings.productName = "CubeVerse";
        PlayerSettings.bundleVersion = "1.0.0";

        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, AndroidAppId);
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel22;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);

        // New CubeVerse icon (drawn locally with primitives; see CUBEVERSE note file).
        try
        {
            var importer = AssetImporter.GetAtPath(IconPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.maxTextureSize = 1024;
                importer.SaveAndReimport();
            }
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon != null)
            {
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android, new[] { icon });
                Debug.Log("CubeVerse icon applied: " + IconPath);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("CubeVerse icon not applied (" + ex.Message + "); continuing build.");
        }

        // Whitelist exactly the scenes upstream enabled for builds. The Mario
        // Obby scene was never in upstream build settings and its files were
        // removed from this fork; nothing here re-adds it.
        var scenes = new EditorBuildSettingsScene[BuildScenes.Length];
        for (int i = 0; i < BuildScenes.Length; i++)
            scenes[i] = new EditorBuildSettingsScene(BuildScenes[i], true);
        EditorBuildSettings.scenes = scenes;

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        AssetDatabase.SaveAssets();
        Debug.Log("CubeVerse Android configured: " + AndroidAppId + " minSdk22 ARM64 IL2CPP");
    }

    public static void BuildAndroid()
    {
        Configure();
        Directory.CreateDirectory("Builds");
        string path = "Builds/CubeVerse-android.apk";
        BuildReport report = BuildPipeline.BuildPlayer(BuildScenes, path, BuildTarget.Android, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("CubeVerse build failed: " + report.summary.result);
            EditorApplication.Exit(1);
        }
        Debug.Log("CubeVerse APK built: " + path + " bytes=" + report.summary.totalSize);
    }
}
