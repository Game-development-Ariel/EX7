using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The state of the hero's lamp, under the hope bar: a small bar with the battery that is left, and words that say if it is lit.
/// It is shown from the moment he has a lamp. The lamp lights by itself while he digs, and the player can't know that without the words.
/// </summary>
public class BatteryBar : MonoBehaviour
{
    [SerializeField] private Lamp lamp;

    [Tooltip("The object that is shown and hidden: the bar with its label")]
    [SerializeField] private GameObject bar;

    [Tooltip("An Image of type Filled. Its fill amount is the battery that is left")]
    [SerializeField] private Image fill;

    [Tooltip("The words next to the bar")]
    [SerializeField] private Text label;

    [SerializeField] private string wordsWhenLit = "lamp: on";
    [SerializeField] private string wordsWhenReady = "lamp: off, lights when I dig";
    [SerializeField] private string wordsWhenEmpty = "lamp: empty, I dig in the dark";

    [Tooltip("Written before and after the seconds that are left, when the lamp has a battery")]
    [SerializeField] private string beforeSeconds = "   ";
    [SerializeField] private string afterSeconds = " s";

    private void Update()
    {
        bar.SetActive(lamp.IsBuilt);
        fill.fillAmount = lamp.BatteryPart;
        // The text is set only when it changed, so it is not drawn again every frame.
        string words = Words();
        if (label.text != words)
        {
            label.text = words;
        }
    }

    private string Words()
    {
        if (lamp.IsEmpty)
        {
            return wordsWhenEmpty;
        }
        string words = lamp.IsLit ? wordsWhenLit : wordsWhenReady;
        return lamp.HasBattery ? words + beforeSeconds + Mathf.CeilToInt(lamp.SecondsLeft) + afterSeconds : words;
    }
}
