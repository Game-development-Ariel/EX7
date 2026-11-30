using UnityEngine;

/// <summary>
/// The "camera" of the opening film. The whole picture is one object, and this script moves it:
/// it shakes it, zooms in for the close look at the bracelet, and tips it over and drops it when the hero falls.
/// </summary>
public class OpeningCamera : MonoBehaviour
{
    // Two unrelated lines of noise, one for the sideways shake and one for the up and down shake.
    private const float SidewaysSeed = 0f;
    private const float UpDownSeed = 10f;

    [SerializeField] private OpeningFilm film;

    [Tooltip("The object that holds the whole picture")]
    [SerializeField] private RectTransform picture;

    [Tooltip("The farthest the picture moves at full shake, in pixels of the reference screen")]
    [SerializeField] private float shakePixels = 34f;

    [Tooltip("How fast the picture shakes, in shakes per second")]
    [SerializeField] private float shakesPerSecond = 14f;

    [Tooltip("How much bigger the picture gets for the close look at the bracelet. 0.2 is 20% bigger")]
    [SerializeField] private float braceletZoom = 0.18f;

    [Tooltip("How far the picture tips over in the fall, in degrees")]
    [SerializeField] private float fallAngle = 34f;

    [Tooltip("How far the picture rises in the fall (the hero's eyes drop to the ground), in pixels")]
    [SerializeField] private float fallDistance = 230f;

    [Tooltip("How much bigger the picture gets in the fall")]
    [SerializeField] private float fallZoom = 0.35f;

    private void Update()
    {
        OpeningLook look = film.Look;
        // SmoothStep makes the fall start slowly and end softly instead of moving at one speed.
        float fall = Mathf.SmoothStep(0f, 1f, look.fall);

        // Smooth noise on the film's own clock: the same shake at every frame rate, and it stands still when the film freezes.
        float shakeTime = film.MovementTime * shakesPerSecond;
        Vector2 shake = new Vector2(Waves.Noise(shakeTime, SidewaysSeed), Waves.Noise(shakeTime, UpDownSeed)) * (look.shake * shakePixels);
        picture.anchoredPosition = shake + Vector2.up * (fall * fallDistance);
        picture.localRotation = Quaternion.Euler(0f, 0f, fall * fallAngle);
        picture.localScale = Vector3.one * (1f + look.bracelet * braceletZoom + fall * fallZoom);
    }
}
