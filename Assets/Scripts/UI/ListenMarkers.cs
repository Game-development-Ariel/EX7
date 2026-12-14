using UnityEngine;

/// <summary>
/// Shows where the guards are while the hero listens: one marker on the screen for every guard, on him when he is in view
/// and at the edge of the screen when he is to the side or behind a wall. A guard too far to hear gets no marker.
/// </summary>
public class ListenMarkers : MonoBehaviour
{
    [SerializeField] private Listening listening;
    [SerializeField] private Transform hero;

    [Tooltip("The guards of the level")]
    [SerializeField] private Transform[] guards;

    [Tooltip("One marker for every guard, in the same order")]
    [SerializeField] private TargetIndicator[] markers;

    [Tooltip("The words shown while he listens")]
    [SerializeField] private GameObject listeningLabel;

    private void Update()
    {
        bool isListening = listening.IsListening;
        listeningLabel.SetActive(isListening);
        for (int i = 0; i < guards.Length; i++)
        {
            bool isHeard = isListening && Vector3.Distance(hero.position, guards[i].position) <= listening.HearingDistance;
            markers[i].PointAt(isHeard ? guards[i] : null);
        }
    }
}
