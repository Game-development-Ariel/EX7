using UnityEngine;

/// <summary>
/// One level of the game: its map, its name in the menu, the line shown when the hero opens his eyes,
/// and how its security cameras behave. Easy, medium and hard are three assets of this kind, built from the
/// stages of the design (stage 2 "day 23", stage 3 "day 140", stage 4 "the night").
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Level Settings")]
public class LevelSettings : ScriptableObject
{
    [Tooltip("The words on the level's button in the main menu")]
    public string menuLabel = "Level";

    [Tooltip("The scene of the level. The builder saves it under this name, and the menu loads it by this name")]
    public string sceneName = "Level";

    [Tooltip("The line shown when the hero opens his eyes, like the caption of the stage in the design")]
    public string caption = "";

    public LevelLayout layout;

    [Header("Security cameras")]
    [Tooltip("The width of a camera's cone, in degrees. The design: 45 easy, 60 medium, 75 hard")]
    [Range(1f, 179f)] public float cameraConeAngle = 60f;

    [Tooltip("How far a camera turns from one side to the other, in degrees")]
    [Range(0f, 180f)] public float cameraSweepAngle = 90f;

    [Tooltip("Seconds for one full sweep, there and back")]
    [Min(0.1f)] public float cameraSweepSeconds = 10f;

    [Tooltip("How far a camera sees, in meters")]
    [Min(0.1f)] public float cameraRange = 9f;
}
