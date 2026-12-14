using NUnit.Framework;

/// <summary>
/// Tests of the digging strokes: how many strokes a meter takes, when a stroke hits the earth,
/// and where the tool is during a stroke.
/// </summary>
public class StrokeRulesTests
{
    private const float SecondsPerMeter = 6f;
    private const float SecondsPerStroke = 0.85f;
    private const int Strokes = 7;
    private const float HitPart = 0.45f;
    private const float Tolerance = 0.0001f;

    [Test]
    public void AMeterOfSixSecondsTakesSevenStrokes()
    {
        Assert.AreEqual(Strokes, StrokeRules.StrokesInMeter(SecondsPerMeter, SecondsPerStroke));
    }

    [Test]
    public void AVeryShortMeterStillTakesOneStroke()
    {
        Assert.AreEqual(1, StrokeRules.StrokesInMeter(0.1f, SecondsPerStroke));
    }

    [Test]
    public void NothingHasLandedBeforeTheFirstHit()
    {
        float justBefore = (HitPart - 0.05f) / Strokes;
        Assert.AreEqual(0, StrokeRules.LandedStrokes(justBefore, Strokes, HitPart));
    }

    [Test]
    public void TheFirstStrokeLandsAtItsHitMoment()
    {
        float justAfter = (HitPart + 0.05f) / Strokes;
        Assert.AreEqual(1, StrokeRules.LandedStrokes(justAfter, Strokes, HitPart));
    }

    [Test]
    public void AFinishedMeterHasAllItsStrokes()
    {
        Assert.AreEqual(Strokes, StrokeRules.LandedStrokes(1f, Strokes, HitPart));
    }

    [Test]
    public void TheEarthGoesBackOneStepForEveryStroke()
    {
        Assert.AreEqual(0f, StrokeRules.DugPart(0, Strokes), Tolerance);
        Assert.AreEqual(3f / Strokes, StrokeRules.DugPart(3, Strokes), Tolerance);
        Assert.AreEqual(1f, StrokeRules.DugPart(Strokes, Strokes), Tolerance);
    }

    [Test]
    public void ThePhaseStartsAgainWithEveryStroke()
    {
        Assert.AreEqual(0.5f, StrokeRules.Phase(1.5f / Strokes, Strokes), Tolerance);
        Assert.AreEqual(0.5f, StrokeRules.Phase(4.5f / Strokes, Strokes), Tolerance);
    }

    [Test]
    public void TheToolRestsAtTheStartOfAStroke()
    {
        Assert.AreEqual(0f, StrokeRules.Reach(0f, HitPart), Tolerance);
    }

    [Test]
    public void TheToolIsPulledBackBeforeItStrikes()
    {
        Assert.Less(StrokeRules.Reach(HitPart * 0.5f, HitPart), 0f);
    }

    [Test]
    public void TheToolIsInTheEarthAtTheHit()
    {
        Assert.AreEqual(1f, StrokeRules.Reach(HitPart, HitPart), Tolerance);
    }

    [Test]
    public void TheToolIsBackAtRestWhenTheStrokeEnds()
    {
        Assert.AreEqual(0f, StrokeRules.Reach(1f, HitPart), Tolerance);
    }
}
