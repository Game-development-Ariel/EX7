using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The main menu: the first thing the player sees. "Begin" fades the menu out and raises GameStarted, which starts the opening film.
/// "How to play" opens a small page with the keys. The buttons work with the mouse, and with the arrow keys and Enter.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Tooltip("Raised when the player chose to begin. The opening film waits for it")]
    [SerializeField] private GameEvent gameStarted;

    [Tooltip("Fades the whole menu, and stops its buttons from being pressed while it fades")]
    [SerializeField] private CanvasGroup menu;

    [Header("The first page")]
    [SerializeField] private GameObject firstPage;
    [SerializeField] private Button beginButton;
    [SerializeField] private Button howToPlayButton;

    [Header("The page with the keys")]
    [SerializeField] private GameObject howToPlayPage;
    [SerializeField] private Button backButton;

    [Tooltip("Seconds the menu takes to fade out after Begin")]
    [SerializeField] private float fadeSeconds = 1.2f;

    private void OnEnable()
    {
        beginButton.onClick.AddListener(Begin);
        howToPlayButton.onClick.AddListener(ShowHowToPlay);
        backButton.onClick.AddListener(ShowFirstPage);
    }

    private void OnDisable()
    {
        beginButton.onClick.RemoveListener(Begin);
        howToPlayButton.onClick.RemoveListener(ShowHowToPlay);
        backButton.onClick.RemoveListener(ShowFirstPage);
    }

    private void Start()
    {
        // After "play again" the mouse is still caught by the game from the last round, and a menu needs a free mouse.
        Cursor.lockState = CursorLockMode.None;
        ShowFirstPage();

        // "Restart" in the pause window asked to start right in the stage: the menu steps aside at once.
        if (SessionStart.GoStraightToStage)
        {
            gameObject.SetActive(false);
            gameStarted.Raise();
        }
    }

    private void ShowFirstPage()
    {
        firstPage.SetActive(true);
        howToPlayPage.SetActive(false);
        Select(beginButton);
    }

    private void ShowHowToPlay()
    {
        firstPage.SetActive(false);
        howToPlayPage.SetActive(true);
        Select(backButton);
    }

    /// <summary>Marks a button as the chosen one, so Enter presses it and the arrow keys move from it.</summary>
    private static void Select(Button button)
    {
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    private void Begin()
    {
        StartCoroutine(FadeOutAndStart());
    }

    private IEnumerator FadeOutAndStart()
    {
        menu.interactable = false; // A second press during the fade does nothing.
        for (float passed = 0f; passed < fadeSeconds; passed += Time.deltaTime)
        {
            menu.alpha = 1f - passed / fadeSeconds;
            yield return null;
        }
        gameObject.SetActive(false);
        gameStarted.Raise();
    }
}
