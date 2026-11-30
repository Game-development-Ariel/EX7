using UnityEngine;

/// <summary>
/// The guard's eyes. He sees the hero when the hero is close enough, inside the cone of the flashlight,
/// and no wall is between them. The rule of the game is "light is being seen", so the cone is the same as the flashlight's light.
/// He doesn't catch at once: while he sees the hero the "exposure" fills up, faster when the hero is close,
/// and it empties when the hero gets out of the light. A full exposure catches the hero: it raises PlayerCaught.
/// </summary>
public class GuardVision : MonoBehaviour
{
    [Tooltip("The hero's head (the camera). The guard looks for it")]
    [SerializeField] private Transform target;

    [Tooltip("The flashlight. The eyes take their range and their angle from it, so what is lit is what is seen")]
    [SerializeField] private Light flashlight;

    [Tooltip("The layers that hide the hero: walls and the door")]
    [SerializeField] private LayerMask walls;

    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private GameEvent heroAwake;

    [Tooltip("Seconds in the light, at the far end of the flashlight, until the guard is sure he sees the hero")]
    [SerializeField] private float secondsToNoticeFar = 1.1f;

    [Tooltip("The same, right in front of the guard. Between the two the time changes with the distance")]
    [SerializeField] private float secondsToNoticeNear = 0.2f;

    [Tooltip("Seconds out of the light until the guard stops looking for what he thought he saw")]
    [SerializeField] private float secondsToForget = 1.5f;

    [Tooltip("Seconds after a catch in which the guard sees nothing, so the hero is taken to his cell and is not caught twice")]
    [SerializeField] private float secondsBlindAfterCatch = 3f;

    private float secondsLeftBlind;

    /// <summary>How sure the guard is that he sees the hero, from 0 (nothing) to 1 (caught).</summary>
    public float Exposure { get; private set; }

    // Until the hero wakes up the guard sees nothing: the opening film is still playing.
    private bool heroIsAwake;

    private void OnEnable()
    {
        heroAwake.Subscribe(StartLooking);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(StartLooking);
    }

    private void StartLooking()
    {
        heroIsAwake = true;
    }

    private void Update()
    {
        if (secondsLeftBlind > 0f)
        {
            secondsLeftBlind -= Time.deltaTime;
            return;
        }
        if (heroIsAwake && CanSee(target.position))
        {
            // The part of the flashlight's reach the hero is at: 0 next to the guard, 1 at the far end.
            float farPart = Vector3.Distance(flashlight.transform.position, target.position) / flashlight.range;
            float secondsToNotice = Mathf.Lerp(secondsToNoticeNear, secondsToNoticeFar, farPart);
            Exposure += Time.deltaTime / secondsToNotice;
        }
        else
        {
            Exposure -= Time.deltaTime / secondsToForget;
        }
        Exposure = Mathf.Clamp01(Exposure);

        if (Exposure >= 1f)
        {
            Exposure = 0f;
            secondsLeftBlind = secondsBlindAfterCatch;
            playerCaught.Raise();
        }
    }

    private bool CanSee(Vector3 position)
    {
        Vector3 eyes = flashlight.transform.position;
        Vector3 toTarget = position - eyes;
        if (toTarget.magnitude > flashlight.range)
        {
            return false; // Too far.
        }
        // spotAngle is the full angle of the cone, so half of it is allowed to each side.
        if (Vector3.Angle(flashlight.transform.forward, toTarget) > flashlight.spotAngle / 2f)
        {
            return false; // Outside the cone.
        }
        // Linecast is true when something on the wall layers is on the straight line between the two points.
        return !Physics.Linecast(eyes, position, walls);
    }
}
