using System;
using UnityEngine;

/// <summary>
/// One of the frozen days: the first days in the cell, when the hero is too afraid to move.
/// Each day shows what happens, may change the hope by itself, and then waits for the one thing the hero can do that day.
/// </summary>
[Serializable]
public class FrozenDay
{
    [Tooltip("The title on the black screen, for example: Day 2")]
    public string title;

    [Tooltip("A smaller line under the title. Empty for none")]
    public string subtitle;

    [Tooltip("What the hero notices when the day starts")]
    [TextArea] public string whatHappens;

    [Header("Something that happens by itself, before the hero does anything")]
    [Tooltip("How much the hope changes by itself. 0 for a day where nothing happens by itself")]
    public int hopeChangeByItself;

    [Tooltip("The short reason shown next to the hope bar, for example: laughter behind the door")]
    public string reasonByItself;

    [Header("The one thing the hero can do")]
    [Tooltip("What the action key does today, for example: eat and drink")]
    public string action;

    [Tooltip("How much the action changes the hope")]
    public int hopeChangeFromAction;

    [Tooltip("The short reason shown next to the hope bar")]
    public string reasonFromAction;

    [Tooltip("What the hero thinks after the action")]
    [TextArea] public string thoughtAfterAction;

    [Tooltip("What the hero thinks if the player tries to walk")]
    public string thoughtWhenTryingToWalk;
}
