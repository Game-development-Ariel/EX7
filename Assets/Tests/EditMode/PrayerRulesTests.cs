using NUnit.Framework;

/// <summary>
/// Tests of the rules of a prayer: the first gives all its hope, the second half, the third nothing,
/// and between two prayers the hero has to wait.
/// </summary>
public class PrayerRulesTests
{
    private const int FullGain = 20;
    private const float SecondsBetween = 60f;

    [Test]
    public void TheFirstPrayerGivesAllItsHope()
    {
        Assert.AreEqual(FullGain, PrayerRules.Gain(0, FullGain));
    }

    [Test]
    public void TheSecondPrayerGivesHalf()
    {
        Assert.AreEqual(FullGain / 2, PrayerRules.Gain(1, FullGain));
    }

    [TestCase(2)]
    [TestCase(3)]
    [TestCase(10)]
    public void FromTheThirdPrayerOnThereIsNoMoreHopeToGet(int prayersBefore)
    {
        Assert.AreEqual(0, PrayerRules.Gain(prayersBefore, FullGain));
    }

    [Test]
    public void TheFirstPrayerNeedsNoWaiting()
    {
        Assert.AreEqual(0f, PrayerRules.SecondsToWait(5f, 0f, SecondsBetween, 0));
    }

    [Test]
    public void RightAfterAPrayerTheHeroWaitsTheWholeTime()
    {
        Assert.AreEqual(SecondsBetween, PrayerRules.SecondsToWait(100f, 100f, SecondsBetween, 1));
    }

    [Test]
    public void TheWaitGetsShorterAsTimePasses()
    {
        Assert.AreEqual(20f, PrayerRules.SecondsToWait(140f, 100f, SecondsBetween, 1), 0.001f);
    }

    [Test]
    public void AfterTheWaitHeCanPrayAgain()
    {
        Assert.AreEqual(0f, PrayerRules.SecondsToWait(100f + SecondsBetween, 100f, SecondsBetween, 1));
        Assert.AreEqual(0f, PrayerRules.SecondsToWait(500f, 100f, SecondsBetween, 1));
    }
}
