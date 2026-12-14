using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// One run of a bot through a level, from loading the scene to the end of the day.
/// It sets up the fast clock, the fake keyboard and mouse, the recorder and the bot, calls the bot every frame,
/// and stops when the level is won, the day is lost, or the time limit passes. The numbers of the run are in Result.
/// </summary>
public class LevelRun
{
    /// <summary>Which bot plays.</summary>
    public enum BotKind
    {
        Simple,
        Smart,
        OneMistake,
    }

    // Frames to wait after asking for a scene, until its objects are there.
    private const int FramesToLoad = 2;

    // The eyes need about six seconds to open. If the hero is not awake after this many, something is broken.
    private const float WakeUpLimitSeconds = 30f;

    // Run number "seed" starts this many seconds times the seed after the hero woke up.
    private const float SecondsOfDelayPerSeed = 7f;

    // After the end of the day the run watches this long, in seconds. Shorter than the time after which the game loads the next scene.
    private const float SecondsAfterTheEnd = 5f;

    private const string EmptySceneName = "After the Run";

    private readonly FastClock clock = new FastClock();
    private FakeInput input;
    private RunRecorder recorder;
    private IBot bot;
    private SceneTuning tuning;

    /// <summary>The numbers of the run. Filled while it plays, and final when Play has ended.</summary>
    public RunResult Result { get; } = new RunResult();

    /// <summary>
    /// Plays a level ("Easy", "Medium" or "Hard") with a bot. The tuning changes numbers of the level, or is null.
    /// The seed makes runs differ: the bot starts to play seed times a few seconds after the hero woke up, so each run meets
    /// the guards at a different moment of their rounds, and the simple bot's pauses come from the same seed.
    /// </summary>
    public IEnumerator Play(string levelName, BotKind kind, SceneTuning levelTuning, int seed, float limitSeconds)
    {
        LevelSettings level = GameFiles.Level(levelName);
        tuning = levelTuning;
        Result.Level = levelName;
        Result.Tuning = tuning == null ? SceneTuning.DefaultLabel : tuning.Label;
        Result.Seed = seed;
        yield return Run(level.sceneName, level.layout, seed, limitSeconds, world => MakeBot(kind, world, seed));
    }

    private IBot MakeBot(BotKind kind, LevelWorld world, int seed)
    {
        switch (kind)
        {
            case BotKind.Simple:
                return new SimpleBot(world, input, seed);
            case BotKind.OneMistake:
                return new OneMistakeBot(world, input, seed);
            default:
                return new SmartBot(world, input);
        }
    }

    /// <summary>
    /// Plays the tutorial with the tutorial bot. It leaves the note that "restart" in the pause menu leaves,
    /// so the game skips the menu and the opening film.
    /// </summary>
    public IEnumerator PlayTutorial(float limitSeconds)
    {
        RestartNote.Leave();
        Result.Level = GameFiles.TutorialScene;
        Result.Tuning = SceneTuning.DefaultLabel;
        yield return Run(GameFiles.TutorialScene, GameFiles.TutorialLayout(), 0, limitSeconds, world => new TutorialBot(world, input));
    }

    private IEnumerator Run(string sceneName, LevelLayout layout, int seed, float limitSeconds, System.Func<LevelWorld, IBot> makeBot)
    {
        clock.Start();
        input = new FakeInput();
        SceneManager.sceneLoaded += TuneTheScene;
        SceneManager.LoadScene(sceneName);
        for (int i = 0; i < FramesToLoad; i++)
        {
            yield return null;
        }

        var world = new LevelWorld(layout);
        bot = makeBot(world);
        Result.Bot = bot.Name;
        recorder = new RunRecorder(world, Result);

        float wakeUpLimit = Time.time + WakeUpLimitSeconds;
        while (!recorder.HeroWokeUp && Time.time < wakeUpLimit)
        {
            yield return null;
        }
        float playFrom = Time.time + seed * SecondsOfDelayPerSeed;
        float playUntil = playFrom + limitSeconds;
        while (!Result.IsOver && Time.time < playUntil)
        {
            if (Time.time >= playFrom)
            {
                bot.Tick();
            }
            recorder.Tick();
            yield return null;
        }
        Result.BlockedSeconds = bot.Body.SecondsBlocked;
        if (Result.IsOver)
        {
            // The day is over. The run watches a little longer: nothing may happen to the hero after the end.
            float watchUntil = Time.time + SecondsAfterTheEnd;
            while (Time.time < watchUntil)
            {
                yield return null;
            }
        }
        CleanUp();
        yield return LeaveTheScene();
    }

    /// <summary>Gives back the clock and the input, and stops listening. Safe to call twice, so a test can call it when it fails.</summary>
    public void CleanUp()
    {
        SceneManager.sceneLoaded -= TuneTheScene;
        if (bot != null)
        {
            bot.Dispose();
            bot = null;
        }
        if (recorder != null)
        {
            recorder.Dispose();
            recorder = null;
        }
        if (input != null)
        {
            input.Dispose();
            input = null;
        }
        clock.Stop();
    }

    // Unity calls this when the scene's objects exist and before their first frame: the moment to change the numbers.
    private void TuneTheScene(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= TuneTheScene;
        if (tuning != null)
        {
            tuning.Apply();
        }
    }

    /// <summary>Swaps the level for an empty scene, so nothing of the level runs on into the next test.</summary>
    private static IEnumerator LeaveTheScene()
    {
        Scene level = SceneManager.GetActiveScene();
        Scene empty = SceneManager.CreateScene(EmptySceneName + " " + Time.frameCount);
        SceneManager.SetActiveScene(empty);
        yield return SceneManager.UnloadSceneAsync(level);
    }
}
