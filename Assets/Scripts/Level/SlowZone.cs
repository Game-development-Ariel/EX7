using UnityEngine;

/// <summary>
/// Ground that is slow to cross, like the rubble of the corridor that fell in. While the hero is inside the trigger
/// he walks at a part of his speed, and when he leaves he walks normally again. Every rubble tile has its own trigger,
/// and the hero counts how many he stands in, so crossing from one tile to the next stays slow.
/// </summary>
[RequireComponent(typeof(Collider))]
public class SlowZone : MonoBehaviour
{
    [Tooltip("The part of his speed the hero keeps here. The design: half")]
    [Range(0f, 1f)]
    [SerializeField] private float speedPart = 0.5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out FirstPersonMovement movement))
        {
            movement.EnterSlowGround(speedPart);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out FirstPersonMovement movement))
        {
            movement.LeaveSlowGround();
        }
    }
}
