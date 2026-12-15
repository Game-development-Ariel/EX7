using UnityEngine;

/// <summary>
/// The torn cloth that hangs over the mouth of the tunnel, made of narrow folds side by side, like a curtain.
/// When the hero comes close the folds gather at one side, so he sees the hole behind them. When he is inside, or far away, they close.
/// It is only what the player sees: what stops the guards' eyes is the box of the cloth, and it never moves.
/// </summary>
public class TunnelCloth : MonoBehaviour
{
    [SerializeField] private DigTunnel tunnel;

    [Tooltip("The folds of the cloth, from one wall to the other, as they hang when it is closed")]
    [SerializeField] private Transform[] folds = new Transform[0];

    [Tooltip("The place of the side the folds gather at, along the cloth's own right (X), in meters")]
    [SerializeField] private float gatherPlace = 0.75f;

    [Tooltip("The part of its width the cloth keeps when it is gathered, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float gatheredWidth = 0.22f;

    [Tooltip("How much every fold is turned when the cloth is closed, in degrees. Neighbors turn in opposite directions")]
    [SerializeField] private float closedTurn = 10f;

    [Tooltip("How much every fold is turned when the cloth is gathered, in degrees")]
    [SerializeField] private float gatheredTurn = 68f;

    [Tooltip("In the corridor, the cloth is open while the hero is closer than this to the mouth, in meters")]
    [SerializeField] private float openDistanceOutside = 2.4f;

    [Tooltip("In the tunnel, the cloth is open while the hero is closer than this to the mouth, in meters")]
    [SerializeField] private float openDistanceInside = 0.45f;

    [Tooltip("Seconds to open or to close all the way")]
    [SerializeField] private float moveSeconds = 0.5f;

    private float[] closedPlaces;

    // 0 is closed, 1 is gathered at the side.
    private float opening;

    private bool IsHeldOpen => ClothRules.IsHeldOpen(tunnel.HeroFromMouth, openDistanceOutside, openDistanceInside);

    private void Awake()
    {
        closedPlaces = new float[folds.Length];
        for (int i = 0; i < folds.Length; i++)
        {
            closedPlaces[i] = folds[i].localPosition.x;
        }
    }

    private void OnEnable()
    {
        // The cloth appears when the sandbags are moved. The hero stands there, so it is already open and he sees the hole.
        opening = IsHeldOpen ? 1f : 0f;
        PlaceFolds();
    }

    private void Update()
    {
        float goal = IsHeldOpen ? 1f : 0f;
        if (!Mathf.Approximately(opening, goal))
        {
            opening = Mathf.MoveTowards(opening, goal, Time.deltaTime / moveSeconds);
            PlaceFolds();
        }
    }

    private void PlaceFolds()
    {
        float part = Mathf.SmoothStep(0f, 1f, opening);
        for (int i = 0; i < folds.Length; i++)
        {
            float gathered = Mathf.Lerp(gatherPlace, closedPlaces[i], gatheredWidth);
            Vector3 place = folds[i].localPosition;
            place.x = Mathf.Lerp(closedPlaces[i], gathered, part);
            folds[i].localPosition = place;
            folds[i].localRotation = Quaternion.Euler(0f, Waves.Alternate(i) * Mathf.Lerp(closedTurn, gatheredTurn, part), 0f);
        }
    }
}
