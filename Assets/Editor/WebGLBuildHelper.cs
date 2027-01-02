using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WebGLBuildHelper
{
    private const string OutputDir = "/tmp/newgame";

    [MenuItem("Build/Build WebGL for GitHub Pages")]
    public static void BuildWebGL()
    {
        // GitHub Pages compatible WebGL settings
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.threadsSupport = false;

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("[WebGLBuildHelper] No enabled scenes found in EditorBuildSettings!");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"[WebGLBuildHelper] Building WebGL with {scenes.Length} scenes: {string.Join(", ", scenes)}");

        if (Directory.Exists(OutputDir))
        {
            Directory.Delete(OutputDir, true);
        }
        Directory.CreateDirectory(OutputDir);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[WebGLBuildHelper] WebGL build succeeded! Size: {summary.totalSize} bytes, Time: {summary.totalTime}");
        }
        else
        {
            Debug.LogError($"[WebGLBuildHelper] WebGL build failed: {summary.result} (errors: {summary.totalErrors})");
            EditorApplication.Exit(1);
        }
    }
}
