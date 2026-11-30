using UnityEngine;

/// <summary>
/// The "camera" of the opening film. The whole picture is one object, and this script moves it:
/// it shakes it, zooms in for the close look at the bracelet, and tips it over and drops it when the hero falls.
/// </summary>
public class OpeningCamera : MonoBehaviour
{
    [SerializeField] private OpeningFilm film;

    [Tooltip("The object that holds the whole picture")]
    [SerializeField] private RectTransform picture;

    [Tooltip("The farthest the picture moves at full shake, in pixels of the reference screen")]
    [SerializeField] private float shakePixels = 34f;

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

        Vector2 shake = Random.insideUnitCircle * (look.shake * shakePixels);
        picture.anchoredPosition = shake + Vector2.up * (fall * fallDistance);
        picture.localRotation = Quaternion.Euler(0f, 0f, fall * fallAngle);
        picture.localScale = Vector3.one * (1f + look.bracelet * braceletZoom + fall * fallZoom);
    }
}
