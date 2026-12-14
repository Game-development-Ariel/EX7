using UnityEngine;

/// <summary>
/// The tunnel the hero digs, meter by meter. Every meter is a block of earth with an Interactable on it, in order from the
/// sandbags to the way out. Only the next block can be dug, by holding the action key. When a block is done it is removed,
/// and the hope goes up (three points a meter in the design).
/// How long a meter takes depends on the hero: his hands are slower when his hope is low, and twice as slow without light.
/// The site is closed until the sandbags in front of it are moved.
/// </summary>
public class DigSite : MonoBehaviour
{
    [Tooltip("The blocks of earth, in the order they are dug")]
    [SerializeField] private Interactable[] blocks;

    [SerializeField] private Hope hope;
    [SerializeField] private Lamp lamp;

    [Tooltip("Seconds to dig one meter with light and with good hope. 6 in the design")]
    [SerializeField] private float secondsPerMeter = 6f;

    [Tooltip("How many times longer a meter takes without light. The design: twice")]
    [SerializeField] private float timesLongerInTheDark = 2f;

    [Tooltip("The hope every dug meter gives. 3 in the design")]
    [SerializeField] private int hopePerMeter = 3;

    [Tooltip("The short reason shown next to the hope bar when the hope changes")]
    [SerializeField] private string hopeReason = "one more meter";

    [Tooltip("True when the way to the earth is already open (the sandbags were moved before this level)")]
    [SerializeField] private bool isOpen;

    [Tooltip("Raised after every meter. The sound and the thoughts listen to it")]
    [SerializeField] private GameEvent meterDug;

    /// <summary>How many meters were dug in this level.</summary>
    public int MetersDug { get; private set; }

    /// <summary>True while the hero is digging right now. The digging sound reads it.</summary>
    public bool IsDigging => isOpen && MetersDug < blocks.Length && blocks[MetersDug].IsBeingHeld;

    private void Start()
    {
        foreach (Interactable block in blocks)
        {
            block.Used += RemoveNextBlock;
        }
        AllowOnlyTheNextBlock();
    }

    private void OnDestroy()
    {
        foreach (Interactable block in blocks)
        {
            block.Used -= RemoveNextBlock;
        }
    }

    /// <summary>The sandbags were moved: the earth behind them can be dug.</summary>
    public void Open()
    {
        isOpen = true;
        AllowOnlyTheNextBlock();
    }

    private void Update()
    {
        lamp.SetWanted(IsDigging);
        if (isOpen && MetersDug < blocks.Length)
        {
            float seconds = secondsPerMeter * HopeStates.WorkTime(HopeStates.Of(hope.Current));
            blocks[MetersDug].HoldSeconds = lamp.IsLit ? seconds : seconds * timesLongerInTheDark;
        }
    }

    private void RemoveNextBlock()
    {
        blocks[MetersDug].gameObject.SetActive(false);
        MetersDug++;
        hope.Add(hopePerMeter, hopeReason);
        AllowOnlyTheNextBlock();
        meterDug.Raise();
    }

    private void AllowOnlyTheNextBlock()
    {
        for (int i = MetersDug; i < blocks.Length; i++)
        {
            blocks[i].enabled = isOpen && i == MetersDug;
        }
    }
}
