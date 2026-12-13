using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Builds the game for the browser. The method is public so it can also run from the command line
/// (Unity -batchmode -executeMethod ProjectBuilder.BuildWebGL).
/// </summary>
public static class ProjectBuilder
{
    // Outside the project folder (next to it), so the build never gets into git.
    private const string WebGLFolder = "../ex7-webgl-build";

    /// <summary>
    /// Builds every scene from code: the levels first, and then the tutorial, whose main menu has a button for every level.
    /// Also runs from the command line (Unity -batchmode -executeMethod ProjectBuilder.BuildAllScenes).
    /// </summary>
    [MenuItem("Tools/Tunnel/Build All Scenes")]
    public static void BuildAllScenes()
    {
        EndingBuilder.Build();
        LevelSceneBuilder.BuildAll();
        SceneBuilder.Build();
    }

    /// <summary>Builds the game into ../ex7-webgl-build, ready to zip and upload to itch.io.</summary>
    [MenuItem("Tools/Tunnel/Build WebGL")]
    public static void BuildWebGL()
    {
        // Gzip with the fallback loader works on itch.io, which doesn't send the compression headers.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        Directory.CreateDirectory(WebGLFolder);
        var options = new BuildPlayerOptions
        {
            // The tutorial with the main menu first, and then every level.
            scenes = GameAssets.ScenesInTheBuild(),
            locationPathName = WebGLFolder,
            target = BuildTarget.WebGL,
        };
        BuildResult result = BuildPipeline.BuildPlayer(options).summary.result;
        Debug.Log("WebGL build: " + result);
        if (result == BuildResult.Succeeded)
        {
            MakeThePageFillTheWindow();
        }
    }

    /// <summary>
    /// Unity's web page draws the game at a fixed size on a computer, so a smaller window (like the itch.io frame) shows only part of it.
    /// On a phone the page fills the window instead. After the build, the computer gets the phone's behavior:
    /// the game fills the window at any size, and the HUD scales with it.
    /// </summary>
    private static void MakeThePageFillTheWindow()
    {
        string page = WebGLFolder + "/index.html";
        string fixedSize =
            $"canvas.style.width = \"{PlayerSettings.defaultWebScreenWidth}px\";\n" +
            $"        canvas.style.height = \"{PlayerSettings.defaultWebScreenHeight}px\";";
        const string fillTheWindow =
            "document.querySelector(\"#unity-container\").className = \"unity-mobile\";\n" +
            "        canvas.className = \"unity-mobile\";";
        string html = File.ReadAllText(page);
        if (!html.Contains(fixedSize))
        {
            Debug.LogWarning("WebGL page: the fixed size was not found, so the game keeps Unity's size on a computer.");
            return;
        }
        File.WriteAllText(page, html.Replace(fixedSize, fillTheWindow));
        Debug.Log("WebGL page: the game fills the window.");
    }
}
