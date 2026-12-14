using UnityEngine;

/// <summary>
/// Listens to the bombings: PowerOut and PowerBack. It knows if the power is out now, and after the first power cut
/// it also knows how long a cut lasts, so the smart bot can tell how many dark seconds are left.
/// </summary>
public class PowerWatch
{
    private readonly GameEvent powerOut = GameFiles.Event(GameFiles.PowerOut);
    private readonly GameEvent powerBack = GameFiles.Event(GameFiles.PowerBack);
    private float outSince;

    // How long a power cut lasts. 0 until the first cut ended: before that the bot does not count on any dark second.
    private float secondsOfACut;

    public PowerWatch()
    {
        powerOut.Subscribe(OnPowerOut);
        powerBack.Subscribe(OnPowerBack);
    }

    public bool IsOut { get; private set; }

    /// <summary>The number of power cuts that started since the level began. A bot looks at it to see that something changed.</summary>
    public int Changes { get; private set; }

    /// <summary>True when the power is out now and, as far as the bot knows, will still be out at this time.</summary>
    public bool IsOutAt(float time)
    {
        return IsOut && time < outSince + secondsOfACut;
    }

    public void Dispose()
    {
        powerOut.Unsubscribe(OnPowerOut);
        powerBack.Unsubscribe(OnPowerBack);
    }

    private void OnPowerOut()
    {
        IsOut = true;
        outSince = Time.time;
        Changes++;
    }

    private void OnPowerBack()
    {
        IsOut = false;
        secondsOfACut = Time.time - outSince;
        Changes++;
    }
}
