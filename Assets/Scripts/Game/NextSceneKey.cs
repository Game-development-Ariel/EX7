using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// After a stage is won, a key goes on to the next scene (Enter by default): from the tutorial to day 23, and so on.
/// The hint for the key appears only when the key starts to work, a few seconds after the end.
/// The last level doesn't wait for a key: its ending starts by itself.
/// </summary>
public class NextSceneKey : MonoBehaviour
{
    [SerializeField] private GameEvent levelWon;

    [Tooltip("The scene that comes after this one. Empty means: play this scene again")]
    [SerializeField] private string nextScene = "";

    [Tooltip("The hint on the HUD. It is shown when the key starts to work")]
    [SerializeField] private GameObject hint;

    [Tooltip("Seconds after the end before the key works, so the last lines are read")]
    [SerializeField] private float secondsBeforeKeyWorks = 7f;

    [Tooltip("True to go on without a key when the seconds are over, and with no hint")]
    [SerializeField] private bool goesOnByItself;

    [Tooltip("Goes on to the next scene. Enter by default")]
    [SerializeField] private InputAction nextAction = new InputAction(type: InputActionType.Button);

    private bool keyWorks;

    private void Awake()
    {
        if (nextAction.bindings.Count == 0)
        {
            nextAction.AddBinding(DefaultKeys.Enter);
            nextAction.AddBinding(DefaultKeys.PadStart);
        }
        hint.SetActive(false);
    }

    private void OnEnable()
    {
        nextAction.Enable();
        levelWon.Subscribe(WaitThenAllow);
    }

    private void OnDisable()
    {
        nextAction.Disable();
        levelWon.Unsubscribe(WaitThenAllow);
    }

    private void WaitThenAllow()
    {
        StartCoroutine(AllowAfterWait());
    }

    private IEnumerator AllowAfterWait()
    {
        yield return new WaitForSeconds(secondsBeforeKeyWorks);
        if (goesOnByItself)
        {
            GoOn();
        }
        else
        {
            keyWorks = true;
            hint.SetActive(true);
        }
    }

    private void Update()
    {
        if (keyWorks && Time.timeScale > 0f && nextAction.WasPressedThisFrame())
        {
            GoOn();
        }
    }

    private void GoOn()
    {
        if (nextScene == "")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}
