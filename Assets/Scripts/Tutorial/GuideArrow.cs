using UnityEngine;

/// <summary>
/// The moving arrow of the tutorial. It floats above the place the current step points at, bobs up and down and spins,
/// so the player sees where to go without reading.
/// </summary>
public class GuideArrow : MonoBehaviour
{
    [SerializeField] private TutorialDirector director;

    [Tooltip("The arrow's shape. It is hidden when the step has no place to point at")]
    [SerializeField] private GameObject shape;

    [Tooltip("How high above the place the arrow floats, in meters")]
    [SerializeField] private float height = 1.2f;

    [Tooltip("How far it bobs up and down, in meters")]
    [SerializeField] private float bobDistance = 0.15f;

    [Tooltip("How many times it bobs every second")]
    [SerializeField] private float bobsPerSecond = 1.2f;

    [Tooltip("How fast it spins, in degrees per second")]
    [SerializeField] private float spinSpeed = 90f;

    private Transform target;

    private void Awake()
    {
        shape.SetActive(false);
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
        shape.SetActive(target != null);
    }

    private void Update()
    {
        if (target == null)
        {
            return;
        }
        // Sin goes between -1 and 1, so the arrow moves bobDistance up and down around its height.
        float bob = Mathf.Sin(Time.time * bobsPerSecond * 2f * Mathf.PI) * bobDistance;
        transform.position = target.position + Vector3.up * (height + bob);
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }
}
