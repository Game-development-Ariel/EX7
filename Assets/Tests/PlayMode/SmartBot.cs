using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The smart bot: a careful player. It has the same goals as the simple bot, but it gets to them the careful way
/// (see CarefulWalker): it waits behind corners, crosses a camera's corridor when the camera looks away or the power is out,
/// and hides when a guard comes. In the tunnel it digs with its lamp lit, and when steps come close it stops and waits in the dark.
/// On the last night it goes home when it hears the cell check coming.
/// It also looks after the hope: it prays on the mattress when the hope is low, goes home when the hope is very low,
/// and keeps a thing that only gives hope (writing on the sandbag) for a low hour.
/// </summary>
public class SmartBot : LevelBot
{
    // Under this hope the bot prays when it is on the mattress.
    private const int PrayBelow = 35;

    // Under this hope (despair: the hero hardly walks) the bot goes home to save what it carries and to pray.
    private const int GoHomeBelow = 25;

    // Under this hope the bot does a thing that is not a must but gives hope.
    private const int OptionalBelow = 35;

    // The third prayer of a level gives nothing, so the bot prays twice at most.
    private const int UsefulPrayers = 2;

    // After a prayer, or a try that gave nothing, the bot waits this long before it tries again, in seconds.
    private const float SecondsBetweenPrayerTries = 30f;

    // If holding the key on the mattress gave no prayer after this long, the try has failed, in seconds.
    private const float PrayerTrySeconds = 10f;

    // A little more than the thing's holding time is asked of the plan, in seconds.
    private const float UseMarginSeconds = 0.3f;

    // The hero's walking speed with full hope, in meters per second.
    private const float FullWalkSpeed = 2.6f;

    // Before a cell check the bot keeps this many times the plain walking time for the way home, and these seconds on top.
    private const float WayHomeFactor = 1.5f;
    private const float WayHomeMarginSeconds = 6f;

    private readonly CarefulWalker walker;
    private readonly GameEvent prayed = GameFiles.Event(GameFiles.Prayed);
    private readonly CellCheckWatch cellCheck;
    private readonly HashSet<Interactable> known = new HashSet<Interactable>();
    private readonly Interactable prayerPlace;

    private int prayers;
    private float nextPrayerTime;
    private float prayerTryStarted = float.NegativeInfinity;

    public SmartBot(LevelWorld world, FakeInput input) : base(world, input)
    {
        walker = new CarefulWalker(world, Map, Body, MattressTile);
        prayed.Subscribe(OnPrayed);
        prayerPlace = QuietPlaceOn(MattressTile);
        foreach (GuardForecast guard in walker.Guards())
        {
            if (guard.Walk.GetComponent<CellCheck>() != null)
            {
                Vector3 door = Map.Center(world.Layout.FindAll(LevelLayout.Door)[0]);
                cellCheck = new CellCheckWatch(guard.Walk, guard.StopClosestTo(door));
            }
        }
    }

    public override string Name => "smart";

    public override void Dispose()
    {
        prayed.Unsubscribe(OnPrayed);
        cellCheck?.Dispose();
        walker.Dispose();
    }

    protected override void Rest()
    {
        walker.Watch();
        walker.Forget();
    }

    protected override void Think()
    {
        walker.Watch();
        Interactable thing = MustGoHome() ? null : ThingToUse();
        Vector2Int? stand = thing == null ? null : Map.StandTile(thing, HeroTile);
        bool isDigging = thing != null && IsAtEarth(thing);
        if (stand == null && !isDigging)
        {
            StayHome();
            return;
        }
        Know(thing);
        float useSeconds = thing.HoldSeconds * (1f - thing.Progress) + UseMarginSeconds;
        if (!isDigging && !walker.GoTo(stand.Value, useSeconds))
        {
            return;
        }
        if (IsEarth(thing) && !DigCarefully(thing))
        {
            return;
        }
        Body.UseToward(thing.transform.position);
    }

