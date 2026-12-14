using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// What happens when the day is lost (the hope ran out twice): the hero says one line, the eyes close,
/// and after a few seconds the level starts again from its beginning. Every try starts from the same state, as the design asks.
/// </summary>
public class DayEnd : MonoBehaviour
{
    [SerializeField] private GameEvent dayLost;
    [SerializeField] private ThoughtLine thoughts;

    [TextArea]
    [SerializeField] private string thought = "No strength left. Not today.\nTomorrow I try again.";

    [Tooltip("Seconds from the moment the day is lost until the level starts again")]
    [SerializeField] private float secondsUntilRestart = 7f;

    private void OnEnable()
    {
        dayLost.Subscribe(End);
    }

    private void OnDisable()
    {
        dayLost.Unsubscribe(End);
    }

    private void End()
    {
        thoughts.Show(thought, secondsUntilRestart);
        StartCoroutine(RestartAfterWait());
    }

    private IEnumerator RestartAfterWait()
    {
        yield return new WaitForSeconds(secondsUntilRestart);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
