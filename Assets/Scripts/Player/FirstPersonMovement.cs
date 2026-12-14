using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Walks the hero through the 3D tunnel, seen through his eyes.
/// W and S go where he faces and A and D go sideways. Gravity keeps him on the floor.
/// The movement goes through a CharacterController, so walls stop him and he slides along them.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FirstPersonMovement : MonoBehaviour
{
    // A small push down while standing on the floor keeps the controller touching it, so IsGrounded stays true.
    private const float StickToFloorSpeed = -1f;

    // The design's "speed floor": however many things slow him down, he keeps at least half his walking speed.
    private const float SlowestSpeedPart = 0.5f;

    // Slower than this, in meters per second, the hero counts as standing.
    private const float MinSpeedToWalk = 0.1f;

    [Tooltip("Walking speed, in meters per second. The hero is weak, so he is slow")]
    [SerializeField] private float walkSpeed = 2.6f;

    [Tooltip("How fast he reaches his walking speed and how fast he stops, in meters per second every second")]
    [SerializeField] private float acceleration = 14f;

    [Tooltip("How fast falling speeds up, in meters per second every second")]
    [SerializeField] private float gravity = 9.81f;

    [Tooltip("The movement direction. WASD, arrows and the left gamepad stick by default")]
    [SerializeField]
    private InputAction moveAction = new InputAction(type: InputActionType.Value, expectedControlType: nameof(Vector2));

    private CharacterController controller;
    private float fallSpeed;
    private Vector3 walkVelocity;

    /// <summary>How fast the hero moves across the floor right now, in meters per second. The head bob reads it.</summary>
    public float Speed => new Vector2(controller.velocity.x, controller.velocity.z).magnitude;

    // How many pieces of slow ground (SlowZone) the hero stands in right now, and the part of his speed they leave him.
    // Pieces of rubble touch each other, so he enters the next one before he leaves the last: a counter, and not a yes or no.
    private int slowGroundCount;
    private float slowGroundPart = 1f;

    // The part of his speed that his hope leaves him (see HopeSpeed). 1 until someone sets it.
    private float hopeSpeedPart = 1f;

    /// <summary>
    /// The part of the walking speed he has right now: 1 normally, less on slow ground and with little hope.
    /// The two slow him together, but never below the slowest part: he can always get away.
    /// </summary>
    public float SpeedPart => Mathf.Max(SlowestSpeedPart, (slowGroundCount > 0 ? slowGroundPart : 1f) * hopeSpeedPart);

    /// <summary>Sets the part of his speed that his hope leaves him, from 0 to 1.</summary>
    public void SetHopeSpeed(float part)
    {
        hopeSpeedPart = part;
    }

    /// <summary>The hero stepped onto a piece of slow ground that leaves him this part of his speed.</summary>
    public void EnterSlowGround(float part)
    {
        slowGroundCount++;
        slowGroundPart = part;
    }

    /// <summary>The hero stepped off a piece of slow ground.</summary>
    public void LeaveSlowGround()
    {
        slowGroundCount = Mathf.Max(0, slowGroundCount - 1);
    }

    /// <summary>Forgets all slow ground, after a jump that the slow ground doesn't hear about (being taken back to the cell).</summary>
    public void ForgetSlowGround()
    {
        slowGroundCount = 0;
    }

    /// <summary>True while the hero really moves across the floor. The step sounds read it.</summary>
    public bool IsWalking => enabled && Speed > MinSpeedToWalk;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        AddDefaultKeys();
    }

    // Unity runs this in the editor when the component is added or changed, so the keys show in the Inspector.
    private void OnValidate()
    {
        AddDefaultKeys();
    }

    private void AddDefaultKeys()
    {
        if (moveAction.bindings.Count == 0)
        {
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            moveAction.AddBinding("<Gamepad>/leftStick");
        }
    }

    // An InputAction reads nothing until it is enabled.
    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        walkVelocity = Vector3.zero;
    }

    private void Update()
    {
        Vector2 input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);

        // The input is in the hero's own directions: Y is forward and X is to his right.
        Vector3 wanted = (transform.forward * input.y + transform.right * input.x) * (walkSpeed * SpeedPart);
        // The speed changes a little every frame toward what the keys ask, so starting and stopping are soft.
        walkVelocity = Vector3.MoveTowards(walkVelocity, wanted, acceleration * Time.deltaTime);

        if (controller.isGrounded)
        {
            fallSpeed = StickToFloorSpeed;
        }
        else
        {
            fallSpeed -= gravity * Time.deltaTime;
        }

        // Move wants the distance for this frame. It stops at walls by itself.
        controller.Move((walkVelocity + Vector3.up * fallSpeed) * Time.deltaTime);
    }
}
