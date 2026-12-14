using UnityEngine;

/// <summary>
/// The math of the guards' ears, apart from Unity's objects so it can be tested: what gives the hero away in his tunnel,
/// when a guard's steps are coming closer, and how a guard's suspicion fills and empties.
/// </summary>
public static class HearingRules
{
    // A guard who moved less than this in a frame, in meters, counts as standing.
    private const float StandingStill = 0.0001f;

    /// <summary>
    /// True when the tunnel gives the hero away to a guard who is close to its mouth.
    /// The cloth hides him, but not the light of his lamp and not the sound of his work.
    /// Outside the tunnel nothing here counts: there the guards catch with their own light.
    /// </summary>
    public static bool GivesHimAway(bool isInsideTunnel, bool lampIsLit, bool isNoisy)
    {
        return isInsideTunnel && (lampIsLit || isNoisy);
    }

    /// <summary>
    /// True while a guard's steps come closer to the tunnel: he is inside the warning distance and walks toward it.
    /// A guard who stands for a moment is still "coming" if he was before.
    /// </summary>
    public static bool IsComing(float distanceBefore, float distanceNow, float warningDistance, bool wasComing)
    {
        if (distanceNow > warningDistance)
        {
            return false;
        }
        if (distanceNow < distanceBefore - StandingStill)
        {
            return true;
        }
        if (distanceNow > distanceBefore + StandingStill)
        {
            return false;
        }
        return wasComing;
    }

    /// <summary>
    /// The suspicion after one frame, from 0 to 1. While something gives the hero away it fills in secondsToNotice,
    /// and when all is dark and quiet again it empties in secondsToForget. At 1 the guard comes to look.
    /// </summary>
    public static float NextSuspicion(float suspicion, bool isNoticed, float secondsToNotice, float secondsToForget, float deltaTime)
    {
        if (isNoticed)
        {
            suspicion += deltaTime / secondsToNotice;
        }
        else
        {
            suspicion -= deltaTime / secondsToForget;
        }
        return Mathf.Clamp01(suspicion);
    }
}
