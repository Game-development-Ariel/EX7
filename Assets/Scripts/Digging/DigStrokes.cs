using System;
using UnityEngine;

/// <summary>
/// The rhythm of the digging. While the hero holds the action key on the earth, the meter is dug in strokes:
/// the spoon swings, hits, and is dragged out. This script follows the part of the meter that is done,
/// says when a stroke hits (StrokeLanded), moves the face of the earth back with every hit,
/// and says where the spoon is in its swing (Reach) for the hands and the head.
/// </summary>
public class DigStrokes : MonoBehaviour
{
    [SerializeField] private DigSite digSite;

    [Tooltip("Seconds one stroke takes with light and good hope. The meter's seconds divided by this is the number of strokes in a meter")]
    [SerializeField] private float secondsPerStroke = 0.85f;

    [Tooltip("The part of a stroke's time that passes before the spoon hits the earth, from 0 to 1")]
    [Range(0.1f, 0.9f)]
    [SerializeField] private float hitPart = 0.45f;

    [Tooltip("How fast the spoon goes back to rest when he lets go of the key in the middle of a stroke, in ways per second")]
    [SerializeField] private float returnSpeed = 4f;

    private EarthBlock followed;
    private int landed;

    /// <summary>Where the spoon is in its swing: 0 at rest, 1 in the earth, below 0 pulled back.</summary>
    public float Reach { get; private set; }

    /// <summary>Raised at the moment a stroke hits the earth.</summary>
    public event Action StrokeLanded;

    private void Update()
    {
        EarthBlock block = digSite.CurrentBlock;
        if (block == null)
        {
            followed = null;
            Reach = 0f;
            return;
        }
        int strokes = StrokeRules.StrokesInMeter(digSite.SecondsPerMeter, secondsPerStroke);
        float meterPart = block.Dig.Progress;
        int landedNow = StrokeRules.LandedStrokes(meterPart, strokes, hitPart);
        if (block != followed)
        {
            // A new meter starts with no strokes in it.
            followed = block;
            landed = landedNow;
        }
        if (landedNow > landed)
        {
            landed = landedNow;
            block.ShowDug(StrokeRules.DugPart(landed, strokes));
            StrokeLanded?.Invoke();
        }

        if (digSite.IsDigging)
        {
            Reach = StrokeRules.Reach(StrokeRules.Phase(meterPart, strokes), hitPart);
        }
        else
        {
            Reach = Mathf.MoveTowards(Reach, 0f, returnSpeed * Time.deltaTime);
        }
    }
}
