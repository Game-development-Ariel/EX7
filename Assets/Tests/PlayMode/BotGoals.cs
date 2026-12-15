using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Decides what a bot should do next in a level, the way a player reads the task list:
/// open the cell door, then go to the thing of the next task that is not done. When there is nothing to take or use,
/// the answer is null, and that means: go back to the mattress.
/// It only reads public things: the task list, the things that can be used now, and the kind of a thing to take.
/// </summary>
public class BotGoals
{
    // Things that are brought home together: the food task wants food and water, the lamp task wants cables and a bulb.
    private static readonly ItemKind[][] Families =
    {
        new[] { ItemKind.Food, ItemKind.Water },
        new[] { ItemKind.Cable, ItemKind.Bulb },
    };

    private readonly LevelWorld world;
    private readonly LevelMap map;

    // The last answer and the task it was for. The bot keeps going to the same thing while it can still be used.
    private Interactable lastThing;
    private LevelTask lastTask;

    public BotGoals(LevelWorld world, LevelMap map)
    {
        this.world = world;
        this.map = map;
    }

    /// <summary>True when a thing can be used right now: it exists and it is turned on.</summary>
    public static bool IsUsable(Interactable thing)
    {
        return thing != null && thing.isActiveAndEnabled;
    }

    /// <summary>The thing to go to and use now, or null to go back to the mattress.</summary>
    public Interactable NextThing()
    {
        Interactable door = ClosedDoor();
        if (door != null)
        {
            return door;
        }
        LevelTask task = world.Tasks.NextTask;
        if (task == null)
        {
            return null;
        }
        if (task == lastTask && IsUsable(lastThing))
        {
            return lastThing;
        }
        lastTask = task;
        lastThing = ThingFor(task);
        return lastThing;
    }

    /// <summary>
    /// A thing that gives hope and is not a must (writing on the sandbag), if it can be used now. Null when there is none.
    /// Only a thing that is used on the spot counts, not things that have to be carried home.
    /// </summary>
    public Interactable OptionalThing()
    {
        foreach (LevelTask task in world.Tasks.Tasks)
        {
            if (task.IsOptional && !task.IsDone && task.Place != null && task.Place.GetComponent<Pickup>() == null)
            {
                Interactable thing = task.Place.GetComponent<Interactable>();
                if (IsUsable(thing))
                {
                    return thing;
                }
            }
        }
        return null;
    }

    private static Interactable ClosedDoor()
    {
        foreach (Interactable thing in LevelWorld.UsableThings())
        {
            if (thing.GetComponent<Door>() != null)
            {
                return thing;
            }
        }
        return null;
    }

    private Interactable ThingFor(LevelTask task)
    {
        Transform place = task.Place;
        if (place != null && place.TryGetComponent(out Pickup pickup))
        {
            // A task of bringing things home: the closest thing of its family that is still out there.
            ItemKind[] family = FamilyOf(pickup.Kind);
            return Closest(thing => thing.TryGetComponent(out Pickup other) && System.Array.IndexOf(family, other.Kind) >= 0);
        }
        if (place != null && place.TryGetComponent(out Interactable thingOfTask))
        {
            if (IsUsable(thingOfTask))
            {
                return thingOfTask;
            }
            // A task of using one thing. It may be turned off until something else is done.
            // Earth that can't be dug is different: a stone is in the way, and the stone is what he has to use.
            if (!place.TryGetComponent(out EarthBlock _))
            {
                return null;
            }
        }
        // A stone in the earth, or a task with no thing of its own: the closest thing that is not a part of another job.
        HashSet<Transform> otherPlaces = PlacesOfTasks();
        return Closest(thing => thing.GetComponent<Pickup>() == null && thing.GetComponent<QuietPlace>() == null
            && thing.GetComponent<Door>() == null && !otherPlaces.Contains(thing.transform));
    }

    private static ItemKind[] FamilyOf(ItemKind kind)
    {
        foreach (ItemKind[] family in Families)
        {
            if (System.Array.IndexOf(family, kind) >= 0)
            {
                return family;
            }
        }
        return new[] { kind };
    }

    private HashSet<Transform> PlacesOfTasks()
    {
        var places = new HashSet<Transform>();
        foreach (LevelTask task in world.Tasks.Tasks)
        {
            if (task.Place != null)
            {
                places.Add(task.Place);
            }
        }
        return places;
    }

    /// <summary>The usable thing that passes the test and is the fewest steps away from the hero. Null when there is none.</summary>
    private Interactable Closest(System.Predicate<Interactable> isWanted)
    {
        Vector2Int heroTile = map.TileOf(world.Hero.position);
        Dictionary<Vector2Int, int> steps = map.StepsFrom(heroTile);
        Interactable best = null;
        int fewest = int.MaxValue;
        foreach (Interactable thing in LevelWorld.UsableThings())
        {
            if (!isWanted(thing))
            {
                continue;
            }
            Vector2Int? stand = map.StandTile(thing, heroTile);
            if (stand != null && steps[stand.Value] < fewest)
            {
                fewest = steps[stand.Value];
                best = thing;
            }
        }
        return best;
    }
}
