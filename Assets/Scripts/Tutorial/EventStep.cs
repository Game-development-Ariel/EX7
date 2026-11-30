using UnityEngine;

/// <summary>
/// A tutorial step that is done when an event is raised, for example DoorOpened or BottlePicked.
/// The event counts even if it was raised before the step started, so a player who runs ahead isn't stuck.
/// A second, optional event undoes the step: taking the water is undone when the water is dropped.
/// </summary>
public class EventStep : TutorialStep
{
    [SerializeField] private GameEvent doneWhenRaised;

    [Tooltip("Raised when what the step asked for is lost again. Empty for a step that can't be undone")]
    [SerializeField] private GameEvent undoneWhenRaised;

    private bool wasRaised;
    private bool wasUndone;

    public override bool IsDone => wasRaised;
    public override bool WasUndone => wasUndone;

    public override void Begin()
    {
        wasUndone = false;
    }

    private void OnEnable()
    {
        doneWhenRaised.Subscribe(Remember);
        if (undoneWhenRaised != null)
        {
            undoneWhenRaised.Subscribe(Undo);
        }
    }

    private void OnDisable()
    {
        doneWhenRaised.Unsubscribe(Remember);
        if (undoneWhenRaised != null)
        {
            undoneWhenRaised.Unsubscribe(Undo);
        }
    }

    private void Remember()
    {
        wasRaised = true;
    }

    private void Undo()
    {
        if (wasRaised)
        {
            wasRaised = false;
            wasUndone = true;
        }
    }
}
