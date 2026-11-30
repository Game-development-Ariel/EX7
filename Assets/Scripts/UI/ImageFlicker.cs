using UnityEngine;
using UnityEngine.UI;

/// <summary>Makes a picture's brightness tremble softly, like the light of a weak bulb. The glow behind the menu's title uses it.</summary>
[RequireComponent(typeof(Image))]
public class ImageFlicker : MonoBehaviour
{
    [Tooltip("How far the picture dims below its full strength, as a part of it. 0.3 means down to 70%")]
    [Range(0f, 1f)]
    [SerializeField] private float depth = 0.3f;

    [Tooltip("How fast the trembling changes. Higher is more nervous")]
    [SerializeField] private float speed = 1.6f;

    private Image image;
    private float fullAlpha;

    private void Awake()
    {
        image = GetComponent<Image>();
        fullAlpha = image.color.a;
    }

    private void Update()
    {
        // Perlin noise changes smoothly between 0 and 1, so the light has no jumps.
        float noise = Mathf.PerlinNoise(Time.time * speed, 0f);
        Color color = image.color;
        color.a = fullAlpha * (1f - depth * noise);
        image.color = color;
    }
}
