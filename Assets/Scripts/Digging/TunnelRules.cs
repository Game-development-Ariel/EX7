using UnityEngine;

/// <summary>The math of "is he inside his tunnel", apart from Unity's objects so it can be tested.</summary>
public static class TunnelRules
{
    // From the middle of a tile to its edge.
    private const float Half = 0.5f;

    /// <summary>True when a place is over a square tile. Only the floor counts, not the height.</summary>
    public static bool IsOnTile(Vector3 place, Vector3 tileCenter, float tileSize)
    {
        float half = tileSize * Half;
        return Mathf.Abs(place.x - tileCenter.x) <= half && Mathf.Abs(place.z - tileCenter.z) <= half;
    }

    /// <summary>True when a place is over any of the tiles.</summary>
    public static bool IsOnAnyTile(Vector3 place, Vector3[] tileCenters, float tileSize)
    {
        foreach (Vector3 center in tileCenters)
        {
            if (IsOnTile(place, center, tileSize))
            {
                return true;
            }
        }
        return false;
    }
}
