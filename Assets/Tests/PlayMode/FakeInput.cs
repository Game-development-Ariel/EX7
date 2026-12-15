using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

/// <summary>
/// A keyboard and a mouse that the test holds instead of a person.
/// The game reads them like real devices, so a bot plays with the same keys as a player.
/// The game does not know they are fake.
/// </summary>
public class FakeInput : IDisposable
{
    private const string KeyboardName = "Bot Keyboard";
    private const string MouseName = "Bot Mouse";

    private readonly Keyboard keyboard;
    private readonly Mouse mouse;
    private readonly InputSettings settingsBefore;
    private readonly InputSettings settings;

    public FakeInput()
    {
        // The tests run without a window. These settings make the game read input also when it has no focus.
        settingsBefore = InputSystem.settings;
        settings = UnityEngine.Object.Instantiate(settingsBefore);
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings = settings;
        keyboard = InputSystem.AddDevice<Keyboard>(KeyboardName);
        mouse = InputSystem.AddDevice<Mouse>(MouseName);
    }

    /// <summary>Holds exactly these keys down from the next frame on. No keys means all keys are let go.</summary>
    public void Hold(params Key[] keys)
    {
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
    }

    /// <summary>Moves the mouse sideways by this many pixels in the next frame. A positive number is to the right.</summary>
    public void MoveMouse(float pixelsToTheRight)
    {
        InputSystem.QueueStateEvent(mouse, new MouseState { delta = new Vector2(pixelsToTheRight, 0f) });
    }

    /// <summary>Lets go of everything and takes the fake devices away.</summary>
    public void Dispose()
    {
        InputSystem.RemoveDevice(keyboard);
        InputSystem.RemoveDevice(mouse);
        // The settings from before can be gone by now (a new scene was loaded). Then the copy stays.
        if (settingsBefore != null)
        {
            InputSystem.settings = settingsBefore;
            UnityEngine.Object.Destroy(settings);
        }
    }
}
