using UnityEngine;

/// <summary>
/// The cell door. When the hero uses it (the action key, close to it) it swings open on its hinge and stays open.
/// The object with this script is the hinge: it sits at the edge of the door, and the door's shape is its child.
/// The key and the distance are the Interactable's job, on the same object.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class Door : MonoBehaviour
{
    [SerializeField] private GameEvent doorOpened;

    [Tooltip("How far the door swings, in degrees")]
    [SerializeField] private float openAngle = 100f;

    [Tooltip("How fast it swings, in degrees per second. A heavy door opens slowly")]
    [SerializeField] private float swingSpeed = 70f;

    private Interactable interactable;
    private bool isOpen;
    private Quaternion openRotation;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
        openRotation = transform.rotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    private void OnEnable()
    {
        interactable.Used += Open;
    }

    private void OnDisable()
    {
        interactable.Used -= Open;
    }

    private void Open()
    {
        isOpen = true;
        doorOpened.Raise();
    }

    private void Update()
    {
        if (isOpen)
        {
            // RotateTowards never passes the goal, so the door stops exactly at the open angle.
            transform.rotation = Quaternion.RotateTowards(transform.rotation, openRotation, swingSpeed * Time.deltaTime);
        }
    }
}
