using NUnit.Framework;

/// <summary>Tests of the day counter of the ending film: where it starts and ends, that it never goes back, and that the last days tick one by one.</summary>
public class DayCounterTests
{
    // The count of the ending film: from day 141 to day 738 in 30 seconds, and the last 10 days take 0.6 seconds each.
    private const int FirstDay = 141;
    private const int LastDay = 738;
    private const float TotalSeconds = 30f;
    private const int TickingDays = 10;
    private const float SecondsPerTick = 0.6f;

    // The second the last days start to tick, and the day the counter shows then.
    private const float TickingStartsAt = TotalSeconds - TickingDays * SecondsPerTick;
    private const int DayWhenTickingStarts = LastDay - TickingDays;

    // The tests walk along the count in steps this long, in seconds. Shorter than a frame of the game.
    private const float SampleStep = 0.005f;

    private static int DayAt(float seconds)
    {
        return DayCounter.DayAt(seconds, FirstDay, LastDay, TotalSeconds, TickingDays, SecondsPerTick);
    }

    [Test]
    public void TheCountStartsOnTheFirstDay()
    {
        Assert.AreEqual(FirstDay, DayAt(0f));
    }

    [Test]
    public void BeforeTheCountStartsItShowsTheFirstDay()
    {
        Assert.AreEqual(FirstDay, DayAt(-5f));
    }

    [Test]
    public void TheCountEndsOnTheLastDay()
    {
        Assert.AreEqual(LastDay, DayAt(TotalSeconds));
    }

    [Test]
    public void TheLastDayIsNotReachedBeforeTheEnd()
    {
        Assert.Less(DayAt(TotalSeconds - SampleStep), LastDay);
    }

    [Test]
    public void TheCountNeverGoesBack()
    {
        int dayBefore = DayAt(0f);
        for (float seconds = 0f; seconds <= TotalSeconds + 1f; seconds += SampleStep)
        {
            int day = DayAt(seconds);
            Assert.GreaterOrEqual(day, dayBefore, "at second " + seconds);
            dayBefore = day;
        }
    }

    [Test]
    public void TheCountStaysBetweenTheFirstDayAndTheLast()
    {
        for (float seconds = 0f; seconds <= TotalSeconds + 1f; seconds += SampleStep)
        {
            Assert.That(DayAt(seconds), Is.InRange(FirstDay, LastDay));
        }
    }

    [Test]
    public void TheCountNeverPassesTheLastDayAfterTheEnd()
    {
        Assert.AreEqual(LastDay, DayAt(TotalSeconds + 0.001f));
        Assert.AreEqual(LastDay, DayAt(TotalSeconds * 2f));
        Assert.AreEqual(LastDay, DayAt(100000f));
    }

    [Test]
    public void TheTickingStartsOnTheDayTheRunningEnded()
    {
        // A moment after the ticking started, and long before the first tick is over.
        Assert.AreEqual(DayWhenTickingStarts, DayAt(TickingStartsAt + SampleStep));
    }

    [Test]
    public void EveryTickingDayIsShownForItsWholeTick()
    {
        // In the middle of tick number 0 no ticking day has passed yet, in the middle of tick number 1 one has passed, and so on.
        for (int tick = 0; tick < TickingDays; tick++)
        {
            float middleOfTheTick = TickingStartsAt + (tick + 0.5f) * SecondsPerTick;
            Assert.AreEqual(DayWhenTickingStarts + tick, DayAt(middleOfTheTick));
        }
    }

    [Test]
    public void TheLastDaysTickOneAtATime()
    {
        int dayBefore = DayAt(TickingStartsAt);
        for (float seconds = TickingStartsAt; seconds <= TotalSeconds; seconds += SampleStep)
        {
            int day = DayAt(seconds);
            Assert.LessOrEqual(day - dayBefore, 1, "at second " + seconds);
            dayBefore = day;
        }
        // The loop's last step can stop just short of the end, so the end itself is checked too.
        Assert.LessOrEqual(DayAt(TotalSeconds) - dayBefore, 1);
    }

    [Test]
    public void TheDaysRunFasterInTheMiddleThanAtTheStart()
    {
        const float stretch = 2f;
        int daysAtTheStart = DayAt(stretch) - DayAt(0f);
        int daysInTheMiddle = DayAt(TickingStartsAt / 2f + stretch) - DayAt(TickingStartsAt / 2f);
        int daysBeforeTheTicking = DayAt(TickingStartsAt) - DayAt(TickingStartsAt - stretch);

        Assert.Greater(daysInTheMiddle, daysAtTheStart);
        Assert.Greater(daysInTheMiddle, daysBeforeTheTicking);
    }

    [Test]
    public void ACountWithNoTickingDaysStillEndsOnTheLastDay()
    {
        Assert.AreEqual(FirstDay, DayCounter.DayAt(0f, FirstDay, LastDay, TotalSeconds, 0, SecondsPerTick));
        Assert.AreEqual(LastDay, DayCounter.DayAt(TotalSeconds, FirstDay, LastDay, TotalSeconds, 0, SecondsPerTick));
    }
}
