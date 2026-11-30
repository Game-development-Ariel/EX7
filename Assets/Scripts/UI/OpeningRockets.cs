using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The rocket trails of the opening film: thin bright lines that climb across the sky, one after the other.
/// Nothing is shown hitting anything. Only the trails are seen, far away.
/// </summary>
public class OpeningRockets : MonoBehaviour
{
    // A trail's flight goes from 0 to 1. Any number above 1 means it is not flying and waits to be launched.
    private const float Waiting = 2f;

    [SerializeField] private OpeningFilm film;

    [Tooltip("The trails. Each is a long thin picture, bright at its head, that is reused again and again")]
    [SerializeField] private Image[] trails;

    [Tooltip("Seconds between two launches when the rockets are at full strength")]
    [SerializeField] private float secondsBetweenLaunches = 0.6f;

    [Tooltip("Seconds a trail takes to cross the sky")]
    [SerializeField] private float flightSeconds = 2.6f;

    [Tooltip("How far a trail flies, in pixels of the reference screen")]
    [SerializeField] private float flightDistance = 1700f;

    [Tooltip("The lowest and highest climbing angle of a trail, in degrees above the horizon")]
    [SerializeField] private float lowestAngle = 18f;
    [SerializeField] private float highestAngle = 42f;

    [Tooltip("The left and right ends of the strip of horizon the rockets rise from, in pixels from the middle")]
    [SerializeField] private float launchLeft = -1300f;
    [SerializeField] private float launchRight = 300f;

    [Tooltip("The height of the horizon, in pixels from the middle of the screen. The trails start there")]
    [SerializeField] private float horizonHeight = -270f;

    [Tooltip("The part of the flight in which a trail fades in at launch, and the part at the end in which it fades out")]
    [Range(0.01f, 1f)]
    [SerializeField] private float fadeInPart = 0.125f;
    [Range(0.01f, 1f)]
    [SerializeField] private float fadeOutPart = 0.33f;

    private Vector2[] starts;
    private float[] flown;      // How much of its flight each trail has done, from 0 to 1. Above 1 it waits for a launch.
    private float secondsToNextLaunch;
    private float lastMovementTime;

    private void Start()
    {
        starts = new Vector2[trails.Length];
        flown = new float[trails.Length];
        for (int i = 0; i < trails.Length; i++)
        {
            flown[i] = Waiting;
            Hide(trails[i]);
        }
    }

    private void Update()
    {
        // The film's own clock, so the trails hang in the air when the film freezes.
        float passed = film.MovementTime - lastMovementTime;
        lastMovementTime = film.MovementTime;

        float strength = film.Look.rockets;
        secondsToNextLaunch -= passed * strength;
        if (strength > 0f && secondsToNextLaunch <= 0f)
        {
            secondsToNextLaunch = secondsBetweenLaunches;
            Launch();
        }

        for (int i = 0; i < trails.Length; i++)
        {
            if (flown[i] > 1f)
            {
                continue;
            }
            flown[i] += passed / flightSeconds;
            RectTransform trail = trails[i].rectTransform;
            // The trail's own "right" is its flying direction, because it was turned to its angle at launch.
            trail.anchoredPosition = starts[i] + (Vector2)trail.right * (flown[i] * flightDistance);

            // It fades in quickly at launch and fades out at the end of the flight.
            Color color = trails[i].color;
            color.a = Mathf.Clamp01(flown[i] / fadeInPart) * Mathf.Clamp01((1f - flown[i]) / fadeOutPart);
            trails[i].color = color;
        }
    }

    /// <summary>Sends the first trail that is waiting: from a random place on the horizon, at a random angle.</summary>
    private void Launch()
    {
        for (int i = 0; i < trails.Length; i++)
        {
            if (flown[i] > 1f)
            {
                flown[i] = 0f;
                starts[i] = new Vector2(Random.Range(launchLeft, launchRight), horizonHeight);
                trails[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(lowestAngle, highestAngle));
                return;
            }
        }
    }

    private static void Hide(Image trail)
    {
        Color color = trail.color;
        color.a = 0f;
        trail.color = color;
    }
}
