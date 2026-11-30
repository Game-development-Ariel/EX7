/// <summary>
/// One note that survives reloading the scene: "start right in the stage". The pause menu's Restart writes it before it reloads,
/// and the main menu and the opening film read it and step aside. It is used once and then cleared.
/// </summary>
public static class SessionStart
{
    public static bool GoStraightToStage { get; set; }
}
