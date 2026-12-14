using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>The four parts of the ending film, in the order they play.</summary>
public enum EndingPart
{
    Stars,
    Catch,
    Count,
    Release,
}

/// <summary>
/// Plays the ending film: the stars, the catch, the count of the days, and the release.
/// It only keeps the time. Every part has its own clock, and the layers of the screen read the clocks and draw themselves.
/// The player only watches. After the film was watched once on this computer, a key jumps to the release.
/// In the release, the same key goes back to the main menu.
/// </summary>
public class EndingFilm : MonoBehaviour
{
    // The key in PlayerPrefs that remembers the ending was already watched on this computer.
    private const string WatchedKey = "EndingWatched";

    // The main menu is in the first scene of the build's list.
    private const int MainMenuScene = 0;

    // How many parts the film has: one clock for each value of EndingPart.
    private const int PartCount = 4;

    [Header("The parts")]
    [Tooltip("Seconds of the first part: the night sky and the verse")]
    [SerializeField] private float starsSeconds = 12f;

    [Tooltip("Seconds of the second part: the hands, the sky that slides away, and the black")]
    [SerializeField] private float catchSeconds = 7f;

    [Header("The count")]
    [Tooltip("The day the counter starts on")]
    [SerializeField] private int firstDay = 141;

    [Tooltip("The day the counter ends on")]
    [SerializeField] private int lastDay = 738;

    [Tooltip("Seconds the wall is shown before the counter starts to move")]
    [SerializeField] private float secondsBeforeCount = 2f;

    [Tooltip("Seconds the counter takes from the first day to the last")]
    [SerializeField] private float countSeconds = 30f;

    [Tooltip("How many of the last days tick one by one")]
    [SerializeField] private int tickingDays = 10;

    [Tooltip("Seconds each of the ticking days stays")]
    [SerializeField] private float secondsPerTick = 0.6f;

    [Tooltip("Seconds the last day stays on the wall before the release starts")]
    [SerializeField] private float secondsAfterCount = 2.5f;

    [Header("The key")]
    [Tooltip("Seconds into the release before the key goes to the main menu, so the message is read. The hint appears at the same second")]
    [SerializeField] private float secondsBeforeKeyWorks = 8f;

    [Tooltip("Seconds from the start of the film before the key can jump to the release. A key that was still held from the level must not skip the film")]
    [SerializeField] private float secondsBeforeSkipWorks = 1f;

    [Tooltip("Jumps to the release (after the film was watched once), and in the release goes to the main menu. Enter or Space by default")]
    [SerializeField] private InputAction continueAction = new InputAction(type: InputActionType.Button);

    // One clock for every part, in seconds. Only the clock of the part that plays now moves.
    private readonly float[] clocks = new float[PartCount];

    /// <summary>The part that plays now.</summary>
    public EndingPart Part { get; private set; }

    /// <summary>Seconds since the film started.</summary>
    public float Second { get; private set; }

    /// <summary>The day on the counter. It is the first day until the count starts, and the last day after it ended.</summary>
    public int Day => DayCounter.DayAt(SecondsIn(EndingPart.Count) - secondsBeforeCount, firstDay, lastDay, countSeconds, tickingDays, secondsPerTick);

    /// <summary>True after the ending was watched once on this computer. Only then the key can jump to the release.</summary>
    public bool CanSkip => PlayerPrefs.GetInt(WatchedKey, 0) == 1;

    /// <summary>
    /// Seconds the given part has played. It is 0 before the part starts, and it stops when the part ends.
    /// So a layer that reads it stays the way the part left it.
    /// </summary>
    public float SecondsIn(EndingPart part)
    {
        return clocks[(int)part];
    }

    private void Awake()
    {
        if (continueAction.bindings.Count == 0)
        {
            continueAction.AddBinding("<Keyboard>/enter");
            continueAction.AddBinding("<Keyboard>/space");
            continueAction.AddBinding("<Gamepad>/start");
        }
    }

    private void OnEnable()
    {
        continueAction.Enable();
    }

    private void OnDisable()
    {
        continueAction.Disable();
    }

    private void Start()
    {
        StartCoroutine(PlayFromTheStart());
    }

    private void Update()
    {
        Second += Time.deltaTime;
        if (!continueAction.WasPressedThisFrame())
        {
            return;
        }

        if (Part == EndingPart.Release)
        {
            if (SecondsIn(EndingPart.Release) >= secondsBeforeKeyWorks)
            {
                SceneManager.LoadScene(MainMenuScene);
            }
        }
        else if (CanSkip && Second >= secondsBeforeSkipWorks)
        {
            // The parts that did not play keep their clocks where they are, and the release covers them.
            StopAllCoroutines();
            StartCoroutine(PlayRelease());
        }
    }

    private IEnumerator PlayFromTheStart()
    {
        yield return PlayPart(EndingPart.Stars, starsSeconds);
        yield return PlayPart(EndingPart.Catch, catchSeconds);
        yield return PlayPart(EndingPart.Count, secondsBeforeCount + countSeconds + secondsAfterCount);
        yield return PlayRelease();
    }

    private IEnumerator PlayRelease()
    {
        PlayerPrefs.SetInt(WatchedKey, 1);
        // In the browser PlayerPrefs reach the disk only on Save, and closing the tab is not a clean quit.
        PlayerPrefs.Save();
        // The release has no end: its message stays until the key is pressed.
        yield return PlayPart(EndingPart.Release, float.PositiveInfinity);
    }

    /// <summary>Makes the part the current one, and moves its clock every frame until the part's seconds have passed.</summary>
    private IEnumerator PlayPart(EndingPart part, float seconds)
    {
        Part = part;
        int clock = (int)part;
        while (clocks[clock] < seconds)
        {
            yield return null;
            // The clock stops exactly at the part's length, so the count ends exactly on the last day.
            clocks[clock] = Mathf.Min(clocks[clock] + Time.deltaTime, seconds);
        }
    }
}
