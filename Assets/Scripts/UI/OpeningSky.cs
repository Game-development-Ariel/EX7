using UnityEngine;
using UnityEngine.UI;

/// <summary>The sky of the opening film: night that turns into dawn, and the sun that climbs over the horizon.</summary>
public class OpeningSky : MonoBehaviour
{
    [SerializeField] private OpeningFilm film;

    [Tooltip("Covers the whole sky with the color of its top")]
    [SerializeField] private Image skyTop;

    [Tooltip("A picture that is solid at the horizon and fades out upwards. It adds the color near the horizon")]
    [SerializeField] private Image skyBottom;

    [SerializeField] private RectTransform sun;
    [SerializeField] private Image sunGlow;

    [Tooltip("The sun's height below the horizon when it is down, and above it when it is fully up, in pixels of the reference screen")]
    [SerializeField] private float sunDownHeight = -260f;
    [SerializeField] private float sunUpHeight = 120f;

    private void Update()
    {
        OpeningLook look = film.Look;
        skyTop.color = look.skyTop;
        skyBottom.color = look.skyBottom;

        Vector2 position = sun.anchoredPosition;
        position.y = Mathf.Lerp(sunDownHeight, sunUpHeight, look.sun);
        sun.anchoredPosition = position;

        Color glow = sunGlow.color;
        glow.a = look.sun;
        sunGlow.color = glow;
    }
}
