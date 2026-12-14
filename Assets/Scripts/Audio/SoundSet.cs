using System;
using UnityEngine;

/// <summary>
/// A few recordings of the same kind of sound (a scrape, a knock, a breath), played so that no two sound the same:
/// each time another recording is picked, a little higher or lower, a little louder or softer.
/// </summary>
[Serializable]
public class SoundSet
{
    [Tooltip("The recordings. One is picked each time, and never the same one twice in a row")]
    [SerializeField] private AudioClip[] clips = new AudioClip[0];

    [Tooltip("The loudest the sound is played, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.5f;

    [Tooltip("The softest the sound is played, as a part of the loudest")]
    [Range(0f, 1f)]
    [SerializeField] private float softestPart = 0.75f;

    [Tooltip("How much lower and higher than recorded the sound can be played. 0.08 is eight percent each way")]
    [Range(0f, 0.5f)]
    [SerializeField] private float pitchChange = 0.08f;

    private int last = -1;

    /// <summary>Plays one of the recordings on the source, after a delay in seconds. It replaces what the source was playing.</summary>
    public void Play(AudioSource source, float delay = 0f)
    {
        if (clips.Length == 0)
        {
            return; // No recordings were given: this sound is silent.
        }
        int index = UnityEngine.Random.Range(0, clips.Length);
        if (index == last)
        {
            // % wraps around: the one after the last is the first.
            index = (index + 1) % clips.Length;
        }
        last = index;
        source.clip = clips[index];
        source.pitch = 1f + UnityEngine.Random.Range(-pitchChange, pitchChange);
        source.volume = volume * UnityEngine.Random.Range(softestPart, 1f);
        source.PlayDelayed(delay);
    }
}
