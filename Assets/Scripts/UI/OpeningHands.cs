using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The end of the attack in the opening film: two dark hands come in from the sides of the screen, and everything goes black.
/// No face and no blow is shown.
/// </summary>
public class OpeningHands : MonoBehaviour
{
    [SerializeField] private OpeningFilm film;
    [SerializeField] private RectTransform leftHand;
    [SerializeField] private RectTransform rightHand;

    [Tooltip("Black over the whole screen. It closes as the hands close in")]
    [SerializeField] private Image black;

    [Tooltip("How far outside the screen a hand waits, and how far from the middle it stops, in pixels of the reference screen")]
    [SerializeField] private float waitingDistance = 2000f;
    [SerializeField] private float closedDistance = 260f;

    [Tooltip("How late the black comes. 1 grows with the hands, and a higher number keeps it light longer and makes it full only when the hands close")]
    [SerializeField] private float blackLateness = 3f;

    private void Update()
    {
        float hands = film.Look.hands;
        // SmoothStep makes the hands start slowly and stop softly.
        float distance = Mathf.Lerp(waitingDistance, closedDistance, Mathf.SmoothStep(0f, 1f, hands));
        leftHand.anchoredPosition = new Vector2(-distance, leftHand.anchoredPosition.y);
        rightHand.anchoredPosition = new Vector2(distance, rightHand.anchoredPosition.y);

        // The black comes late: a power above 1 stays near 0 for most of the way, and reaches 1 when the hands are closed.
        Color color = black.color;
        color.a = Mathf.Pow(hands, blackLateness);
        black.color = color;
    }
}
