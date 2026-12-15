using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Plays the frozen days, between the opening film and the first stage. The hero lies on the mattress and can't walk.
/// Every day something happens, and the player presses the action key to do the one thing that day allows.
/// The only thing that changes is the hope, so the player learns what lowers it and what raises it before taking a step.
/// On the last day the hero stands up, and HeroAwake is raised: from then the player walks.
/// A player who skipped the opening film skips the days too, and starts with the same hope.
/// </summary>
public class FrozenDays : MonoBehaviour
{
    // Written between the reason and its number.
    private const string GapBeforeNumber = "  ";

    [SerializeField] private FrozenDaysPlan plan;
    [SerializeField] private Hope hope;
    [SerializeField] private OpeningFilm film;

    [Header("Events")]
    [Tooltip("Raised when the eyes are open after the opening film. The days start then")]
    [SerializeField] private GameEvent eyesOpen;

    [Tooltip("Raised when the hero is on his feet. From then the player controls him")]
    [SerializeField] private GameEvent heroAwake;

    [Header("Lying down and standing up")]
    [Tooltip("The hero's head (the camera)")]
    [SerializeField] private Transform head;

    [Tooltip("The head bob moves the head too, so it is off while the hero lies")]
    [SerializeField] private HeadBob headBob;

    [Tooltip("The height of the eyes above the floor while he lies on the mattress, in meters")]
    [SerializeField] private float lyingHeight = 0.38f;

    [Tooltip("How far the head is tilted up while he lies, in degrees")]
    [SerializeField] private float lyingTilt = 12f;

    [Tooltip("Seconds he takes to stand up")]
    [SerializeField] private float secondsToStand = 2.5f;

    [Header("Timing, in seconds")]
    [Tooltip("The black screen with the day's title")]
    [SerializeField] private float titleSeconds = 3.2f;

    [Tooltip("From the start of a day until the thing that happens by itself")]
    [SerializeField] private float secondsBeforeItHappens = 2.5f;

    [Tooltip("From the start of a day until the action key works")]
    [SerializeField] private float secondsBeforeAction = 5f;

    [Tooltip("After the action, before the day ends")]
    [SerializeField] private float secondsAfterAction = 4f;

    [Tooltip("The hope never goes below this once the first stage starts")]
    [SerializeField] private int hopeFloorInTheStage = 25;

    [Header("Keys")]
    [Tooltip("The action key. E by default")]
    [SerializeField] private InputAction actionKey = new InputAction(type: InputActionType.Button);

    [Tooltip("The walking keys. They do nothing here but show the day's thought")]
    [SerializeField] private InputAction walkKeys = new InputAction(type: InputActionType.Button);

    private float standingHeight;
    private FrozenDay today;

    /// <summary>A day starts: the screen goes black and shows its title.</summary>
    public event Action<FrozenDay> DayStarted;

    /// <summary>The hero notices or thinks something.</summary>
    public event Action<string> Thought;

    /// <summary>The hope changed, with the short reason for it.</summary>
    public event Action<string> HopeChangedBecause;

    /// <summary>What the action key does now. An empty text means the key does nothing at the moment.</summary>
    public event Action<string> ActionOffered;

    private void Awake()
    {
        if (actionKey.bindings.Count == 0)
        {
            actionKey.AddBinding(DefaultKeys.Action);
            actionKey.AddBinding(DefaultKeys.PadAction);
        }
        if (walkKeys.bindings.Count == 0)
        {
            foreach (string key in DefaultKeys.Walking)
            {
                walkKeys.AddBinding(key);
            }
        }
    }

    private void OnEnable()
    {
        actionKey.Enable();
        walkKeys.Enable();
        eyesOpen.Subscribe(Begin);
    }

    private void OnDisable()
    {
        actionKey.Disable();
        walkKeys.Disable();
        eyesOpen.Unsubscribe(Begin);
    }

    private void Start()
    {
        // He lies on the mattress from the first moment, so the eyes open on the view from the floor.
        standingHeight = head.localPosition.y;
        headBob.enabled = false;
        SetHead(lyingHeight, lyingTilt);
    }

    private void Begin()
    {
        if (film.WasSkipped)
        {
            // The same hope as after playing the days, at once.
            ChangeHope(plan.TotalHopeChange());
            SetHead(standingHeight, 0f);
            FinishDays();
        }
        else
        {
            StartCoroutine(PlayDays());
        }
    }

    private void Update()
    {
        if (today != null && walkKeys.WasPressedThisFrame() && today.thoughtWhenTryingToWalk != "")
        {
            Thought?.Invoke(today.thoughtWhenTryingToWalk);
        }
    }

    private IEnumerator PlayDays()
    {
        foreach (FrozenDay day in plan.days)
        {
            DayStarted?.Invoke(day);
            yield return new WaitForSeconds(titleSeconds);
            today = day;
            Thought?.Invoke(day.whatHappens);

            if (day.hopeChangeByItself != 0)
            {
                yield return new WaitForSeconds(secondsBeforeItHappens);
                ChangeHope(day.hopeChangeByItself);
                HopeChangedBecause?.Invoke(WithNumber(day.reasonByItself, day.hopeChangeByItself));
            }

            yield return new WaitForSeconds(secondsBeforeAction - (day.hopeChangeByItself != 0 ? secondsBeforeItHappens : 0f));
            ActionOffered?.Invoke(day.action);
            // WaitUntil checks the condition every frame and goes on when it is true.
            yield return new WaitUntil(() => actionKey.WasPressedThisFrame());
            ActionOffered?.Invoke("");

            if (day.hopeChangeFromAction != 0)
            {
                ChangeHope(day.hopeChangeFromAction);
                HopeChangedBecause?.Invoke(WithNumber(day.reasonFromAction, day.hopeChangeFromAction));
            }
            Thought?.Invoke(day.thoughtAfterAction);
            yield return new WaitForSeconds(secondsAfterAction);
        }

        today = null;
        yield return StandUp();
        FinishDays();
    }

    /// <summary>"laughter behind the door" and -5 become "laughter behind the door  -5". A rise gets a plus sign.</summary>
    private static string WithNumber(string reason, int change)
    {
        return reason + GapBeforeNumber + Hope.WithSign(change);
    }

    private void ChangeHope(int change)
    {
        if (change > 0)
        {
            hope.Add(change);
        }
        else
        {
            hope.Lose(-change);
        }
    }

    private IEnumerator StandUp()
    {
        for (float passed = 0f; passed < secondsToStand; passed += Time.deltaTime)
        {
            // SmoothStep starts slowly and ends softly, like someone weak getting to his feet.
            float part = Mathf.SmoothStep(0f, 1f, passed / secondsToStand);
            SetHead(Mathf.Lerp(lyingHeight, standingHeight, part), Mathf.Lerp(lyingTilt, 0f, part));
            yield return null;
        }
        SetHead(standingHeight, 0f);
    }

    /// <summary>Puts the head at a height above the hero's feet, tilted up by an angle.</summary>
    private void SetHead(float height, float tiltUp)
    {
        Vector3 position = head.localPosition;
        position.y = height;
        head.localPosition = position;
        // Looking up is a negative angle around X.
        head.localRotation = Quaternion.Euler(-tiltUp, 0f, 0f);
    }

    private void FinishDays()
    {
        hope.RaiseFloor(hopeFloorInTheStage);
        headBob.enabled = true;
        heroAwake.Raise();
    }
}
