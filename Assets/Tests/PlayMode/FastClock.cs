using UnityEngine;

/// <summary>
/// Makes a play test run fast and the same on every computer.
/// Every frame counts as a fixed piece of game time, however long the computer needed for it.
/// So the game runs as fast as the computer can, and a slow frame never makes the bot late.
/// It also keeps the run silent.
/// </summary>
public class FastClock
{
    // The game time of one frame before the time scale, in seconds. 50 frames a second, like the physics.
    private const float FrameSeconds = 0.02f;

    // How many times faster than real play the game time runs. One frame is then 0.04 seconds of game time.
    private const float Speed = 2f;

    private const float NormalSpeed = 1f;
    private const float Silent = 0f;

    // 0 tells Unity to measure real time again.
    private const float RealTime = 0f;

    /// <summary>The game time that passes in one frame while the clock is fast, in seconds.</summary>
    public static float GameSecondsPerFrame => FrameSeconds * Speed;

    public void Start()
    {
        Time.captureDeltaTime = FrameSeconds;
        Time.timeScale = Speed;
        AudioListener.volume = Silent;
    }

    public void Stop()
    {
        Time.captureDeltaTime = RealTime;
        Time.timeScale = NormalSpeed;
    }
}
