using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the cloth over the tunnel: it is open when the hero comes close, and closes behind him.</summary>
public class ClothRulesTests
{
    private const float Outside = 2.4f;
    private const float Inside = 0.45f;

    [Test]
    public void ItIsOpenWhenHeComesCloseInTheCorridor()
    {
        Assert.IsTrue(ClothRules.IsHeldOpen(new Vector3(0f, 0f, -2f), Outside, Inside));
    }

    [Test]
    public void ItIsClosedWhenHeIsFarInTheCorridor()
    {
        Assert.IsFalse(ClothRules.IsHeldOpen(new Vector3(0f, 0f, -3f), Outside, Inside));
    }

    [Test]
    public void ADistanceToTheSideCountsInTheCorridor()
    {
        Assert.IsFalse(ClothRules.IsHeldOpen(new Vector3(3f, 0f, -1f), Outside, Inside));
    }

    [Test]
    public void ItClosesBehindHimInTheTunnel()
    {
        Assert.IsTrue(ClothRules.IsHeldOpen(new Vector3(0f, 0f, 0.3f), Outside, Inside));
        Assert.IsFalse(ClothRules.IsHeldOpen(new Vector3(0f, 0f, 1f), Outside, Inside));
    }

    [Test]
    public void TheHeightDoesNotCount()
    {
        Assert.IsTrue(ClothRules.IsHeldOpen(new Vector3(0f, 5f, -1f), Outside, Inside));
    }
}
