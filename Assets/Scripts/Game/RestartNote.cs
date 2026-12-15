using UnityEngine;

/// <summary>
/// One note that survives reloading the scene: "start right in the stage". The pause menu's Restart leaves it before it reloads,
/// and the main menu and the opening film read it and step aside. It is used once and then cleared.
/// The note is kept in PlayerPrefs, the same place that remembers the films were watched, so no script holds it.
/// </summary>
public static class RestartNote
{
    // The name the note is saved under.
    private const string Key = "RestartInStage";

    // What is saved under the name: PlayerPrefs has no yes and no, so they are two numbers.
    private const int No = 0;
    private const int Yes = 1;

    /// <summary>True when Restart left the note and nobody cleared it yet.</summary>
    public static bool IsLeft => PlayerPrefs.GetInt(Key, No) == Yes;

    /// <summary>Asks the next scene to start right in the stage, with no menu and no film.</summary>
    public static void Leave()
    {
        PlayerPrefs.SetInt(Key, Yes);
    }

    /// <summary>Takes the note away, so the next visit to the menu shows it.</summary>
    public static void Clear()
    {
        PlayerPrefs.DeleteKey(Key);
    }
}
