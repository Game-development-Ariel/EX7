using UnityEngine;

/// <summary>
/// The hero's head while he digs: with every stroke it leans into the earth a little and comes back, so the work is felt.
/// It sits on the head (the camera), next to HeadBob. HeadBob sets the head's height in Update, and this adds the lean after it.
/// </summary>
public class DigNod : MonoBehaviour
{
    [SerializeField] private DigStrokes strokes;

    [Tooltip("How far the head goes forward at the hit, in meters")]
    [SerializeField] private float lean = 0.05f;

    [Tooltip("How far the head goes down at the hit, in meters")]
    [SerializeField] private float dip = 0.025f;

    private float restForward;

    private void Awake()
    {
        restForward = transform.localPosition.z;
    }

    private void LateUpdate()
    {
        Vector3 place = transform.localPosition;
        place.z = restForward + lean * strokes.Reach;
        // The height was set by HeadBob in this frame, so the dip is not added twice.
        place.y -= dip * Mathf.Max(0f, strokes.Reach);
        transform.localPosition = place;
    }
}
