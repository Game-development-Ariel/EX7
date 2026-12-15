using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;

/// <summary>
/// Tests of the real level assets in the project: every map uses only the legend, is a rectangle, has a mattress and a
/// cell door, every guard can walk his route, and each level is harder than the one before it.
/// </summary>
public class LevelAssetsTests
{
    private static readonly string[] LevelPaths =
    {
        "Assets/Data/Levels/EasyLevel.asset",
        "Assets/Data/Levels/MediumLevel.asset",
        "Assets/Data/Levels/HardLevel.asset",
    };

    private const string TutorialPath = "Assets/Data/TutorialLayout.asset";

    private static IEnumerable<LevelLayout> AllLayouts()
    {
        yield return AssetDatabase.LoadAssetAtPath<LevelLayout>(TutorialPath);
        foreach (string path in LevelPaths)
        {
            yield return AssetDatabase.LoadAssetAtPath<LevelSettings>(path).layout;
        }
    }

    [Test]
    public void EveryMapIsAWellFormedRectangleOfKnownSymbols()
    {
        foreach (LevelLayout layout in AllLayouts())
        {
            Assert.IsNotNull(layout);
            Assert.IsEmpty(layout.UnknownSymbols(), layout.name);
            Assert.IsEmpty(layout.RowsOfWrongLength(), layout.name);
            Assert.AreEqual(1, layout.FindAll(LevelLayout.Mattress).Count, layout.name);
            Assert.AreEqual(1, layout.FindAll(LevelLayout.Door).Count, layout.name);
        }
    }

    [Test]
    public void EveryGuardCanWalkHisRoute()
    {
        foreach (LevelLayout layout in AllLayouts())
        {
            Assert.IsNotEmpty(layout.guards, layout.name);
            foreach (GuardRoute route in layout.guards)
            {
                Assert.IsEmpty(route.Problems(layout), layout.name + ": " + string.Join(" ", route.Problems(layout)));
            }
        }
    }

    [Test]
    public void EveryLevelHasMoreEyesThanTheOneBeforeAndCamerasNoNarrower()
    {
        int eyesBefore = 0;
        float coneBefore = 0f;
        foreach (string path in LevelPaths)
        {
            LevelSettings level = AssetDatabase.LoadAssetAtPath<LevelSettings>(path);
            LevelLayout layout = level.layout;
            int cameras = layout.FindAll(LevelLayout.CameraOne).Count + layout.FindAll(LevelLayout.CameraTwo).Count;
            int eyes = layout.guards.Count + cameras;

            Assert.Greater(eyes, eyesBefore, level.name);
            // The playtest bots showed that a wider cone on the medium level closes the junction, so it may stay the same.
            Assert.GreaterOrEqual(level.cameraConeAngle, coneBefore, level.name);
            eyesBefore = eyes;
            coneBefore = level.cameraConeAngle;
        }
    }

    [Test]
    public void EveryLevelHasItsOwnScene()
    {
        var scenes = new HashSet<string>();
        foreach (string path in LevelPaths)
        {
            Assert.IsTrue(scenes.Add(AssetDatabase.LoadAssetAtPath<LevelSettings>(path).sceneName), path);
        }
    }
}
