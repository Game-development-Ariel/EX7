using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The list of the level's tasks on the screen, like the headings of the hero's journal: an empty mark before a task
/// that is still open and a full one before a task that is done. Under the next task it says how to do it. When all are done it says to go back to the mattress.
/// </summary>
public class TaskList : MonoBehaviour
{
    [SerializeField] private LevelTasks tasks;
    [SerializeField] private LevelRound round;
    [SerializeField] private Text text;

    [SerializeField] private string openMark = "-  ";
    [SerializeField] private string doneMark = "+  ";
    [Tooltip("Written between a task's title and its progress")]
    [SerializeField] private string gapBeforeProgress = "  ";
    [SerializeField] private string optionalNote = "  (if I can)";
    [Tooltip("Written before the line that says how to do the next task")]
    [SerializeField] private string beforeHint = "       ";
    [SerializeField] private string wayBack = ">  back to the mattress";

    private void Update()
    {
        var lines = new StringBuilder();
        LevelTask next = tasks.NextTask;
        foreach (LevelTask task in tasks.Tasks)
        {
            lines.Append(task.IsDone ? doneMark : openMark).Append(task.Title);
            if (!task.IsDone && task.Progress != "")
            {
                lines.Append(gapBeforeProgress).Append(task.Progress);
            }
            if (!task.IsDone && task.IsOptional)
            {
                lines.Append(optionalNote);
            }
            lines.Append('\n');
            if (task == next && task.Hint != "")
            {
                lines.Append(beforeHint).Append(task.Hint).Append('\n');
            }
        }
        if (round.OnlyTheWayBackIsLeft)
        {
            lines.Append(wayBack);
        }
        // The text is set only when it changed, so the list is not drawn again every frame.
        string list = lines.ToString();
        if (text.text != list)
        {
            text.text = list;
        }
    }
}
