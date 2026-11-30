using System.Collections.Generic;
using UnityEngine;

/// <summary>The list of the frozen days, in order, as an asset. The texts and the numbers are changed in the Inspector.</summary>
[CreateAssetMenu(menuName = "Tunnel/Frozen Days Plan")]
public class FrozenDaysPlan : ScriptableObject
{
    public List<FrozenDay> days = new List<FrozenDay>();

    /// <summary>
    /// How much the hope changes over all the days together. A player who skips the days gets this change at once,
    /// so skipping and playing end with the same hope.
    /// </summary>
    public int TotalHopeChange()
    {
        int total = 0;
        foreach (FrozenDay day in days)
        {
            total += day.hopeChangeByItself + day.hopeChangeFromAction;
        }
        return total;
    }
}
