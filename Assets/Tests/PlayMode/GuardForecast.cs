using UnityEngine;

/// <summary>
/// The smart bot's picture of one guard. A careful player watches a guard and learns his round: where he walks,
/// where he stops and for how long. The bot takes the round from the level's map, sees where the guard is now,
/// and walks him forward in its head with the same rule the guard follows: turn in place, then walk straight, stand at a stop.
/// How long he stands at each stop is learned by listening to the guard's own ReachedPoint event.
/// </summary>
public class GuardForecast : IWatcherForecast
{
    // What a player sees of a guard's walk: how fast he turns (degrees a second), that he walks only when he faces his way
    // (to within a few degrees), and how close to a stop he has to be to count as there (meters).
    private const float TurnSpeed = 120f;
    private const float FacingAngle = 5f;
    private const float ReachedDistance = 0.05f;

    private readonly GuardWalk walk;
    private readonly GuardVision vision;
    private readonly Light flashlight;
    private readonly Vector3[] points;
    private readonly float[] standSeconds;
    private readonly float speed;

    // The flashlight's place and direction, as seen from the guard's own position and facing. They don't change while he walks.
    private readonly Vector3 eyePlace;
    private readonly Quaternion eyeTurn;

    // The bot is surprised when the real guard is farther than this from where the last plan expected him, in meters.
    private const float SurpriseDistance = 0.5f;

    // The imagined guard.
    private Vector3 position;
    private Quaternion rotation;
    private int next;
    private float standing;

    // Where the last plan expects the guard to be right now. It is walked forward every frame, next to the real guard.
    private Vector3 expectedPosition;
    private Quaternion expectedRotation;
    private int expectedNext;
    private float expectedStanding;

    public GuardForecast(GuardWalk walk, LevelLayout layout)
    {
        this.walk = walk;
        vision = walk.GetComponent<GuardVision>();
        flashlight = walk.GetComponentInChildren<Light>(true);
        Transform body = walk.transform;
        eyePlace = body.InverseTransformPoint(flashlight.transform.position);
        eyeTurn = Quaternion.Inverse(body.rotation) * flashlight.transform.rotation;

        GuardRoute route = RouteOf(body.position, layout);
        speed = route.speed;
        points = new Vector3[route.stops.Count];
        standSeconds = new float[route.stops.Count];
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = layout.TileCenter(route.stops[i].tile);
            standSeconds[i] = route.stops[i].seconds;
        }
        walk.ReachedPoint += LearnTheStop;
        Sync();
    }

    /// <summary>The real guard this is a picture of.</summary>
    public GuardWalk Walk => walk;

    public EyePose Pose => new EyePose
    {
        Position = position + rotation * eyePlace,
        Forward = rotation * eyeTurn * Vector3.forward,
        Range = flashlight.range,
        Angle = flashlight.spotAngle,
        IsOn = vision.isActiveAndEnabled,
        HasBody = true,
        BodyPosition = position,
    };

    /// <summary>True when the real guard is not where the last plan expected him to be by now. Then the plan is not to be trusted.</summary>
    public bool IsSurprised => (walk.transform.position - expectedPosition).magnitude > SurpriseDistance;

    public void Sync()
    {
        Transform body = walk.transform;
        position = body.position;
        rotation = body.rotation;
        // LastPoint is the stop he stands at or left last, so the one after it is where he goes.
        next = (walk.LastPoint + 1) % points.Length;
        standing = walk.SecondsLeftStanding;
        // A new plan starts from what is seen now, so what is expected starts from the same.
        expectedPosition = position;
        expectedRotation = rotation;
        expectedNext = next;
        expectedStanding = standing;
    }

    /// <summary>Called every frame: walks the expected guard one frame forward, so it can be compared with the real one.</summary>
    public void Follow()
    {
        Vector3 imaginedPosition = position;
        Quaternion imaginedRotation = rotation;
        int imaginedNext = next;
        float imaginedStanding = standing;
        position = expectedPosition;
        rotation = expectedRotation;
        next = expectedNext;
        standing = expectedStanding;
        Step(Time.deltaTime);
        expectedPosition = position;
        expectedRotation = rotation;
        expectedNext = next;
        expectedStanding = standing;
        position = imaginedPosition;
        rotation = imaginedRotation;
        next = imaginedNext;
        standing = imaginedStanding;
    }

    public void Advance(float seconds)
    {
        // Small steps, as long as the game's frames, so the picture turns corners like the real guard.
        float stepSeconds = FastClock.GameSecondsPerFrame;
        for (float done = 0f; done < seconds; done += stepSeconds)
        {
            Step(Mathf.Min(stepSeconds, seconds - done));
        }
    }

    public void Dispose()
    {
        walk.ReachedPoint -= LearnTheStop;
    }

    /// <summary>The number of the stop on his round that is closest to a place.</summary>
    public int StopClosestTo(Vector3 place)
    {
        int best = 0;
        for (int i = 1; i < points.Length; i++)
        {
            if ((points[i] - place).sqrMagnitude < (points[best] - place).sqrMagnitude)
            {
                best = i;
            }
        }
        return best;
    }

    // The guard just reached a stop. How long he will stand there is what he does there every round.
    private void LearnTheStop(int point)
    {
        standSeconds[point] = walk.SecondsLeftStanding;
    }

    /// <summary>The guard's round on the map: the one that starts closest to where he stands when the level starts.</summary>
    private static GuardRoute RouteOf(Vector3 guardPosition, LevelLayout layout)
    {
        GuardRoute best = layout.guards[0];
        float closest = float.MaxValue;
        foreach (GuardRoute route in layout.guards)
        {
            float distance = (layout.TileCenter(route.stops[0].tile) - guardPosition).sqrMagnitude;
            if (distance < closest)
            {
                closest = distance;
                best = route;
            }
        }
        return best;
    }

    /// <summary>One small step of the imagined guard: stand, or turn to the next stop, or walk to it.</summary>
    private void Step(float seconds)
    {
        if (standing > 0f)
        {
            standing -= seconds;
            return;
        }
        Vector3 target = points[next];
        target.y = position.y;
        Vector3 toTarget = target - position;
        if (toTarget.magnitude <= ReachedDistance)
        {
            standing = standSeconds[next];
            next = (next + 1) % points.Length;
            return;
        }
        Quaternion facing = Quaternion.LookRotation(toTarget);
        rotation = Quaternion.RotateTowards(rotation, facing, TurnSpeed * seconds);
        if (Quaternion.Angle(rotation, facing) < FacingAngle)
        {
            position = Vector3.MoveTowards(position, target, speed * seconds);
        }
    }
}
