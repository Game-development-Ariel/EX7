using UnityEngine;

/// <summary>
/// The guard walks between the points of his route, in order, and goes back to the first after the last.
/// At every point he stands as long as the route says (0 at a corner he only turns at). He turns toward where he walks,
/// and his flashlight turns with him.
/// He starts walking only when the opening film is over, so his steps are not heard during the film.
/// </summary>
public class GuardWalk : MonoBehaviour
{
    // Closer than this to a point, in meters, the point counts as reached.
    private const float ReachedDistance = 0.05f;

    [Tooltip("The places he walks between, in order")]
    [SerializeField] private Transform[] route;

    [Tooltip("Walking speed, in meters per second")]
    [SerializeField] private float speed = 1.4f;

    [Tooltip("How fast he turns, in degrees per second")]
    [SerializeField] private float turnSpeed = 120f;

    [Tooltip("Seconds he stands at each point of the route, in the same order. A missing number counts as 0")]
    [SerializeField] private float[] secondsAtPoints = new float[0];

    [Tooltip("He walks only when he faces the next point to within this many degrees, so he turns a corner in place")]
    [SerializeField] private float facingAngle = 5f;

    [Tooltip("Raised when the opening film ends. The guard stands still until then")]
    [SerializeField] private GameEvent startWalking;

    private bool isWalking;
    private int next;
    private float secondsLeftStanding;

    /// <summary>Raised when he reaches a point of his route, with the point's number (0 is the first). The cell check listens to it.</summary>
    public event System.Action<int> ReachedPoint;

    /// <summary>The seconds he will still stand at the point he reached. 0 while he walks.</summary>
    public float SecondsLeftStanding => secondsLeftStanding;

    /// <summary>The number of the point he stands at or left last (0 is the first).</summary>
    public int LastPoint => (next + route.Length - 1) % route.Length;

    private void OnEnable()
    {
        startWalking.Subscribe(StartWalking);
    }

    private void OnDisable()
    {
        startWalking.Unsubscribe(StartWalking);
    }

    private void StartWalking()
    {
        isWalking = true;
    }

    private void Update()
    {
        if (!isWalking)
        {
            return;
        }
        if (secondsLeftStanding > 0f)
        {
            secondsLeftStanding -= Time.deltaTime;
            return;
        }

        Vector3 target = route[next].position;
        target.y = transform.position.y; // He stays at his own height.
        Vector3 toTarget = target - transform.position;
        if (toTarget.magnitude <= ReachedDistance)
        {
            // % wraps around: after the last point comes the first.
            secondsLeftStanding = next < secondsAtPoints.Length ? secondsAtPoints[next] : 0f;
            int reached = next;
            next = (next + 1) % route.Length;
            ReachedPoint?.Invoke(reached);
            return;
        }

        Quaternion facing = Quaternion.LookRotation(toTarget);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnSpeed * Time.deltaTime);
        // He walks only when he almost faces the way, so he turns a corner in place and doesn't slide sideways.
        if (Quaternion.Angle(transform.rotation, facing) < facingAngle)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        }
    }
}
