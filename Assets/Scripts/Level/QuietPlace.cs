using UnityEngine;

/// <summary>
/// A quiet place in the tunnel: the mattress, and the corners the map marks. Holding the action key here is a prayer.
/// The place only passes it on: the rules of the prayer are in Prayer, on the hero.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class QuietPlace : MonoBehaviour
{
    [SerializeField] private Prayer prayer;

    private Interactable interactable;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        interactable.Used += prayer.Pray;
    }

    private void OnDisable()
    {
        interactable.Used -= prayer.Pray;
    }
}
