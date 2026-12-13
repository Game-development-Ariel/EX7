using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The catch in the ending film: two dark hands rise from the bottom of the screen, and everything goes black.
/// No face and no blow is shown. The black stays, and the wall of the count appears over it.
/// </summary>
public class EndingHands : MonoBehaviour
{
    [SerializeField] private EndingFilm film;
    [SerializeField] private RectTransform leftHand;
    [SerializeField] private RectTransform rightHand;

    [Tooltip("Black over the whole screen. It closes as the hands rise")]
    [SerializeField] private Image black;

    [Tooltip("Seconds the hands take to rise")]
    [SerializeField] private float riseSeconds = 3f;

    [Tooltip("The height of a hand's middle while it waits below the screen, and when it has risen, in pixels of the reference screen from the middle of the screen")]
    [SerializeField] private float waitingHeight = -1500f;
    [SerializeField] private float risenHeight = -330f;

    [Tooltip("How late the black comes. 1 grows with the hands, and a higher number keeps it light longer and makes it full only when the hands have risen")]
    [SerializeField] private float blackLateness = 3f;

    private void Update()
    {
        float risen = Mathf.Clamp01(film.SecondsIn(EndingPart.Catch) / riseSeconds);
        // SmoothStep makes the hands start slowly and stop softly.
        float height = Mathf.Lerp(waitingHeight, risenHeight, Mathf.SmoothStep(0f, 1f, risen));
        leftHand.anchoredPosition = new Vector2(leftHand.anchoredPosition.x, height);
        rightHand.anchoredPosition = new Vector2(rightHand.anchoredPosition.x, height);

        // The black comes late: a power above 1 stays near 0 for most of the way, and reaches 1 when the hands have risen.
        Color color = black.color;
        color.a = Mathf.Pow(risen, blackLateness);
        black.color = color;
    }
}
