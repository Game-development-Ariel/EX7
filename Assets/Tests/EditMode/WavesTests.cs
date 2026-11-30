using NUnit.Framework;

/// <summary>Tests of the shared wave math: the beat of the music, the sine waves, the spread over a list, and walking through a repeating list.</summary>
public class WavesTests
{
    private const float Tolerance = 0.0001f;
    private const float QuarterCycle = 0.25f;
    private const float ThreeQuarterCycles = 0.75f;

    [Test]
    public void OneMinuteHasAsManyBeatsAsTheTempo()
    {
        Assert.AreEqual(140f, Waves.Beats(Waves.SecondsPerMinute, 140f), Tolerance);
    }

    [Test]
    public void TheSineIsHighestAfterAQuarterCycleAndLowestAfterThreeQuarters()
    {
        Assert.AreEqual(1f, Waves.Sine(QuarterCycle), Tolerance);
        Assert.AreEqual(-1f, Waves.Sine(ThreeQuarterCycles), Tolerance);
    }

    [Test]
    public void TheSineRepeatsEveryCycle()
    {
        Assert.AreEqual(Waves.Sine(QuarterCycle), Waves.Sine(QuarterCycle + 3f), Tolerance);
    }

    [Test]
    public void TheZeroToOneSineStaysBetweenZeroAndOne()
    {
        Assert.AreEqual(1f, Waves.Sine01(QuarterCycle), Tolerance);
        Assert.AreEqual(0f, Waves.Sine01(ThreeQuarterCycles), Tolerance);
    }

    [Test]
    public void TheSpreadIsAlwaysBetweenZeroAndOne()
    {
        for (int i = 0; i < 50; i++)
        {
            float spread = Waves.Spread(i, 0.37f);
            Assert.That(spread, Is.InRange(0f, 1f));
        }
    }

    [Test]
    public void NeighborsInTheSpreadGetDifferentNumbers()
    {
        Assert.AreNotEqual(Waves.Spread(1, 0.37f), Waves.Spread(2, 0.37f));
    }

    [Test]
    public void NeighborsAlternate()
    {
        Assert.AreEqual(1f, Waves.Alternate(0));
        Assert.AreEqual(-1f, Waves.Alternate(1));
        Assert.AreEqual(1f, Waves.Alternate(2));
    }

    [Test]
    public void TheNoiseStaysBetweenMinusOneAndOne()
    {
        for (int i = 0; i < 100; i++)
        {
            Assert.That(Waves.Noise(i * 0.37f, 10f), Is.InRange(-1f, 1f));
        }
    }

    [Test]
    public void ACycleThroughAnEmptyListFails()
    {
        Assert.IsFalse(Waves.Cycle(5f, 1f, 0, out _, out _, out _));
    }

    [Test]
    public void ACycleIsHalfWayBetweenTwoItems()
    {
        Assert.IsTrue(Waves.Cycle(1.5f, 1f, 3, out int from, out int to, out float between));

        Assert.AreEqual(1, from);
        Assert.AreEqual(2, to);
        Assert.AreEqual(0.5f, between, Tolerance);
    }

    [Test]
    public void AfterTheLastItemComesTheFirst()
    {
        Waves.Cycle(2.5f, 1f, 3, out int from, out int to, out _);

        Assert.AreEqual(2, from);
        Assert.AreEqual(0, to);
    }

    [Test]
    public void ACycleWrapsAroundAfterTheWholeList()
    {
        Waves.Cycle(7f, 1f, 3, out int from, out _, out float between);

        Assert.AreEqual(1, from);
        Assert.AreEqual(0f, between, Tolerance);
    }
}
