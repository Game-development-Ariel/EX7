using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The line on the screen that says what the action key does right now: "E  take the bread", "hold E  dig".
/// While the key is held on a thing that takes time, a bar under the words fills up.
/// It only reads the hero's Interactor. Nothing here changes the game.
/// </summary>
public class InteractionPrompt : MonoBehaviour
{
    [SerializeField] private Interactor interactor;

    [Tooltip("The object that is shown and hidden: the words with the bar")]
    [SerializeField] private GameObject box;

    [SerializeField] private Text words;

    [Tooltip("The back of the bar. It is shown only for a thing that takes time")]
    [SerializeField] private GameObject bar;

    [Tooltip("An Image of type Filled. Its fill amount is the part of the holding that is done")]
    [SerializeField] private Image barFill;

    [SerializeField] private string keyForOnePress = "E   ";
    [SerializeField] private string keyForHolding = "hold E   ";

    private void LateUpdate()
    {
        Interactable thing = interactor.enabled ? interactor.Current : null;
        box.SetActive(thing != null);
        if (thing == null)
        {
            return;
        }
        if (thing.IsLocked)
        {
            // No key: pressing does nothing yet. The words say what is missing.
            words.text = thing.Prompt;
            bar.SetActive(false);
            return;
        }
        bool takesTime = thing.HoldSeconds > 0f;
        words.text = (takesTime ? keyForHolding : keyForOnePress) + thing.Prompt;
        bar.SetActive(takesTime);
        barFill.fillAmount = thing.Progress;
    }
}
