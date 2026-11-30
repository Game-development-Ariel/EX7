using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of reading a level's text map.</summary>
public class LevelLayoutTests
{
    private LevelLayout layout;

    [SetUp]
    public void CreateLayout()
    {
        layout = ScriptableObject.CreateInstance<LevelLayout>();
        layout.tileSize = 2f;
        layout.rows = new[]
        {
            "######",
            "#S..C#",
            "#@..W#",
            "######",
        };
    }

    [TearDown]
    public void DestroyLayout()
    {
        Object.DestroyImmediate(layout);
    }

    [Test]
    public void TheSizeComesFromTheRows()
    {
        Assert.AreEqual(6, layout.ColumnCount);
        Assert.AreEqual(4, layout.RowCount);
    }

    [Test]
    public void EverythingOutsideTheMapIsWall()
    {
        Assert.IsTrue(layout.IsWall(-1, 0));
        Assert.IsTrue(layout.IsWall(0, 99));
        Assert.IsTrue(layout.IsWall(6, 1));
    }

    [Test]
    public void ThingsOnTheFloorAreNotWall()
    {
        Assert.IsFalse(layout.IsWall(1, 1)); // The mattress.
        Assert.IsFalse(layout.IsWall(2, 1)); // Plain floor.
        Assert.IsTrue(layout.IsWall(0, 0));
    }

    [Test]
    public void AWallNextToFloorTouchesFloorAndADeepWallDoesNot()
    {
        Assert.IsTrue(layout.TouchesFloor(0, 0));  // Diagonal to the mattress.
        Assert.IsFalse(layout.TouchesFloor(5, 0)); // Its neighbors are all wall.
    }

    [Test]
    public void ColumnsGoAlongXAndRowsGoDownAlongZ()
    {
        Assert.AreEqual(new Vector3(0f, 0f, 0f), layout.TileCenter(0, 0));
        Assert.AreEqual(new Vector3(6f, 0f, -4f), layout.TileCenter(3, 2));
    }

    [Test]
    public void FindAllGivesEveryPlaceOfASymbol()
    {
        List<Vector2Int> hero = layout.FindAll(LevelLayout.HeroStart);
        List<Vector2Int> walls = layout.FindAll(LevelLayout.Wall);

        Assert.AreEqual(new[] { new Vector2Int(1, 2) }, hero);
        Assert.AreEqual(16, walls.Count);
        Assert.IsEmpty(layout.FindAll(LevelLayout.Door));
    }

    [Test]
    public void ACameraOnTheWallIsWallAndFacesTheFloorNextToIt()
    {
        var camera = new Vector2Int(4, 1);

        Assert.IsTrue(layout.IsWall(camera));
        Assert.AreEqual(new Vector2Int(0, 1), layout.FirstOpenSide(camera)); // South, toward the water.
    }

    [Test]
    public void BothDoorsAreDoors()
    {
        layout.rows = new[] { "#Dd.#" };

        Assert.IsTrue(layout.IsDoor(1, 0));
        Assert.IsTrue(layout.IsDoor(2, 0));
        Assert.IsFalse(layout.IsDoor(3, 0));
    }

    [Test]
    public void EarthAndTheRootAreNotWalkableButTheDugTunnelIs()
    {
        layout.rows = new[] { "#=~Y#" };

        Assert.IsTrue(layout.IsWalkable(new Vector2Int(1, 0)));
        Assert.IsFalse(layout.IsWalkable(new Vector2Int(2, 0)));
        Assert.IsFalse(layout.IsWalkable(new Vector2Int(3, 0)));
        Assert.IsTrue(layout.IsDigTile(new Vector2Int(2, 0)));
    }

    [Test]
    public void TheHeroStartsAtTheAtSignAndWithoutItOnTheMattress()
    {
        Assert.AreEqual(new Vector2Int(1, 2), layout.HeroStartTile());

        layout.rows = new[] { "#..S#" };

        Assert.AreEqual(new Vector2Int(3, 0), layout.HeroStartTile());
    }

    [Test]
    public void UnknownSymbolsAreFoundOnceEach()
    {
        Assert.IsEmpty(layout.UnknownSymbols());

        layout.rows = new[] { "#1.Z1#" };

        Assert.AreEqual(new[] { '1', 'Z' }, layout.UnknownSymbols());
    }

    [Test]
    public void RowsOfAnotherLengthAreFound()
    {
        layout.rows = new[] { "####", "#..", "####", "#.#" };

        Assert.AreEqual(new[] { 1, 3 }, layout.RowsOfWrongLength());
    }

    [Test]
    public void APassageHasWallsOnTwoOppositeSides()
    {
        layout.rows = new[]
        {
            "#####",
            "#...#",
            "##.##",
            "#...#",
            "#...#",
            "#####",
        };

        Assert.AreEqual(LevelLayout.Passage.AlongZ, layout.PassageAt(2, 2));
        Assert.AreEqual(LevelLayout.Passage.AlongX, layout.PassageAt(1, 1));
        Assert.AreEqual(LevelLayout.Passage.Open, layout.PassageAt(2, 4));
    }

    [Test]
    public void TheCellEndsAtTheDoor()
    {
        layout.rows = new[]
        {
            "#######",
            "#S.D..#",
            "#..####",
            "#######",
        };

        HashSet<Vector2Int> cell = layout.CellTiles();

        Assert.AreEqual(4, cell.Count);
        Assert.IsTrue(cell.Contains(new Vector2Int(2, 2)));
        Assert.IsFalse(cell.Contains(new Vector2Int(3, 1))); // The door.
        Assert.IsFalse(cell.Contains(new Vector2Int(4, 1))); // Behind the door.
    }

    [Test]
    public void StepsAreCountedOnlyThroughTheTilesLetThrough()
    {
        layout.rows = new[] { "#B==~~.#" };

        Dictionary<Vector2Int, int> steps = layout.StepsFrom(new Vector2Int(1, 0), layout.IsDigTile);

        Assert.AreEqual(5, steps.Count); // The sandbags and four tunnel tiles. The floor after them is not a tunnel tile.
        Assert.AreEqual(0, steps[new Vector2Int(1, 0)]);
        Assert.AreEqual(4, steps[new Vector2Int(5, 0)]);
        Assert.IsFalse(steps.ContainsKey(new Vector2Int(6, 0)));
    }

    [Test]
    public void AStraightWalkGivesEveryTileOnTheWay()
    {
        List<Vector2Int> walk = layout.StraightWalk(new Vector2Int(1, 1), new Vector2Int(3, 1));

        Assert.AreEqual(new[] { new Vector2Int(1, 1), new Vector2Int(2, 1), new Vector2Int(3, 1) }, walk);
    }

    [Test]
    public void ADiagonalOrAWalkThroughRockIsNotAStraightWalk()
    {
        Assert.IsNull(layout.StraightWalk(new Vector2Int(1, 1), new Vector2Int(2, 2))); // Diagonal.
        Assert.IsNull(layout.StraightWalk(new Vector2Int(1, 1), new Vector2Int(4, 1))); // Ends in the camera's wall.
    }
}
