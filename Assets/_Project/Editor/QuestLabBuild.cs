using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class QuestLabBuild
{
    // The headset test skips the desktop menus without reordering the project scenes.
    private const string LabScene = "Assets/_Project/Scenes/Laboratory Scene.unity";
    private const string ApkPath = "Builds/Quest/ChemLabVR-Lab.apk";

    [MenuItem("ChemLabVR/Build Quest Lab APK")]
    public static void Build()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new BuildFailedException("Select the Android build target first.");

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LabScene) == null)
            throw new BuildFailedException("Missing lab scene: " + LabScene);

        Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
        bool previousBundle = EditorUserBuildSettings.buildAppBundle;
        bool previousExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
        try
        {
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { LabScene },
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
