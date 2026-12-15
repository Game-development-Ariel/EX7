using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Finds a way through the tunnel and through time. An ordinary path search asks "which tiles?".
/// This one asks "which tile at which moment?", because a tile that is lit now is dark a few seconds later.
/// From every tile and step the hero can wait one step or walk to a tile next to him, as long as both tiles stay dark meanwhile.
/// The search goes step after step in time (a breadth-first search), so the first way it finds is the earliest.
/// A plan has two parts: before the goal was used, and after. After the goal it must still reach a place that stays dark.
/// </summary>
public class TimePlanner
{
    // Walking from a tile to the next takes this many steps of the forecast. On rubble it takes twice as many.
    public const int StepsPerTile = 4;
    private const int SlowTileFactor = 2;

    // A walk is counted in quarters, because the forecast has three spots on the way from a tile to the next.
    private const int QuartersOfAWalk = 4;

    // The two parts of a plan.
    private const int BeforeGoal = 0;
    private const int AfterGoal = 1;
    private const int Parts = 2;

    private const int NotReached = -1;
    private const int IsStart = -2;

    private readonly LevelMap map;
    private readonly DangerForecast danger;

    // For every state (part, step, tile): the state it was reached from, and how many walks it took to get there.
    // Reused between searches.
    private int[] cameFrom = new int[0];
    private int[] walksTo = new int[0];

    public TimePlanner(LevelMap map, DangerForecast danger)
    {
        this.map = map;
        this.danger = danger;
    }

    /// <summary>
    /// The earliest safe plan from the start tile. With a goal: get to the goal, stay there useSteps, then get to a hiding place.
    /// Without a goal (null): only get to a hiding place. A hiding place is a tile that stays dark for hideSteps.
    /// Null when there is no such plan in the time the forecast covers.
    /// </summary>
    public TimePlan Search(Vector2Int start, Vector2Int? goal, int useSteps, int hideSteps)
    {
        return Search(start, goal, useSteps, hideSteps, null);
    }

    /// <summary>
    /// A plan that only hides, in the hiding place with the fewest steps left to somewhere (the table says how many from each tile).
    /// The bot uses it to wait close to its goal, so a short dark moment is enough to get there. Null when no hiding place can be reached.
    /// </summary>
    public TimePlan SearchHideClose(Vector2Int start, int hideSteps, Dictionary<Vector2Int, int> stepsLeft)
    {
        return Search(start, null, 0, hideSteps, stepsLeft);
    }

    private TimePlan Search(Vector2Int start, Vector2Int? goal, int useSteps, int hideSteps, Dictionary<Vector2Int, int> stepsLeft)
    {
        int bestState = NotReached;
        int bestLeft = int.MaxValue;
        int stateCount = Parts * (danger.LastStep + 1) * danger.TileCount;
        if (cameFrom.Length < stateCount)
        {
            cameFrom = new int[stateCount];
            walksTo = new int[stateCount];
        }
        for (int i = 0; i < stateCount; i++)
        {
            cameFrom[i] = NotReached;
        }
        int startState = State(goal == null ? AfterGoal : BeforeGoal, 0, start);
        cameFrom[startState] = IsStart;
        walksTo[startState] = 0;

        for (int step = 0; step <= danger.LastStep; step++)
        {
            for (int part = 0; part < Parts; part++)
            {
                for (int row = 0; row < map.Layout.RowCount; row++)
                {
                    for (int column = 0; column < map.Layout.ColumnCount; column++)
                    {
                        var tile = new Vector2Int(column, row);
                        int state = State(part, step, tile);
                        if (cameFrom[state] == NotReached)
                        {
                            continue;
                        }
                        if (part == AfterGoal && IsHidingPlace(tile, step, hideSteps))
                        {
                            if (stepsLeft == null)
                            {
                                return PlanTo(state);
                            }
                            // The search goes forward in time, so of two places as close the earlier one is kept.
                            if (stepsLeft.TryGetValue(tile, out int left) && left < bestLeft)
                            {
                                bestLeft = left;
                                bestState = state;
                            }
                        }
                        GoOnFrom(part, step, tile, state, goal, useSteps, step == 0 && tile == start);
                    }
                }
            }
        }
        return bestState == NotReached ? null : PlanTo(bestState);
    }

