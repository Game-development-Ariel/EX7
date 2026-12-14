using UnityEngine;

/// <summary>
/// The earth that comes off while he digs. With every stroke a few crumbs fall from where the spoon hit
/// and a little dust hangs in the light of the lamp. When a whole meter gives way, much more falls at once.
/// </summary>
public class DigDebris : MonoBehaviour
{
    [SerializeField] private DigSite digSite;
    [SerializeField] private DigStrokes strokes;

    [Tooltip("Small pieces of earth that fall to the floor")]
    [SerializeField] private ParticleSystem crumbs;

    [Tooltip("Dust that hangs in the air for a moment")]
    [SerializeField] private ParticleSystem dust;

    [Tooltip("The hero's lamp. Dust is seen only in its light")]
    [SerializeField] private Lamp lamp;

    [Tooltip("How many crumbs and puffs of dust one stroke knocks off")]
    [SerializeField] private int crumbsPerStroke = 22;
    [SerializeField] private int dustPerStroke = 4;

    [Tooltip("How many crumbs and puffs of dust fall when a meter gives way")]
    [SerializeField] private int crumbsPerMeter = 70;
    [SerializeField] private int dustPerMeter = 10;

    private Vector3 lastHit;
    private Quaternion towardDigger = Quaternion.identity;

    private void OnEnable()
    {
        strokes.StrokeLanded += OnStroke;
        digSite.MeterFinished += OnMeterFinished;
        digSite.StoneCameLoose += OnStroke;
    }

    private void OnDisable()
    {
        strokes.StrokeLanded -= OnStroke;
        digSite.MeterFinished -= OnMeterFinished;
        digSite.StoneCameLoose -= OnStroke;
    }

    private void OnStroke()
    {
        EarthBlock block = digSite.CurrentBlock;
        if (block == null)
        {
            return;
        }
        lastHit = block.FacePoint;
        towardDigger = block.transform.rotation;
        Throw(crumbsPerStroke, dustPerStroke);
    }

    private void OnMeterFinished(bool wasRoot)
    {
        // The block is gone already, so the earth falls from where the last stroke hit.
        Throw(crumbsPerMeter, dustPerMeter);
    }

    private void Throw(int crumbCount, int dustCount)
    {
        // The earth flies off the face toward the digger, which is the block's forward.
        crumbs.transform.SetPositionAndRotation(lastHit, towardDigger);
        dust.transform.SetPositionAndRotation(lastHit, towardDigger);
        crumbs.Emit(crumbCount);
        if (lamp.IsLit)
        {
            dust.Emit(dustCount);
        }
    }
}
