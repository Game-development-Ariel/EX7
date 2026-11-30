using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Fades a title in, holds it and fades it out when an event is raised. "Day 5" appears this way while the eyes open.</summary>
public class TitleOnEvent : MonoBehaviour
{
    [SerializeField] private GameEvent gameEvent;

    [Tooltip("The texts of the title. They fade together")]
    [SerializeField] private Text[] texts;

    [SerializeField] private float secondsBefore = 0.5f;
    [SerializeField] private float fadeSeconds = 1.5f;
    [SerializeField] private float holdSeconds = 3f;

    private void Awake()
    {
        SetAlpha(0f);
    }

    private void OnEnable()
    {
        gameEvent.Subscribe(Show);
    }

    private void OnDisable()
    {
        gameEvent.Unsubscribe(Show);
    }

    private void Show()
    {
        StopAllCoroutines();
        StartCoroutine(ShowSlowly());
    }

    private IEnumerator ShowSlowly()
    {
        yield return new WaitForSeconds(secondsBefore);
        yield return FadeTo(1f);
        yield return new WaitForSeconds(holdSeconds);
        yield return FadeTo(0f);
    }

    private IEnumerator FadeTo(float alpha)
    {
        float start = texts[0].color.a;
        for (float passed = 0f; passed < fadeSeconds; passed += Time.deltaTime)
        {
            SetAlpha(Mathf.Lerp(start, alpha, passed / fadeSeconds));
            yield return null;
        }
        SetAlpha(alpha);
    }

    private void SetAlpha(float alpha)
    {
        foreach (Text text in texts)
        {
            Color color = text.color;
            color.a = alpha;
            text.color = color;
        }
    }
}
