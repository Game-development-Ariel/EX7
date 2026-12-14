using UnityEngine;

/// <summary>Plays a looping sound for as long as the hero digs, and stops it when he stops: the scraping of earth.</summary>
[RequireComponent(typeof(AudioSource))]
public class DiggingSound : MonoBehaviour
{
    [SerializeField] private DigSite digSite;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (digSite.IsDigging && !source.isPlaying)
        {
            source.Play();
        }
        else if (!digSite.IsDigging && source.isPlaying)
        {
            source.Stop();
        }
    }
}
