using UnityEngine;

/// <summary>
/// Turns a security camera slowly from side to side around the way it faces, like a real camera that scans a corridor.
/// The turn follows a sine wave, so the camera slows down at both ends and is fastest in the middle.
/// The camera's eyes are a GuardVision on the same object: what its light touches is what it sees.
/// </summary>
public class CameraSweep : MonoBehaviour
{
    [Tooltip("How far it turns from one side to the other, in degrees")]
    [SerializeField] private float sweepAngle = 90f;

    [Tooltip("Seconds for one full sweep, there and back")]
    [SerializeField] private float sweepSeconds = 10f;

    // The way it faces when it is in the middle of its sweep.
    private float middleYaw;

    private void Awake()
    {
        middleYaw = transform.eulerAngles.y;
    }

    private void Update()
    {
        Vector3 angles = transform.eulerAngles;
        angles.y = Yaw(middleYaw, sweepAngle, sweepSeconds, Time.time);
        transform.eulerAngles = angles;
    }

    /// <summary>
    /// Which way the camera faces at a time, in degrees around the up axis: the middle way plus half the sweep times a sine wave.
    /// At time 0 it faces the middle, a quarter of the sweep later it is at one end, and after a whole sweep it is back.
    /// </summary>
    public static float Yaw(float middleYaw, float sweepAngle, float sweepSeconds, float time)
    {
        float wave = Mathf.Sin(2f * Mathf.PI * time / sweepSeconds);
        return middleYaw + sweepAngle / 2f * wave;
    }
}
