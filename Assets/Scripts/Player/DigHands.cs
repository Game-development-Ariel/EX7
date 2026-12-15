using UnityEngine;

/// <summary>
/// The hero's hand with the spoon, as he sees it. It sits on an object under his head (the camera).
/// The hand waits below the view. When he stands at the earth with the spoon it comes up, and while he digs
/// it follows the stroke: back, into the earth, and out again. A knock on a stone is one short jab.
/// </summary>
public class DigHands : MonoBehaviour
{
    // A jab is half a wave: the hand goes out and comes back.
    private const float WavesInAJab = 0.5f;

    [SerializeField] private DigSite digSite;
    [SerializeField] private DigStrokes strokes;

    [Tooltip("The hand and the spoon. They are hidden while the hand is down")]
    [SerializeField] private GameObject shapes;

    [Tooltip("Where the hand waits, below the view, in the head's own space")]
    [SerializeField] private Vector3 downPlace = new Vector3(0.32f, -0.75f, 0.45f);

    [Tooltip("Where the hand is held when he is ready to dig")]
    [SerializeField] private Vector3 readyPlace = new Vector3(0.26f, -0.25f, 0.36f);

    [Tooltip("How far the hand moves from ready to the hit: forward, down, and toward the middle")]
    [SerializeField] private Vector3 strikeMove = new Vector3(-0.12f, 0.05f, 0.12f);

    [Tooltip("How the hand is turned when ready, and at the hit, in degrees")]
    [SerializeField] private Vector3 readyTurn = new Vector3(-28f, -12f, 8f);
    [SerializeField] private Vector3 strikeTurn = new Vector3(22f, -6f, 0f);

    [Tooltip("Seconds the hand takes to come up and to go down")]
    [SerializeField] private float raiseSeconds = 0.35f;

    [Tooltip("Seconds one jab at a stone takes")]
    [SerializeField] private float jabSeconds = 0.3f;

    private float raised;
    private float jabLeft;

    private void OnEnable()
    {
        digSite.StoneKnocked += Jab;
        digSite.StoneCameLoose += Jab;
    }

    private void OnDisable()
    {
        digSite.StoneKnocked -= Jab;
        digSite.StoneCameLoose -= Jab;
    }

    private void Jab()
    {
        jabLeft = jabSeconds;
    }

    private void Update()
    {
        raised = Mathf.MoveTowards(raised, digSite.HeroIsAtTheFace ? 1f : 0f, Time.deltaTime / raiseSeconds);
        shapes.SetActive(raised > 0f);

        jabLeft = Mathf.Max(0f, jabLeft - Time.deltaTime);
        // A jab goes in and out once: half a sine wave over its time.
        float jab = Waves.Sine(jabLeft / jabSeconds * WavesInAJab);
        float reach = Mathf.Max(strokes.Reach, jab);

        Vector3 held = Vector3.Lerp(downPlace, readyPlace, Mathf.SmoothStep(0f, 1f, raised));
        transform.localPosition = held + strikeMove * reach;
        transform.localRotation = Quaternion.Euler(Vector3.LerpUnclamped(readyTurn, strikeTurn, reach));
    }
}
