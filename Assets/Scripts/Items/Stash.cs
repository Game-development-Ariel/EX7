using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What the hero has hidden under his mattress. Whenever he stands on the mattress with things in his hands,
/// they move here and are safe: a catch can't take them any more. The tasks count what is here.
/// </summary>
[RequireComponent(typeof(Mattress))]
public class Stash : MonoBehaviour
{
    [SerializeField] private Carrier carrier;

    // How many things of every kind are hidden.
    private readonly Dictionary<ItemKind, int> counts = new Dictionary<ItemKind, int>();
    private Mattress mattress;

    /// <summary>Raised when something new is hidden.</summary>
    public event Action Changed;

    private void Awake()
    {
        mattress = GetComponent<Mattress>();
    }

    public int Count(ItemKind kind)
    {
        return counts.TryGetValue(kind, out int count) ? count : 0;
    }

    private void Update()
    {
        if (carrier.Count > 0 && mattress.HeroIsOnIt)
        {
            foreach (Pickup pickup in carrier.GiveEverything())
            {
                counts[pickup.Kind] = Count(pickup.Kind) + 1;
            }
            Changed?.Invoke();
        }
    }
}
