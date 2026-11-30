using System.Collections;
using UnityEngine;

/// <summary>
/// Brings the hero back to where he woke up every time he is caught. The screen fade hides the jump.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Seconds from being caught until the hero is back in the cell. The screen is black by then")]
    [SerializeField] private float secondsUntilMoved = 0.7f;

    private CharacterController controller;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void OnEnable()
    {
        playerCaught.Subscribe(BringBack);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(BringBack);
    }

    private void BringBack()
    {
        StopAllCoroutines();
        StartCoroutine(BringBackSlowly());
    }

    private IEnumerator BringBackSlowly()
    {
        yield return new WaitForSeconds(secondsUntilMoved);
        // A CharacterController ignores a change of position while it is on, so it is turned off for the jump.
        controller.enabled = false;
        transform.SetPositionAndRotation(startPosition, startRotation);
        controller.enabled = true;
        // A jump out of slow ground (the rubble) doesn't tell the slow ground that he left, so his speed is made whole here.
        if (TryGetComponent(out FirstPersonMovement movement))
        {
            movement.ForgetSlowGround();
        }
    }
}
