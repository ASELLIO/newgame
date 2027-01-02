using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class MacBuildHelper
{
    private const string OutputDir = "/tmp/newgame_mac";
    private const string OutputApp = "/tmp/newgame_mac/newgame.app";

    [MenuItem("Build/Build macOS App")]
    public static void BuildMac()
    {
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("[MacBuildHelper] No enabled scenes found in EditorBuildSettings!");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"[MacBuildHelper] Building macOS app with {scenes.Length} scenes: {string.Join(", ", scenes)}");

        if (Directory.Exists(OutputDir))
        {
            Directory.Delete(OutputDir, true);
        }
        Directory.CreateDirectory(OutputDir);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputApp,
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[MacBuildHelper] macOS build succeeded! Size: {summary.totalSize} bytes, Time: {summary.totalTime}");
        }
        else
        {
            Debug.LogError($"[MacBuildHelper] macOS build failed: {summary.result} (errors: {summary.totalErrors})");
            EditorApplication.Exit(1);
        }
    }
}
