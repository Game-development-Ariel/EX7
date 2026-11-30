using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of checking a guard's route against the map: every leg must be a straight walk over floor.</summary>
public class GuardRouteTests
{
    private LevelLayout layout;

    [SetUp]
    public void CreateLayout()
    {
        layout = ScriptableObject.CreateInstance<LevelLayout>();
        // A ring corridor around a block of rock.
        layout.rows = new[]
        {
            "#####",
            "#...#",
            "#.#.#",
            "#...#",
            "#####",
        };
    }

    [TearDown]
    public void DestroyLayout()
    {
        Object.DestroyImmediate(layout);
    }

    private static GuardRoute Route(params Vector2Int[] tiles)
    {
        var route = new GuardRoute();
        foreach (Vector2Int tile in tiles)
        {
            route.stops.Add(new RouteStop { tile = tile });
        }
        return route;
    }

    [Test]
    public void ARouteAroundTheRingIsFine()
    {
        GuardRoute route = Route(new Vector2Int(1, 1), new Vector2Int(3, 1), new Vector2Int(3, 3), new Vector2Int(1, 3));

        Assert.IsEmpty(route.Problems(layout));
    }

    [Test]
    public void TheLegBackToTheFirstStopIsCheckedToo()
    {
        // From (3,3) back to (1,1) is a diagonal through the rock.
        GuardRoute route = Route(new Vector2Int(1, 1), new Vector2Int(3, 1), new Vector2Int(3, 3));

        Assert.AreEqual(1, route.Problems(layout).Count);
    }

    [Test]
    public void ALegThroughRockIsAProblem()
    {
        GuardRoute route = Route(new Vector2Int(2, 1), new Vector2Int(2, 3));

        Assert.AreEqual(2, route.Problems(layout).Count); // There and back.
    }

    [Test]
    public void ARouteNeedsTwoStops()
    {
        Assert.IsNotEmpty(Route(new Vector2Int(1, 1)).Problems(layout));
    }

    [Test]
    public void TheWalkedTilesAreEveryTileOnEveryLeg()
    {
        GuardRoute route = Route(new Vector2Int(1, 1), new Vector2Int(3, 1), new Vector2Int(3, 3), new Vector2Int(1, 3));

        HashSet<Vector2Int> walked = route.WalkedTiles(layout);

        Assert.AreEqual(8, walked.Count); // The whole ring.
        Assert.IsFalse(walked.Contains(new Vector2Int(2, 2))); // The rock in the middle.
    }
}
