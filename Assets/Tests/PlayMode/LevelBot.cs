using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What every bot that plays a level has: the world it sees, its map, its hands on the keys, and its goals.
/// Each frame the test calls Tick. When the hero cannot move (asleep, caught, the day is over) the bot holds no key.
/// A bot that inherits from this writes Think: what to do in a frame in which the hero can move.
/// </summary>
public abstract class LevelBot : IBot
{
    // Closer than this to the middle of a tile, in meters, the bot counts as standing on it.
    protected const float ArriveDistance = 0.3f;

    // Seconds the bot waits after it opened a door, until the door has swung out of the way.
    private const float DoorSwingSeconds = 2f;

    private readonly HashSet<Interactable> watched = new HashSet<Interactable>();
    private float restUntil;

    protected LevelBot(LevelWorld world, FakeInput input)
    {
        World = world;
        Map = new LevelMap(world.Layout);
        Body = new BotBody(input, world.Hero);
        Goals = new BotGoals(world, Map);
        // An open door is seen by everyone, so the map learns of it whoever opens it.
        foreach (Interactable thing in LevelWorld.UsableThings())
        {
            if (thing.GetComponent<Door>() != null)
            {
                Map.OpenWhenUsed(thing);
            }
        }
    }

    /// <summary>The name of the bot in the results tables.</summary>
    public abstract string Name { get; }

    public BotBody Body { get; }

    protected LevelWorld World { get; }

    protected LevelMap Map { get; }

    protected BotGoals Goals { get; }

    protected Vector2Int HeroTile => Map.TileOf(World.Hero.position);

    protected Vector2Int MattressTile => Map.TileOf(World.Mattress.transform.position);

    /// <summary>One frame of the bot.</summary>
    public void Tick()
    {
        if (!World.HeroCanMove || Time.time < restUntil)
        {
            Body.Stand();
            Rest();
        }
        else
        {
            Think();
        }
        Body.Send();
    }

    /// <summary>Stops listening to the game. Called when the run is over.</summary>
    public virtual void Dispose()
    {
    }

    /// <summary>Decides what the hero does in this frame, and tells the body.</summary>
    protected abstract void Think();

    /// <summary>Called in a frame in which the hero cannot move. A bot can forget its plans here.</summary>
    protected virtual void Rest()
    {
    }

    /// <summary>
    /// The bot is about to use this thing. When the thing is used, the bot lets go of the key, its map opens the thing's tile,
    /// and after a door the bot waits until the door has swung open.
    /// </summary>
    protected void Watch(Interactable thing)
    {
        Map.OpenWhenUsed(thing);
        if (watched.Add(thing))
        {
            bool isDoor = thing.GetComponent<Door>() != null;
            thing.Used += () =>
            {
                Body.LetGoOfUse();
                if (isDoor)
                {
                    restUntil = Time.time + DoorSwingSeconds;
                }
            };
        }
    }

    /// <summary>
    /// One frame of walking the shortest way to a tile, with no care for guards.
    /// Returns true when the hero stands on the middle of the tile.
    /// </summary>
    protected bool WalkStraightTo(Vector2Int goal)
    {
        Vector2Int heroTile = HeroTile;
        if (heroTile == goal)
        {
            Vector3 toMiddle = Map.Center(goal) - World.Hero.position;
            toMiddle.y = 0f;
            if (toMiddle.magnitude <= ArriveDistance)
            {
                Body.Stand();
                return true;
            }
            Body.WalkToward(Map.Center(goal));
            return false;
        }
        List<Vector2Int> path = Map.Path(heroTile, goal);
        if (path == null)
        {
            Body.Stand();
            return false;
        }
        Body.WalkToward(Map.Center(path[0]));
        return false;
    }
}
