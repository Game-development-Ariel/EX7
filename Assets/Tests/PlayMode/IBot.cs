/// <summary>What a run needs from a bot: a name, a frame, its hands on the keys, and a way to stop listening.</summary>
public interface IBot
{
    /// <summary>The name of the bot in the results tables.</summary>
    string Name { get; }

    BotBody Body { get; }

    /// <summary>One frame of the bot.</summary>
    void Tick();

    /// <summary>Stops listening to the game. Called when the run is over.</summary>
    void Dispose();
}
