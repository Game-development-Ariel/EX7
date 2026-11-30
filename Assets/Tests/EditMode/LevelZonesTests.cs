using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of splitting a map into areas, and of choosing the tiles the dressing stands on.</summary>
public class LevelZonesTests
{
    private LevelLayout layout;

    [SetUp]
    public void CreateLayout()
    {
        layout = ScriptableObject.CreateInstance<LevelLayout>();
        // A cell, its door, a corridor, and a guards' room with a strong lamp's place (M) in it.
        layout.rows = new[]
        {
            "###########",
            "#S.D...rrr#",
            "#..####rrr#",
            "#######rrM#",
            "###########",
        };
    }

    [TearDown]
    public void DestroyLayout()
    {
        Object.DestroyImmediate(layout);
    }

    [Test]
    public void TheFloorOfTheCellAndOfTheCorridorAreToldApartByTheDoor()
    {
        Dictionary<Vector2Int, Zone> zones = LevelZones.Map(layout);

        Assert.AreEqual(Zone.Cell, zones[new Vector2Int(2, 1)]);
        Assert.AreEqual(Zone.Corridor, zones[new Vector2Int(5, 1)]);
        Assert.AreEqual(Zone.GuardRoom, zones[new Vector2Int(8, 2)]);
    }

    [Test]
    public void AThingOnTheFloorBelongsToTheAreaAroundIt()
    {
        Dictionary<Vector2Int, Zone> zones = LevelZones.Map(layout);

        Assert.AreEqual(Zone.GuardRoom, zones[new Vector2Int(9, 3)]); // The lamp's place, in the guards' room.
        Assert.AreEqual(Zone.Cell, zones[new Vector2Int(1, 1)]);      // The mattress, in the cell.
    }

    [Test]
    public void TheTunnelHeDigsIsItsOwnArea()
    {
        layout.rows = new[] { "#S.=~#" };

        Dictionary<Vector2Int, Zone> zones = LevelZones.Map(layout);

        Assert.AreEqual(Zone.DugTunnel, zones[new Vector2Int(3, 0)]);
        Assert.AreEqual(Zone.DugTunnel, zones[new Vector2Int(4, 0)]);
    }

    [Test]
    public void NothingStandsInADoorwayOrOnAThingOrWhereAGuardWalks()
    {
        Dictionary<Vector2Int, Zone> zones = LevelZones.Map(layout);
        var guardsWay = new HashSet<Vector2Int> { new Vector2Int(8, 2) };

        List<Vector2Int> floor = LevelZones.Candidates(layout, zones, Zone.GuardRoom, PropPlace.Floor, guardsWay);

        Assert.IsFalse(floor.Contains(new Vector2Int(7, 1))); // The doorway from the corridor.
        Assert.IsFalse(floor.Contains(new Vector2Int(9, 3))); // The lamp's place.
        Assert.IsFalse(floor.Contains(new Vector2Int(8, 2))); // Where the guard walks.
        Assert.IsTrue(floor.Contains(new Vector2Int(9, 1)));
    }

    [Test]
    public void AFloorThingNeverStandsInANarrowPassageButAWallThingMay()
    {
        Dictionary<Vector2Int, Zone> zones = LevelZones.Map(layout);
        var nobody = new HashSet<Vector2Int>();

        List<Vector2Int> floor = LevelZones.Candidates(layout, zones, Zone.Corridor, PropPlace.Floor, nobody);
        List<Vector2Int> wall = LevelZones.Candidates(layout, zones, Zone.Corridor, PropPlace.Wall, nobody);

        Assert.IsEmpty(floor);                                 // The corridor is one tile wide.
        Assert.IsTrue(wall.Contains(new Vector2Int(5, 1)));    // Its middle, away from both doorways.
        Assert.IsFalse(wall.Contains(new Vector2Int(4, 1)));   // Next to the door.
    }

    [Test]
    public void TheCandidatesAreInReadingOrder()
    {
        Dictionary<Vector2Int, Zone> zones = LevelZones.Map(layout);

        List<Vector2Int> ceiling = LevelZones.Candidates(layout, zones, Zone.GuardRoom, PropPlace.Ceiling, new HashSet<Vector2Int>());

        Assert.AreEqual(new Vector2Int(7, 1), ceiling[0]);
        Assert.AreEqual(new Vector2Int(8, 3), ceiling[ceiling.Count - 1]);
    }

    [Test]
    public void PickEvenlyTakesTheMiddleOfEqualParts()
    {
        var tiles = new List<Vector2Int>();
        for (int i = 0; i < 10; i++)
        {
            tiles.Add(new Vector2Int(i, 0));
        }

        List<Vector2Int> picked = LevelZones.PickEvenly(tiles, 2);

        Assert.AreEqual(new[] { new Vector2Int(2, 0), new Vector2Int(7, 0) }, picked);
    }

    [Test]
    public void PickEvenlyWithMoreThingsThanTilesTakesEveryTileOnce()
    {
        var tiles = new List<Vector2Int> { Vector2Int.zero, Vector2Int.one };

        Assert.AreEqual(tiles, LevelZones.PickEvenly(tiles, 5));
        Assert.IsEmpty(LevelZones.PickEvenly(tiles, 0));
    }

    [Test]
    public void TheEarthLayersSplitTheTunnelIntoEqualParts()
    {
        const int longest = 9;
        const int layers = 3;

        Assert.AreEqual(0, LevelDressing.LayerAt(1, longest, layers));
        Assert.AreEqual(0, LevelDressing.LayerAt(3, longest, layers));
        Assert.AreEqual(1, LevelDressing.LayerAt(4, longest, layers));
        Assert.AreEqual(2, LevelDressing.LayerAt(longest, longest, layers));
        Assert.AreEqual(0, LevelDressing.LayerAt(1, longest, 0)); // No layers at all.
    }
}
