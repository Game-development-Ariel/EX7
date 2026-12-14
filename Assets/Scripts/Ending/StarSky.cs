using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The night sky of the ending film. It fades in from black in the first part, and some of its stars twinkle softly.
/// In the second part the whole sky slides up and off the screen, as the hero is pulled back down.
/// The stars themselves are made by the editor builder. This script only fades and moves them.
/// </summary>
public class StarSky : MonoBehaviour
{
    [SerializeField] private EndingFilm film;

    [Tooltip("Fades the whole sky, the stars included")]
    [SerializeField] private CanvasGroup group;

    [Tooltip("The parent of the sky and the stars. It is the thing that slides")]
    [SerializeField] private RectTransform sky;

    [SerializeField] private Image[] stars;

    [Tooltip("Seconds the sky takes to fade in from black")]
    [SerializeField] private float fadeSeconds = 5f;

    [Tooltip("Seconds the sky takes to slide off the screen")]
    [SerializeField] private float slideSeconds = 3f;

    [Tooltip("How far up the sky slides, in pixels of the reference screen. It must be more than the height of the screen")]
    [SerializeField] private float slideHeight = 1700f;

    [Tooltip("One star in this many twinkles. The others shine steadily")]
    [SerializeField] private int twinkleEvery = 3;

    [Tooltip("How far a twinkling star dims below its full strength, as a part of it. 0.6 means down to 40%")]
    [Range(0f, 1f)]
    [SerializeField] private float twinkleDepth = 0.6f;

    [Tooltip("How many times a second a star dims and comes back. Low is calm")]
    [SerializeField] private float twinklesPerSecond = 0.25f;

    [Tooltip("Gives every star its own moment to dim, so they don't blink together. Any fraction that doesn't repeat quickly")]
    [SerializeField] private float phaseStep = 0.37f;

    // The strength the builder gave every star. The twinkle dims a star below it and brings it back.
    private float[] fullAlphas;

    private void Awake()
    {
        fullAlphas = new float[stars.Length];
        for (int i = 0; i < stars.Length; i++)
        {
            fullAlphas[i] = stars[i].color.a;
        }
    }

    private void Update()
    {
        group.alpha = Mathf.Clamp01(film.SecondsIn(EndingPart.Stars) / fadeSeconds);

        // SmoothStep makes the sky start to move slowly and stop softly.
        float slide = Mathf.SmoothStep(0f, 1f, film.SecondsIn(EndingPart.Catch) / slideSeconds);
        sky.anchoredPosition = new Vector2(sky.anchoredPosition.x, slide * slideHeight);

        // One star in "twinkleEvery" twinkles: the first, then the one "twinkleEvery" places after it, and so on.
        // The step is at least one star, or the loop would never end.
        int step = Mathf.Max(1, twinkleEvery);
        for (int i = 0; i < stars.Length; i += step)
        {
            float wave = Waves.Sine01(Time.time * twinklesPerSecond + Waves.Spread(i, phaseStep));
            Color color = stars[i].color;
            color.a = fullAlphas[i] * (1f - twinkleDepth * wave);
            stars[i].color = color;
        }
    }
}
