using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A small marker on the screen for the place the current tutorial step points at, with the distance to it.
/// When the place is in view the marker sits on it. When it is to the side or behind, the marker waits at the edge of the screen
/// and points the way, so the player always knows where to turn, even through walls.
/// </summary>
public class TargetIndicator : MonoBehaviour
{
    [SerializeField] private TutorialDirector director;
    [SerializeField] private Transform hero;

    [Tooltip("The object that is shown and hidden: the marker with its text")]
    [SerializeField] private RectTransform marker;

    [Tooltip("The arrow picture. It points down when it is not turned")]
    [SerializeField] private RectTransform arrow;

    [SerializeField] private Text distanceText;

    [Tooltip("How far from the middle of the screen the marker may go, as a part of the screen. 0.5 is the very edge")]
    [Range(0.1f, 0.5f)]
    [SerializeField] private float edge = 0.42f;

    [Tooltip("The marker points at this height above the place, in meters")]
    [SerializeField] private float heightAbovePlace = 1f;

    [Tooltip("Closer than this, in meters, the marker hides: the hero is there")]
    [SerializeField] private float hideDistance = 1.6f;

    private Transform target;
    private Camera view;

    private void Start()
    {
        view = Camera.main;
        marker.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        director.StepStarted += PointAt;
        director.StepReturned += PointAt;
    }

    private void OnDisable()
    {
        director.StepStarted -= PointAt;
        director.StepReturned -= PointAt;
    }

    private void PointAt(TutorialStep step)
    {
        target = step != null ? step.ArrowTarget : null;
    }

    private void LateUpdate()
    {
        float distance = target != null ? Vector3.Distance(hero.position, target.position) : 0f;
        bool show = target != null && distance > hideDistance;
        marker.gameObject.SetActive(show);
        if (!show)
        {
            return;
        }

        // Viewport coordinates: (0,0) is the bottom left of the screen, (1,1) the top right, and z is the distance ahead.
        Vector3 onScreen = view.WorldToViewportPoint(target.position + Vector3.up * heightAbovePlace);
        Vector2 fromMiddle = new Vector2(onScreen.x - 0.5f, onScreen.y - 0.5f);
        bool behind = onScreen.z < 0f;
        if (behind)
        {
            // A point behind the camera comes out mirrored, so it is flipped back, and it always belongs at the edge.
            fromMiddle = -fromMiddle;
        }

        bool outOfView = behind || Mathf.Abs(fromMiddle.x) > edge || Mathf.Abs(fromMiddle.y) > edge;
        if (outOfView)
        {
            if (fromMiddle.sqrMagnitude < 0.0001f)
            {
                fromMiddle = Vector2.down; // Exactly behind: there is no side to prefer.
            }
            // Stretch the direction until it touches the square of the allowed area.
            fromMiddle *= edge / Mathf.Max(Mathf.Abs(fromMiddle.x), Mathf.Abs(fromMiddle.y));
            // The arrow picture points down, which is -90 degrees, so 90 is added to turn it to the direction.
            float angle = Mathf.Atan2(fromMiddle.y, fromMiddle.x) * Mathf.Rad2Deg + 90f;
            arrow.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            arrow.localRotation = Quaternion.identity;
        }

        Vector2 anchor = new Vector2(0.5f + fromMiddle.x, 0.5f + fromMiddle.y);
        marker.anchorMin = anchor;
        marker.anchorMax = anchor;
        distanceText.text = Mathf.RoundToInt(distance) + " m";
    }
}
