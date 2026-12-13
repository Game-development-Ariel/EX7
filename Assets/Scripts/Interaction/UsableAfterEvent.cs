using UnityEngine;

/// <summary>
/// A thing that can be used only after something else happened. The thing starts turned off, and when the event
/// is raised it is turned on. On day 140 the sandbags wait for the lamp: without light there is no digging.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class UsableAfterEvent : MonoBehaviour
{
    [Tooltip("When this event is raised the thing can be used")]
    [SerializeField] private GameEvent gameEvent;

    private void OnEnable()
    {
        gameEvent.Subscribe(MakeUsable);
    }

    private void OnDisable()
    {
        gameEvent.Unsubscribe(MakeUsable);
    }

    private void MakeUsable()
    {
        GetComponent<Interactable>().enabled = true;
    }
}
