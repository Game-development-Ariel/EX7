/// <summary>
/// A bot that makes one mistake and then learns. It plays like the simple bot until the first time it is caught,
/// and from then on like the smart bot. The tests use it to check that a level can still be won after a catch.
/// </summary>
public class OneMistakeBot : IBot
{
    private readonly SimpleBot careless;
    private readonly SmartBot careful;
    private readonly GameEvent playerCaught = GameFiles.Event(GameFiles.PlayerCaught);
    private bool wasCaught;
    private bool hasLearned;

    public OneMistakeBot(LevelWorld world, FakeInput input, int seed)
    {
        careless = new SimpleBot(world, input, seed);
        careful = new SmartBot(world, input);
        playerCaught.Subscribe(OnCaught);
    }

    public string Name => "one mistake";

    public BotBody Body => hasLearned ? careful.Body : careless.Body;

    public void Tick()
    {
        if (hasLearned)
        {
            careful.Tick();
            return;
        }
        if (wasCaught)
        {
            // The careless hands let go of every key, and the careful ones take over.
            careless.Body.Stand();
            careless.Body.Send();
            hasLearned = true;
            return;
        }
        careless.Tick();
    }

    public void Dispose()
    {
        playerCaught.Unsubscribe(OnCaught);
        careless.Dispose();
        careful.Dispose();
    }

    private void OnCaught()
    {
        wasCaught = true;
    }
}
