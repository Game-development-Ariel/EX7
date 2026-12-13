using UnityEngine;

/// <summary>
/// Turns scripts off when one of its events is raised, and never turns them on again. The levels use it for the end
/// of a day: when the level is won or the day is lost, the guards and the cameras stop catching.
/// </summary>
public class StopOnEvent : MonoBehaviour
{
    [Tooltip("Any one of these events stops the scripts")]
    [SerializeField] private GameEvent[] events;

    [Tooltip("The scripts that are turned off")]
    [SerializeField] private Behaviour[] stopped;

    private void OnEnable()
    {
        foreach (GameEvent gameEvent in events)
        {
            gameEvent.Subscribe(Stop);
        }
    }

    private void OnDisable()
    {
        foreach (GameEvent gameEvent in events)
        {
            gameEvent.Unsubscribe(Stop);
        }
    }

    private void Stop()
    {
        foreach (Behaviour script in stopped)
        {
            script.enabled = false;
        }
    }
}
