using UnityEngine;

/// <summary>
/// How close the hero is to being caught right now, from 0 (safe) to 1 (caught): the highest "exposure" of all the guards,
/// or the suspicion of a guard who hears him dig, whichever is higher.
/// The screen edges and the heartbeat read it, so the player feels the danger before it is too late.
/// </summary>
public class DangerMeter : MonoBehaviour
{
    [SerializeField] private GuardVision[] guards;

    [Tooltip("The guards' ears at the tunnel he digs. Empty in a scene with no digging")]
    [SerializeField] private GuardHearing hearing;

    public float Danger { get; private set; }

    private void Update()
    {
        float highest = 0f;
        foreach (GuardVision guard in guards)
        {
            highest = Mathf.Max(highest, guard.Exposure);
        }
        if (hearing != null)
        {
            highest = Mathf.Max(highest, hearing.Suspicion);
        }
        Danger = highest;
    }
}
