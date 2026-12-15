using UnityEngine;

/// <summary>
/// The math of the digging strokes, apart from Unity's objects so it can be tested.
/// A meter of earth is dug in a fixed number of strokes. The part of the meter that is done says which stroke
/// the hero is in, how far into it he is, and how many strokes already landed.
/// </summary>
public static class StrokeRules
{
    // The tool is pulled back this far before it strikes, as a part of the whole way forward.
    private const float PullBack = 0.3f;

    // The pulling back takes this part of the time before the hit. The rest is the strike itself.
    private const float PullBackPartOfTheWayIn = 0.6f;

    /// <summary>How many strokes dig one meter. One at least.</summary>
    public static int StrokesInMeter(float secondsPerMeter, float secondsPerStroke)
    {
        return Mathf.Max(1, Mathf.RoundToInt(secondsPerMeter / secondsPerStroke));
    }

    /// <summary>How far into the current stroke he is, from 0 to 1, when this part of the meter is done.</summary>
    public static float Phase(float meterPart, int strokesInMeter)
    {
        return Mathf.Repeat(meterPart * strokesInMeter, 1f);
    }

    /// <summary>
    /// How many strokes have hit the earth when this part of the meter is done.
    /// A stroke hits at hitPart of its own time: the time before it is the swing.
    /// </summary>
    public static int LandedStrokes(float meterPart, int strokesInMeter, float hitPart)
    {
        int landed = Mathf.FloorToInt(meterPart * strokesInMeter + 1f - hitPart);
        return Mathf.Clamp(landed, 0, strokesInMeter);
    }

    /// <summary>The part of the meter that is seen as gone after this many strokes: the earth goes back in steps.</summary>
    public static float DugPart(int landedStrokes, int strokesInMeter)
    {
        return Mathf.Clamp01((float)landedStrokes / strokesInMeter);
    }

    /// <summary>
    /// Where the tool is at a moment of the stroke: 0 is at rest, 1 is in the earth, and below 0 is pulled back.
    /// He pulls back slowly, strikes fast, and drags the tool back out for the rest of the stroke.
    /// </summary>
    public static float Reach(float phase, float hitPart)
    {
        if (phase >= hitPart)
        {
            // After the hit: out of the earth and back to rest, softly.
            return 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(hitPart, 1f, phase));
        }
        float turn = hitPart * PullBackPartOfTheWayIn;
        if (phase < turn)
        {
            return -PullBack * Mathf.SmoothStep(0f, 1f, phase / turn);
        }
        // The strike: it speeds up all the way into the earth.
        float strike = Mathf.InverseLerp(turn, hitPart, phase);
        return Mathf.Lerp(-PullBack, 1f, strike * strike);
    }
}
