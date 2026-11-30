using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The frame of the opening film: the caption, the dark edges and the skip hint, and hiding everything when the film ends.
/// The moving picture itself is drawn by the small Opening... scripts next to this one, one for every layer.
/// </summary>
public class OpeningScreen : MonoBehaviour
{
    [SerializeField] private OpeningFilm film;
    [SerializeField] private GameEvent openingFinished;

    [Tooltip("The object with everything the film draws. It is hidden when the film ends")]
    [SerializeField] private GameObject screen;

    [SerializeField] private Text caption;
    [SerializeField] private Text skipHint;

    [Tooltip("A picture that is dark at the edges of the screen and clear in the middle")]
    [SerializeField] private Image edges;

    [Tooltip("How fast a caption fades in and out, per second")]
    [SerializeField] private float captionFadeSpeed = 1.5f;

    private string wantedCaption = "";

    private void OnEnable()
    {
        film.BeatStarted += ShowBeat;
        openingFinished.Subscribe(Hide);
    }

    private void OnDisable()
    {
        film.BeatStarted -= ShowBeat;
        openingFinished.Unsubscribe(Hide);
    }

    private void Start()
    {
        skipHint.enabled = film.CanSkip;
        SetAlpha(caption, 0f);
    }

    private void ShowBeat(OpeningBeat beat)
    {
        wantedCaption = beat.caption;
    }

    private void Hide()
    {
        screen.SetActive(false);
    }

    private void Update()
    {
        // The old caption fades out first. When it is gone the new words are put in and fade in.
        bool showsWantedWords = caption.text == wantedCaption;
        float goal = showsWantedWords && wantedCaption != "" ? 1f : 0f;
        float alpha = Mathf.MoveTowards(caption.color.a, goal, captionFadeSpeed * Time.deltaTime);
        SetAlpha(caption, alpha);
        if (!showsWantedWords && alpha <= 0f)
        {
            caption.text = wantedCaption;
        }

        Color edgeColor = edges.color;
        edgeColor.a = film.Look.edges;
        edges.color = edgeColor;
    }

    private static void SetAlpha(Graphic graphic, float alpha)
    {
        Color color = graphic.color;
        color.a = alpha;
        graphic.color = color;
    }
}
