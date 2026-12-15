using UnityEngine;

/// <summary>
/// Where one eye of the tunnel (a guard's flashlight or a security camera) is at one moment, and what its light is like.
/// The smart bot imagines these for the next seconds, to know which tiles will be in the light.
/// </summary>
public struct EyePose
{
    /// <summary>Where the light comes from.</summary>
    public Vector3 Position;

    /// <summary>The way the light points.</summary>
    public Vector3 Forward;

    /// <summary>How far the light reaches, in meters.</summary>
    public float Range;

    /// <summary>The full width of the light's cone, in degrees.</summary>
    public float Angle;

    /// <summary>False while the light is off: a camera in a power cut.</summary>
    public bool IsOn;

    /// <summary>True for a guard, whose body also blocks the corridor.</summary>
    public bool HasBody;

    /// <summary>Where the guard's feet are.</summary>
    public Vector3 BodyPosition;
}
