using System;
using UnityEngine;

/// <summary>
/// How the opening film looks at one moment: the sky, and how strong every moving part of the picture is, each from 0 to 1.
/// Every part of the film (OpeningBeat) has the look it wants, and the film moves the look on the screen toward it a little
/// every frame, so one part flows into the next instead of jumping.
/// </summary>
[Serializable]
public class OpeningLook
{
    [Tooltip("The color at the top of the sky")]
    public Color skyTop = Color.black;

    [Tooltip("The color of the sky near the horizon")]
    public Color skyBottom = Color.black;

    [Tooltip("How high the sun is: 0 is below the horizon, 1 is fully up")]
    [Range(0f, 1f)] public float sun;

    [Tooltip("How hard the crowd dances")]
    [Range(0f, 1f)] public float dance;

    [Tooltip("How strong the stage's light beams are")]
    [Range(0f, 1f)] public float beams;

    [Tooltip("The close look at the wrist with the festival bracelet")]
    [Range(0f, 1f)] public float bracelet;

    [Tooltip("How fast the crowd runs away")]
    [Range(0f, 1f)] public float panic;

    [Tooltip("How many rocket trails cross the sky")]
    [Range(0f, 1f)] public float rockets;

    [Tooltip("How much smoke covers the picture, and how much the colors fade")]
    [Range(0f, 1f)] public float smoke;

    [Tooltip("The fall: the picture tips over and drops")]
    [Range(0f, 1f)] public float fall;

    [Tooltip("The hands that come in from the edges of the screen")]
    [Range(0f, 1f)] public float hands;

    [Tooltip("How dark the edges of the screen are")]
    [Range(0f, 1f)] public float edges;

    [Tooltip("How hard the picture shakes")]
    [Range(0f, 1f)] public float shake;

    /// <summary>Moves every value of this look toward the target's value, by at most "step". It never passes the target.</summary>
    public void MoveTowards(OpeningLook target, float step)
    {
        // A color is four numbers, and Vector4.MoveTowards moves all four together along a straight line.
        skyTop = Vector4.MoveTowards(skyTop, target.skyTop, step);
        skyBottom = Vector4.MoveTowards(skyBottom, target.skyBottom, step);
        sun = Mathf.MoveTowards(sun, target.sun, step);
        dance = Mathf.MoveTowards(dance, target.dance, step);
        beams = Mathf.MoveTowards(beams, target.beams, step);
        bracelet = Mathf.MoveTowards(bracelet, target.bracelet, step);
        panic = Mathf.MoveTowards(panic, target.panic, step);
        rockets = Mathf.MoveTowards(rockets, target.rockets, step);
        smoke = Mathf.MoveTowards(smoke, target.smoke, step);
        fall = Mathf.MoveTowards(fall, target.fall, step);
        hands = Mathf.MoveTowards(hands, target.hands, step);
        edges = Mathf.MoveTowards(edges, target.edges, step);
        shake = Mathf.MoveTowards(shake, target.shake, step);
    }
}
