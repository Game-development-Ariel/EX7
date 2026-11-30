using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>A menu button that opens a scene: one button in the main menu for every level.</summary>
[RequireComponent(typeof(Button))]
public class LoadSceneButton : MonoBehaviour
{
    [Tooltip("The name of the scene to open. It must be in the build's list of scenes")]
    [SerializeField] private string sceneName;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(Load);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(Load);
    }

    private void Load()
    {
        SceneManager.LoadScene(sceneName);
    }
}
