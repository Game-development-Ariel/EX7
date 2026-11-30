using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The close look at the hero's wrist: the festival bracelet, glowing in the colors of the party.
/// It is the one thing that stays with him from outside until the end of the game.
/// </summary>
public class OpeningBracelet : MonoBehaviour
{
    [SerializeField] private OpeningFilm film;

    [Tooltip("Fades the arm and the bracelet in and out together")]
    [SerializeField] private CanvasGroup group;

    [Tooltip("The band of the bracelet. Its color moves through the party colors")]
    [SerializeField] private Image band;

    [Tooltip("The soft glow around the band")]
    [SerializeField] private Image glow;

    [Tooltip("The colors the band moves through, in order")]
    [SerializeField] private Color[] partyColors;

    [Tooltip("Seconds the band takes to move from one color to the next")]
    [SerializeField] private float secondsPerColor = 0.9f;

    [Tooltip("How strong the glow around the band is, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float glowStrength = 0.6f;

    private void Update()
    {
        group.alpha = film.Look.bracelet;

        // With no colors in the list the band keeps the color it has.
        if (!Waves.Cycle(film.MovementTime, secondsPerColor, partyColors.Length, out int from, out int to, out float between))
        {
            return;
        }
        Color color = Color.Lerp(partyColors[from], partyColors[to], between);
        band.color = color;
        glow.color = new Color(color.r, color.g, color.b, glowStrength);
    }
}
