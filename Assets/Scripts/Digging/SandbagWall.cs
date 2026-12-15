using UnityEngine;

/// <summary>
/// The wall of sandbags in front of the tunnel the hero digs. When he uses it he drags the bags to one side:
/// every bag slides to its place in a small pile by the wall, and the way to the dig site behind is open.
/// The way opens at once. The sliding is only what the player sees.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class SandbagWall : MonoBehaviour
{
    // The bags start to move one after the other and not all at once. Any fraction that doesn't repeat quickly mixes their order.
    private const float DelaySpread = 0.37f;

    [Tooltip("The bags across the whole tile, as they stand at first")]
    [SerializeField] private GameObject fullWall;

    [Tooltip("The bags of the full wall. They slide along their own forward (Z) until they reach the pile")]
    [SerializeField] private Transform[] bags = new Transform[0];

    [Tooltip("The box of the full wall that stops the hero and the guards' eyes")]
    [SerializeField] private Collider fullWallBlock;

    [Tooltip("The place of the pile's bags along the wall's own forward (Z), in meters")]
    [SerializeField] private float pilePlace = 0.18f;

    [Tooltip("The bags after he pulled them aside")]
    [SerializeField] private GameObject pulledAside;

    [Tooltip("Seconds one bag slides to the pile")]
    [SerializeField] private float slideSeconds = 0.8f;

    [Tooltip("The last bag starts to slide this many seconds after the first")]
    [SerializeField] private float longestDelay = 0.6f;

    [SerializeField] private DigSite digSite;

    private Interactable interactable;
    private float[] startPlaces;
    private float secondsSliding;
    private bool isSliding;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
        pulledAside.SetActive(false);
        startPlaces = new float[bags.Length];
        for (int i = 0; i < bags.Length; i++)
        {
            startPlaces[i] = bags[i].localPosition.z;
        }
    }

    private void OnEnable()
    {
        interactable.Used += PullAside;
    }

    private void OnDisable()
    {
        interactable.Used -= PullAside;
    }

    private void PullAside()
    {
        fullWallBlock.enabled = false;
        pulledAside.SetActive(true);
        digSite.Open();
        isSliding = true;
    }

    private void Update()
    {
        if (!isSliding)
        {
            return;
        }
        secondsSliding += Time.deltaTime;
        for (int i = 0; i < bags.Length; i++)
        {
            float delay = Waves.Spread(i, DelaySpread) * longestDelay;
            Vector3 place = bags[i].localPosition;
            place.z = Mathf.SmoothStep(startPlaces[i], pilePlace, (secondsSliding - delay) / slideSeconds);
            bags[i].localPosition = place;
        }
        if (secondsSliding >= longestDelay + slideSeconds)
        {
            // All the bags are on the pile now, so the pile itself is enough.
            isSliding = false;
            fullWall.SetActive(false);
        }
    }
}
