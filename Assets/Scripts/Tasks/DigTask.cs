using UnityEngine;

/// <summary>A task that is done when the hero has dug enough meters of his tunnel in this level.</summary>
public class DigTask : LevelTask
{
    [SerializeField] private DigSite digSite;

    [Tooltip("How many meters must be dug in this level")]
    [SerializeField] private int meters = 3;

    public override bool IsDone => digSite.MetersDug >= meters;

    /// <summary>The meter that is dug now, so the marker leads to the end of his tunnel and not back to its beginning.</summary>
    public override Transform Place
    {
        get
        {
            EarthBlock block = digSite.CurrentBlock;
            return block != null ? block.transform : base.Place;
        }
    }

    [Tooltip("Written between the two numbers of the progress, like the word in \"1 of 3\"")]
    [SerializeField] private string wordBetweenNumbers = " of ";

    public override string Progress => digSite.MetersDug + wordBetweenNumbers + meters;
}
