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

    // The word "Paused" at the top of the window.
    private static readonly Vector2 TitlePosition = new Vector2(0f, 290f);
    private static readonly Vector2 TitleSize = new Vector2(900f, 110f);
    private const int TitleFontSize = 76;

    // The three buttons under the sliders, and the hint for the Escape key at the bottom of the screen.
    private static readonly Vector2 ResumeButtonPosition = new Vector2(0f, -130f);
    private static readonly Vector2 RestartButtonPosition = new Vector2(0f, -200f);
    private static readonly Vector2 MainMenuButtonPosition = new Vector2(0f, -270f);
    private static readonly Vector2 HintPosition = new Vector2(0f, -470f);
    private static readonly Vector2 HintSize = new Vector2(900f, 36f);
    private const int HintFontSize = 20;

    // A slider: a thin track, a handle that is taller than it, and a label to its left.
    private static readonly Vector2 TrackSize = new Vector2(420f, 8f);
    private static readonly Vector2 HandleSize = new Vector2(14f, 30f);
    private static readonly Vector2 LabelSize = new Vector2(400f, 40f);
    private const int LabelFontSize = 26;
    // The filled part gets no width of its own (the slider stretches it), only the track's height.
    private static readonly Vector2 FillSize = new Vector2(0f, TrackSize.y);
    // Anchors: (0, 0.5) is the middle of the parent's left edge, and (1, 0.5) the middle of its right edge.
    private static readonly Vector2 MiddleLeft = new Vector2(0f, 0.5f);
    private static readonly Vector2 MiddleRight = new Vector2(1f, 0.5f);
    // A slider's label ends this far left of the middle, and its track starts a little right of it.
    private const float LabelRight = -40f;
    private const float TrackLeft = 0f;

    // Each slider: its label, the height of its row, and the lowest and highest value it can give.
    private const float SoundRow = 130f;
    private const float MouseRow = 60f;
    private const float BrightnessRow = -10f;
    private const float SilentVolume = 0f;
    private const float FullVolume = 1f;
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

        MenuBuilder.AddText(window, "Title", titleFont, TitleFontSize, TitleColor, TitlePosition, TitleSize).text = "Paused";

        Slider volume = AddSlider(window, "Sound", smallFont, SoundRow, SilentVolume, FullVolume);
        Slider mouse = AddSlider(window, "Mouse speed", smallFont, MouseRow, SlowestMouse, FastestMouse);
        Slider brightness = AddSlider(window, "Brightness", smallFont, BrightnessRow, DarkestBrightness, BrightestBrightness);

        Button resume = MenuBuilder.AddButton(window, "Resume", smallFont, ResumeButtonPosition);
        Button restart = MenuBuilder.AddButton(window, "Restart", smallFont, RestartButtonPosition);
        Button toMenu = MenuBuilder.AddButton(window, "Main menu", smallFont, MainMenuButtonPosition);
        Text hint = MenuBuilder.AddText(window, "Hint", smallFont, HintFontSize, LabelColor, HintPosition, HintSize);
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
        Text text = MenuBuilder.AddText(parent, label + " Label", font, LabelFontSize, LabelColor, new Vector2(LabelRight - LabelSize.x * Proportions.Half, row), LabelSize);
        text.alignment = TextAnchor.MiddleRight;
        text.text = label;

        // The slider's own rectangle is taller than the track, so it is easy to hit with the mouse.
        Image area = MenuBuilder.AddImage(parent, label + " Slider", null, Color.clear, new Vector2(TrackLeft + TrackSize.x * Proportions.Half, row), new Vector2(TrackSize.x, HandleSize.y));
        area.raycastTarget = true;
        MenuBuilder.AddImage(area.transform, "Track", null, TrackColor, Vector2.zero, TrackSize);

        // The slider stretches the fill from the left edge to the handle, and moves the handle inside its parent.
        RectTransform fillArea = Stretched(area.transform, "Fill Area");
        // The fill is as thin as the track: its area keeps the full width but only the track's height, in the middle.
        fillArea.anchorMin = MiddleLeft;
        fillArea.anchorMax = MiddleRight;
        fillArea.sizeDelta = FillSize;
        Image fill = MenuBuilder.AddImage(fillArea, "Fill", null, FillColor, Vector2.zero, FillSize);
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
