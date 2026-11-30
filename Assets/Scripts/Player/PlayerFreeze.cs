using UnityEngine;

/// <summary>
/// The hero can't walk or look around during the opening film, while his eyes are shut after being caught, and after the stage ends.
/// It turns his movement scripts on when he wakes up or recovers, and off when he is caught or the stage is won.
/// </summary>
public class PlayerFreeze : MonoBehaviour
{
    [SerializeField] private FirstPersonMovement movement;
    [SerializeField] private MouseLook look;

    [Tooltip("Raised when the eyes are open after the opening. From then the player controls the hero")]
    [SerializeField] private GameEvent heroAwake;

    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Raised when the eyes are open again after being caught")]
    [SerializeField] private GameEvent heroRecovered;

    [SerializeField] private GameEvent levelWon;

    // After the stage is won the hero stays frozen, even if a catch and a recovery come later.
    private bool isWon;

    private void Awake()
    {
        SetFrozen(true);
    }

    private void OnEnable()
    {
        heroAwake.Subscribe(Release);
        playerCaught.Subscribe(Freeze);
        heroRecovered.Subscribe(Release);
        levelWon.Subscribe(FreezeForGood);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(Release);
        playerCaught.Unsubscribe(Freeze);
        heroRecovered.Unsubscribe(Release);
        levelWon.Unsubscribe(FreezeForGood);
    }

    private void Release()
    {
        if (!isWon)
        {
            SetFrozen(false);
        }
    }

    private void Freeze()
    {
        SetFrozen(true);
    }

    private void FreezeForGood()
    {
        isWon = true;
        SetFrozen(true);
    }

    private void SetFrozen(bool frozen)
    {
        movement.enabled = !frozen;
        look.enabled = !frozen;
    }
}
