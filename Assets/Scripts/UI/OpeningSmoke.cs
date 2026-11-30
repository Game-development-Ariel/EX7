using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The smoke of the opening film: dark clouds that rise and grow, and a gray wash over everything that drains the colors,
/// the way a moment of shock is remembered.
/// </summary>
public class OpeningSmoke : MonoBehaviour
{
    [SerializeField] private OpeningFilm film;

    [Tooltip("The clouds. Their places in the scene are where they start")]
    [SerializeField] private Image[] clouds;

    [Tooltip("A gray picture over the whole scene")]
    [SerializeField] private Image wash;

    [Tooltip("How dark the wash gets at full smoke, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float washAtFullSmoke = 0.4f;

    [Tooltip("How fast a cloud rises, in pixels of the reference screen per second")]
    [SerializeField] private float riseSpeed = 55f;

    [Tooltip("How much a cloud grows every second, as a part of its size")]
    [SerializeField] private float growth = 0.12f;

    [Tooltip("The slowest cloud, as a part of the fastest. Every cloud gets its own speed between the two")]
    [Range(0f, 1f)]
    [SerializeField] private float slowestCloud = 0.6f;

    [Tooltip("A fraction that gives every cloud its own speed. Any fraction that doesn't repeat quickly works")]
    [SerializeField] private float speedStep = 0.53f;

    [Tooltip("How solid the clouds are at full smoke, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float cloudsAtFullSmoke = 0.85f;

    private float lastMovementTime;

    private void Update()
    {
        float passed = film.MovementTime - lastMovementTime;
        lastMovementTime = film.MovementTime;
        float smoke = film.Look.smoke;

        for (int i = 0; i < clouds.Length; i++)
        {
            // The clouds only move while there is smoke, so they start from their places when the attack begins.
            RectTransform cloud = clouds[i].rectTransform;
            float speed = Mathf.Lerp(slowestCloud, 1f, Waves.Spread(i, speedStep));
            cloud.anchoredPosition += Vector2.up * (riseSpeed * speed * smoke * passed);
            cloud.localScale += Vector3.one * (growth * smoke * passed);

            Color color = clouds[i].color;
            color.a = smoke * cloudsAtFullSmoke;
            clouds[i].color = color;
        }

        Color washColor = wash.color;
        washColor.a = smoke * washAtFullSmoke;
        wash.color = washColor;
    }
}
