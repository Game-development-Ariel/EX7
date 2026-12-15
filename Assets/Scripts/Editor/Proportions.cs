/// <summary>The few numbers of plain geometry that all the builders share, so each has one name and one meaning.</summary>
public static class Proportions
{
    /// <summary>
    /// Half of a size: from the middle of a thing to its edge. It is also the middle of the range 0..1,
    /// so a random number or a place on a picture minus Half is how far it is from the middle.
    /// </summary>
    public const float Half = 0.5f;

    /// <summary>A gap that is left on both sides of a thing is counted this many times.</summary>
    public const float BothSides = 2f;

    /// <summary>A radius times this is the whole width of a circle.</summary>
    public const float RadiusToWidth = 2f;

    /// <summary>Unity's cylinder is this many meters high, so its scale times this is its height.</summary>
    public const float CylinderHeight = 2f;

    /// <summary>The remainder of dividing a row's number by this tells even rows from odd ones.</summary>
    public const int EvenAndOdd = 2;
}
