/// <summary>The four states of the hope in the design ("the hope in the body"), from the worst to the best.</summary>
public enum HopeState
{
    Despair,
    Broken,
    HoldingOn,
    Faith,
}

/// <summary>
/// Turns the hope number into one of the four states of the design, and says what each state does to the body.
/// It has no Unity objects, so it can be tested.
/// The design: despair is under 25, broken is 25 to 50, holding on is 50 to 75, and faith is 75 and up.
/// </summary>
public static class HopeStates
{
    private const int BrokenFrom = 25;
    private const int HoldingOnFrom = 50;
    private const int FaithFrom = 75;

    // The part of his walking speed he keeps in each state. The design: "almost crawling", "very slow", "a little slow", "normal".
    private const float DespairSpeed = 0.6f;
    private const float BrokenSpeed = 0.8f;
    private const float HoldingOnSpeed = 0.92f;
    private const float FaithSpeed = 1f;

    // How much longer the work of his hands takes (digging). The design: a meter takes 6 seconds, and 9 when he is broken.
    private const float DespairWorkTime = 2f;
    private const float BrokenWorkTime = 1.5f;
    private const float NormalWorkTime = 1f;

    public static HopeState Of(int hope)
    {
        if (hope >= FaithFrom)
        {
            return HopeState.Faith;
        }
        if (hope >= HoldingOnFrom)
        {
            return HopeState.HoldingOn;
        }
        return hope >= BrokenFrom ? HopeState.Broken : HopeState.Despair;
    }

    /// <summary>The part of his normal walking speed in this state, from 0 to 1.</summary>
    public static float SpeedPart(HopeState state)
    {
        switch (state)
        {
            case HopeState.Despair:
                return DespairSpeed;
            case HopeState.Broken:
                return BrokenSpeed;
            case HopeState.HoldingOn:
                return HoldingOnSpeed;
            default:
                return FaithSpeed;
        }
    }

    /// <summary>How many times longer digging takes in this state. 1 is the normal time.</summary>
    public static float WorkTime(HopeState state)
    {
        switch (state)
        {
            case HopeState.Despair:
                return DespairWorkTime;
            case HopeState.Broken:
                return BrokenWorkTime;
            default:
                return NormalWorkTime;
        }
    }
}
