using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the security camera's turn from side to side.</summary>
public class CameraSweepTests
{
    private const float Middle = 90f;
    private const float Sweep = 60f;
    private const float Seconds = 8f;
    private const float Tolerance = 0.001f;

    // The test of the ends looks at the camera this often, in seconds, over this many whole sweeps.
    private const float SecondsBetweenLooks = 0.1f;
    private const float SweepsToWatch = 2f;

    // More cameras than any level has, to check that the spread holds.
    private const int ManyCameras = 10;

    // With 10 cameras the golden steps leave every two of them at least this far apart (the closest pair is about 0.056 apart).
    private const float SmallestGap = 0.05f;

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
        for (float time = 0f; time < Seconds * SweepsToWatch; time += SecondsBetweenLooks)
        {
            float yaw = CameraSweep.Yaw(Middle, Sweep, Seconds, time);
            Assert.LessOrEqual(yaw, Middle + Sweep / 2f + Tolerance);
            Assert.GreaterOrEqual(yaw, Middle - Sweep / 2f - Tolerance);
        }
    }

    [Test]
    public void HalfASweepAheadItFacesTheOtherEnd()
    {
        float quarter = Seconds / 4f;
        float ahead = quarter + Seconds / 2f;
        Assert.AreEqual(Middle - Sweep / 2f, CameraSweep.Yaw(Middle, Sweep, Seconds, ahead), Tolerance);
    }

    [Test]
    public void TheFirstCameraStartsInTheMiddleOfItsSweep()
    {
        Assert.AreEqual(0f, CameraSweep.SpreadOffset(0), Tolerance);
    }

    [Test]
    public void EveryOffsetIsAPartOfOneSweep()
    {
        for (int camera = 0; camera < ManyCameras; camera++)
        {
            float offset = CameraSweep.SpreadOffset(camera);
            Assert.GreaterOrEqual(offset, 0f);
            Assert.Less(offset, 1f);
        }
    }

    [Test]
    public void NoTwoCamerasTurnTogether()
    {
        for (int first = 0; first < ManyCameras; first++)
        {
            for (int second = first + 1; second < ManyCameras; second++)
            {
                float gap = Mathf.Abs(CameraSweep.SpreadOffset(first) - CameraSweep.SpreadOffset(second));
                // Offsets are around a circle: 0.95 and 0.05 are only 0.1 apart.
                float aroundTheCircle = Mathf.Min(gap, 1f - gap);
                Assert.Greater(aroundTheCircle, SmallestGap, $"Cameras {first} and {second} turn almost together");
            }
        }
    }
}
