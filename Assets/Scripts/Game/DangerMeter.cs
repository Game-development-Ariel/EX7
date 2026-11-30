using UnityEngine;

/// <summary>
/// How close the hero is to being caught right now, from 0 (safe) to 1 (caught): the highest "exposure" of all the guards.
/// The screen edges and the heartbeat read it, so the player feels the danger before it is too late.
/// </summary>
public class DangerMeter : MonoBehaviour
{
    [SerializeField] private GuardVision[] guards;

    public float Danger { get; private set; }

    private void Update()
    {
        float highest = 0f;
        foreach (GuardVision guard in guards)
        {
            highest = Mathf.Max(highest, guard.Exposure);
        }
        Danger = highest;
    }
}
