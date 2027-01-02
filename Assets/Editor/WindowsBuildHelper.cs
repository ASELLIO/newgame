using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WindowsBuildHelper
{
    private const string OutputDir = "/tmp/newgame_win";
    private const string OutputExe = "/tmp/newgame_win/newgame.exe";

    [MenuItem("Build/Build Windows (64-bit)")]
    public static void BuildWindows()
    {
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("[WindowsBuildHelper] No enabled scenes found in EditorBuildSettings!");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"[WindowsBuildHelper] Building Windows64 with {scenes.Length} scenes: {string.Join(", ", scenes)}");

        if (Directory.Exists(OutputDir))
        {
            Directory.Delete(OutputDir, true);
        }
        Directory.CreateDirectory(OutputDir);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputExe,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[WindowsBuildHelper] Windows build succeeded! Size: {summary.totalSize} bytes, Time: {summary.totalTime}");
        }
        else
        {
            Debug.LogError($"[WindowsBuildHelper] Windows build failed: {summary.result} (errors: {summary.totalErrors})");
            EditorApplication.Exit(1);
        }
    }
}
