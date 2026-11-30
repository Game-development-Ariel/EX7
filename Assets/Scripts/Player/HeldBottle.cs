using UnityEngine;

/// <summary>Shows the bottle in the hero's hand, at the edge of the view, while he carries it.</summary>
public class HeldBottle : MonoBehaviour
{
    [SerializeField] private BottleCarrier carrier;

    [Tooltip("The bottle in the hand: a child of the head, so it moves with the view")]
    [SerializeField] private GameObject bottleInHand;

    private void Update()
    {
        bottleInHand.SetActive(carrier.HasBottle);
    }
}
