using UnityEngine;
using UnityEngine.UI;

/// <summary>Darkens the edges of the screen as the danger grows: the hero's view narrows when a flashlight is on him.</summary>
public class DangerVignette : MonoBehaviour
{
    [SerializeField] private DangerMeter danger;

    [Tooltip("A picture that is dark at the edges of the screen and clear in the middle")]
    [SerializeField] private Image edges;

    [Tooltip("How dark the edges get at full danger, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float darkest = 0.9f;

    [Tooltip("How fast the edges follow the danger, per second")]
    [SerializeField] private float followSpeed = 2.5f;

    private void Update()
    {
        Color color = edges.color;
        color.a = Mathf.MoveTowards(color.a, danger.Danger * darkest, followSpeed * Time.deltaTime);
        edges.color = color;
    }
}
