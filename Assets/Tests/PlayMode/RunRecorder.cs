using System;
using UnityEngine;

/// <summary>
/// Writes down what happens in one run, by listening to the game's events: catches, prayers, bombings, the hope,
/// the end of the level. The game does not know it is listened to. The connection goes one way only: test to game.
/// </summary>
public class RunRecorder : IDisposable
{
    // Two guards who see the hero together raise the catch twice. Like the game's rule, catches this close count as one.
    private const float SecondsOneCatchLasts = 3f;

    private readonly LevelWorld world;
    private readonly GameEvent heroAwake = GameFiles.Event(GameFiles.HeroAwake);
    private readonly GameEvent playerCaught = GameFiles.Event(GameFiles.PlayerCaught);
    private readonly GameEvent levelWon = GameFiles.Event(GameFiles.LevelWon);
    private readonly GameEvent dayLost = GameFiles.Event(GameFiles.DayLost);
    private readonly GameEvent prayed = GameFiles.Event(GameFiles.Prayed);
    private readonly GameEvent powerOut = GameFiles.Event(GameFiles.PowerOut);
    private readonly GameEvent cellCheckComing = GameFiles.Event(GameFiles.CellCheckComing);
    private readonly GameEvent meterDug = GameFiles.Event(GameFiles.MeterDug);
    private readonly GameEvent taskDone = GameFiles.Event(GameFiles.TaskDone);

    private float startTime;
    private float lastCatchTime = float.NegativeInfinity;

    public RunRecorder(LevelWorld world, RunResult result)
    {
        this.world = world;
        Result = result;
        result.HopeAtStart = world.Hope.Current;
        result.LowestHope = world.Hope.Current;
        result.HighestHope = world.Hope.Current;
        startTime = Time.time;

        heroAwake.Subscribe(OnAwake);
        playerCaught.Subscribe(OnCaught);
        levelWon.Subscribe(OnWon);
        dayLost.Subscribe(OnDayLost);
        prayed.Subscribe(OnPrayed);
        powerOut.Subscribe(OnPowerOut);
        cellCheckComing.Subscribe(OnWarning);
        meterDug.Subscribe(OnMeterDug);
        taskDone.Subscribe(OnTaskDone);
        world.Hope.Changed += OnHopeChanged;
    }

    public RunResult Result { get; }

    /// <summary>True from the moment the hero woke up.</summary>
    public bool HeroWokeUp { get; private set; }

    /// <summary>Called every frame, for the numbers that have no event: the time, the lamp, digging in the dark.</summary>
    public void Tick()
    {
        if (Result.IsOver)
        {
            return;
        }
        Result.Seconds = Time.time - startTime;
        if (world.Lamp != null && world.Lamp.IsLit)
        {
            Result.LampSeconds += Time.deltaTime;
        }
        if (world.DigSite != null && world.DigSite.IsDigging && !world.Lamp.IsLit)
        {
            Result.DarkDigSeconds += Time.deltaTime;
        }
    }

    /// <summary>Stops listening. The event assets live longer than a scene, so every listener must be taken off.</summary>
    public void Dispose()
    {
        heroAwake.Unsubscribe(OnAwake);
        playerCaught.Unsubscribe(OnCaught);
        levelWon.Unsubscribe(OnWon);
        dayLost.Unsubscribe(OnDayLost);
        prayed.Unsubscribe(OnPrayed);
        powerOut.Unsubscribe(OnPowerOut);
        cellCheckComing.Unsubscribe(OnWarning);
        meterDug.Unsubscribe(OnMeterDug);
        taskDone.Unsubscribe(OnTaskDone);
        if (world.Hope != null)
        {
            world.Hope.Changed -= OnHopeChanged;
        }
        Result.HopeAtEnd = world.Hope != null ? world.Hope.Current : Result.HopeAtEnd;
        Result.BatteryLeft = world.Lamp != null ? world.Lamp.BatteryPart : 0f;
    }

    private void OnAwake()
    {
        HeroWokeUp = true;
        startTime = Time.time;
    }

    private void OnCaught()
    {
        CountIfAfterTheEnd();
        if (!Result.IsOver && Time.time >= lastCatchTime + SecondsOneCatchLasts)
        {
            lastCatchTime = Time.time;
            Result.Catches++;
        }
    }

    private void OnWon()
    {
        CountIfAfterTheEnd();
        Tick();
        Result.Won = true;
    }

    private void OnDayLost()
    {
        CountIfAfterTheEnd();
        Tick();
        Result.DayLost = true;
    }

    /// <summary>A day ends once. A catch, a win or a lost day after that is a bug of the game, and the tests look for it.</summary>
    private void CountIfAfterTheEnd()
    {
        if (Result.IsOver)
        {
            Result.EventsAfterTheEnd++;
        }
    }

    private void OnPrayed()
    {
        Result.Prayers++;
    }

    private void OnPowerOut()
    {
        Result.PowerCuts++;
    }

    private void OnWarning()
    {
        Result.CellCheckWarnings++;
    }

    private void OnMeterDug()
    {
        Result.MetersDug++;
    }

    private void OnTaskDone()
    {
        Result.TasksDone++;
    }

    private void OnHopeChanged()
    {
        int hope = world.Hope.Current;
        Result.LowestHope = Mathf.Min(Result.LowestHope, hope);
        Result.HighestHope = Mathf.Max(Result.HighestHope, hope);
        Result.HopeAtEnd = hope;
        if (hope <= 0)
        {
            Result.TimesHopeRanOut++;
        }
    }
}
