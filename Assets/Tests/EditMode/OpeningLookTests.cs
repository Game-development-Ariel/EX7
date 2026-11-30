using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of how the opening film's look moves toward the look of the current part.</summary>
public class OpeningLookTests
{
    private const float Tolerance = 0.0001f;

    [Test]
    public void AStepMovesEveryValueTowardTheTarget()
    {
        var look = new OpeningLook();
        var target = new OpeningLook { dance = 1f, smoke = 1f, sun = 1f };

        look.MoveTowards(target, 0.25f);

        Assert.AreEqual(0.25f, look.dance, Tolerance);
        Assert.AreEqual(0.25f, look.smoke, Tolerance);
        Assert.AreEqual(0.25f, look.sun, Tolerance);
    }

    [Test]
    public void AValueNeverPassesTheTarget()
    {
        var look = new OpeningLook();
        var target = new OpeningLook { beams = 0.3f };

        look.MoveTowards(target, 5f);

        Assert.AreEqual(0.3f, look.beams, Tolerance);
    }

    [Test]
    public void ValuesGoDownAsWellAsUp()
    {
        var look = new OpeningLook { dance = 1f };

        look.MoveTowards(new OpeningLook(), 0.4f);

        Assert.AreEqual(0.6f, look.dance, Tolerance);
    }

    [Test]
    public void TheSkyColorMovesTowardTheTargetColor()
    {
        var look = new OpeningLook();
        var target = new OpeningLook { skyTop = new Color(1f, 0f, 0f, 1f) };

        look.MoveTowards(target, 100f);

        Assert.AreEqual(target.skyTop, look.skyTop);
    }

    [Test]
    public void AZeroStepChangesNothing()
    {
        var look = new OpeningLook { fall = 0.5f };

        look.MoveTowards(new OpeningLook { fall = 1f }, 0f);

        Assert.AreEqual(0.5f, look.fall, Tolerance);
    }

    [Test]
    public void TheTargetIsNotChanged()
    {
        var target = new OpeningLook { hands = 1f };

        new OpeningLook().MoveTowards(target, 0.5f);

        Assert.AreEqual(1f, target.hands, Tolerance);
    }
}
