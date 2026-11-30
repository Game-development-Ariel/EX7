using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the math of the on-screen marker: in view it stays on the place, and out of view it goes to the edge, pointing the right way.</summary>
public class ScreenEdgeTests
{
    private const float Tolerance = 0.0001f;
    private const float Edge = 0.4f;
    private const float InFront = 5f;
    private const float Behind = -5f;

    [Test]
    public void APlaceInViewKeepsItsSpot()
    {
        Vector2 place = ScreenEdge.Place(new Vector3(0.6f, 0.45f, InFront), Edge, out bool outOfView);

        Assert.IsFalse(outOfView);
        Assert.AreEqual(0.1f, place.x, Tolerance);
        Assert.AreEqual(-0.05f, place.y, Tolerance);
    }

    [Test]
    public void APlaceToTheRightIsPushedToTheRightEdge()
    {
        Vector2 place = ScreenEdge.Place(new Vector3(1.5f, 0.5f, InFront), Edge, out bool outOfView);

        Assert.IsTrue(outOfView);
        Assert.AreEqual(Edge, place.x, Tolerance);
        Assert.AreEqual(0f, place.y, Tolerance);
    }

    [Test]
    public void APlaceBehindIsAlwaysOutOfViewAndFlippedBack()
    {
        // Behind the camera and to the right comes out mirrored, on the left. The marker must say "turn right".
        Vector2 place = ScreenEdge.Place(new Vector3(0.3f, 0.5f, Behind), Edge, out bool outOfView);

        Assert.IsTrue(outOfView);
        Assert.AreEqual(Edge, place.x, Tolerance);
    }

    [Test]
    public void APlaceExactlyBehindGoesToTheBottom()
    {
        Vector2 place = ScreenEdge.Place(new Vector3(0.5f, 0.5f, Behind), Edge, out _);

        Assert.AreEqual(0f, place.x, Tolerance);
        Assert.AreEqual(-Edge, place.y, Tolerance);
    }

    [Test]
    public void AnOutOfViewPlaceNeverPassesTheEdge()
    {
        Vector2 place = ScreenEdge.Place(new Vector3(3f, -2f, InFront), Edge, out _);

        Assert.That(Mathf.Abs(place.x), Is.LessThanOrEqualTo(Edge + Tolerance));
        Assert.That(Mathf.Abs(place.y), Is.LessThanOrEqualTo(Edge + Tolerance));
    }

    [Test]
    public void TheArrowIsNotTurnedWhenItPointsDown()
    {
        Assert.AreEqual(0f, ScreenEdge.ArrowAngle(Vector2.down), Tolerance);
    }

    [Test]
    public void TheArrowTurnsAQuarterToPointRight()
    {
        Assert.AreEqual(90f, ScreenEdge.ArrowAngle(Vector2.right), Tolerance);
    }
}
