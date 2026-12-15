using UnityEngine;

/// <summary>The rule of when the cloth over the tunnel is held open, apart from Unity's objects so it can be tested.</summary>
public static class ClothRules
{
    /// <summary>
    /// True while the hero is close to the mouth of the tunnel. heroFromMouth is his place seen from the mouth: Z is how deep
    /// he is inside, and a negative Z is the corridor. Outside he sees the hole from farther away than he needs to walk out of it,
    /// so inside the cloth closes right behind him.
    /// </summary>
    public static bool IsHeldOpen(Vector3 heroFromMouth, float distanceOutside, float distanceInside)
    {
        if (heroFromMouth.z > 0f)
        {
            return heroFromMouth.z <= distanceInside;
        }
        heroFromMouth.y = 0f;
        return heroFromMouth.magnitude <= distanceOutside;
    }
}
