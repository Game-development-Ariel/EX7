using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Plays the opening film, once the main menu says the game has started: it walks along the timeline and tells the screen and the sound when a new part starts.
/// The player only watches. The first time the film can't be skipped, and from the second time a key skips it.
/// When it ends it raises OpeningFinished, and the hero opens his eyes.
/// </summary>
public class OpeningFilm : MonoBehaviour
{
    // The key in PlayerPrefs that remembers the film was already watched to its end on this computer.
    private const string WatchedKey = "OpeningWatched";

    [SerializeField] private OpeningTimeline timeline;
    [SerializeField] private GameEvent openingFinished;

    [Tooltip("Raised by the main menu when the player chose to begin. The film waits for it")]
    [SerializeField] private GameEvent gameStarted;

    [Tooltip("Seconds from the start of the film before the skip key works. The same Enter that pressed Begin must not skip the film")]
    [SerializeField] private float secondsBeforeSkipWorks = 1f;

    [Tooltip("Skips the film, from the second viewing. Enter or Space by default")]
    [SerializeField] private InputAction skipAction = new InputAction(type: InputActionType.Button);

    private int beatIndex = -1;
    private bool isOver;
    private bool hasStarted;
    private OpeningBeat beat;

    /// <summary>How the picture looks right now. The parts of the screen (sky, crowd, beams...) read it every frame.</summary>
    public OpeningLook Look { get; } = new OpeningLook();

    /// <summary>A clock for the picture's movement. It stops while a part of the film says "freeze", so everything stands still.</summary>
    public float MovementTime { get; private set; }

    /// <summary>Seconds since the film started.</summary>
    public float Second { get; private set; }

    /// <summary>True when the player already watched the film once, so the skip key works and the hint for it is shown.</summary>
    public bool CanSkip => PlayerPrefs.GetInt(WatchedKey, 0) == 1;

    /// <summary>True when the film ended because it was skipped (or the stage was restarted). The frozen days are skipped with it.</summary>
    public bool WasSkipped { get; private set; }

    /// <summary>Raised when a new part of the film starts.</summary>
    public event Action<OpeningBeat> BeatStarted;

    private void Awake()
    {
        if (skipAction.bindings.Count == 0)
        {
            skipAction.AddBinding("<Keyboard>/enter");
            skipAction.AddBinding("<Keyboard>/space");
            skipAction.AddBinding("<Gamepad>/start");
        }
    }

    private void OnEnable()
    {
        skipAction.Enable();
        gameStarted.Subscribe(StartFilm);
    }

    private void OnDisable()
    {
        skipAction.Disable();
        gameStarted.Unsubscribe(StartFilm);
    }

    private void StartFilm()
    {
        hasStarted = true;
        // "Restart" in the pause window asked to start right in the stage: the film ends before it begins.
        if (SessionStart.GoStraightToStage)
        {
            SessionStart.GoStraightToStage = false;
            WasSkipped = true;
            Finish();
        }
    }

    private void Update()
    {
        if (isOver || !hasStarted)
        {
            return;
        }

        Second += Time.deltaTime;
        bool skipped = CanSkip && Second >= secondsBeforeSkipWorks && skipAction.WasPressedThisFrame();
        if (Second >= timeline.totalSeconds || skipped)
        {
            WasSkipped = skipped;
            Finish();
            return;
        }

        int index = timeline.BeatIndexAt(Second);
        if (index != beatIndex)
        {
            beatIndex = index;
            beat = timeline.beats[index];
            BeatStarted?.Invoke(beat);
        }

        if (beat != null)
        {
            Look.MoveTowards(beat.look, beat.changeSpeed * Time.deltaTime);
            if (!beat.freeze)
            {
                MovementTime += Time.deltaTime;
            }
        }
    }

    private void Finish()
    {
        isOver = true;
        PlayerPrefs.SetInt(WatchedKey, 1);
        openingFinished.Raise();
    }
}
