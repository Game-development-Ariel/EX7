using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// After the stage is won, a key starts it again from the beginning (Enter by default).
/// The hint for the key appears only when the key starts to work, a few seconds after the end.
/// </summary>
public class RestartKey : MonoBehaviour
{
    [SerializeField] private GameEvent levelWon;

    [Tooltip("The hint on the HUD. It is shown when the key starts to work")]
    [SerializeField] private GameObject hint;

    [Tooltip("Seconds after the end before the key works, so the last lines are read")]
    [SerializeField] private float secondsBeforeKeyWorks = 7f;

    [SerializeField] private InputAction restartAction = new InputAction(type: InputActionType.Button);

    private bool keyWorks;

    private void Awake()
    {
        if (restartAction.bindings.Count == 0)
        {
            restartAction.AddBinding("<Keyboard>/enter");
            restartAction.AddBinding("<Gamepad>/start");
        }
        hint.SetActive(false);
    }

    private void OnEnable()
    {
        restartAction.Enable();
        levelWon.Subscribe(WaitThenAllow);
    }

    private void OnDisable()
    {
        restartAction.Disable();
        levelWon.Unsubscribe(WaitThenAllow);
    }

    private void WaitThenAllow()
    {
        StartCoroutine(AllowAfterWait());
    }

    private IEnumerator AllowAfterWait()
    {
        yield return new WaitForSeconds(secondsBeforeKeyWorks);
        keyWorks = true;
        hint.SetActive(true);
    }

    private void Update()
    {
        if (keyWorks && restartAction.WasPressedThisFrame())
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
