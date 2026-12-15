using UnityEngine;

/// <summary>
/// The dark of the tunnel he digs. In the corridors a weak light always lets him see a little.
/// Behind the cloth there is none: the dim light of the scene and the weak light around him fade out,
/// and only his lamp shows the earth. When he comes out they fade back in.
/// </summary>
public class TunnelDarkness : MonoBehaviour
{
    [SerializeField] private DigTunnel tunnel;

    [Tooltip("The weak light around the hero. It is dimmed inside the tunnel")]
    [SerializeField] private Light lightAroundHero;

    [Tooltip("The dim light of the whole scene while he is inside the tunnel. Almost black")]
    [SerializeField] private Color ambientInside = new Color(0.004f, 0.004f, 0.006f);

    [Tooltip("Seconds the eyes take to lose the light, and to get it back")]
    [SerializeField] private float fadeSeconds = 0.6f;

    private Color ambientOutside;
    private float darkness;

    /// <summary>How dark it is for him now, from 0 (the corridor) to 1 (inside the tunnel).</summary>
    public float Darkness => darkness;

    private void Start()
    {
        ambientOutside = RenderSettings.ambientLight;
    }

    private void OnDisable()
    {
        RenderSettings.ambientLight = ambientOutside;
    }

    // LateUpdate, because HopeLight sets the strength of the weak light in Update, and this dims what it set.
    private void LateUpdate()
    {
        float target = tunnel.HeroIsInside ? 1f : 0f;
        darkness = Mathf.MoveTowards(darkness, target, Time.deltaTime / fadeSeconds);
        RenderSettings.ambientLight = Color.Lerp(ambientOutside, ambientInside, darkness);
        lightAroundHero.intensity *= 1f - darkness;
    }
}
