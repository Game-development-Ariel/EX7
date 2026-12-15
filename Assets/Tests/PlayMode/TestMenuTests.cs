using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>Tests of the test menu's actions: with them alone a level can be finished, and the hero can be put next to everything in it.</summary>
public class TestMenuTests
{
    private const int FramesToLoad = 2;
    private const float WakeUpLimitSeconds = 30f;
    private const int MostTasks = 10;

    // After an action the tasks and the stash need a few frames to notice it.
    private const int FramesToNotice = 3;

    // Next to a thing means no farther than this, in meters, along the floor.
    private const float NextTo = 2f;

    private readonly FastClock clock = new FastClock();

    [UnityTearDown]
    public IEnumerator LeaveTheLevel()
    {
        clock.Stop();
        // The next test starts with no level running.
        Scene level = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(SceneManager.CreateScene("After the Test Menu " + Time.frameCount));
        yield return SceneManager.UnloadSceneAsync(level);
    }

    [UnityTest]
    public IEnumerator EveryTaskCanBeFinishedFromTheMenu([Values(GameFiles.Easy, GameFiles.Medium, GameFiles.Hard)] string level)
    {
        yield return Open(level);
        var actions = new TestActions();
        for (int i = 0; i < MostTasks && actions.NextTask != null; i++)
        {
            actions.FinishNextTask();
            for (int frame = 0; frame < FramesToNotice; frame++)
            {
                yield return null;
            }
        }

        Assert.IsNull(actions.NextTask, "The menu should be able to finish every task of the level.");
    }

    [UnityTest]
    public IEnumerator TheHeroCanBePutNextToEveryThing([Values(GameFiles.Easy, GameFiles.Medium, GameFiles.Hard)] string level)
    {
        yield return Open(level);
        TestActions.LetGuardsCatch(false);
        var actions = new TestActions();
        Transform hero = Object.FindAnyObjectByType<FirstPersonMovement>().transform;
        List<Interactable> places = actions.Places();

        Assert.IsNotEmpty(places);
        foreach (Interactable place in places)
        {
            actions.PutHeroAt(place.transform.position);
            Vector3 away = hero.position - place.transform.position;
            away.y = 0f;
            Assert.LessOrEqual(away.magnitude, NextTo, "The hero should stand next to: " + place.name);
        }
    }

    [UnityTest]
    public IEnumerator TheBatteryCanBeFilled()
    {
        yield return Open(GameFiles.Hard);
        Lamp lamp = Object.FindAnyObjectByType<Lamp>();
        float full = lamp.SecondsLeft;
        TestActions.SetBattery(lamp, full / 2f);
        Assert.Less(lamp.SecondsLeft, full);

        new TestActions().FillBattery();

        Assert.AreEqual(full, lamp.SecondsLeft);
    }

    private IEnumerator Open(string level)
    {
        clock.Start();
        SceneManager.LoadScene(GameFiles.Level(level).sceneName);
        for (int i = 0; i < FramesToLoad; i++)
        {
            yield return null;
        }
        FirstPersonMovement movement = Object.FindAnyObjectByType<FirstPersonMovement>(FindObjectsInactive.Include);
        float limit = Time.time + WakeUpLimitSeconds;
        yield return new WaitUntil(() => movement.enabled || Time.time > limit);
        Assert.IsTrue(movement.enabled, "The hero should wake up.");
    }
}
