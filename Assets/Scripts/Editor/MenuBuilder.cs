using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Builds the main menu on the HUD: a black screen with a weak, trembling glow like a far bulb, the game's name,
/// the buttons (Begin, one button for every level, How to play) and a second page with the keys.
/// The buttons are plain words that light up when chosen. Begin plays the opening and the tutorial in this scene,
/// and a level's button opens that level's scene, so every level can be chosen and tested from the first screen.
/// Positions are in pixels of the reference screen (1920 by 1080), measured from the middle of the screen.
/// </summary>
public static class MenuBuilder
{
    private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

    private static readonly Color TitleColor = new Color(0.9f, 0.87f, 0.8f);
    private static readonly Color QuietColor = new Color(0.86f, 0.84f, 0.78f, 0.5f);
    private static readonly Color GlowColor = new Color(1f, 0.72f, 0.42f, 0.2f);

    // A button's words in its three states: waiting, chosen (mouse over it or reached with the arrow keys), and being pressed.
    private static readonly Color ButtonWaiting = new Color(0.62f, 0.6f, 0.56f);
    private static readonly Color ButtonChosen = new Color(1f, 0.85f, 0.55f);
    private static readonly Color ButtonPressed = new Color(1f, 0.95f, 0.8f);
    private static readonly Vector2 ButtonSize = new Vector2(520f, 64f);
    private const float ButtonFadeSeconds = 0.12f;

    private const string Title = "Light in the Tunnel";
    private const string Subtitle = "T H E   F I R S T   D A Y S";
    private const string Warning = "This game deals with captivity and violence.";
    private const string Keys =
        "MOUSE      look around\n" +
        "W A S D    walk\n" +
        "E          use what is in front of you. Hold it to dig or to pray\n" +
        "SHIFT      stand still and listen for the guards\n" +
        "ENTER      skip the opening, and go on after a day\n" +
        "ESC        pause\n\n" +
        "Do the tasks of the day, and come back to the mattress.\n" +
        "Stay out of the light of the guards and the cameras.\n" +
        "On the mattress you are safe. In a quiet corner you can pray.\n" +
        "Hope keeps you moving. Do not let it run out.";

    // The buttons of the first page, from the top down, this far apart.
    private const float FirstButtonY = -40f;
    private const float ButtonSpacing = 70f;

    public static GameObject Build(GameObject hud, Font titleFont, Font smallFont)
    {
        AddEventSystem();
        // Without a raycaster the canvas doesn't know which button the mouse is over.
        hud.AddComponent<GraphicRaycaster>();

        Image background = AddImage(hud.transform, "Main Menu", null, Color.black, Vector2.zero, Vector2.zero);
        background.rectTransform.anchorMin = Vector2.zero;
        background.rectTransform.anchorMax = Vector2.one;
        // The background takes the clicks, so nothing behind the menu can be pressed.
        background.raycastTarget = true;
        CanvasGroup group = background.gameObject.AddComponent<CanvasGroup>();

        Image glow = AddImage(background.transform, "Glow", Resources.Load<Sprite>("UI/Glow"), GlowColor, new Vector2(0f, 230f), Vector2.one * 1500f);
        glow.gameObject.AddComponent<ImageFlicker>();

        Transform first = SetupTools.Child(background.transform, "First Page").AddComponent<RectTransform>();
        AddText(first, "Title", titleFont, 104, TitleColor, new Vector2(0f, 190f), new Vector2(1600f, 160f)).text = Title;
        AddText(first, "Subtitle", smallFont, 24, QuietColor, new Vector2(0f, 95f), new Vector2(1200f, 40f)).text = Subtitle;
        float y = FirstButtonY;
        Button begin = AddButton(first, "Begin", smallFont, new Vector2(0f, y));
        foreach (LevelSettings level in GameAssets.Levels)
        {
            y -= ButtonSpacing;
            Button button = AddButton(first, level.menuLabel, smallFont, new Vector2(0f, y));
            var fields = new UnityEditor.SerializedObject(button.gameObject.AddComponent<LoadSceneButton>());
            fields.FindProperty("sceneName").stringValue = level.sceneName;
            fields.ApplyModifiedPropertiesWithoutUndo();
        }
        y -= ButtonSpacing;
        Button howTo = AddButton(first, "How to play", smallFont, new Vector2(0f, y));
        AddText(first, "Warning", smallFont, 20, QuietColor, new Vector2(0f, -470f), new Vector2(1400f, 36f)).text = Warning;

        Transform second = SetupTools.Child(background.transform, "How to Play Page").AddComponent<RectTransform>();
        AddText(second, "Heading", titleFont, 60, TitleColor, new Vector2(0f, 300f), new Vector2(1200f, 90f)).text = "How to play";
        Text keys = AddText(second, "Keys", smallFont, 26, TitleColor, new Vector2(0f, 10f), new Vector2(1300f, 480f));
        keys.alignment = TextAnchor.MiddleLeft;
        keys.lineSpacing = 1.25f;
        keys.text = Keys;
        Button back = AddButton(second, "Back", smallFont, new Vector2(0f, -300f));

        MainMenu menu = background.gameObject.AddComponent<MainMenu>();
        SetupTools.SetField(menu, "gameStarted", GameAssets.GameStarted);
        SetupTools.SetField(menu, "menu", group);
        SetupTools.SetField(menu, "firstPage", first.gameObject);
        SetupTools.SetField(menu, "beginButton", begin);
        SetupTools.SetField(menu, "howToPlayButton", howTo);
        SetupTools.SetField(menu, "howToPlayPage", second.gameObject);
        SetupTools.SetField(menu, "backButton", back);
        return background.gameObject;
    }

    /// <summary>The object that sends mouse and keyboard input to the buttons. A scene needs exactly one.</summary>
    public static void AddEventSystem()
    {
        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }

    /// <summary>A button that is only words. The words change color when the button is chosen and when it is pressed.</summary>
    public static Button AddButton(Transform parent, string label, Font font, Vector2 position)
    {
        Text text = AddText(parent, label + " Button", font, 34, Color.white, position, ButtonSize);
        text.text = label;
        text.raycastTarget = true; // The words themselves are what the mouse clicks.

        Button button = text.gameObject.AddComponent<Button>();
        button.targetGraphic = text;
        ColorBlock colors = button.colors;
        colors.normalColor = ButtonWaiting;
        colors.highlightedColor = ButtonChosen;
        colors.selectedColor = ButtonChosen;
        colors.pressedColor = ButtonPressed;
        colors.fadeDuration = ButtonFadeSeconds;
        button.colors = colors;
        return button;
    }

    public static Image AddImage(Transform parent, string name, Sprite sprite, Color color, Vector2 position, Vector2 size)
    {
        Image image = SetupTools.Child(parent, name).AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        Place(image.rectTransform, position, size);
        return image;
    }

    public static Text AddText(Transform parent, string name, Font font, int fontSize, Color color, Vector2 position, Vector2 size)
    {
        Text text = SetupTools.Child(parent, name).AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.raycastTarget = false;
        Place(text.rectTransform, position, size);
        return text;
    }

    public static void Place(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = Middle;
        rect.anchorMax = Middle;
        rect.pivot = Middle;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
