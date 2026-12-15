using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Gives the mouse to the game and frees it again. A browser gives the mouse to a game only after a click,
/// so the first click catches it, and Escape frees it.
/// It works only while the hero can look around: PlayerFreeze turns it on and off together with the mouse look.
/// </summary>
public class MouseCatcher : MonoBehaviour
{
    [Tooltip("Catches the mouse for the game. The left mouse button by default")]
    [SerializeField] private InputAction catchAction = new InputAction(type: InputActionType.Button);

    [Tooltip("Frees the mouse. Escape by default")]
    [SerializeField] private InputAction freeAction = new InputAction(type: InputActionType.Button);

    private void Awake()
    {
        if (catchAction.bindings.Count == 0)
        {
            catchAction.AddBinding(DefaultKeys.MouseClick);
        }
        if (freeAction.bindings.Count == 0)
        {
            freeAction.AddBinding(DefaultKeys.Escape);
        }
    }

    private void OnEnable()
    {
        catchAction.Enable();
        freeAction.Enable();
    }

    private void OnDisable()
    {
        catchAction.Disable();
        freeAction.Disable();
    }

    private void Update()
    {
        // While the game is paused the mouse belongs to the pause window.
        if (Time.timeScale == 0f)
        {
            return;
        }

        if (catchAction.WasPressedThisFrame())
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        if (freeAction.WasPressedThisFrame())
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
