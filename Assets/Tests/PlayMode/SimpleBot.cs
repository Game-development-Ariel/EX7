using UnityEngine;

/// <summary>
/// The simple bot: a careless player. It walks the shortest way to the thing of the next task and uses it,
/// and when there is nothing more to take it walks back to the mattress. It never looks at the guards or the cameras,
/// never waits and never prays. It gets caught, and that is the point: it measures what carelessness costs.
/// </summary>
public class SimpleBot : LevelBot
{
    // After a catch a person needs a moment before he walks out again: between these two numbers of seconds.
    // Without it every try would take exactly as long as the one before, and the bot would meet the same guard at the same spot forever.
    private const float ShortestPause = 0.5f;
    private const float LongestPause = 5f;

    private readonly System.Random dice;
    private bool wasResting = true;
    private float pauseUntil;

    /// <summary>The seed makes the pauses of one run different from another run, and the same when the run is repeated.</summary>
    public SimpleBot(LevelWorld world, FakeInput input, int seed) : base(world, input)
    {
        dice = new System.Random(seed);
    }

    public override string Name => "simple";

    protected override void Rest()
    {
        wasResting = true;
    }

    protected override void Think()
    {
        if (wasResting)
        {
            wasResting = false;
            pauseUntil = Time.time + Mathf.Lerp(ShortestPause, LongestPause, (float)dice.NextDouble());
        }
        if (Time.time < pauseUntil)
        {
            Body.Stand();
            return;
        }
        Interactable thing = Goals.NextThing();
        Vector2Int? stand = thing == null ? null : Map.StandTile(thing, HeroTile);
        bool isDigging = thing != null && IsAtEarth(thing);
        if (stand == null && !isDigging)
        {
            // Nothing to use, or no way to it: home. Things in the hands are saved on the mattress.
            WalkStraightTo(MattressTile);
            return;
        }
        Watch(thing);
        if (isDigging || WalkStraightTo(stand.Value))
        {
            if (IsEarth(thing))
            {
                // It digs with light, and it does not listen for steps: a guard who passes will hear it.
                WantLight();
            }
            Body.UseToward(thing.transform.position);
        }
    }
}
