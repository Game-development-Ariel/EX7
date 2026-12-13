using UnityEngine;

/// <summary>
/// The rule of the game "hope is power", for the legs: the less hope the hero has, the slower he walks.
/// It tells his movement which part of the speed the hope leaves him. The movement keeps its own floor,
/// so hope and rubble together never slow him below half his speed (the "speed floor" safety rule of the design).
/// </summary>
public class HopeSpeed : MonoBehaviour
{
    [SerializeField] private Hope hope;
    [SerializeField] private FirstPersonMovement movement;

    private void OnEnable()
    {
        hope.Changed += Apply;
    }

    private void OnDisable()
    {
        hope.Changed -= Apply;
    }

    private void Start()
    {
        Apply();
    }

    private void Apply()
    {
        movement.SetHopeSpeed(HopeStates.SpeedPart(HopeStates.Of(hope.Current)));
    }
}
