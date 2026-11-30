using UnityEngine;

/// <summary>
/// Makes a bulb's light tremble like a weak bulb on a bad wire: it drifts a little all the time,
/// and once in a while it dips for a moment.
/// </summary>
[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    // Bulbs start somewhere in the first this-many units of the noise. Far enough apart that no two tremble alike.
    private const float NoiseStartsSpread = 100f;

    [Tooltip("How far the light drifts below its full strength, as a part of it. 0.15 means down to 85%")]
    [Range(0f, 1f)]
    [SerializeField] private float drift = 0.15f;

    [Tooltip("How fast the drift changes. Higher is more nervous")]
    [SerializeField] private float driftSpeed = 3f;

    [Tooltip("How many times a minute the light dips for a moment. 0 for a steady bulb")]
    [SerializeField] private float dipsPerMinute = 4f;

    [Tooltip("How long a dip lasts, in seconds")]
    [SerializeField] private float dipSeconds = 0.12f;

    [Tooltip("The part of the light that is left during a dip")]
    [Range(0f, 1f)]
    [SerializeField] private float lightLeftInDip = 0.35f;

    private Light bulb;
    private float fullIntensity;
    private float noiseStart;
    private float dipSecondsLeft;

    private void Awake()
    {
        bulb = GetComponent<Light>();
        fullIntensity = bulb.intensity;
        // Every bulb starts at another place of the noise, so they don't tremble together.
        noiseStart = Random.value * NoiseStartsSpread;
    }

    private void Update()
    {
        // Perlin noise changes smoothly between 0 and 1, so the drift has no jumps.
        float noise = Mathf.PerlinNoise(noiseStart + Time.time * driftSpeed, 0f);
        float intensity = fullIntensity * (1f - drift * noise);

        // The chance of a dip starting in this frame: dips per second times the length of the frame.
        if (dipSecondsLeft <= 0f && Random.value < dipsPerMinute / Waves.SecondsPerMinute * Time.deltaTime)
        {
            dipSecondsLeft = dipSeconds;
        }
        if (dipSecondsLeft > 0f)
        {
            dipSecondsLeft -= Time.deltaTime;
            intensity *= lightLeftInDip;
        }
        bulb.intensity = intensity;
    }
}
