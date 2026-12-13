using UnityEngine;

/// <summary>
/// The wall of sandbags in front of the tunnel the hero digs. When he uses it he pulls the bags to one side:
/// the full wall is hidden, a small pile by the wall is shown, and the dig site behind is open.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class SandbagWall : MonoBehaviour
{
    [Tooltip("The bags across the whole tile, as they stand at first")]
    [SerializeField] private GameObject fullWall;

    [Tooltip("The bags after he pulled them aside")]
    [SerializeField] private GameObject pulledAside;

    [SerializeField] private DigSite digSite;

    private Interactable interactable;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
        pulledAside.SetActive(false);
    }

    private void OnEnable()
    {
        interactable.Used += PullAside;
    }

    private void OnDisable()
    {
        interactable.Used -= PullAside;
    }

    private void PullAside()
    {
        fullWall.SetActive(false);
        pulledAside.SetActive(true);
        digSite.Open();
    }
}
