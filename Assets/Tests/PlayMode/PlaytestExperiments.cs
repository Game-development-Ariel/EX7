using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>
/// The experiments that answer the questions in docs/playtest-questions.md. Each one plays a level several times
/// with a few values of one number, and writes a table of what happened to the folder PlaytestResults (next to Assets).
/// They are slow and they do not judge the game, so they are not part of the regular tests: they run only when asked for,
/// by the category "Experiment". They assert only that the runs made sense.
/// </summary>
[Category("Experiment")]
[Explicit("Slow. Run with the category Experiment.")]
public class PlaytestExperiments
{
    // An experiment plays many runs. This is the most real time one of them may take, in milliseconds.
    private const int ExperimentLimitMilliseconds = 3600000;

    // The most game seconds a bot gets for one run.
    private const float RunLimitSeconds = 600f;

    // How many runs each value gets. Each run starts at another moment of the guards' rounds.
    private const int RunsPerValue = 3;
    private const int RunsPerSlowValue = 2;

    // With the default camera the smart bot can't cross the junction of the medium and the hard level (question 3).
    // The experiments that ask about something else on these levels use this narrow cone, in degrees, so the bot can play.
    private const float NarrowCone = 30f;

    // With the default cell check the smart bot has no time to dig (question 5). The digging experiment uses this long wait
    // of the checking guard, in seconds, so there is digging to measure.
    private const float LongCellCheckWait = 120f;

    // The names of the number fields the experiments change, as they are written in the game's scripts.
    private const string HopeLostPerMinuteField = "hopeLostPerMinute";
    private const string HopeLostWhenCaughtField = "hopeLostWhenCaught";
    private const string SecondsBetweenBombingsField = "secondsBetween";
    private const string SecondsOfDarknessField = "secondsOfDarkness";
    private const string WarningSecondsField = "warningSeconds";
    private const string DigSecondsPerMeterField = "secondsPerMeter";

    private static readonly float[] HopeLostPerMinuteValues = { 3f, 5f, 7f, 10f };
    private static readonly float[] HopeLostWhenCaughtValues = { 5f, 10f, 20f };
    private static readonly float[] EasyConeValues = { 45f, 60f, 75f };
    private static readonly float[] MediumConeValues = { 30f, 40f, 50f, 60f };
    private static readonly float[] SecondsWithoutPowerValues = { 5f, 8f, 12f };
    private static readonly float[] SecondsBetweenBombingsValues = { 90f, 45f };
    private static readonly float[] WarningSecondsValues = { 14f, 30f };
    private static readonly float[] CellCheckWaitValues = { 60f, 120f };
    private static readonly float[] DigSecondsPerMeterValues = { 3f, 6f, 9f };

    private LevelRun run;

    [TearDown]
    public void CleanUp()
    {
        run?.CleanUp();
        run = null;
    }

    /// <summary>Question 1: how fast may the hope fall by itself, before a careful player loses a day he played well?</summary>
    [UnityTest]
    [Timeout(ExperimentLimitMilliseconds)]
    public IEnumerator Q1_HopeLostPerMinute()
    {
        var table = new ResultsTable("q1-hope-lost-per-minute");
        foreach (float value in HopeLostPerMinuteValues)
        {
            for (int seed = 0; seed < RunsPerValue; seed++)
            {
                yield return Measure(table, GameFiles.Easy, LevelRun.BotKind.Smart, seed, new SceneTuning().Set<HopeDrain>(HopeLostPerMinuteField, value));
            }
            for (int seed = 0; seed < RunsPerSlowValue; seed++)
            {
                SceneTuning tuning = new SceneTuning().Set<HopeDrain>(HopeLostPerMinuteField, value).SetCameraCone(NarrowCone);
                yield return Measure(table, GameFiles.Medium, LevelRun.BotKind.Smart, seed, tuning);
            }
        }
        Finish(table);
    }

    /// <summary>Question 2: what does a catch cost, and how many mistakes does a day forgive?</summary>
    [UnityTest]
    [Timeout(ExperimentLimitMilliseconds)]
    public IEnumerator Q2_HopeLostWhenCaught()
    {
        var table = new ResultsTable("q2-hope-lost-when-caught");
        foreach (float value in HopeLostWhenCaughtValues)
        {
            for (int seed = 0; seed < RunsPerValue; seed++)
            {
                yield return Measure(table, GameFiles.Easy, LevelRun.BotKind.Simple, seed, new SceneTuning().Set<LevelRound>(HopeLostWhenCaughtField, value));
            }
            for (int seed = 0; seed < RunsPerValue; seed++)
            {
                yield return Measure(table, GameFiles.Easy, LevelRun.BotKind.OneMistake, seed, new SceneTuning().Set<LevelRound>(HopeLostWhenCaughtField, value));
            }
        }
        // The same careless bot on the other levels, with their own default price.
        foreach (string level in new[] { GameFiles.Medium, GameFiles.Hard })
        {
            for (int seed = 0; seed < RunsPerValue; seed++)
            {
                yield return Measure(table, level, LevelRun.BotKind.Simple, seed, null);
            }
        }
        Finish(table);
    }

