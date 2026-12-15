using UnityEngine;

/// <summary>
/// The bot that plays the tutorial. It does what the tutorial asks, step by step: it reads the current step from the
/// tutorial's director (the same step the hint on the screen shows), and goes where the arrow points.
/// It walks the careful way, like the smart bot: it waits in the dark until the guard has passed.
/// </summary>
public class TutorialBot : IBot
{
    // Seconds the bot waits after it opened a door, until the door has swung out of the way.
    private const float DoorSwingSeconds = 2f;

    // The bot holds the action key this much longer than the thing asks, in seconds.
    private const float UseMarginSeconds = 0.3f;

    // Closer than this to the middle of the last tile, in meters, the bot walks straight to the arrow's place.
    private const float LastStepDistance = 0.3f;

    private readonly LevelWorld world;
    private readonly LevelMap map;
    private readonly CarefulWalker walker;
    private readonly TutorialDirector director;
    private readonly Interactable door;
    private TutorialStep step;
    private bool isDoorOpen;
    private float restUntil;

    public TutorialBot(LevelWorld world, FakeInput input)
    {
        this.world = world;
        map = new LevelMap(world.Layout);
        Body = new BotBody(input, world.Hero);
        walker = new CarefulWalker(world, map, Body, null);
        director = Object.FindAnyObjectByType<TutorialDirector>();
        director.StepStarted += OnStep;
        director.StepReturned += OnStep;
        door = Object.FindAnyObjectByType<Door>().GetComponent<Interactable>();
        map.OpenWhenUsed(door);
        door.Used += OnDoorUsed;
    }

    public string Name => "tutorial";

    public BotBody Body { get; }

    /// <summary>One frame of the bot.</summary>
    public void Tick()
    {
        walker.Watch();
        if (!world.HeroCanMove || Time.time < restUntil)
        {
            Body.Stand();
            walker.Forget();
        }
        else
        {
            Think();
        }
        Body.Send();
    }

    /// <summary>Stops listening to the game. Called when the run is over.</summary>
    public void Dispose()
    {
        director.StepStarted -= OnStep;
        director.StepReturned -= OnStep;
        door.Used -= OnDoorUsed;
        walker.Dispose();
    }

    private void Think()
    {
        if (step == null)
        {
            Body.Stand();
            return;
        }
        if (step.ArrowTarget == null)
        {
            // "Look around": no place to go to. The bot turns to its right, again and again.
            Body.LookToward(world.Hero.position + world.Hero.right);
            return;
        }
        Vector2Int heroTile = map.TileOf(world.Hero.position);
        Vector2Int arrowTile = map.TileOf(step.ArrowTarget.position);
        // The arrow points at the closed door, or at a place behind it: the door comes first.
        if (!isDoorOpen && !map.StepsFrom(heroTile).ContainsKey(arrowTile))
        {
            OpenTheDoor(heroTile);
            return;
        }
        GoToTheArrow(heroTile, arrowTile);
    }

    private void OpenTheDoor(Vector2Int heroTile)
    {
        Vector2Int? stand = map.StandTile(door, heroTile);
        if (stand == null)
        {
            Body.Stand();
            return;
        }
        if (walker.GoTo(stand.Value, door.HoldSeconds + UseMarginSeconds))
        {
            Body.UseToward(door.transform.position);
        }
    }

    /// <summary>Walks to the arrow's tile. If a thing stands on it (the crates with the water), to the open tile next to it.</summary>
    private void GoToTheArrow(Vector2Int heroTile, Vector2Int arrowTile)
    {
        Vector2Int goal = arrowTile;
        if (!map.CanPass(arrowTile))
        {
            goal = ClosestOpenTileNextTo(arrowTile, heroTile);
        }
        walker.GoTo(goal, 0f);
        Vector3 toMiddle = map.Center(goal) - world.Hero.position;
        toMiddle.y = 0f;
        if (heroTile == goal && toMiddle.magnitude <= LastStepDistance)
        {
            // On the last tile: the rest of the way is a step toward the place itself.
            Body.WalkToward(step.ArrowTarget.position);
        }
    }

    private Vector2Int ClosestOpenTileNextTo(Vector2Int tile, Vector2Int from)
    {
        var steps = map.StepsFrom(from);
        Vector2Int best = from;
        int bestSteps = int.MaxValue;
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            if (steps.TryGetValue(tile + side, out int count) && count < bestSteps)
            {
                best = tile + side;
                bestSteps = count;
            }
        }
        return best;
    }

    private void OnStep(TutorialStep started)
    {
        step = started;
    }

    private void OnDoorUsed()
    {
        isDoorOpen = true;
        Body.LetGoOfUse();
        restUntil = Time.time + DoorSwingSeconds;
        walker.TunnelChanged();
    }
}
