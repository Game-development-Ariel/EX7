using UnityEngine;

/// <summary>
/// The smart bot's picture of one security camera. A careful player watches the camera turn and learns its rhythm.
/// The bot does the same: it looks at the camera every frame, finds the two ends of its sweep and the time between them,
/// and from then on it knows where the camera will look at any moment.
/// Until it has seen both ends, it treats the camera as looking everywhere around it.
/// </summary>
public class CameraForecast : IWatcherForecast
{
    // The camera stands in the middle of its sweep half way between its two ends.
    private const float Half = 0.5f;

    // A change of direction smaller than this, in degrees, is not a real turn.
    private const float SmallestTurn = 0.0001f;

    // A cone this wide sees all around. Used while the camera's rhythm is not known yet.
    private const float AllAround = 360f;

    // The two ends of a sweep are half a full wave apart.
    private const float HalfWave = Mathf.PI;

    private readonly Transform body;
    private readonly GuardVision vision;
    private readonly Light eye;
    private readonly PowerWatch power;
    private readonly Vector3 eyePlace;
    private readonly Quaternion eyeTurn;
    private readonly float firstYaw;

    // What was seen in the last frame, measured from the first direction.
    private bool hasLast;
    private float lastYaw;
    private float lastTime;
    private float lastDirection;

    // The last end of the sweep that was seen.
    private bool hasEnd;
    private float endYaw;
    private float endTime;

    // The learned rhythm: the middle direction, how far it turns to each side, the seconds from one end to the other,
    // and a moment at which it was at its right end.
    private bool isKnown;
    private float middle;
    private float halfSweep;
    private float secondsBetweenEnds;
    private float timeAtRightEnd;

    // The imagined moment.
    private float time;

    public CameraForecast(CameraSweep camera, PowerWatch power)
    {
        this.power = power;
        body = camera.transform;
        vision = camera.GetComponent<GuardVision>();
        eye = camera.GetComponentInChildren<Light>(true);
        eyePlace = body.InverseTransformPoint(eye.transform.position);
        eyeTurn = Quaternion.Inverse(body.rotation) * eye.transform.rotation;
        firstYaw = body.eulerAngles.y;
        Sync();
    }

    public EyePose Pose => new EyePose
    {
        Position = body.position + Rotation() * eyePlace,
        Forward = Rotation() * eyeTurn * Vector3.forward,
        Range = eye.range,
        Angle = isKnown ? eye.spotAngle : AllAround,
        IsOn = !power.IsOutAt(time) && (vision.isActiveAndEnabled || power.IsOut),
        HasBody = false,
    };

    /// <summary>True from the moment the bot has seen both ends of the sweep and knows the camera's rhythm.</summary>
    public bool IsKnown => isKnown;

    public void Sync()
    {
        time = Time.time;
    }

    public void Advance(float seconds)
    {
        time += seconds;
    }

    public void Dispose()
    {
    }

    /// <summary>Looks at the camera now. Called every frame. Each time the camera changes direction, an end of its sweep was found.</summary>
    public void Watch()
    {
        if (power.IsOut)
        {
            // In a power cut the camera stands still. That is not an end of its sweep.
            // The end it may pass in the dark is not seen, so the next end is not measured from the last one.
            hasLast = false;
            hasEnd = false;
            lastDirection = 0f;
            return;
        }
        float yaw = Mathf.DeltaAngle(firstYaw, body.eulerAngles.y);
        if (hasLast && Mathf.Abs(yaw - lastYaw) > SmallestTurn)
        {
            float direction = Mathf.Sign(yaw - lastYaw);
            if (lastDirection != 0f && direction != lastDirection)
            {
                FoundAnEnd(lastYaw, lastTime, lastDirection > 0f);
            }
            lastDirection = direction;
        }
        hasLast = true;
        lastYaw = yaw;
        lastTime = Time.time;
    }

    private void FoundAnEnd(float yaw, float atTime, bool isRightEnd)
    {
        if (hasEnd && atTime - endTime > 0f)
        {
            middle = (yaw + endYaw) * Half;
            halfSweep = Mathf.Abs(yaw - endYaw) * Half;
            secondsBetweenEnds = atTime - endTime;
            timeAtRightEnd = isRightEnd ? atTime : atTime + secondsBetweenEnds;
            isKnown = true;
        }
        hasEnd = true;
        endYaw = yaw;
        endTime = atTime;
    }

    /// <summary>The camera's facing at the imagined moment. A sweep is a wave: it is at the right end, half a wave later at the left end.</summary>
    private Quaternion Rotation()
    {
        if (!isKnown)
        {
            return body.rotation;
        }
        float wave = Mathf.Cos(HalfWave * (time - timeAtRightEnd) / secondsBetweenEnds);
        return Quaternion.Euler(0f, firstYaw + middle + halfSweep * wave, 0f);
    }
}
