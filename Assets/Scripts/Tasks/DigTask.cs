using UnityEngine;

/// <summary>A task that is done when the hero has dug enough meters of his tunnel in this level.</summary>
public class DigTask : LevelTask
{
    [SerializeField] private DigSite digSite;

    [Tooltip("How many meters must be dug in this level")]
    [SerializeField] private int meters = 3;

    public override bool IsDone => digSite.MetersDug >= meters;

    public override string Progress => digSite.MetersDug + " of " + meters;
}
