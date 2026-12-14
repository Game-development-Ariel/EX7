using UnityEngine;

/// <summary>
/// Shows one thought when one event is raised. The HUD has one of these for every event that has something to say,
/// so the texts are edited in the Inspector and not in code.
/// </summary>
public class ThoughtOnEvent : MonoBehaviour
{
    [SerializeField] private GameEvent gameEvent;
    [SerializeField] private ThoughtLine line;

    [TextArea]
    [SerializeField] private string thought;

    [Tooltip("Seconds the thought stays on the screen")]
    [SerializeField] private float seconds = 4f;

    private void OnEnable()
    {
        gameEvent.Subscribe(Show);
    }

    private void OnDisable()
    {
        gameEvent.Unsubscribe(Show);
    }

    private void Show()
    {
        line.Show(thought, seconds);
    }
}
