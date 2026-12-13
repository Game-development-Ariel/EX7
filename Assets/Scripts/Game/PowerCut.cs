using UnityEngine;

/// <summary>
/// A thing that works on the tunnel's electricity: a security camera, a bulb. When the power falls (PowerOut) its parts
/// are turned off, and when it is back (PowerBack) they are turned on again. The guards' flashlights have batteries,
/// so they have no PowerCut and keep working.
/// </summary>
public class PowerCut : MonoBehaviour
{
    [SerializeField] private GameEvent powerOut;
    [SerializeField] private GameEvent powerBack;

    [Tooltip("The scripts and lights that stop while there is no power: the light, the eyes, the turning")]
    [SerializeField] private Behaviour[] stopped;

    [Tooltip("The objects that are hidden while there is no power: the beam, the glow of a bulb")]
    [SerializeField] private GameObject[] hidden;

    private void OnEnable()
    {
        powerOut.Subscribe(TurnOff);
        powerBack.Subscribe(TurnOn);
    }

    private void OnDisable()
    {
        powerOut.Unsubscribe(TurnOff);
        powerBack.Unsubscribe(TurnOn);
    }

    private void TurnOff()
    {
        SetPower(false);
    }

    private void TurnOn()
    {
        SetPower(true);
    }

    private void SetPower(bool hasPower)
    {
        foreach (Behaviour part in stopped)
        {
            part.enabled = hasPower;
        }
        foreach (GameObject part in hidden)
        {
            part.SetActive(hasPower);
        }
    }
}
