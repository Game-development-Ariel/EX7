using UnityEngine;

/// <summary>
/// The sounds of the digging, one for everything that happens: the spoon scraping the dry earth with every stroke,
/// loose earth falling a moment after, the spoon on the root, the tick of a stone, the knocks that work it loose,
/// the thud when it falls or when a meter gives way, and his breath every few strokes. Tired, he breathes more often.
/// Each kind has a few recordings (SoundSet), so the work never sounds like a loop.
/// </summary>
public class DiggingSound : MonoBehaviour
{
    [SerializeField] private DigSite digSite;
    [SerializeField] private DigStrokes strokes;
    [SerializeField] private Hope hope;

    [Header("Where the sounds play")]
    [Tooltip("Plays the hits: scrapes, knocks and thuds")]
    [SerializeField] private AudioSource hits;

    [Tooltip("Plays the earth that falls after a hit")]
    [SerializeField] private AudioSource falls;

    [Tooltip("Plays his breath")]
    [SerializeField] private AudioSource breaths;

    [Header("The sounds")]
    [SerializeField] private SoundSet scrape = new SoundSet();
    [SerializeField] private SoundSet rootScrape = new SoundSet();
    [SerializeField] private SoundSet earthFall = new SoundSet();
    [SerializeField] private SoundSet stoneTick = new SoundSet();
    [SerializeField] private SoundSet stoneKnock = new SoundSet();
    [SerializeField] private SoundSet thud = new SoundSet();
    [SerializeField] private SoundSet rootCrack = new SoundSet();
    [SerializeField] private SoundSet breath = new SoundSet();

    [Tooltip("Seconds after a hit until the loose earth is heard falling")]
    [SerializeField] private float fallDelay = 0.16f;

    [Tooltip("Seconds after a hit until he breathes out")]
    [SerializeField] private float breathDelay = 0.4f;

    [Tooltip("He breathes out once in this many strokes when his hope is good, and when it is low")]
    [SerializeField] private int strokesPerBreath = 3;
    [SerializeField] private int strokesPerBreathWhenTired = 2;

    private int strokesSinceBreath;

    private void OnEnable()
    {
        strokes.StrokeLanded += OnStroke;
        digSite.StoneFound += OnStoneFound;
        digSite.StoneKnocked += OnStoneKnocked;
        digSite.StoneCameLoose += OnStoneCameLoose;
        digSite.MeterFinished += OnMeterFinished;
    }

    private void OnDisable()
    {
        strokes.StrokeLanded -= OnStroke;
        digSite.StoneFound -= OnStoneFound;
        digSite.StoneKnocked -= OnStoneKnocked;
        digSite.StoneCameLoose -= OnStoneCameLoose;
        digSite.MeterFinished -= OnMeterFinished;
    }

    private void OnStroke()
    {
        EarthBlock block = digSite.CurrentBlock;
        bool isRoot = block != null && block.IsRoot;
        (isRoot ? rootScrape : scrape).Play(hits);
        earthFall.Play(falls, fallDelay);

        strokesSinceBreath++;
        // A work time above 1 means the hope is low and his hands are slow: he is tired.
        bool isTired = HopeStates.WorkTime(HopeStates.Of(hope.Current)) > 1f;
        if (strokesSinceBreath >= (isTired ? strokesPerBreathWhenTired : strokesPerBreath))
        {
            strokesSinceBreath = 0;
            breath.Play(breaths, breathDelay);
        }
    }

    private void OnStoneFound()
    {
        stoneTick.Play(hits);
    }

    private void OnStoneKnocked()
    {
        stoneKnock.Play(hits);
    }

    private void OnStoneCameLoose()
    {
        thud.Play(hits);
    }

    private void OnMeterFinished(bool wasRoot)
    {
        (wasRoot ? rootCrack : thud).Play(hits);
        earthFall.Play(falls, fallDelay);
    }
}
