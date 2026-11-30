using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// With little hope the hero sees the world through a small circle, and the circle opens as the hope rises.
/// This is how the frozen days show "hope is power" without a word: the player sees it in the hero's own eyes.
/// </summary>
public class TunnelVision : MonoBehaviour
{
    [SerializeField] private Hope hope;

    [Tooltip("A picture that is dark at the edges and clear in the middle. It is made bigger to open the view")]
    [SerializeField] private RectTransform circle;

    [Tooltip("A darkness over the whole screen that is added when the hope is low")]
    [SerializeField] private Image darkness;

    [Tooltip("At this hope or less the circle is as small as it gets")]
    [SerializeField] private int hopeWhenClosed = 10;

    [Tooltip("At this hope or more the view is fully open")]
    [SerializeField] private int hopeWhenOpen = 30;

    [Tooltip("The size of the picture when closed, as a part of the screen. At 1 its dark edges sit on the edges of the screen")]
    [SerializeField] private float closedSize = 1f;

    [Tooltip("The size when open. Big enough that the dark edges are outside the screen")]
    [SerializeField] private float openSize = 3f;

    [Tooltip("How dark the whole screen is when closed, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float darknessWhenClosed = 0.55f;

    [Tooltip("How fast the view follows the hope, as a part of the whole way per second")]
    [SerializeField] private float followSpeed = 0.35f;

    private float open; // From 0 (closed) to 1 (open): what is shown now.

    private void Start()
    {
        open = HowOpen();
    }

    /// <summary>0 at hopeWhenClosed or less, 1 at hopeWhenOpen or more, and in between in between.</summary>
    private float HowOpen()
    {
        return Mathf.InverseLerp(hopeWhenClosed, hopeWhenOpen, hope.Current);
    }

    private void Update()
    {
        open = Mathf.MoveTowards(open, HowOpen(), followSpeed * Time.deltaTime);
        circle.localScale = Vector3.one * Mathf.Lerp(closedSize, openSize, open);
        Color color = darkness.color;
        color.a = Mathf.Lerp(darknessWhenClosed, 0f, open);
        darkness.color = color;
    }
}
