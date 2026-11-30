using System;
using UnityEngine;

/// <summary>
/// The hero's hope, from 0 to the maximum. It is the "life" of the game: being caught lowers it, and water raises it.
/// It can have a floor that it never goes below. The frozen days have no floor, and when the first stage starts
/// the floor is raised (to 25 in the design), so the first stage can't be lost.
/// </summary>
public class Hope : MonoBehaviour
{
    [SerializeField] private int maximum = 100;

    [Tooltip("The hope when the hero first opens his eyes in the tunnel: 15 in the design")]
    [SerializeField] private int atStart = 15;

    // The hope never goes below this number. 0 until RaiseFloor is called.
    private int floor;

    public int Current { get; private set; }
    public int Maximum => maximum;

    /// <summary>The hope as a part of the maximum, from 0 to 1.</summary>
    public float Part => (float)Current / maximum;

    /// <summary>Raised after every change, so the hope bar can follow.</summary>
    public event Action Changed;

    private void Awake()
    {
        Current = atStart;
    }

    public void Add(int amount)
    {
        Set(Current + amount);
    }

    public void Lose(int amount)
    {
        Set(Current - amount);
    }

    /// <summary>From now on the hope never goes below this number. If it is below it now, it is lifted to it.</summary>
    public void RaiseFloor(int newFloor)
    {
        floor = newFloor;
        Set(Current);
    }

    private void Set(int value)
    {
        Current = Mathf.Clamp(value, floor, maximum);
        Changed?.Invoke();
    }
}
