using NUnit.Framework;

/// <summary>Tests of the security camera's turn from side to side.</summary>
public class CameraSweepTests
{
    private const float Middle = 90f;
    private const float Sweep = 60f;
    private const float Seconds = 8f;
    private const float Tolerance = 0.001f;

    [Test]
    public void AtTheStartItFacesTheMiddle()
    {
        Assert.AreEqual(Middle, CameraSweep.Yaw(Middle, Sweep, Seconds, 0f), Tolerance);
    }

    [Test]
    public void AQuarterOfTheWayItIsAtOneEndAndThreeQuartersAtTheOther()
    {
        Assert.AreEqual(Middle + Sweep / 2f, CameraSweep.Yaw(Middle, Sweep, Seconds, Seconds / 4f), Tolerance);
        Assert.AreEqual(Middle - Sweep / 2f, CameraSweep.Yaw(Middle, Sweep, Seconds, Seconds * 3f / 4f), Tolerance);
    }

    [Test]
    public void AfterAWholeSweepItIsBackInTheMiddle()
    {
        Assert.AreEqual(Middle, CameraSweep.Yaw(Middle, Sweep, Seconds, Seconds), Tolerance);
    }

    [Test]
    public void ItNeverTurnsPastItsEnds()
    {
        for (float time = 0f; time < Seconds * 2f; time += 0.1f)
        {
            float yaw = CameraSweep.Yaw(Middle, Sweep, Seconds, time);
            Assert.LessOrEqual(yaw, Middle + Sweep / 2f + Tolerance);
            Assert.GreaterOrEqual(yaw, Middle - Sweep / 2f - Tolerance);
        }
    }
}
