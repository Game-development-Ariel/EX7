using UnityEngine;

/// <summary>
/// The light the hero builds from two cables and a bulb. Until now light meant being seen. This one is his.
/// He lights it only while he digs, because digging in the dark takes twice as long.
/// On the last night it has a battery: it burns down only while the lamp is lit, and when it is empty he digs in the dark.
/// </summary>
public class Lamp : MonoBehaviour
{
    [Tooltip("The light of the lamp, a child of the hero's head. It is on only while the lamp is lit")]
    [SerializeField] private Light lampLight;

    [Tooltip("True when the hero has the lamp from the start of the level (the last night)")]
    [SerializeField] private bool isBuilt;

    [Tooltip("Seconds the lamp can be lit in this level. 0 means it never runs out. The design: 65 on the last night")]
    [SerializeField] private float batterySeconds;

    [Tooltip("Raised when the parts are home. The lamp is built then. Can be empty when he has it from the start")]
    [SerializeField] private GameEvent buildWhenRaised;

    private float secondsLeft;
    private bool wantsLight;

    public bool IsBuilt => isBuilt;

    /// <summary>True when the lamp has a battery that runs out.</summary>
    public bool HasBattery => batterySeconds > 0f;

    /// <summary>The part of the battery that is left, from 0 to 1.</summary>
    public float BatteryPart => HasBattery ? secondsLeft / batterySeconds : 1f;

    /// <summary>The seconds of light that are left in the battery.</summary>
    public float SecondsLeft => secondsLeft;

    /// <summary>True when the battery ran out.</summary>
    public bool IsEmpty => HasBattery && secondsLeft <= 0f;

    /// <summary>True while the lamp really gives light: it is built, it is wanted, and the battery is not empty.</summary>
    public bool IsLit => isBuilt && wantsLight && !IsEmpty;

    private void Awake()
    {
        secondsLeft = batterySeconds;
        lampLight.enabled = false;
    }

    private void OnEnable()
    {
        if (buildWhenRaised != null)
        {
            buildWhenRaised.Subscribe(Build);
        }
    }

    private void OnDisable()
    {
        if (buildWhenRaised != null)
        {
            buildWhenRaised.Unsubscribe(Build);
        }
    }

    private void Build()
    {
        isBuilt = true;
    }

    /// <summary>The dig site asks for light while the hero digs, and gives it up when he stops.</summary>
    public void SetWanted(bool wanted)
    {
        wantsLight = wanted;
    }

    private void Update()
    {
        if (IsLit && HasBattery)
        {
            secondsLeft = Mathf.Max(0f, secondsLeft - Time.deltaTime);
        }
        lampLight.enabled = IsLit;
    }
}
