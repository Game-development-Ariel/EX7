using UnityEngine;

/// <summary>A task that is done when the hero uses one thing: he looks at the marks on the wall, or touches the sandbags.</summary>
public class UseTask : LevelTask
{
    [Tooltip("The thing to use")]
    [SerializeField] private Interactable thing;

    private bool wasUsed;

    public override bool IsDone => wasUsed;

    private void OnEnable()
    {
        thing.Used += Remember;
    }

    private void OnDisable()
    {
        thing.Used -= Remember;
    }

    private void Remember()
    {
        wasUsed = true;
    }
}
