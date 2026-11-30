using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the pause window on the HUD: a dark sheet over the game, the word "Paused", three sliders for the quick settings
/// (sound, mouse speed, brightness) and three buttons (Resume, Restart, Main menu).
/// Positions are in pixels of the reference screen (1920 by 1080), measured from the middle of the screen.
/// </summary>
public static class PauseMenuBuilder
{
    private static readonly Color SheetColor = new Color(0f, 0f, 0f, 0.92f);
    private static readonly Color TitleColor = new Color(0.9f, 0.87f, 0.8f);
    private static readonly Color LabelColor = new Color(0.72f, 0.7f, 0.65f);
    private static readonly Color TrackColor = new Color(1f, 1f, 1f, 0.16f);
    private static readonly Color FillColor = new Color(0.95f, 0.78f, 0.45f);

    private static readonly Vector2 TrackSize = new Vector2(420f, 8f);
    private static readonly Vector2 HandleSize = new Vector2(14f, 30f);
    // A slider's label ends this far left of the middle, and its track starts a little right of it.
    private const float LabelRight = -40f;
    private const float TrackLeft = 0f;

    // Each slider: its label, the height of its row, and the lowest and highest value it can give.
    private const float SoundRow = 130f;
    private const float MouseRow = 60f;
    private const float BrightnessRow = -10f;
    private const float SlowestMouse = 0.3f;
    private const float FastestMouse = 3f;
    private const float DarkestBrightness = -1f;   // In stops of exposure: -1 is half as bright.
    private const float BrightestBrightness = 2f;  // +2 is four times as bright.

    public static void Build(GameObject hud, GameSettings settings, GameObject mainMenu, Font titleFont, Font smallFont)
    {
        Image sheet = MenuBuilder.AddImage(hud.transform, "Pause Window", null, SheetColor, Vector2.zero, Vector2.zero);
        sheet.rectTransform.anchorMin = Vector2.zero;
        sheet.rectTransform.anchorMax = Vector2.one;
        sheet.raycastTarget = true; // The sheet takes the clicks, so nothing behind the window can be pressed.
        Transform window = sheet.transform;

        MenuBuilder.AddText(window, "Title", titleFont, 76, TitleColor, new Vector2(0f, 290f), new Vector2(900f, 110f)).text = "Paused";

        Slider volume = AddSlider(window, "Sound", smallFont, SoundRow, 0f, 1f);
        Slider mouse = AddSlider(window, "Mouse speed", smallFont, MouseRow, SlowestMouse, FastestMouse);
        Slider brightness = AddSlider(window, "Brightness", smallFont, BrightnessRow, DarkestBrightness, BrightestBrightness);

        Button resume = MenuBuilder.AddButton(window, "Resume", smallFont, new Vector2(0f, -130f));
        Button restart = MenuBuilder.AddButton(window, "Restart", smallFont, new Vector2(0f, -200f));
        Button toMenu = MenuBuilder.AddButton(window, "Main menu", smallFont, new Vector2(0f, -270f));
        Text hint = MenuBuilder.AddText(window, "Hint", smallFont, 20, LabelColor, new Vector2(0f, -470f), new Vector2(900f, 36f));
        hint.text = "Esc   back to the game";

        // The script sits on the HUD and not on the window, because a script on a hidden object can't listen for Escape.
        PauseMenu pause = hud.AddComponent<PauseMenu>();
        SetupTools.SetField(pause, "settings", settings);
        SetupTools.SetField(pause, "window", sheet.gameObject);
        SetupTools.SetField(pause, "mainMenu", mainMenu);
        SetupTools.SetField(pause, "resumeButton", resume);
        SetupTools.SetField(pause, "restartButton", restart);
        SetupTools.SetField(pause, "mainMenuButton", toMenu);
        SetupTools.SetField(pause, "volumeSlider", volume);
        SetupTools.SetField(pause, "mouseSpeedSlider", mouse);
        SetupTools.SetField(pause, "brightnessSlider", brightness);
    }

    /// <summary>One row: a label on the left and a slider on the right. The slider is a thin track, the filled part, and a handle.</summary>
    private static Slider AddSlider(Transform parent, string label, Font font, float row, float lowest, float highest)
    {
        Text text = MenuBuilder.AddText(parent, label + " Label", font, 26, LabelColor, new Vector2(LabelRight - 200f, row), new Vector2(400f, 40f));
        text.alignment = TextAnchor.MiddleRight;
        text.text = label;

        // The slider's own rectangle is taller than the track, so it is easy to hit with the mouse.
        Image area = MenuBuilder.AddImage(parent, label + " Slider", null, Color.clear, new Vector2(TrackLeft + TrackSize.x / 2f, row), new Vector2(TrackSize.x, HandleSize.y));
        area.raycastTarget = true;
        MenuBuilder.AddImage(area.transform, "Track", null, TrackColor, Vector2.zero, TrackSize);

        // The slider stretches the fill from the left edge to the handle, and moves the handle inside its parent.
        RectTransform fillArea = Stretched(area.transform, "Fill Area");
        // The fill is as thin as the track: its area keeps the full width but only the track's height, in the middle.
        fillArea.anchorMin = new Vector2(0f, 0.5f);
        fillArea.anchorMax = new Vector2(1f, 0.5f);
        fillArea.sizeDelta = new Vector2(0f, TrackSize.y);
        Image fill = MenuBuilder.AddImage(fillArea, "Fill", null, FillColor, Vector2.zero, new Vector2(0f, TrackSize.y));
        RectTransform handleArea = Stretched(area.transform, "Handle Area");
        Image handle = MenuBuilder.AddImage(handleArea, "Handle", null, FillColor, Vector2.zero, HandleSize);

        Slider slider = area.gameObject.AddComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = lowest;
        slider.maxValue = highest;
        return slider;
    }

    /// <summary>An empty child that covers its whole parent.</summary>
    private static RectTransform Stretched(Transform parent, string name)
    {
        RectTransform rect = SetupTools.Child(parent, name).AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }
}
