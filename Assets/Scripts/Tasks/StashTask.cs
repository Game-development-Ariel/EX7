using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A task that is done when the hero has brought things home: enough of every kind it needs is hidden under the mattress.
/// Taking a thing is not enough. He has to get back with it, and a catch on the way sends it back.
/// </summary>
public class StashTask : LevelTask
{
    [SerializeField] private Stash stash;

    [Tooltip("What must be under the mattress, for example 2 cables and 1 bulb")]
    [SerializeField] private List<ItemNeed> needs = new List<ItemNeed>();

    public override bool IsDone => Brought() >= Needed();

    public override string Progress => Brought() + " of " + Needed();

    private int Needed()
    {
        int needed = 0;
        foreach (ItemNeed need in needs)
        {
            needed += need.count;
        }
        return needed;
    }

    /// <summary>How many of the needed things are home. More than needed of one kind doesn't make up for another kind.</summary>
    private int Brought()
    {
        int brought = 0;
        foreach (ItemNeed need in needs)
        {
            brought += Mathf.Min(stash.Count(need.kind), need.count);
        }
        return brought;
    }
}
