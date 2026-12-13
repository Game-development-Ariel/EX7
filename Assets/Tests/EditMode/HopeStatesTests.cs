using NUnit.Framework;

/// <summary>
/// Tests of the four states of the hope: where each state starts, and that less hope never makes the hero faster
/// or his work shorter.
/// </summary>
public class HopeStatesTests
{
    private const int FullHope = 100;

    [TestCase(0, HopeState.Despair)]
    [TestCase(24, HopeState.Despair)]
    [TestCase(25, HopeState.Broken)]
    [TestCase(49, HopeState.Broken)]
    [TestCase(50, HopeState.HoldingOn)]
    [TestCase(74, HopeState.HoldingOn)]
    [TestCase(75, HopeState.Faith)]
    [TestCase(100, HopeState.Faith)]
    public void EachStateStartsWhereTheDesignSays(int hope, HopeState expected)
    {
        Assert.AreEqual(expected, HopeStates.Of(hope));
    }

    [Test]
    public void MoreHopeNeverMakesTheHeroSlower()
    {
        float speedBefore = 0f;
        for (int hope = 0; hope <= FullHope; hope++)
        {
            float speed = HopeStates.SpeedPart(HopeStates.Of(hope));
            Assert.GreaterOrEqual(speed, speedBefore, "hope " + hope);
            speedBefore = speed;
        }
    }

    [Test]
    public void MoreHopeNeverMakesTheWorkLonger()
    {
        float timeBefore = float.MaxValue;
        for (int hope = 0; hope <= FullHope; hope++)
        {
            float time = HopeStates.WorkTime(HopeStates.Of(hope));
            Assert.LessOrEqual(time, timeBefore, "hope " + hope);
            timeBefore = time;
        }
    }

    [Test]
    public void WithFaithTheHeroWalksAndWorksAtHisNormalPace()
    {
        Assert.AreEqual(1f, HopeStates.SpeedPart(HopeState.Faith));
        Assert.AreEqual(1f, HopeStates.WorkTime(HopeState.Faith));
    }

    [Test]
    public void EvenInDespairTheHeroCanStillWalkAndWork()
    {
        // The game must stay possible to finish: despair slows him down, and never stops him.
        Assert.Greater(HopeStates.SpeedPart(HopeState.Despair), 0f);
        Assert.Less(HopeStates.WorkTime(HopeState.Despair), float.PositiveInfinity);
    }
}
