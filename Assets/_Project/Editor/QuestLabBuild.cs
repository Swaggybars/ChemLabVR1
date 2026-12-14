using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class QuestLabBuild
{
    private const string MenuScene = "Assets/_Project/Scenes/MainMenu.unity";
    private const string SelectionScene = "Assets/_Project/Scenes/ScenarioSelection.unity";
    private const string LabScene = "Assets/_Project/Scenes/Laboratory Scene.unity";
    private const string ApkPath = "Builds/Quest/ChemLabVR.apk";

    [MenuItem("ChemLabVR/Build Quest Lab APK")]
    public static void Build()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new BuildFailedException("Select the Android build target first.");

        var scenes = new[] { MenuScene, SelectionScene, LabScene };
        foreach (var scene in scenes)
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(scene))
                throw new BuildFailedException("Missing scene: " + scene);

        Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
        bool previousBundle = EditorUserBuildSettings.buildAppBundle;
        bool previousExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
        try
        {
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded || !File.Exists(ApkPath))
                throw new BuildFailedException($"Quest lab build: {report.summary.result}, {report.summary.totalErrors} errors.");

            Debug.Log($"Quest lab APK: {report.summary.outputPath} ({new FileInfo(ApkPath).Length} bytes)");
        }
        finally
        {
            EditorUserBuildSettings.exportAsGoogleAndroidProject = previousExport;
            EditorUserBuildSettings.buildAppBundle = previousBundle;
        }
    }
}
