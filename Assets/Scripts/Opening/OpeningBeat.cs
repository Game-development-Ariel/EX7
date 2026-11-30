using System;
using UnityEngine;

/// <summary>
/// One part of the opening film: when it starts, what the picture should look like during it, and what is heard.
/// The film is a list of these, so the timing and the look are changed in the Inspector and not in code.
/// </summary>
[Serializable]
public class OpeningBeat
{
    [Tooltip("A name for the Inspector only")]
    public string name;

    [Tooltip("When this part starts, in seconds from the start of the film. It lasts until the next part starts")]
    public float startSecond;

    [Tooltip("Words in the middle of the screen. Empty for none")]
    public string caption;

    [Tooltip("The look the picture moves toward during this part")]
    public OpeningLook look = new OpeningLook();

    [Tooltip("How fast the picture moves toward this look. 1 changes a value fully in one second, 0.2 takes five seconds")]
    public float changeSpeed = 1f;

    [Tooltip("On: everything in the picture stands still, like a held breath")]
    public bool freeze;

    [Tooltip("How loud the party music is, from 0 (cut) to 1")]
    [Range(0f, 1f)] public float musicVolume;

    [Tooltip("A sound that loops during this part, like breathing. Empty for none")]
    public AudioClip loopingSound;
}
