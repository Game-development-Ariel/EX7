using UnityEngine;

/// <summary>
/// Finds the game's assets for the tests: the event assets and the level assets.
/// The game holds these assets in its scenes. A test loads the same assets from the project folder,
/// so it can listen to the same events. This works in the Unity editor, where the play tests run.
/// </summary>
public static class GameFiles
{
    public const string PlayerCaught = "PlayerCaught";
    public const string HeroAwake = "HeroAwake";
    public const string LevelWon = "LevelWon";
    public const string DayLost = "DayLost";
    public const string Prayed = "Prayed";
    public const string PowerOut = "PowerOut";
    public const string PowerBack = "PowerBack";
    public const string CellCheckComing = "CellCheckComing";
    public const string MeterDug = "MeterDug";
    public const string TaskDone = "TaskDone";

    public const string Easy = "Easy";
    public const string Medium = "Medium";
    public const string Hard = "Hard";
    public const string TutorialScene = "Tutorial";

    private const string EventsFolder = "Assets/Data/Events/";
    private const string LevelsFolder = "Assets/Data/Levels/";
    private const string TutorialLayoutPath = "Assets/Data/TutorialLayout.asset";
    private const string AssetEnding = ".asset";
    private const string LevelEnding = "Level.asset";

    /// <summary>The event asset with this name, for example "PlayerCaught".</summary>
    public static GameEvent Event(string name)
    {
        return Load<GameEvent>(EventsFolder + name + AssetEnding);
    }

    /// <summary>The settings of a level: "Easy", "Medium" or "Hard".</summary>
    public static LevelSettings Level(string name)
    {
        return Load<LevelSettings>(LevelsFolder + name + LevelEnding);
    }

    /// <summary>The map of the tutorial.</summary>
    public static LevelLayout TutorialLayout()
    {
        return Load<LevelLayout>(TutorialLayoutPath);
    }

    private static T Load<T>(string path) where T : Object
    {
#if UNITY_EDITOR
        T asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            throw new System.IO.FileNotFoundException("The tests did not find the game asset " + path);
        }
        return asset;
#else
        throw new System.NotSupportedException("The play tests run in the Unity editor only: " + path);
#endif
    }
}
