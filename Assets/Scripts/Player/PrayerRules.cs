/// <summary>
/// The numbers of the design's hope rules for a prayer, with no Unity objects, so they can be tested:
/// "a verse grows weaker when it is repeated": the first prayer of a level gives everything, the second half, the third nothing.
/// </summary>
public static class PrayerRules
{
    // How many times he prayed before the second prayer of a level.
    private const int PrayersBeforeTheSecond = 1;

    // The second prayer gives the full gain divided by this: half.
    private const int SecondPrayerDivider = 2;

    /// <summary>
    /// The hope a prayer gives. prayersBefore is how many times he already prayed in this level (0 for the first prayer).
    /// </summary>
    public static int Gain(int prayersBefore, int fullGain)
    {
        if (prayersBefore == 0)
        {
            return fullGain;
        }
        return prayersBefore == PrayersBeforeTheSecond ? fullGain / SecondPrayerDivider : 0;
    }

    /// <summary>The seconds he still has to wait before the next prayer. 0 when he can pray now.</summary>
    public static float SecondsToWait(float now, float lastPrayerTime, float secondsBetweenPrayers, int prayersBefore)
    {
        if (prayersBefore == 0)
        {
            return 0f;
        }
        float left = lastPrayerTime + secondsBetweenPrayers - now;
        return left > 0f ? left : 0f;
    }
}
