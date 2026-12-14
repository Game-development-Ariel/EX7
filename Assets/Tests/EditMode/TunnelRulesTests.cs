using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of "is he inside his tunnel": a place is inside when it is over one of the tunnel's tiles.</summary>
public class TunnelRulesTests
{
    private const float TileSize = 1.5f;
    private static readonly Vector3 FirstTile = new Vector3(3f, 0f, 6f);
    private static readonly Vector3 SecondTile = new Vector3(4.5f, 0f, 6f);
    private static readonly Vector3[] Tiles = { FirstTile, SecondTile };

    [Test]
    public void TheMiddleOfATileIsOnIt()
    {
        Assert.IsTrue(TunnelRules.IsOnTile(FirstTile, FirstTile, TileSize));
    }

    [Test]
    public void APlaceNearTheEdgeIsStillOnTheTile()
    {
        Vector3 place = FirstTile + new Vector3(0.7f, 0f, -0.7f);
        Assert.IsTrue(TunnelRules.IsOnTile(place, FirstTile, TileSize));
    }

    [Test]
    public void APlacePastTheEdgeIsNotOnTheTile()
    {
        Vector3 place = FirstTile + new Vector3(0.8f, 0f, 0f);
        Assert.IsFalse(TunnelRules.IsOnTile(place, FirstTile, TileSize));
    }

    [Test]
    public void TheHeightDoesNotCount()
    {
        Vector3 place = FirstTile + new Vector3(0f, 1.6f, 0f);
        Assert.IsTrue(TunnelRules.IsOnTile(place, FirstTile, TileSize));
    }

    [Test]
    public void APlaceOnTheSecondTileIsInTheTunnel()
    {
        Assert.IsTrue(TunnelRules.IsOnAnyTile(SecondTile, Tiles, TileSize));
    }

    [Test]
    public void APlaceFarAwayIsNotInTheTunnel()
    {
        Vector3 place = SecondTile + new Vector3(3f, 0f, 0f);
        Assert.IsFalse(TunnelRules.IsOnAnyTile(place, Tiles, TileSize));
    }

    [Test]
    public void ATunnelWithNoTilesHoldsNobody()
    {
        Assert.IsFalse(TunnelRules.IsOnAnyTile(FirstTile, new Vector3[0], TileSize));
    }
}
