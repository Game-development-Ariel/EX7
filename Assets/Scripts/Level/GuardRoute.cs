using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>One stop on a guard's route: a tile, and how long he stands there before he walks on.</summary>
[Serializable]
public class RouteStop
{
    [Tooltip("The tile, as (column, row) on the map")]
    public Vector2Int tile;

    [Tooltip("Seconds he stands at this tile. 0 for a corner he only turns at")]
    public float seconds;
}

/// <summary>
/// The route of one guard over a level's map. He walks from stop to stop in order, and after the last stop back to the first,
/// so a route that goes and comes back lists the way back too. Every leg is a straight line along a row or a column,
/// because the guard walks straight and a diagonal would cut through rock.
/// </summary>
[Serializable]
public class GuardRoute
{
    // A route with fewer stops than this has nowhere to walk to.
    private const int FewestStops = 2;

    [Tooltip("The stops, in order. After the last he walks back to the first")]
    public List<RouteStop> stops = new List<RouteStop>();

    [Tooltip("Walking speed, in meters per second")]
    public float speed = 1.4f;

    /// <summary>
    /// The problems with the route on this map, as sentences. An empty list means the guard can walk it:
    /// it has two stops at least, and every leg (the last one back to the first too) is a straight walk over floor.
    /// </summary>
    public List<string> Problems(LevelLayout layout)
    {
        var problems = new List<string>();
        if (stops.Count < FewestStops)
        {
            problems.Add("A route needs two stops at least.");
            return problems;
        }
        for (int i = 0; i < stops.Count; i++)
        {
            Vector2Int from = stops[i].tile;
            // % wraps around: the leg after the last stop goes back to the first.
            Vector2Int to = stops[(i + 1) % stops.Count].tile;
            if (layout.StraightWalk(from, to) == null)
            {
                problems.Add($"The leg from {from} to {to} is not a straight walk over floor.");
            }
        }
        return problems;
    }

    /// <summary>Every tile the guard walks over on this map. Things that block the way are not put on these tiles.</summary>
    public HashSet<Vector2Int> WalkedTiles(LevelLayout layout)
    {
        var walked = new HashSet<Vector2Int>();
        for (int i = 0; i < stops.Count; i++)
        {
            List<Vector2Int> leg = layout.StraightWalk(stops[i].tile, stops[(i + 1) % stops.Count].tile);
            if (leg != null)
            {
                walked.UnionWith(leg);
            }
        }
        return walked;
    }
}