    /// <summary>Question 3: how wide may the camera's cone be, before the junction can't be crossed in the dark?</summary>
    [UnityTest]
    [Timeout(ExperimentLimitMilliseconds)]
    public IEnumerator Q3_CameraCone()
    {
        var table = new ResultsTable("q3-camera-cone");
        foreach (float value in EasyConeValues)
        {
            for (int seed = 0; seed < RunsPerSlowValue; seed++)
            {
                yield return Measure(table, GameFiles.Easy, LevelRun.BotKind.Smart, seed, new SceneTuning().SetCameraCone(value));
            }
        }
        foreach (float value in MediumConeValues)
        {
            for (int seed = 0; seed < RunsPerSlowValue; seed++)
            {
                yield return Measure(table, GameFiles.Medium, LevelRun.BotKind.Smart, seed, new SceneTuning().SetCameraCone(value));
            }
        }
        Finish(table);
    }

    /// <summary>Question 4: is the power cut after a bombing long enough, and often enough, to be the way across the junction?</summary>
    [UnityTest]
    [Timeout(ExperimentLimitMilliseconds)]
    public IEnumerator Q4_PowerCut()
    {
        var table = new ResultsTable("q4-power-cut");
        foreach (float between in SecondsBetweenBombingsValues)
        {
            foreach (float dark in SecondsWithoutPowerValues)
            {
                for (int seed = 0; seed < RunsPerSlowValue; seed++)
                {
                    SceneTuning tuning = new SceneTuning().Set<Bombing>(SecondsBetweenBombingsField, between).Set<Bombing>(SecondsOfDarknessField, dark);
                    yield return Measure(table, GameFiles.Medium, LevelRun.BotKind.Smart, seed, tuning);
                }
            }
        }
        Finish(table);
    }

    /// <summary>Question 5: how long before the cell check must the warning come, and how often may the guard check?</summary>
    [UnityTest]
    [Timeout(ExperimentLimitMilliseconds)]
    public IEnumerator Q5_CellCheck()
    {
        var table = new ResultsTable("q5-cell-check");
        foreach (float value in WarningSecondsValues)
        {
            for (int seed = 0; seed < RunsPerSlowValue; seed++)
            {
                SceneTuning tuning = new SceneTuning().Set<CellCheck>(WarningSecondsField, value).SetCameraCone(NarrowCone);
                yield return Measure(table, GameFiles.Hard, LevelRun.BotKind.Smart, seed, tuning);
            }
        }
        foreach (float value in CellCheckWaitValues)
        {
            for (int seed = 0; seed < RunsPerSlowValue; seed++)
            {
                SceneTuning tuning = new SceneTuning().SetCellCheckWait(value).SetCameraCone(NarrowCone);
                yield return Measure(table, GameFiles.Hard, LevelRun.BotKind.Smart, seed, tuning);
            }
        }
        Finish(table);
    }

    /// <summary>Question 6: how long may a meter of digging take? The same runs show how much of the lamp's battery the night uses.</summary>
    [UnityTest]
    [Timeout(ExperimentLimitMilliseconds)]
    public IEnumerator Q6_DigSecondsPerMeter()
    {
        var table = new ResultsTable("q6-dig-seconds-per-meter");
        foreach (float value in DigSecondsPerMeterValues)
        {
            for (int seed = 0; seed < RunsPerSlowValue; seed++)
            {
                SceneTuning tuning = new SceneTuning().Set<DigSite>(DigSecondsPerMeterField, value).SetCellCheckWait(LongCellCheckWait).SetCameraCone(NarrowCone);
                yield return Measure(table, GameFiles.Hard, LevelRun.BotKind.Smart, seed, tuning);
            }
        }
        Finish(table);
    }

    /// <summary>Plays one run and adds its numbers to the table.</summary>
    private IEnumerator Measure(ResultsTable table, string level, LevelRun.BotKind bot, int seed, SceneTuning tuning)
    {
        run?.CleanUp();
        run = new LevelRun();
        yield return run.Play(level, bot, tuning, seed, RunLimitSeconds);
        table.Add(run.Result);
    }

    /// <summary>Writes the table, and checks only that the runs made sense. The numbers themselves are for people to read.</summary>
    private static void Finish(ResultsTable table)
    {
        table.Write();
        Assert.Greater(table.Rows.Count, 0);
        foreach (RunResult row in table.Rows)
        {
            Assert.Greater(row.Seconds, 0f, "A run should take time.");
            Assert.GreaterOrEqual(row.LowestHope, 0, "The hope should never go below zero.");
            Assert.IsFalse(row.Won && row.DayLost, "A day can't be both won and lost.");
            Assert.AreEqual(0, row.EventsAfterTheEnd, "Nothing should happen to the hero after the end of the day.");
        }
    }
}
