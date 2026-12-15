using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Walks the hero to a tile the careful way. It keeps a picture of every guard and camera, asks the planner for a way
/// that stays out of their light, and follows it on time: wait behind the corner, cross when it is dark, hide when someone comes.
/// It keeps to a plan while the world goes as the plan expected. It makes a new plan when the plan is used up, when a guard is
/// not where the plan expected him, when the power falls or comes back, and every second while it only hides and waits for a way.
/// It reads only what a player can see or hear: where the guards and cameras are and where they face, and the power cuts.
/// </summary>
public class CarefulWalker
{
    // How far ahead the bot imagines, in seconds. A little more than one full round of a guard.
    private const float ForecastSeconds = 70f;

    // While the bot only hides, it looks for a way to the goal again this often, in seconds.
    private const float SecondsBetweenPlans = 1f;

    // A hiding place must stay dark for this long, in seconds. When there is no such place, a place that is dark
    // for the short time is taken: a few safe seconds are better than none, and the next plan may find more.
    private const float HideSeconds = 25f;
    private const float ShortHideSeconds = 6f;

    // The bot prefers to arrive at a thing when it can stay there this long. If there is no such time, a short stay is enough,
    // because the game keeps the part of the work that was done.
    private const float LongStaySeconds = 6f;
    private const float ShortStaySeconds = 1.5f;

    // The hero's walking speed with full hope, in meters per second, as the bot measured it by walking.
    private const float FullWalkSpeed = 2.6f;

    // The plan counts on a slower walk than the real one, so the hero is never late.
    private const float PlanSlowerBy = 1.05f;

    // Closer than this to the middle of a tile, in meters, the hero counts as standing on it.
    private const float ArriveDistance = 0.12f;

    // A thing can stand on the middle of a tile. When the hero pushes against it this long, in seconds, he is as close as he gets.
    private const float PushSeconds = 0.5f;

    // Slower than this, in meters per second, the hero is not really moving.
    private const float PushSpeed = 0.2f;

    private readonly LevelWorld world;
    private readonly LevelMap map;
    private readonly BotBody body;
    private readonly PowerWatch power = new PowerWatch();
    private readonly List<IWatcherForecast> watchers = new List<IWatcherForecast>();
    private readonly DangerForecast danger;
    private readonly TimePlanner planner;

    private TimePlan plan;
    private Vector2Int planGoal;
    private float nextPlanTime;
    private int powerChangesSeen;
    private int camerasKnown;
    private float speedPart = 1f;
    private Vector2Int pushedTile;
    private float pushedSeconds;

    /// <summary>The safe tile is the hero's mattress, where no eye catches him. Null in the tutorial.</summary>
    public CarefulWalker(LevelWorld world, LevelMap map, BotBody body, Vector2Int? safeTile)
    {
        this.world = world;
        this.map = map;
        this.body = body;
        foreach (GuardWalk guard in world.Guards)
        {
            watchers.Add(new GuardForecast(guard, world.Layout));
        }
        foreach (CameraSweep camera in Object.FindObjectsByType<CameraSweep>(FindObjectsSortMode.None))
        {
            watchers.Add(new CameraForecast(camera, power));
        }
        danger = new DangerForecast(map, watchers, safeTile);
        planner = new TimePlanner(map, danger);
    }

    /// <summary>The pictures of the guards, for a bot that wants to listen to one of them.</summary>
    public IEnumerable<GuardForecast> Guards()
    {
        foreach (IWatcherForecast watcher in watchers)
        {
            if (watcher is GuardForecast guard)
            {
                yield return guard;
            }
        }
    }

    /// <summary>Looks at the cameras and the guards. Called every frame, also while the hero cannot move.</summary>
    public void Watch()
    {
        foreach (IWatcherForecast watcher in watchers)
        {
            if (watcher is CameraForecast camera)
            {
                camera.Watch();
            }
            if (watcher is GuardForecast guard)
            {
                guard.Follow();
            }
        }
    }

    /// <summary>Drops the plan. The next step starts with a new one.</summary>
    public void Forget()
    {
        plan = null;
        nextPlanTime = 0f;
    }

    /// <summary>The tunnel changed (a door opened, earth was dug): what can be seen from where has to be checked again.</summary>
    public void TunnelChanged()
    {
        danger.ForgetSights();
        plan = null;
        nextPlanTime = 0f;
    }

    /// <summary>Stops listening to the game.</summary>
    public void Dispose()
    {
        power.Dispose();
        foreach (IWatcherForecast watcher in watchers)
        {
            watcher.Dispose();
        }
    }

    /// <summary>
    /// One frame of careful walking to a tile, where a thing will be used for useSeconds (0 for only getting there).
    /// Returns true in a frame in which the hero stands on the tile and it is safe to use the thing now.
    /// </summary>
    public bool GoTo(Vector2Int goal, float useSeconds)
    {
        float now = Time.time;
        if (goal != planGoal || NeedsNewPlan(now))
        {
            planGoal = goal;
            nextPlanTime = now + SecondsBetweenPlans;
            TimePlan found = MakePlan(goal, useSeconds);
            // When no new way is found, the old plan is still the best the bot has, until it is used up.
            if (found != null || plan == null || (plan.ReachesGoal && plan.IsOver(now)))
            {
                plan = found;
            }
        }
        if (plan == null)
        {
            // No safe way to the goal and none to a hiding place. Standing still is the least he can do.
            body.Stand();
            return false;
        }
        Vector2Int tile = plan.TileAt(now);
        bool isThere = StepTo(tile);
        return isThere && tile == goal && plan.IsUseTime(now);
    }

