using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

public static class AndroidApkBuild
{
    public static void Run() => Build(true, true, false);
    public static void RunRelease() => Build(true, true, false);
    public static void RunClean() => Build(true, true);
    // Diagnostic variant: change the graphics/driver path without migrating the project.
    public static void RunCompatibility() => Build(true);
    private static void Build(bool compatibility, bool clean = false, bool development = true)
    {
        bool isDevelopment = compatibility && development;
        string output = !development ? "Builds/Android/TetrisBlast-1.0.3-arm64.apk" : clean ? "Builds/Android/TetrisBlast-1.0.2-arm64.apk" : compatibility ? "Builds/Android/TetrisBlast-1.0.1-compat-arm64.apk"
            : "Builds/Android/TetrisBlast-1.0-arm64.apk";
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        PlayerSettings.productName = "Tetris Blast";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.tetrisblast.game");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.useCustomKeystore = false;
        if (compatibility)
        {
            PlayerSettings.bundleVersion = !development ? "1.0.3" : clean ? "1.0.2" : "1.0.1";
            PlayerSettings.Android.bundleVersionCode = !development ? 4 : clean ? 3 : 2;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.Android.optimizedFramePacing = false;
        }
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/GameScene.unity" },
            locationPathName = output,
            target = BuildTarget.Android,
            options = (isDevelopment ? BuildOptions.Development : BuildOptions.None) | (clean ? BuildOptions.CleanBuildCache : BuildOptions.None)
        });
        var summary = report.summary;
        File.WriteAllText(Path.ChangeExtension(output, ".build.txt"),
            $"Product: Tetris Blast\nPackage: com.tetrisblast.game\nArchitecture: ARM64\nBackend: IL2CPP\nDevelopment build: {isDevelopment}\nGraphics: {string.Join(", ", PlayerSettings.GetGraphicsAPIs(BuildTarget.Android))}\nOptimized frame pacing: {PlayerSettings.Android.optimizedFramePacing}\nSigning: Unity debug keystore (local installation)\nResult: {summary.result}\nBuild report bytes (includes auxiliary outputs): {summary.totalSize}\nDuration: {summary.totalTime}\nErrors: {summary.totalErrors}\nWarnings: {summary.totalWarnings}\n");
        if (summary.result != BuildResult.Succeeded) throw new Exception("Android APK build failed: " + summary.result);
        Debug.Log("APK built: " + Path.GetFullPath(output));
    }
}