    /// <summary>
    /// At the earth: when steps come close the bot stops, stays dark and waits, and it answers false.
    /// When no guard is near it lights the lamp and answers true: dig.
    /// </summary>
    private bool DigCarefully(Interactable earth)
    {
        GuardHearing ears = World.Hearing;
        if (ears != null && (ears.StepsAreComing || ears.GuardIsClose))
        {
            Body.LookToward(earth.transform.position);
            return false;
        }
        WantLight();
        return true;
    }

    /// <summary>True when the mattress is the place to be: the cell check is coming, or the hope is low and a prayer can lift it.</summary>
    private bool MustGoHome()
    {
        if (cellCheck != null && cellCheck.MustBeHome && cellCheck.SecondsUntilCheck <= SecondsToGetHome())
        {
            return true;
        }
        if (World.Mattress.HeroIsOnIt)
        {
            // Already home: stay for a prayer if the hope is low.
            return World.Hope.Current < PrayBelow && CanPray();
        }
        bool hasReason = World.Carrier.Count > 0 || CanPray();
        return World.Hope.Current < GoHomeBelow && hasReason;
    }

    /// <summary>The time the bot keeps for the way home before a cell check: the walk, half as much again for waiting on the way, and a margin.</summary>
    private float SecondsToGetHome()
    {
        if (!Map.StepsFrom(MattressTile).TryGetValue(HeroTile, out int tiles))
        {
            return float.PositiveInfinity;
        }
        float secondsPerTile = Map.Layout.tileSize / (FullWalkSpeed * World.Movement.SpeedPart);
        return tiles * secondsPerTile * WayHomeFactor + WayHomeMarginSeconds;
    }

    /// <summary>The thing to go to now, or null for home. With low hope, a thing that only gives hope comes first (after the cell door).</summary>
    private Interactable ThingToUse()
    {
        Interactable next = Goals.NextThing();
        bool isDoor = next != null && next.GetComponent<Door>() != null;
        if (!isDoor && World.Hope.Current < OptionalBelow)
        {
            Interactable optional = Goals.OptionalThing();
            if (optional != null)
            {
                return optional;
            }
        }
        return next;
    }

    /// <summary>Walks home the careful way. On the mattress it prays if the hope is low, and otherwise waits.</summary>
    private void StayHome()
    {
        walker.GoTo(MattressTile, 0f);
        if (!World.Mattress.HeroIsOnIt || !CanPray() || World.Hope.Current >= PrayBelow || prayerPlace == null)
        {
            prayerTryStarted = float.NegativeInfinity;
            return;
        }
        if (float.IsNegativeInfinity(prayerTryStarted))
        {
            prayerTryStarted = Time.time;
        }
        if (Time.time > prayerTryStarted + PrayerTrySeconds)
        {
            // The words did not come (a guard is close, or it is too soon). Try again later.
            nextPrayerTime = Time.time + SecondsBetweenPrayerTries;
            return;
        }
        Vector3 toPlace = prayerPlace.transform.position - World.Hero.position;
        toPlace.y = 0f;
        if (toPlace.magnitude <= prayerPlace.Reach)
        {
            Body.UseToward(prayerPlace.transform.position);
        }
    }

    private bool CanPray()
    {
        return prayers < UsefulPrayers && Time.time >= nextPrayerTime;
    }

    private void OnPrayed()
    {
        prayers++;
        nextPrayerTime = Time.time + SecondsBetweenPrayerTries;
    }

    /// <summary>The first time the bot goes to a thing: when the thing is used the tunnel may change, and the walker has to know.</summary>
    private void Know(Interactable thing)
    {
        Watch(thing);
        if (known.Add(thing))
        {
            thing.Used += walker.TunnelChanged;
        }
    }

    private Interactable QuietPlaceOn(Vector2Int tile)
    {
        foreach (QuietPlace place in Object.FindObjectsByType<QuietPlace>(FindObjectsSortMode.None))
        {
            if (Map.TileOf(place.transform.position) == tile)
            {
                return place.GetComponent<Interactable>();
            }
        }
        return null;
    }
}
