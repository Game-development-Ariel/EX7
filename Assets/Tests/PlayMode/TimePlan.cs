using System.Collections.Generic;
using UnityEngine;

/// <summary>One stop of a plan: be on this tile at this step of the forecast.</summary>
public struct PlanStop
{
    public Vector2Int Tile;
    public int Step;
}

/// <summary>
/// A plan of the smart bot: which tile to be on at which moment, so that no light falls on the hero on the way.
/// It can hold a time at the goal for using a thing there, and it always ends in a place that stays dark for a while.
/// </summary>
public class TimePlan
{
    private readonly List<PlanStop> stops;
    private readonly float startTime;
    private readonly float stepSeconds;
    private readonly int useFromStep;
    private readonly int useUntilStep;

    /// <summary>The use steps are the time at the goal. Both are -1 when the plan does not reach the goal (it only hides).</summary>
    public TimePlan(List<PlanStop> stops, float startTime, float stepSeconds, int useFromStep, int useUntilStep)
    {
        this.stops = stops;
        this.startTime = startTime;
        this.stepSeconds = stepSeconds;
        this.useFromStep = useFromStep;
        this.useUntilStep = useUntilStep;
    }

    public bool ReachesGoal => useFromStep >= 0;

    /// <summary>True when the last stop of the plan is behind.</summary>
    public bool IsOver(float time)
    {
        return time > TimeOf(stops[stops.Count - 1].Step);
    }

    /// <summary>True when the time the plan keeps at the goal is behind. What comes after it only shows that a way out existed.</summary>
    public bool IsUseOver(float time)
    {
        return ReachesGoal && time > TimeOf(useUntilStep);
    }

    /// <summary>True in the time the plan keeps for using the thing at the goal.</summary>
    public bool IsUseTime(float time)
    {
        return ReachesGoal && time >= TimeOf(useFromStep) && time <= TimeOf(useUntilStep);
    }

    /// <summary>The tile to be on, or to walk to, at this time: the first stop that is not behind yet.</summary>
    public Vector2Int TileAt(float time)
    {
        foreach (PlanStop stop in stops)
        {
            if (TimeOf(stop.Step) >= time)
            {
                return stop.Tile;
            }
        }
        return stops[stops.Count - 1].Tile;
    }

    private float TimeOf(int step)
    {
        return startTime + step * stepSeconds;
    }
}
