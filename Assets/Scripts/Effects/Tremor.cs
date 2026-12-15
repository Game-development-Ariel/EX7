using UnityEngine;

/// <summary>
/// Shakes the hero's head for a moment when an event is raised: the far explosion of a bombing.
/// The shake is a small turn of the head that gets weaker until it stops. It is added after the mouse look turned the head,
/// and taken off again in the next frame, so nothing is left over.
/// </summary>
public class Tremor : MonoBehaviour
{
    // Two unrelated lines of noise, one for looking up and down and one for tilting.
    private const float PitchSeed = 0f;
    private const float RollSeed = 1f;

    [SerializeField] private GameEvent shakeWhenRaised;

    [Tooltip("The strongest turn of the head, in degrees")]
    [SerializeField] private float strength = 1.6f;

    [Tooltip("Seconds until the shake is gone")]
    [SerializeField] private float seconds = 1.8f;

    [Tooltip("How fast the head trembles, in changes of direction per second")]
    [SerializeField] private float speed = 22f;

    private float secondsLeft;

    // The head's turn before and after the shake of the last frame, to take that shake off again.
    private bool isShaken;
    private Quaternion rotationBeforeShake;
    private Quaternion shakenRotation;

    private void OnEnable()
    {
        shakeWhenRaised.Subscribe(Shake);
    }

    private void OnDisable()
    {
        shakeWhenRaised.Unsubscribe(Shake);
    }

    private void Shake()
    {
        secondsLeft = seconds;
    }

    // LateUpdate runs after every Update, so the head was already turned by the mouse in this frame.
    private void LateUpdate()
    {
        // The shake of the frame before is taken off first. Without this it would pile up while the mouse look is off.
        if (isShaken && transform.localRotation == shakenRotation)
        {
            transform.localRotation = rotationBeforeShake;
        }
        isShaken = false;
        if (secondsLeft <= 0f || Time.deltaTime == 0f)
        {
            return;
        }
        secondsLeft -= Time.deltaTime;
        float weaker = Mathf.Clamp01(secondsLeft / seconds);
        // Two smooth noises, one for looking up and down and one for tilting, so the shake has no pattern.
        float pitch = Waves.Noise(Time.time * speed, PitchSeed) * strength * weaker;
        float roll = Waves.Noise(Time.time * speed, RollSeed) * strength * weaker;
        rotationBeforeShake = transform.localRotation;
        transform.localRotation *= Quaternion.Euler(pitch, 0f, roll);
        shakenRotation = transform.localRotation;
        isShaken = true;
    }
}
