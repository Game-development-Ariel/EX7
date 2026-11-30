using UnityEngine;
using UnityEngine.UI;

/// <summary>The stage lights of the opening film: colored beams that sweep slowly across the sky and pulse with the music.</summary>
public class OpeningBeams : MonoBehaviour
{
    [SerializeField] private OpeningFilm film;

    [Tooltip("The beams. Each turns around its own top end")]
    [SerializeField] private Image[] beams;

    [Tooltip("How far a beam sweeps to each side, in degrees")]
    [SerializeField] private float sweep = 24f;

    [Tooltip("How many sweeps a beam makes every second")]
    [SerializeField] private float sweepsPerSecond = 0.22f;

    [Tooltip("The beat of the party music, in beats per minute. The beams pulse with it")]
    [SerializeField] private float beatsPerMinute = 140f;

    [Tooltip("The brightest a beam gets, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float brightest = 0.55f;

    [Tooltip("How dim a beam gets at the low point of every beat, as a part of its brightness")]
    [Range(0f, 1f)]
    [SerializeField] private float dimmestPulse = 0.6f;

    [Tooltip("How far apart the beams are in their sweeps, as a part of a sweep. Any fraction that doesn't repeat quickly works")]
    [SerializeField] private float phaseStep = 0.17f;

    private float[] restAngles;

    private void Start()
    {
        restAngles = new float[beams.Length];
        for (int i = 0; i < beams.Length; i++)
        {
            restAngles[i] = beams[i].rectTransform.localEulerAngles.z;
        }
    }

    private void Update()
    {
        float time = film.MovementTime;
        // The pulse goes between dimmestPulse and 1, once every beat.
        float pulse = Mathf.Lerp(dimmestPulse, 1f, Waves.Sine01(Waves.Beats(time, beatsPerMinute)));
        for (int i = 0; i < beams.Length; i++)
        {
            // Every beam is at another point of its sweep, and neighbors sweep in opposite directions.
            float direction = Waves.Alternate(i);
            float angle = restAngles[i] + direction * Waves.Sine(time * sweepsPerSecond + Waves.Spread(i, phaseStep)) * sweep;
            beams[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);

            Color color = beams[i].color;
            color.a = film.Look.beams * brightest * pulse;
            beams[i].color = color;
        }
    }
}
