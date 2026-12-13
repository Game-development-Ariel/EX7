using System;
using UnityEngine;

/// <summary>
/// The tasks of a level. Every frame it asks each task if it is done. The first time a task is done it shows the hero's
/// thought, gives the hope, and tells whoever listens. The tasks can be done in any order.
/// The level is ready to end when every task that is not optional is done.
/// </summary>
public class LevelTasks : MonoBehaviour
{
    [SerializeField] private LevelTask[] tasks;
    [SerializeField] private Hope hope;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("Raised every time a task is done. The sound listens to it")]
    [SerializeField] private GameEvent taskDone;

    [Tooltip("Seconds the thought of a finished task stays on the screen")]
    [SerializeField] private float thoughtSeconds = 7f;

    // For every task, true after its thought and hope were given. A task is rewarded once.
    private bool[] rewarded;

    public LevelTask[] Tasks => tasks;

    /// <summary>Raised when a task is done, so the list on the HUD and the marker can follow.</summary>
    public event Action Changed;

    /// <summary>True when every task that the level needs is done. The optional ones don't count.</summary>
    public bool AllDone
    {
        get
        {
            foreach (LevelTask task in tasks)
            {
                if (!task.IsDone && !task.IsOptional)
                {
                    return false;
                }
            }
            return true;
        }
    }

    /// <summary>The first task that the level needs and is not done yet, or null when all are done.</summary>
    public LevelTask NextTask
    {
        get
        {
            foreach (LevelTask task in tasks)
            {
                if (!task.IsDone && !task.IsOptional)
                {
                    return task;
                }
            }
            return null;
        }
    }

    private void Awake()
    {
        rewarded = new bool[tasks.Length];
    }

    private void Update()
    {
        for (int i = 0; i < tasks.Length; i++)
        {
            if (!rewarded[i] && tasks[i].IsDone)
            {
                rewarded[i] = true;
                Reward(tasks[i]);
            }
        }
    }

    private void Reward(LevelTask task)
    {
        if (task.ThoughtWhenDone != "")
        {
            thoughts.Show(task.ThoughtWhenDone, thoughtSeconds);
        }
        if (task.HopeWhenDone > 0)
        {
            hope.Add(task.HopeWhenDone, task.HopeReason);
        }
        if (task.RaisedWhenDone != null)
        {
            task.RaisedWhenDone.Raise();
        }
        taskDone.Raise();
        Changed?.Invoke();
    }
}
