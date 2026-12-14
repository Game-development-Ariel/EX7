using UnityEngine;

/// <summary>
/// The math of the day counter in the ending film: which day the counter shows at a given second.
/// The count has two stretches. In the first, the days run: slowly, then fast, then slowly again.
/// In the second, the last few days tick one by one, each for the same time.
/// It is only math, with no objects of the game, so it can be tested alone.
/// </summary>
public static class DayCounter
{
    // The middle of the running stretch: until it the days speed up, and after it they slow down.
    private const float Middle = 0.5f;

    // Half the time, squared, is a quarter. Doubling it makes the first half of the time cover exactly half of the way.
    private const float Doubled = 2f;

    /// <summary>
    /// The day shown after the given seconds of counting.
    /// It starts at firstDay at second 0, never goes back, and reaches lastDay exactly at totalSeconds and stays there.
    /// tickingDays is how many of the last days tick one by one, and secondsPerTick is how long each of them takes.
    /// </summary>
    public static int DayAt(float seconds, int firstDay, int lastDay, float totalSeconds, int tickingDays, float secondsPerTick)
    {
        if (seconds <= 0f)
        {
            return firstDay;
        }
        if (seconds >= totalSeconds || lastDay <= firstDay)
        {
            return lastDay;
        }

        // The ticking stretch can't have more days than the whole count, or take longer than the whole count.
        int ticks = Mathf.Clamp(tickingDays, 0, lastDay - firstDay);
        float tickingSeconds = Mathf.Min(ticks * secondsPerTick, totalSeconds);

        // The running stretch gets the days and the seconds that are left.
        int runningDays = lastDay - firstDay - ticks;
        float runningSeconds = totalSeconds - tickingSeconds;

        if (seconds < runningSeconds)
        {
            float partOfTheTime = seconds / runningSeconds;
            return firstDay + Mathf.FloorToInt(runningDays * SpeedUpThenSlowDown(partOfTheTime));
        }

        // The ticking stretch starts on the day the running stretch ended, and adds one day for every full tick that passed.
        // The time is between runningSeconds and totalSeconds here, so tickingSeconds and ticks are both above zero.
        int dayWhenTickingStarts = firstDay + runningDays;
        float secondsOfOneTick = tickingSeconds / ticks;
        int ticksPassed = Mathf.FloorToInt((seconds - runningSeconds) / secondsOfOneTick);
        return Mathf.Min(dayWhenTickingStarts + ticksPassed, lastDay);
    }

    /// <summary>
    /// Turns the part of the time that passed (0 to 1) into the part of the way that was done (0 to 1).
    /// In the first half the speed grows steadily, like a falling stone: the way is the time squared, doubled.
    /// The second half is the mirror picture of the first: the same curve, counted back from the end, so the speed drops steadily to zero.
    /// Both halves give exactly one half in the middle, and the result only goes up, so the day never goes back.
    /// </summary>
    private static float SpeedUpThenSlowDown(float partOfTheTime)
    {
        if (partOfTheTime < Middle)
        {
            return Doubled * partOfTheTime * partOfTheTime;
        }
        float partLeft = 1f - partOfTheTime;
        return 1f - Doubled * partLeft * partLeft;
    }
}
