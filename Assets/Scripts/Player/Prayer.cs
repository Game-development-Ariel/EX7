using UnityEngine;

/// <summary>
/// The hero prays in a quiet place, and his hope goes up. The design limits it with rules, so hope stays precious:
/// he prays only where it is quiet (no guard close by), he has to wait between prayers, and a verse grows weaker
/// when it is repeated: the first prayer of a level gives everything, the second half, and the third nothing.
/// Each level brings its own verses, said in order.
/// </summary>
public class Prayer : MonoBehaviour
{
    [SerializeField] private Hope hope;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("The guards of the level. A place is quiet only when all of them are far")]
    [SerializeField] private Transform[] guards;

    [Tooltip("The verses of this level, in the order they are said")]
    [TextArea]
    [SerializeField] private string[] verses;

    [Tooltip("The hope the first prayer gives. 20 in the design")]
    [SerializeField] private int fullGain = 20;

    [Tooltip("Seconds he has to wait between prayers. The design: a minute on day 23, and longer in every level")]
    [SerializeField] private float secondsBetweenPrayers = 60f;

    [Tooltip("A guard closer than this, in meters, means the place is not quiet. The design: five tiles")]
    [SerializeField] private float quietDistance = 7.5f;

    [Tooltip("Raised after a prayer that gave hope. The sound listens to it")]
    [SerializeField] private GameEvent prayed;

    [Header("What he thinks")]
    [SerializeField] private string thoughtWhenNotQuiet = "Not now. Someone is close.";
    [SerializeField] private string thoughtWhenTooSoon = "The words don't come yet. Later.";
    [SerializeField] private string thoughtWhenWornOut = "The words no longer reach me. I need something new.";
    [SerializeField] private string thoughtWhenFull = "I am as steady as I can be here. I will keep the words for a harder hour.";

    [Tooltip("The short reason shown next to the hope bar when the hope changes")]
    [SerializeField] private string reason = "a prayer";

    [SerializeField] private float thoughtSeconds = 6f;
    [SerializeField] private float verseSeconds = 9f;

    private int prayersSaid;
    private float lastPrayerTime;

    /// <summary>Called by a quiet place when the hero finished holding the key there.</summary>
    public void Pray()
    {
        if (!IsQuiet())
        {
            thoughts.Show(thoughtWhenNotQuiet, thoughtSeconds);
            return;
        }
        if (PrayerRules.SecondsToWait(Time.time, lastPrayerTime, secondsBetweenPrayers, prayersSaid) > 0f)
        {
            thoughts.Show(thoughtWhenTooSoon, thoughtSeconds);
            return;
        }
        int gain = PrayerRules.Gain(prayersSaid, fullGain);
        if (gain == 0 || verses.Length == 0)
        {
            thoughts.Show(thoughtWhenWornOut, thoughtSeconds);
            return;
        }
        if (hope.IsAtTheTop)
        {
            thoughts.Show(thoughtWhenFull, thoughtSeconds);
            return;
        }
        // After the last verse of the level he says the last one again.
        string verse = verses[Mathf.Min(prayersSaid, verses.Length - 1)];
        prayersSaid++;
        lastPrayerTime = Time.time;
        thoughts.Show(verse, verseSeconds);
        hope.Add(gain, reason);
        prayed.Raise();
    }

    private bool IsQuiet()
    {
        foreach (Transform guard in guards)
        {
            if (Vector3.Distance(guard.position, transform.position) < quietDistance)
            {
                return false;
            }
        }
        return true;
    }
}
