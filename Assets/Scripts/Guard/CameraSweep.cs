using UnityEngine;

/// <summary>
/// Turns a security camera slowly from side to side around the way it faces, like a real camera that scans a corridor.
/// The turn follows a sine wave, so the camera slows down at both ends and is fastest in the middle.
/// The camera's eyes are a GuardVision on the same object: what its light touches is what it sees.
/// Each camera can start at a different point of its sweep, so the cameras of a level don't all turn together.
/// </summary>
public class CameraSweep : MonoBehaviour
{
    // The camera turns half of the sweep to each side of its middle.
    private const float HalfOfTheSweep = 0.5f;

    [Tooltip("How far it turns from one side to the other, in degrees")]
    [SerializeField] private float sweepAngle = 90f;

    [Tooltip("Seconds for one full sweep, there and back")]
    [SerializeField] private float sweepSeconds = 10f;

    [Tooltip("How far this camera is ahead in its sweep, as a part of one sweep: 0 starts in the middle, 0.5 is half a sweep ahead")]
    [Range(0f, 1f)]
    [SerializeField] private float startOffset;

    // The fraction part of the golden ratio. Stepping by it around a circle never lands on the same point twice,
    // and every new point falls in the biggest gap left, so any number of cameras ends up spread far apart.
    private const float GoldenFraction = 0.618034f;

    // The way it faces when it is in the middle of its sweep.
    private float middleYaw;

    private void Awake()
    {
        middleYaw = transform.eulerAngles.y;
    }

    private void Update()
    {
        Vector3 angles = transform.eulerAngles;
        angles.y = Yaw(middleYaw, sweepAngle, sweepSeconds, Time.time + startOffset * sweepSeconds);
        transform.eulerAngles = angles;
    }

    /// <summary>
    /// Which way the camera faces at a time, in degrees around the up axis: the middle way plus half the sweep times a sine wave.
    /// At time 0 it faces the middle, a quarter of the sweep later it is at one end, and after a whole sweep it is back.
    /// </summary>
    public static float Yaw(float middleYaw, float sweepAngle, float sweepSeconds, float time)
    {
        float wave = Mathf.Sin(Waves.FullTurn * time / sweepSeconds);
        return middleYaw + sweepAngle * HalfOfTheSweep * wave;
    }

    /// <summary>
    /// The start offset for the camera with this number in its level (0, 1, 2...): a part of a sweep, from 0 up to 1.
    /// The cameras step around the sweep by the golden fraction, so no two of them turn together.
    /// </summary>
    public static float SpreadOffset(int cameraNumber)
    {
        return Mathf.Repeat(cameraNumber * GoldenFraction, 1f);
    }
}
