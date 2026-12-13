using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One line of words in the ending film. It is shown during a stretch of one part of the film,
/// and it fades in and out slowly, never at once.
/// </summary>
public class EndingLine : MonoBehaviour
{
    [SerializeField] private EndingFilm film;
    [SerializeField] private Text text;

    [Tooltip("The part of the film this line belongs to")]
    [SerializeField] private EndingPart part;

    [Tooltip("The second of that part when the line starts to appear")]
    [SerializeField] private float showAtSecond;

    [Tooltip("The second of that part when the line starts to disappear. 0 means it stays until the part ends")]
    [SerializeField] private float hideAtSecond;

    [Tooltip("Seconds the line takes to fade in, and to fade out")]
    [SerializeField] private float fadeSeconds = 1.5f;

    // How strong the line is now, from 0 (hidden) to 1 (full).
    private float strength;

    // The color the builder gave the words. Its alpha is the line's full strength.
    private Color fullColor;

    private void Awake()
    {
        fullColor = text.color;
        Show(0f);
    }

    private void Update()
    {
        float second = film.SecondsIn(part);
        bool hasStarted = film.Part == part && second >= showAtSecond;
        bool hasEnded = hideAtSecond > 0f && second >= hideAtSecond;
        float wanted = hasStarted && !hasEnded ? 1f : 0f;

        // Walks toward the wanted strength a little every frame, so the line fades softly even when the film is skipped.
        Show(Mathf.MoveTowards(strength, wanted, Time.deltaTime / Mathf.Max(fadeSeconds, Waves.Tiny)));
    }

    private void Show(float newStrength)
    {
        strength = newStrength;
        Color color = fullColor;
        color.a = fullColor.a * strength;
        text.color = color;
    }
}
