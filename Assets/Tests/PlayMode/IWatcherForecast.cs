/// <summary>
/// Something that watches the tunnel and whose near future the smart bot can imagine: a walking guard or a turning camera.
/// The bot calls Sync to start from what it sees now, reads Pose, and calls Advance to move the picture forward in time.
/// </summary>
public interface IWatcherForecast
{
    /// <summary>Start again from what is seen right now.</summary>
    void Sync();

    /// <summary>Where the eye is at the imagined moment.</summary>
    EyePose Pose { get; }

    /// <summary>Move the imagined moment this many seconds forward.</summary>
    void Advance(float seconds);

    /// <summary>Stop listening to the game.</summary>
    void Dispose();
}
