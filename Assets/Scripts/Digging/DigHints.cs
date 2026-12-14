using UnityEngine;

/// <summary>
/// What the hero tells himself about his tunnel, so the player learns its rules without reading them anywhere:
/// the first time it is dark around him, the first time steps come close (the whole rule, once) and every time after that
/// (two words), the moment the steps are gone, why he was caught when a guard heard him or saw his light, and the moment the battery dies.
/// </summary>
public class DigHints : MonoBehaviour
{
    [SerializeField] private ThoughtLine thoughts;
    [SerializeField] private GuardHearing hearing;
    [SerializeField] private DigTunnel tunnel;
    [SerializeField] private Lamp lamp;

    [TextArea]
    [SerializeField] private string firstDarkness = "Behind the cloth it is black. I can't see my own hands.\nF lights my lamp.";

    [TextArea]
    [SerializeField] private string firstSteps = "Steps. If he hears the spoon or sees my light through the cloth, he will come.\nStop. Light out ( F ). Wait in the dark until he is gone.";

    [TextArea]
    [SerializeField] private string stepsAgain = "Steps. Close.";

    [TextArea]
    [SerializeField] private string stepsGone = "Gone. Back to work.";

    [TextArea]
    [SerializeField] private string caughtByNoise = "He heard the spoon.\nWhen steps come close: stop, light out, wait.";

    [TextArea]
    [SerializeField] private string caughtByLight = "He saw my light through the cloth.\nWhen steps come close: light out, and wait.";

    [TextArea]
    [SerializeField] private string batteryDied = "The lamp is dead.\nFrom here I dig blind.";

    [Tooltip("Seconds a long thought stays on the screen")]
    [SerializeField] private float longSeconds = 9f;

    [Tooltip("Seconds the short warning stays on the screen")]
    [SerializeField] private float shortSeconds = 3f;

    private bool saidDarkness;
    private bool saidSteps;
    private bool saidBattery;

    private void OnEnable()
    {
        hearing.StepsCameClose += OnStepsCameClose;
        hearing.StepsWentAway += OnStepsWentAway;
        hearing.GaveHimAway += OnGaveHimAway;
    }

    private void OnDisable()
    {
        hearing.StepsCameClose -= OnStepsCameClose;
        hearing.StepsWentAway -= OnStepsWentAway;
        hearing.GaveHimAway -= OnGaveHimAway;
    }

    private void Update()
    {
        if (!saidDarkness && lamp.IsBuilt && !lamp.IsLit && tunnel.HeroIsInside)
        {
            saidDarkness = true;
            thoughts.Show(firstDarkness, longSeconds);
        }
        if (!saidBattery && lamp.HasBattery && lamp.BatteryPart <= 0f)
        {
            saidBattery = true;
            thoughts.Show(batteryDied, longSeconds);
        }
    }

    private void OnStepsCameClose()
    {
        thoughts.Show(saidSteps ? stepsAgain : firstSteps, saidSteps ? shortSeconds : longSeconds);
        saidSteps = true;
    }

    private void OnStepsWentAway()
    {
        thoughts.Show(stepsGone, shortSeconds);
    }

    private void OnGaveHimAway(bool lightOnly)
    {
        thoughts.Show(lightOnly ? caughtByLight : caughtByNoise, longSeconds);
    }
}
