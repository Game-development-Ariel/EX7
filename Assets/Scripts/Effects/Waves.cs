using UnityEngine;

/// <summary>
/// Small math for the things that move in repeating patterns: the beat of the music, waves that go up and down,
/// and lists of items that each need their own phase. The numbers that repeat in many places get one name here.
/// </summary>
public static class Waves
{
    /// <summary>One full turn, in radians. A sine wave repeats itself after this.</summary>
    public const float FullTurn = 2f * Mathf.PI;

    /// <summary>Half a turn, in radians. A sine wave goes from zero to its top and back to zero in this.</summary>
    public const float HalfTurn = Mathf.PI;

    /// <summary>Music speed is given in beats per minute, and the game clock counts seconds.</summary>
    public const float SecondsPerMinute = 60f;

    /// <summary>A movement or a distance smaller than this counts as none. It keeps the code from dividing by almost zero.</summary>
    public const float Tiny = 0.0001f;

    // The middle of the range 0..1. Moving a -1..1 wave up by 1 and halving it gives 0..1, and the opposite turns 0..1 into -1..1.
    private const float Half = 0.5f;

    // The remainder of dividing a place in a list by this tells even places from odd ones.
    private const int EvenAndOdd = 2;

    /// <summary>A smooth wave from -1 to 1 that goes up and down once every cycle.</summary>
    public static float Sine(float cycles)
    {
        return Mathf.Sin(cycles * FullTurn);
    }

    /// <summary>The same wave, moved to go between 0 and 1.</summary>
    public static float Sine01(float cycles)
    {
        return (Sine(cycles) + 1f) * Half;
    }

    /// <summary>How many beats of the music passed in the given seconds.</summary>
    public static float Beats(float seconds, float beatsPerMinute)
    {
        return seconds * beatsPerMinute / SecondsPerMinute;
    }

    /// <summary>
    /// A number from 0 to 1 that looks random, but is always the same for the same place in a list.
    /// It gives every item its own phase or strength, so a crowd doesn't move as one. step is any fraction that doesn't repeat quickly.
    /// </summary>
    public static float Spread(int index, float step)
    {
        return Mathf.Repeat(index * step, 1f);
    }

    /// <summary>1 for the items in even places and -1 for the odd ones, so neighbors move in opposite directions.</summary>
    public static float Alternate(int index)
    {
        return index % EvenAndOdd == 0 ? 1f : -1f;
    }

    /// <summary>Smooth noise from -1 to 1 that changes with time and never jumps. Each seed gives another, unrelated line of noise.</summary>
    public static float Noise(float time, float seed)
    {
        return (Mathf.PerlinNoise(time, seed) - Half) / Half;
    }

    /// <summary>
    /// Walks through a list of items that repeats forever, spending the given seconds on each one.
    /// Returns false for an empty list. Otherwise from is the current item, to is the next one (after the last comes the first),
    /// and between is how far it is on the way from one to the other, from 0 to 1.
    /// </summary>
    public static bool Cycle(float time, float secondsPerItem, int count, out int from, out int to, out float between)
    {
        from = 0;
        to = 0;
        between = 0f;
        if (count == 0 || secondsPerItem <= 0f)
        {
            return false;
        }
        float place = time / secondsPerItem;
        from = (int)Mathf.Repeat(Mathf.Floor(place), count);
        to = (from + 1) % count;
        between = place - Mathf.Floor(place);
        return true;
    }
}
