using UnityEngine;

/// <summary>
/// Listens for the cell check of the last night. When the warning event is raised (the hero hears the guard get up),
/// the bot must be home. It stays so until the guard has reached the cell door and looked in, or until a catch.
/// The bot knows the guard reached the door by listening to the guard's own ReachedPoint event.
/// The first check also teaches the bot how long it is from the warning to the look into the cell, the way a player learns it.
/// From then on the bot knows how many seconds it still has.
/// </summary>
public class CellCheckWatch
{
    private readonly GameEvent cellCheckComing = GameFiles.Event(GameFiles.CellCheckComing);
    private readonly GameEvent playerCaught = GameFiles.Event(GameFiles.PlayerCaught);
    private readonly GuardWalk guard;
    private readonly int doorStop;
    private float warningTime;
    private float secondsFromWarningToCheck;
    private bool hasLearned;

    /// <summary>The guard is the one who checks the cell, and doorStop is the number of the stop of his round at the cell door.</summary>
    public CellCheckWatch(GuardWalk guard, int doorStop)
    {
        this.guard = guard;
        this.doorStop = doorStop;
        cellCheckComing.Subscribe(OnWarning);
        playerCaught.Subscribe(OnOver);
        guard.ReachedPoint += OnReachedPoint;
    }

    /// <summary>True from the warning until the check is over.</summary>
    public bool MustBeHome { get; private set; }

    /// <summary>The seconds left until the guard looks into the cell. 0 when no check is coming, and before the bot has seen one whole check.</summary>
    public float SecondsUntilCheck
    {
        get
        {
            if (!MustBeHome || !hasLearned)
            {
                return 0f;
            }
            return Mathf.Max(0f, warningTime + secondsFromWarningToCheck - Time.time);
        }
    }

    public void Dispose()
    {
        cellCheckComing.Unsubscribe(OnWarning);
        playerCaught.Unsubscribe(OnOver);
        if (guard != null)
        {
            guard.ReachedPoint -= OnReachedPoint;
        }
    }

    private void OnWarning()
    {
        MustBeHome = true;
        warningTime = Time.time;
    }

    private void OnOver()
    {
        MustBeHome = false;
    }

    private void OnReachedPoint(int point)
    {
        if (point == doorStop)
        {
            if (MustBeHome && !hasLearned)
            {
                secondsFromWarningToCheck = Time.time - warningTime;
                hasLearned = true;
            }
            MustBeHome = false;
        }
    }
}
