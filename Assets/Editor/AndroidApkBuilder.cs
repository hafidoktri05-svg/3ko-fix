#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AndroidApkBuilder
{
    [MenuItem("3KO Tools/2. Build APK Android Langsung")]
    public static void BuildApkFromMenu()
    {
        string savePath = EditorUtility.SaveFilePanel(
            "Simpan File APK 3 Kingdoms Online",
            "Builds/Android",
            "3KO_Native_Android.apk",
            "apk"
        );
        if (string.IsNullOrEmpty(savePath)) return;

        BuildApkInternal(savePath, false);
    }

    // Dipanggil otomatis oleh GitHub Actions (game-ci/unity-builder) di Cloud!
    public static void BuildApkFromCI()
    {
        string outputPath = GetArg("-customBuildPath");
        if (string.IsNullOrEmpty(outputPath))
        {
            outputPath = "build/Android/3KO_Native_Android.apk";
        }
        else if (!outputPath.EndsWith(".apk", StringComparison.OrdinalIgnoreCase))
        {
            outputPath = Path.Combine(outputPath, "3KO_Native_Android.apk");
        }

        BuildApkInternal(outputPath, true);
    }

    private static void BuildApkInternal(string outputPath, bool isCI)
    {
        // Pastikan Scene & Material 3KO selalu terbentuk sebelum compile APK
        if (!File.Exists(ThreeKingdomsAutoSetup.MainScenePath))
        {
            ThreeKingdomsAutoSetup.BuildThreeKingdomsScene(true);
        }

        // Konfigurasi Identitas & Performa Android Native
        PlayerSettings.companyName = "ThreeKingdomsFan";
        PlayerSettings.productName = "3 Kingdoms Online Native";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.threeko.nativeandroid");
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        string dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { ThreeKingdomsAutoSetup.MainScenePath },
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[3KO Builder] SUKSES! File APK tersimpan di: {outputPath} ({report.summary.totalSize / (1024 * 1024)} MB)");
            if (!isCI)
            {
                EditorUtility.DisplayDialog("APK Berhasil Dibuat!", $"File APK siap diinstal di HP Android:\n{outputPath}", "OK");
                EditorUtility.RevealInFinder(outputPath);
            }
        }
        else
        {
            string err = $"[3KO Builder] Build APK Gagal: {report.summary.result}";
            Debug.LogError(err);
            if (isCI) EditorApplication.Exit(1);
            else EditorUtility.DisplayDialog("Build APK Gagal", "Pastikan modul 'Android Build Support (SDK, NDK, OpenJDK)' sudah terinstal di Unity Hub.", "Tutup");
        }
    }

    private static string GetArg(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == name) return args[i + 1];
        }
        return null;
    }
}
#endif
