using UnityEngine;

/// <summary>
/// The math of the on-screen marker, apart from Unity's objects so it can be tested: where on the screen the marker goes
/// for a place in the world, and which way its arrow turns. Places are in viewport coordinates, where (0,0) is the bottom left
/// of the screen, (1,1) the top right, and z is the distance in front of the camera.
/// </summary>
public static class ScreenEdge
{
    /// <summary>The middle of the screen, in viewport coordinates.</summary>
    public static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

    // The arrow picture points down, which is -90 degrees, so this is added to turn it to a direction.
    private const float ArrowPictureTurn = 90f;

    /// <summary>
    /// Where the marker goes, as a distance from the middle of the screen. A place in view keeps its spot.
    /// A place out of view (to the side, or behind the camera) is pushed to the edge, in its direction, and outOfView is true.
    /// edge is how far from the middle the marker may go: 0.5 is the very edge of the screen.
    /// </summary>
    public static Vector2 Place(Vector3 viewport, float edge, out bool outOfView)
    {
        Vector2 fromMiddle = (Vector2)viewport - Middle;
        bool behind = viewport.z < 0f;
        if (behind)
        {
            // A point behind the camera comes out mirrored, so it is flipped back, and it always belongs at the edge.
            fromMiddle = -fromMiddle;
        }

        outOfView = behind || Mathf.Abs(fromMiddle.x) > edge || Mathf.Abs(fromMiddle.y) > edge;
        if (!outOfView)
        {
            return fromMiddle;
        }
        if (fromMiddle.sqrMagnitude < Waves.Tiny)
        {
            fromMiddle = Vector2.down; // Exactly behind: there is no side to prefer.
        }
        // Stretch the direction until it touches the square of the allowed area.
        return fromMiddle * (edge / Mathf.Max(Mathf.Abs(fromMiddle.x), Mathf.Abs(fromMiddle.y)));
    }

    /// <summary>The turn of the arrow picture, in degrees, so it points from the middle of the screen along the given direction.</summary>
    public static float ArrowAngle(Vector2 fromMiddle)
    {
        return Mathf.Atan2(fromMiddle.y, fromMiddle.x) * Mathf.Rad2Deg + ArrowPictureTurn;
    }
}
