using UnityEngine;

/// <summary>
/// The safety net of the design, "Shema Yisrael": the first time in a level that the hope runs out, the hero says the
/// one verse he always has, and the hope comes back to 25. The second time there is nothing left, and the day is lost:
/// DayLost is raised, and the level starts again.
/// </summary>
public class LastPrayer : MonoBehaviour
{
    [SerializeField] private Hope hope;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("Raised when the hope runs out for the second time")]
    [SerializeField] private GameEvent dayLost;

    [Tooltip("The hope after the verse. 25 in the design")]
    [SerializeField] private int hopeAfterVerse = 25;

    // Deuteronomy 6:4: "Hear, O Israel: the Lord our God, the Lord is one."
    [Tooltip("The verse, in normal Hebrew order. The thought line turns it for the screen")]
    [TextArea]
    [SerializeField] private string verse = "\"שמע ישראל ה' א-להינו ה' אחד\"";

    [Tooltip("The short reason shown next to the hope bar when the hope changes")]
    [SerializeField] private string reason = "Shema Yisrael";

    [SerializeField] private float verseSeconds = 8f;

    private bool verseWasSaid;
    private bool dayIsLost;
    private bool hopeRanOut;

    private void OnEnable()
    {
        hope.Changed += Check;
    }

    private void OnDisable()
    {
        hope.Changed -= Check;
    }

    private void Check()
    {
        // Only remembered here. The hope is in the middle of a change now, and changing it again from inside would mix the two.
        if (hope.Current <= 0)
        {
            hopeRanOut = true;
        }
    }

    private void Update()
    {
        if (!hopeRanOut || dayIsLost)
        {
            return;
        }
        hopeRanOut = false;
        if (hope.Current > 0)
        {
            return;
        }
        if (!verseWasSaid)
        {
            verseWasSaid = true;
            thoughts.Show(verse, verseSeconds);
            hope.SetTo(hopeAfterVerse, reason);
        }
        else
        {
            dayIsLost = true;
            dayLost.Raise();
        }
    }
}
