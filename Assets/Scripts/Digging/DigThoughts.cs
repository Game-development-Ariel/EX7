using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>One thought of the hero that comes after a number of dug meters.</summary>
[Serializable]
public class DigThought
{
    public int meters = 1;

    [TextArea]
    public string thought;
}

/// <summary>
/// What the hero thinks while his tunnel grows: a verse after the first meter, and the last page of those who were here
/// before him in the middle of the last night. The list is edited in the Inspector.
/// </summary>
public class DigThoughts : MonoBehaviour
{
    [SerializeField] private DigSite digSite;
    [SerializeField] private ThoughtLine thoughts;
    [SerializeField] private GameEvent meterDug;
    [SerializeField] private List<DigThought> list = new List<DigThought>();
    [SerializeField] private float seconds = 9f;

    private void OnEnable()
    {
        meterDug.Subscribe(Think);
    }

    private void OnDisable()
    {
        meterDug.Unsubscribe(Think);
    }

    private void Think()
    {
        foreach (DigThought entry in list)
        {
            if (entry.meters == digSite.MetersDug)
            {
                thoughts.Show(entry.thought, seconds);
            }
        }
    }
}
