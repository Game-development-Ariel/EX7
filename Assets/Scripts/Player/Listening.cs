using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The listening key of the design: while the hero stands still and holds it, he hears where the guards are,
/// and the HUD marks every guard that is close enough to hear, even through walls. He can't listen while he walks:
/// his own steps cover theirs.
/// </summary>
public class Listening : MonoBehaviour
{
    [SerializeField] private FirstPersonMovement movement;

    [Tooltip("How far he hears a guard's steps, in meters")]
    [SerializeField] private float hearingDistance = 16f;

    [Tooltip("The listening key. Left Shift by default")]
    [SerializeField] private InputAction listenAction = new InputAction(type: InputActionType.Button);

    /// <summary>True while he listens: the key is held and he stands still.</summary>
    public bool IsListening => enabled && listenAction.IsPressed() && !movement.IsWalking;

    public float HearingDistance => hearingDistance;

    private void Awake()
    {
        if (listenAction.bindings.Count == 0)
        {
            listenAction.AddBinding("<Keyboard>/leftShift");
            listenAction.AddBinding("<Gamepad>/leftShoulder");
        }
    }

    private void OnEnable()
    {
        listenAction.Enable();
    }

    private void OnDisable()
    {
        listenAction.Disable();
    }
}
