using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public class BuildScript
{
    private static readonly string BuildFolder = "Builds/WebGL";
    private static readonly string ProductName = "FlappyComet";

    [MenuItem("Build/WebGL Build")]
    public static void BuildWebGL()
    {
        // Ensure build folder exists
        if (!Directory.Exists(BuildFolder))
        {
            Directory.CreateDirectory(BuildFolder);
        }

        // Get scenes to build
        string[] scenes = GetBuildScenes();

        if (scenes.Length == 0)
        {
            Debug.LogError("No scenes found in build settings!");
            return;
        }

        // Configure WebGL build options
        BuildPlayerOptions buildOptions = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = Path.Combine(BuildFolder, ProductName),
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        // Perform the build
        Debug.Log($"Starting WebGL build to: {buildOptions.locationPathName}");
        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"WebGL build succeeded! Size: {summary.totalSize / (1024 * 1024)} MB");
            Debug.Log($"Build location: {Path.GetFullPath(buildOptions.locationPathName)}");
        }
        else if (summary.result == BuildResult.Failed)
        {
            Debug.LogError($"WebGL build failed with {summary.totalErrors} errors");
        }
    }

    private static string[] GetBuildScenes()
    {
        // Get enabled scenes from build settings
        var scenes = new System.Collections.Generic.List<string>();

        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled)
            {
                scenes.Add(scene.path);
            }
        }

        // If no scenes in build settings, use the current scene
        if (scenes.Count == 0)
        {
            string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
            if (!string.IsNullOrEmpty(currentScene))
            {
                scenes.Add(currentScene);
            }
        }

        return scenes.ToArray();
    }
}
