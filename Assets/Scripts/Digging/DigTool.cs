using UnityEngine;

/// <summary>
/// The thing he digs with: a bent spoon that those before him left in the hole. It stands in the earth of the tunnel until he takes it.
/// From then on it is his for the rest of the level, and it stays in the tunnel: he never carries it past the guards.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class DigTool : MonoBehaviour
{
    [Tooltip("The spoon as it waits in the earth, with its light. It is hidden when he takes it")]
    [SerializeField] private GameObject waiting;

    private Interactable interactable;

    /// <summary>True from the moment he took the spoon.</summary>
    public bool IsFound { get; private set; }

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        interactable.Used += Take;
    }

    private void OnDisable()
    {
        interactable.Used -= Take;
    }

    /// <summary>Lets him take the spoon, or not yet: while the sandbags stand in front of the hole nobody reaches it.</summary>
    public void SetReachable(bool isReachable)
    {
        if (!IsFound)
        {
            interactable.enabled = isReachable;
        }
    }

    private void Take()
    {
        IsFound = true;
        waiting.SetActive(false);
    }
}
