using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The wall of the count in the ending film: one scratched mark for every day, and the big counter over them.
/// It fades in when the count starts, shows as many marks as the day on the counter, and writes the day in the counter.
/// The marks are made by the editor builder, all of them hidden. This script only shows them.
/// </summary>
public class TallyWall : MonoBehaviour
{
    [SerializeField] private EndingFilm film;

    [Tooltip("Fades the wall with its marks and its counter")]
    [SerializeField] private CanvasGroup group;

    [Tooltip("The marks in the order they are scratched: the first is day 1")]
    [SerializeField] private Image[] marks;

    [SerializeField] private Text counter;

    [Tooltip("The words of the counter. {0} is replaced by the day")]
    [SerializeField] private string counterFormat = "Day {0}";

    [Tooltip("Seconds the wall takes to fade in from black")]
    [SerializeField] private float fadeSeconds = 2f;

    // The day that is written in the counter now. 0 means nothing was written yet.
    private int dayShown;

    // How many marks are shown now. The day never goes back, so marks are only added.
    private int marksShown;

    private void Awake()
    {
        foreach (Image mark in marks)
        {
            mark.enabled = false;
        }
    }

    private void Update()
    {
        group.alpha = Mathf.Clamp01(film.SecondsIn(EndingPart.Count) / fadeSeconds);

        int day = film.Day;
        if (day == dayShown)
        {
            return;
        }
        dayShown = day;
        counter.text = string.Format(counterFormat, day);

        // One more mark for every day that passed. The wall can't show more marks than the builder made.
        int marksWanted = Mathf.Min(day, marks.Length);
        while (marksShown < marksWanted)
        {
            marks[marksShown].enabled = true;
            marksShown++;
        }
    }
}
