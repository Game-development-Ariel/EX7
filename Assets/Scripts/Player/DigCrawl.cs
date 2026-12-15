using UnityEngine;

/// <summary>
/// Keeps the hero at arm's length from the earth while he digs. Every stroke moves the face of the earth back,
/// so he shuffles forward after it, slowly, and his spoon always reaches the earth.
/// It moves him only while he digs. The walls and the earth still stop him, because it moves through the CharacterController.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class DigCrawl : MonoBehaviour
{
    [SerializeField] private DigSite digSite;

    [Tooltip("How far from the face of the earth he keeps himself while he digs, in meters")]
    [SerializeField] private float armLength = 0.65f;

    [Tooltip("How fast he shuffles forward after the earth, in meters per second")]
    [SerializeField] private float speed = 0.45f;

    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (!digSite.IsDigging)
        {
            return;
        }
        Vector3 toFace = digSite.CurrentBlock.FacePoint - transform.position;
        toFace.y = 0f;
        float tooFar = toFace.magnitude - armLength;
        if (tooFar > 0f)
        {
            controller.Move(toFace.normalized * Mathf.Min(tooFar, speed * Time.deltaTime));
        }
    }
}
