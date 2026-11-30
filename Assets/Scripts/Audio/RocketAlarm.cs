using UnityEngine;

/// <summary>
/// An alarm of the opening film, like the siren or the "Color Red" voice. It is heard only while rockets fly,
/// as loud as there are rockets: silent without them, at its loudest in the attack, quieter as they thin out.
/// The volume set on the AudioSource is the loudest it gets, so each alarm can be louder or quieter than the others.
/// It stops for good when the film ends.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class RocketAlarm : MonoBehaviour
{
    [SerializeField] private OpeningFilm film;
    [SerializeField] private GameEvent openingFinished;

    private AudioSource source;
    private float loudestVolume;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        loudestVolume = source.volume;
        source.volume = 0f;
    }

    private void OnEnable()
    {
        openingFinished.Subscribe(StopForGood);
    }

    private void OnDisable()
    {
        openingFinished.Unsubscribe(StopForGood);
    }

    private void Update()
    {
        // The rockets already change slowly from part to part, so the alarm fades in and out with them.
        float rockets = film.Look.rockets;
        source.volume = rockets * loudestVolume;

        // The loop plays only while there is something to hear.
        if (rockets > 0f && !source.isPlaying)
        {
            source.Play();
        }
        else if (rockets <= 0f && source.isPlaying)
        {
            source.Stop();
        }
    }

    private void StopForGood()
    {
        source.Stop();
        enabled = false;
    }
}
