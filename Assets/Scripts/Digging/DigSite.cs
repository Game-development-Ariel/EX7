using System;
using UnityEngine;

/// <summary>
/// The tunnel the hero digs, meter by meter. Every meter is a block of earth (EarthBlock), in order from the sandbags
/// to the way out. Only the next block can be dug, by holding the action key, and only with the spoon in his hand.
/// When a block is done it is removed, and the hope goes up (three points a meter in the design).
/// How long a meter takes depends on the hero: his hands are slower when his hope is low, and much slower without light.
/// A stone inside a meter stops the digging until he works it loose.
/// The site is closed until the sandbags in front of it are moved.
/// </summary>
public class DigSite : MonoBehaviour
{
    [Tooltip("The blocks of earth, in the order they are dug")]
    [SerializeField] private EarthBlock[] blocks;

    [SerializeField] private Hope hope;
    [SerializeField] private Lamp lamp;

    [Tooltip("The spoon. Without it the earth can't be dug")]
    [SerializeField] private DigTool tool;

    [Tooltip("The hero's hands. They say whether he stands at the earth right now")]
    [SerializeField] private Interactor hands;

    [Tooltip("Seconds to dig one meter with light and with good hope. 6 in the design")]
    [SerializeField] private float secondsPerMeter = 6f;

    [Tooltip("How many times longer a meter takes without light: he digs blind")]
    [SerializeField] private float timesLongerInTheDark = 3f;

    [Tooltip("The words of the action key at the earth while there is no light")]
    [SerializeField] private string promptInTheDark = "dig blind, slowly   ( F  lamp )";

    [Tooltip("The hope every dug meter gives. 3 in the design")]
    [SerializeField] private int hopePerMeter = 3;

    [Tooltip("The short reason shown next to the hope bar when the hope changes")]
    [SerializeField] private string hopeReason = "one more meter";

    [Tooltip("True when the way to the earth is already open (the sandbags were moved before this level)")]
    [SerializeField] private bool isOpen;

    [Tooltip("Seconds after a knock on a stone in which the sound still hangs in the air")]
    [SerializeField] private float noiseSeconds = 0.8f;

    [Tooltip("Raised after every meter. The thoughts and the tasks listen to it")]
    [SerializeField] private GameEvent meterDug;

    private string[] promptsWithLight;
    private float noisyUntil;

    /// <summary>How many meters were dug in this level.</summary>
    public int MetersDug { get; private set; }

    /// <summary>The block that is dug now. Null when the site is closed or all the blocks are done.</summary>
    public EarthBlock CurrentBlock => isOpen && MetersDug < blocks.Length ? blocks[MetersDug] : null;

    /// <summary>True while the hero is digging right now.</summary>
    public bool IsDigging => CurrentBlock != null && CurrentBlock.Dig.IsBeingHeld;

    /// <summary>True while the work can be heard: he digs, or he just knocked on a stone.</summary>
    public bool IsNoisy => IsDigging || Time.time < noisyUntil;

    /// <summary>True while he stands at the earth with the spoon: the earth or its stone is what his hands would use.</summary>
    public bool HeroIsAtTheFace
    {
        get
        {
            EarthBlock block = CurrentBlock;
            if (block == null || !tool.IsFound || hands.Current == null)
            {
                return false;
            }
            return hands.Current == block.Dig || (block.Stone != null && hands.Current == block.Stone.Interactable);
        }
    }

    /// <summary>Seconds a meter takes with light and good hope. The strokes are counted from it.</summary>
    public float SecondsPerMeter => secondsPerMeter;

    /// <summary>Raised when the spoon meets a stone.</summary>
    public event Action StoneFound;

    /// <summary>Raised with every knock on a stone that is still stuck.</summary>
    public event Action StoneKnocked;

    /// <summary>Raised when a stone falls out of the earth.</summary>
    public event Action StoneCameLoose;

    /// <summary>Raised when a meter is done and its earth is gone. The flag is true for the root.</summary>
    public event Action<bool> MeterFinished;

    private void Start()
    {
        promptsWithLight = new string[blocks.Length];
        for (int i = 0; i < blocks.Length; i++)
        {
            promptsWithLight[i] = blocks[i].Dig.Prompt;
            blocks[i].Dig.Used += RemoveNextBlock;
            // Only the block that is dug now can be used. Update turns it on.
            blocks[i].Dig.enabled = false;
            if (blocks[i].Stone != null)
            {
                blocks[i].Stone.Knocked += OnStoneKnocked;
                blocks[i].Stone.CameLoose += OnStoneCameLoose;
            }
        }
    }

    private void OnDestroy()
    {
        foreach (EarthBlock block in blocks)
        {
            block.Dig.Used -= RemoveNextBlock;
            if (block.Stone != null)
            {
                block.Stone.Knocked -= OnStoneKnocked;
                block.Stone.CameLoose -= OnStoneCameLoose;
            }
        }
    }

    /// <summary>The sandbags were moved: the earth behind them can be dug.</summary>
    public void Open()
    {
        isOpen = true;
    }

    private void Update()
    {
        tool.SetReachable(isOpen);
        EarthBlock block = CurrentBlock;
        if (block == null)
        {
            return;
        }
        float seconds = secondsPerMeter * HopeStates.WorkTime(HopeStates.Of(hope.Current));
        block.Dig.HoldSeconds = lamp.IsLit ? seconds : seconds * timesLongerInTheDark;
        block.Dig.Prompt = lamp.IsLit ? promptsWithLight[MetersDug] : promptInTheDark;

        bool stoneInTheWay = block.StoneIsInTheWay;
        if (stoneInTheWay && !block.Stone.gameObject.activeSelf)
        {
            block.Stone.gameObject.SetActive(true);
            MakeNoise();
            StoneFound?.Invoke();
        }
        block.Dig.enabled = tool.IsFound && !stoneInTheWay;
    }

    private void OnStoneKnocked()
    {
        MakeNoise();
        StoneKnocked?.Invoke();
    }

    private void OnStoneCameLoose()
    {
        MakeNoise();
        StoneCameLoose?.Invoke();
    }

    private void MakeNoise()
    {
        noisyUntil = Time.time + noiseSeconds;
    }

    private void RemoveNextBlock()
    {
        EarthBlock done = blocks[MetersDug];
        done.gameObject.SetActive(false);
        MetersDug++;
        hope.Add(hopePerMeter, hopeReason);
        MakeNoise();
        MeterFinished?.Invoke(done.IsRoot);
        meterDug.Raise();
    }
}
