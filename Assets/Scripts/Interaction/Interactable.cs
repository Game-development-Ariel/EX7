using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A thing in the tunnel the hero can use with the action key: food to take, sandbags to move, earth to dig, a place to pray.
/// It only knows how it is used: the words on the screen, how close the hero must be, and how long the key is held.
/// What happens then is not here: other scripts on the same object listen to Used (a Pickup, a task, the dig site).
/// A thing that takes time (digging) keeps the part that was already done when the key is let go.
/// </summary>
public class Interactable : MonoBehaviour
{
    // Every thing that can be used right now. The hero's Interactor looks through it for the closest one.
    private static readonly List<Interactable> Active = new List<Interactable>();

    [Tooltip("The words shown next to the key, for example: take the bread")]
    [SerializeField] private string prompt = "use";

    [Tooltip("How close the hero must stand, in meters")]
    [SerializeField] private float reach = 2.2f;

    [Tooltip("Seconds the key is held until the thing is used. 0 means one press is enough")]
    [SerializeField] private float holdSeconds;

    [Tooltip("True for a thing that is used one time only, like a door that stays open")]
    [SerializeField] private bool worksOnce = true;

    /// <summary>Every thing that can be used right now.</summary>
    public static IReadOnlyList<Interactable> All => Active;

    public string Prompt => prompt;
    public float Reach => reach;

    /// <summary>Seconds of holding the key. The dig site changes it: digging is slower in the dark.</summary>
    public float HoldSeconds
    {
        get => holdSeconds;
        set => holdSeconds = value;
    }

    /// <summary>The part of the holding that is done, from 0 to 1.</summary>
    public float Progress { get; private set; }

    /// <summary>True in a frame in which the hero holds the key on this thing.</summary>
    public bool IsBeingHeld { get; private set; }

    /// <summary>Raised when the thing is used: after one press, or when the holding is complete.</summary>
    public event Action Used;

    private void OnEnable()
    {
        Active.Add(this);
    }

    private void OnDisable()
    {
        Active.Remove(this);
        IsBeingHeld = false;
    }

    /// <summary>The hero holds the key on this thing for one more frame. When the holding is complete the thing is used.</summary>
    public void Hold(float seconds)
    {
        IsBeingHeld = true;
        // A thing with no holding time is done on the first frame.
        Progress = holdSeconds > 0f ? Mathf.Clamp01(Progress + seconds / holdSeconds) : 1f;
        if (Progress >= 1f)
        {
            Use();
        }
    }

    /// <summary>The hero let go of the key, or walked away. What was done so far is kept.</summary>
    public void Release()
    {
        IsBeingHeld = false;
    }

    private void Use()
    {
        Progress = 0f;
        IsBeingHeld = false;
        if (worksOnce)
        {
            enabled = false;
        }
        Used?.Invoke();
    }
}
