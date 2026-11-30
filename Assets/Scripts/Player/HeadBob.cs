using System;
using UnityEngine;

/// <summary>
/// Moves the hero's head up and down a little while he walks, like a real walk, and says when a foot lands.
/// It sits on the head (the camera). The step sounds listen to StepLanded, so sound and picture stay together.
/// </summary>
public class HeadBob : MonoBehaviour
{
    [SerializeField] private FirstPersonMovement movement;

    [Tooltip("How far the head moves up and down, in meters")]
    [SerializeField] private float height = 0.045f;

    [Tooltip("How many meters of walking one step is")]
    [SerializeField] private float stepLength = 0.85f;

    [Tooltip("How fast the head returns to rest when the hero stops, in meters per second")]
    [SerializeField] private float returnSpeed = 0.3f;

    private float restHeight;
    private float stepPart; // How far into the current step the hero is, from 0 to 1.
    private float bob;

    /// <summary>Raised every time a foot lands.</summary>
    public event Action StepLanded;

    private void Awake()
    {
        restHeight = transform.localPosition.y;
    }

    private void Update()
    {
        if (movement.IsWalking)
        {
            stepPart += movement.Speed * Time.deltaTime / stepLength;
            if (stepPart >= 1f)
            {
                stepPart -= 1f;
                StepLanded?.Invoke();
            }
            // One full sine wave for every step: the head is lowest when the foot lands.
            bob = -Mathf.Cos(stepPart * Waves.FullTurn) * height;
        }
        else
        {
            bob = Mathf.MoveTowards(bob, 0f, returnSpeed * Time.deltaTime);
        }

        Vector3 position = transform.localPosition;
        position.y = restHeight + bob;
        transform.localPosition = position;
    }
}