    /// <summary>True when it is time for a new plan: there is none, it is used up, or the world is not as the plan expected.</summary>
    private bool NeedsNewPlan(float now)
    {
        if (plan == null)
        {
            // No plan was found. The next try comes a second later, not in every frame.
            return now >= nextPlanTime;
        }
        // A plan is made from the middle of a tile. In the middle of a walk the bot finishes the walk first.
        if (!StandsOn(map.TileOf(world.Hero.position)))
        {
            return false;
        }
        // A plan that is used up, and a plan that only hides, are made again, but not more often than once a second.
        bool isUsedUp = !plan.ReachesGoal || plan.IsOver(now) || plan.IsUseOver(now);
        if (isUsedUp && now >= nextPlanTime)
        {
            return true;
        }
        return WorldChanged();
    }

    /// <summary>True once after the power fell or came back, a camera's rhythm became known, or a guard is not where the plan expected him.</summary>
    private bool WorldChanged()
    {
        int known = 0;
        bool isSurprised = false;
        foreach (IWatcherForecast watcher in watchers)
        {
            if (watcher is CameraForecast camera && camera.IsKnown)
            {
                known++;
            }
            if (watcher is GuardForecast guard && guard.IsSurprised)
            {
                isSurprised = true;
            }
        }
        bool changed = isSurprised || known != camerasKnown || power.Changes != powerChangesSeen;
        camerasKnown = known;
        powerChangesSeen = power.Changes;
        return changed;
    }

    /// <summary>One frame of walking to the middle of a tile that is this tile or next to it. True when he stands on it.</summary>
    private bool StepTo(Vector2Int tile)
    {
        if (StandsOn(tile))
        {
            body.Stand();
            return true;
        }
        if (tile != pushedTile)
        {
            pushedTile = tile;
            pushedSeconds = 0f;
        }
        if (world.Movement.Speed < PushSpeed)
        {
            pushedSeconds += Time.deltaTime;
        }
        body.WalkToward(map.Center(tile));
        return false;
    }

    /// <summary>True when the hero is on the middle of the tile, or as close to it as the things on the tile let him get.</summary>
    private bool StandsOn(Vector2Int tile)
    {
        Vector3 toMiddle = map.Center(tile) - world.Hero.position;
        toMiddle.y = 0f;
        if (toMiddle.magnitude <= ArriveDistance)
        {
            return true;
        }
        return tile == pushedTile && pushedSeconds >= PushSeconds && map.TileOf(world.Hero.position) == tile;
    }

    private TimePlan MakePlan(Vector2Int goal, float useSeconds)
    {
        Vector2Int start = map.TileOf(world.Hero.position);
        float stepSeconds = SecondsPerTile(start) / TimePlanner.StepsPerTile;
        danger.Build(stepSeconds, Mathf.CeilToInt(ForecastSeconds / stepSeconds));
        int hideSteps = Mathf.CeilToInt(HideSeconds / stepSeconds);
        int longStay = Mathf.CeilToInt(Mathf.Min(useSeconds, LongStaySeconds) / stepSeconds);
        int shortStay = Mathf.CeilToInt(Mathf.Min(useSeconds, ShortStaySeconds) / stepSeconds);

        int shortHideSteps = Mathf.CeilToInt(ShortHideSeconds / stepSeconds);

        // The best plan first: a long stay at the goal and a long dark place after it. Then less and less.
        TimePlan found = planner.Search(start, goal, longStay, hideSteps);
        if (found == null && shortStay < longStay)
        {
            found = planner.Search(start, goal, shortStay, hideSteps);
        }
        if (found == null)
        {
            // Between guards there is often no place that stays dark for long. A few dark seconds after the goal are enough to plan again.
            found = planner.Search(start, goal, shortStay, shortHideSteps);
        }
        if (found == null)
        {
            // The goal can't be reached safely now. Hide as close to it as there is a dark place, and try again with the next plan.
            found = planner.SearchHideClose(start, hideSteps, map.StepsFrom(goal));
        }
        if (found == null)
        {
            found = planner.Search(start, null, 0, shortHideSteps);
        }
        return found;
    }

    /// <summary>The seconds the plan gives the hero for one tile. Low hope slows him, and the game says by how much.</summary>
    private float SecondsPerTile(Vector2Int heroTile)
    {
        // On rubble the game's number also holds the rubble, and the planner counts rubble by itself. So it is read on normal floor only.
        if (!map.IsSlow(heroTile))
        {
            speedPart = world.Movement.SpeedPart;
        }
        return map.Layout.tileSize / (FullWalkSpeed * speedPart) * PlanSlowerBy;
    }
}
