using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The battery of the hero's lamp, as a small bar under the hope bar. It is shown only when he has a lamp with a battery
/// (the last night), so on the other days the screen stays clean.
/// </summary>
public class BatteryBar : MonoBehaviour
{
    [SerializeField] private Lamp lamp;

    [Tooltip("The object that is shown and hidden: the bar with its label")]
    [SerializeField] private GameObject bar;

    [Tooltip("An Image of type Filled. Its fill amount is the battery that is left")]
    [SerializeField] private Image fill;

    private void Update()
    {
        bar.SetActive(lamp.IsBuilt && lamp.HasBattery);
        fill.fillAmount = lamp.BatteryPart;
    }
}
