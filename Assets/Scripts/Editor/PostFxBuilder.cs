using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The look of the picture after it is drawn, like the settings of a film camera:
/// bright things glow (bloom), the corners are darker (vignette), there is a little grain,
/// and the colors are a bit faded and warm. All of it is in one Volume Profile asset that can be tuned in the Inspector.
/// </summary>
public static class PostFxBuilder
{
    private const string ProfilePath = "Assets/Settings/TunnelLook.asset";

    // Only things brighter than this glow. The bulbs' glass, the water and the flashlight's lens are above it.
    private const float BloomThreshold = 1f;
    private const float BloomIntensity = 1.1f;
    private const float BloomScatter = 0.72f;
    private const float VignetteIntensity = 0.34f;
    private const float VignetteSmoothness = 0.45f;
    private const float GrainIntensity = 0.32f;
    private const float Exposure = 0.3f;      // In stops: +1 is twice as bright.
    private const float Contrast = 14f;
    private const float Saturation = -14f;
    private static readonly Color WarmFilter = new Color(1f, 0.96f, 0.9f);

    public static Volume Build(Camera camera)
    {
        AssetDatabase.DeleteAsset(ProfilePath);
        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, ProfilePath);

        Bloom bloom = Add<Bloom>(profile);
        bloom.threshold.Override(BloomThreshold);
        bloom.intensity.Override(BloomIntensity);
        bloom.scatter.Override(BloomScatter);

        Vignette vignette = Add<Vignette>(profile);
        vignette.intensity.Override(VignetteIntensity);
        vignette.smoothness.Override(VignetteSmoothness);

        FilmGrain grain = Add<FilmGrain>(profile);
        grain.type.Override(FilmGrainLookup.Thin1);
        grain.intensity.Override(GrainIntensity);

        ColorAdjustments colors = Add<ColorAdjustments>(profile);
        colors.postExposure.Override(Exposure);
        colors.contrast.Override(Contrast);
        colors.saturation.Override(Saturation);
        colors.colorFilter.Override(WarmFilter);

        // Squeezes very bright light into what a screen can show, without burning it to flat white.
        Add<Tonemapping>(profile).mode.Override(TonemappingMode.Neutral);
        EditorUtility.SetDirty(profile);

        Volume volume = new GameObject("Picture Look").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = profile;

        // The camera ignores the volume until post-processing is turned on for it.
        camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        return volume;
    }

    /// <summary>Adds one effect to the profile and saves it inside the profile's asset file.</summary>
    private static T Add<T>(VolumeProfile profile) where T : VolumeComponent
    {
        T effect = profile.Add<T>(true);
        AssetDatabase.AddObjectToAsset(effect, profile);
        return effect;
    }
}