    /// <summary>Marks the states that can be reached from this one: wait a step, walk to a tile next to it, or use the goal.</summary>
    private void GoOnFrom(int part, int step, Vector2Int tile, int state, Vector2Int? goal, int useSteps, bool isStart)
    {
        int safeHere = danger.SafeSteps(step, tile);
        // Wait: the tile must be dark now and in the next step.
        if (safeHere > 1 && step + 1 <= danger.LastStep)
        {
            Reach(State(part, step + 1, tile), state, 0);
        }
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            Vector2Int next = tile + side;
            if (!map.CanPass(next))
            {
                continue;
            }
            int walkSteps = map.IsSlow(tile) || map.IsSlow(next) ? StepsPerTile * SlowTileFactor : StepsPerTile;
            if (step + walkSteps > danger.LastStep)
            {
                continue;
            }
            if (CanWalk(step, tile, next, walkSteps, safeHere, isStart))
            {
                Reach(State(part, step + walkSteps, next), state, 1);
            }
        }
        // Use the thing at the goal: the tile must stay dark all that time. Then the second part of the plan starts.
        if (part == BeforeGoal && goal != null && tile == goal.Value && step + useSteps <= danger.LastStep && safeHere > useSteps)
        {
            Reach(State(AfterGoal, step + useSteps, tile), state, 0);
        }
    }

    /// <summary>
    /// True when a walk that starts at this step stays in the dark. The walk has four quarters, and after each quarter
    /// the hero is on the next spot: the middle he leaves, three spots on the way, the middle he arrives at.
    /// Every spot must be dark from one quarter before he is on it until one quarter after.
    /// From a start tile that is already lit he may still run away.
    /// </summary>
    private bool CanWalk(int step, Vector2Int tile, Vector2Int next, int walkSteps, int safeHere, bool isStart)
    {
        int quarter = walkSteps / QuartersOfAWalk;
        if (safeHere <= quarter && !isStart)
        {
            return false;
        }
        for (int spotOnWay = 1; spotOnWay <= DangerForecast.SpotsOnAWay; spotOnWay++)
        {
            // He is on this spot after spotOnWay quarters.
            int from = step + (spotOnWay - 1) * quarter;
            if (danger.SafeStepsOnWay(from, tile, next, spotOnWay) <= quarter + quarter)
            {
                return false;
            }
        }
        return danger.SafeSteps(step + walkSteps - quarter, next) > quarter;
    }

    /// <summary>
    /// Notes that a state can be reached from another. Of all the ways to be on a tile at a step, the one with the fewest walks
    /// is kept, so the hero waits where he is and then goes straight, and does not wander while he waits.
    /// </summary>
    private void Reach(int state, int from, int walks)
    {
        int total = walksTo[from] + walks;
        if (cameFrom[state] == NotReached || total < walksTo[state])
        {
            cameFrom[state] = from;
            walksTo[state] = total;
        }
    }

    /// <summary>A hiding place stays dark for hideSteps from this step, or until the end of the forecast if that comes first.</summary>
    private bool IsHidingPlace(Vector2Int tile, int step, int hideSteps)
    {
        int needed = Mathf.Min(hideSteps, danger.LastStep - step + 1);
        return danger.SafeSteps(step, tile) >= needed;
    }

    /// <summary>Walks back from the last state to the start, and turns the states into the stops of a plan.</summary>
    private TimePlan PlanTo(int lastState)
    {
        var stops = new List<PlanStop>();
        int useFrom = NotReached;
        int useUntil = NotReached;
        int state = lastState;
        while (state != IsStart)
        {
            int from = cameFrom[state];
            if (from != IsStart && PartOf(state) == AfterGoal && PartOf(from) == BeforeGoal)
            {
                // The place where the plan crosses from "before the goal" to "after the goal" is the time at the goal.
                useFrom = StepOf(from);
                useUntil = StepOf(state);
            }
            stops.Add(new PlanStop { Tile = TileOf(state), Step = StepOf(state) });
            state = from;
        }
        stops.Reverse();
        return new TimePlan(stops, danger.StartTime, danger.StepSeconds, useFrom, useUntil);
    }

    private int State(int part, int step, Vector2Int tile)
    {
        return (part * (danger.LastStep + 1) + step) * danger.TileCount + danger.IndexOf(tile);
    }

    private int PartOf(int state)
    {
        return state / danger.TileCount / (danger.LastStep + 1);
    }

    private int StepOf(int state)
    {
        return state / danger.TileCount % (danger.LastStep + 1);
    }

    private Vector2Int TileOf(int state)
    {
        int index = state % danger.TileCount;
        return new Vector2Int(index % map.Layout.ColumnCount, index / map.Layout.ColumnCount);
    }
}
