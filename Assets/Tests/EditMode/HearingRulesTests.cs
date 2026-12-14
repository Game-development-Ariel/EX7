using NUnit.Framework;

/// <summary>
/// Tests of the guards' ears: what gives the hero away in his tunnel, when steps count as coming closer,
/// and how a guard's suspicion fills and empties.
/// </summary>
public class HearingRulesTests
{
    private const float WarningDistance = 9f;
    private const float SecondsToNotice = 1.5f;
    private const float SecondsToForget = 2f;
    private const float Tolerance = 0.0001f;

    [Test]
    public void DarkAndQuietInTheTunnelIsSafe()
    {
        Assert.IsFalse(HearingRules.GivesHimAway(true, false, false));
    }

    [Test]
    public void TheLampGivesHimAwayEvenWhenHeIsQuiet()
    {
        Assert.IsTrue(HearingRules.GivesHimAway(true, true, false));
    }

    [Test]
    public void DiggingGivesHimAwayEvenInTheDark()
    {
        Assert.IsTrue(HearingRules.GivesHimAway(true, false, true));
    }

    [Test]
    public void OutsideTheTunnelTheEarsDoNotCount()
    {
        Assert.IsFalse(HearingRules.GivesHimAway(false, true, true));
    }

    [Test]
    public void AGuardWhoWalksCloserInsideTheWarningDistanceIsComing()
    {
        Assert.IsTrue(HearingRules.IsComing(8f, 7.9f, WarningDistance, false));
    }

    [Test]
    public void AGuardWhoIsStillFarIsNotComing()
    {
        Assert.IsFalse(HearingRules.IsComing(12f, 11.9f, WarningDistance, false));
    }

    [Test]
    public void AGuardWhoWalksAwayIsNotComing()
    {
        Assert.IsFalse(HearingRules.IsComing(6f, 6.1f, WarningDistance, true));
    }

    [Test]
    public void AGuardWhoStopsForAMomentIsStillComing()
    {
        Assert.IsTrue(HearingRules.IsComing(6f, 6f, WarningDistance, true));
    }

    [Test]
    public void AGuardWhoStandsAndWasNotComingIsNotComing()
    {
        Assert.IsFalse(HearingRules.IsComing(6f, 6f, WarningDistance, false));
    }

    [Test]
    public void SuspicionFillsInTheTimeToNotice()
    {
        float half = HearingRules.NextSuspicion(0f, true, SecondsToNotice, SecondsToForget, SecondsToNotice / 2f);
        Assert.AreEqual(0.5f, half, Tolerance);
    }

    [Test]
    public void SuspicionEmptiesInTheTimeToForget()
    {
        float half = HearingRules.NextSuspicion(1f, false, SecondsToNotice, SecondsToForget, SecondsToForget / 2f);
        Assert.AreEqual(0.5f, half, Tolerance);
    }

    [Test]
    public void SuspicionStaysBetweenZeroAndOne()
    {
        Assert.AreEqual(1f, HearingRules.NextSuspicion(0.9f, true, SecondsToNotice, SecondsToForget, 10f), Tolerance);
        Assert.AreEqual(0f, HearingRules.NextSuspicion(0.1f, false, SecondsToNotice, SecondsToForget, 10f), Tolerance);
    }
}
