using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the HUD: the hope bar, the tutorial's keys box, the black of the closed eyes, the opening film's screen
/// and the hero's thoughts. The HUD only listens to the game's events. The game doesn't know it exists.
/// </summary>
public static class HudBuilder
{
    // The HUD is laid out for this screen size and scales with the real screen.
    private static readonly Vector2 ReferenceScreen = new Vector2(1920f, 1080f);

    private static readonly Color TextColor = new Color(0.86f, 0.84f, 0.78f);
    private static readonly Color QuietTextColor = new Color(0.86f, 0.84f, 0.78f, 0.6f);
    private static readonly Color HopeColor = new Color(0.95f, 0.78f, 0.45f);
    private static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.6f);

    // Anchors: (0,0) is the bottom left of the screen and (1,1) the top right.
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
    private static readonly Vector2 BottomRight = new Vector2(1f, 0f);
    private static readonly Vector2 MiddleLeft = new Vector2(0f, 0.5f);
    private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    private static readonly Vector2 TopRight = new Vector2(1f, 1f);

    // The lamp's battery is a cold white, and the markers of the guards are pale, so neither looks like hope.
    private static readonly Color BatteryColor = new Color(0.8f, 0.85f, 0.9f);
    private static readonly Color GuardMarkerColor = new Color(0.75f, 0.82f, 0.9f, 0.85f);

    // How long a level's caption stays, and the thought after being caught, in seconds.
    private const float CaptionSeconds = 4f;
    private const float CaughtThoughtSeconds = 4f;
    private const float StoryThoughtSeconds = 8f;

    public static void Build(GameObject game, GameObject hero, TutorialDirector director, OpeningFilm film, DangerMeter danger, FrozenDays days)
    {
        Hope hope = hero.GetComponent<Hope>();
        GameObject hud = NewCanvas();
        Font thoughtFont = ThoughtFont;
        Font titleFont = TitleFont;

        // The order here is the drawing order: what is created later is drawn on top.
        // The eyes' black and the opening cover the game's HUD, and the thoughts are above everything.
        BuildDangerEdges(hud, danger);
        BuildTunnelVision(hud, hope);
        BuildHopeBar(hud.transform, hope);
        Text reasonText = AddText(hud.transform, "Hope Reason", TopLeft, new Vector2(40f, -74f), new Vector2(700f, 34f), thoughtFont, 22, TextAnchor.MiddleLeft);
        reasonText.color = HopeColor;
        ThoughtLine reason = reasonText.gameObject.AddComponent<ThoughtLine>();
        SetupTools.SetField(reason, "text", reasonText);
        BuildTargetMarker(hud, "Target Marker", director, hero.transform, thoughtFont, HopeColor);
        GameObject keysBox = BuildKeysBox(hud.transform, thoughtFont, out Text keysText, out RectTransform movingArrow);
        BuildPrompt(hud, hero.GetComponent<Interactor>(), thoughtFont);
        BuildEyes(hud, null);
        OpeningBuilder.Build(hud, film, titleFont, thoughtFont);
        FrozenDaysView daysView = BuildDayScreen(hud, days, titleFont, thoughtFont);
        // After the tutorial the game goes on to the first level.
        BuildNextSceneHint(hud, game, thoughtFont, "Enter   continue to day 23", GameAssets.Levels[0].sceneName, false);

        Text thoughtText = AddText(hud.transform, "Thought", BottomCenter, new Vector2(0f, 150f), new Vector2(1400f, 130f), thoughtFont, 32, TextAnchor.MiddleCenter);
        // A soft dark copy behind the letters keeps them readable over a bright wall.
        Shadow shadow = thoughtText.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
        shadow.effectDistance = new Vector2(2f, -2f);
        ThoughtLine thoughts = hud.AddComponent<ThoughtLine>();
        SetupTools.SetField(thoughts, "text", thoughtText);
        AddThought(hud, thoughts, GameAssets.BottlePicked, "Water. Back to the mattress.", 5f);
        AddThought(hud, thoughts, GameAssets.PlayerCaught, "Back in the cell. Whatever I carried is gone.", 5f);
        AddThought(hud, thoughts, GameAssets.LevelWon, "Water. Day 5 is over, and I am still here.\nEighteen days later...", 8f);

        SetupTools.SetField(daysView, "thoughts", thoughts);
        SetupTools.SetField(daysView, "reason", reason);
        SetupTools.SetField(daysView, "keysBox", keysBox);
        SetupTools.SetField(daysView, "keysText", keysText);

        TutorialHint hint = hud.AddComponent<TutorialHint>();
        SetupTools.SetField(hint, "director", director);
        SetupTools.SetField(hint, "thoughts", thoughts);
        SetupTools.SetField(hint, "keysBox", keysBox);
        SetupTools.SetField(hint, "keysText", keysText);
        SetupTools.SetField(hint, "movingArrow", movingArrow);

        // The menu is built last, so it is drawn over everything else until the player begins.
        GameObject mainMenu = MenuBuilder.Build(hud, titleFont, thoughtFont);
        PauseMenuBuilder.Build(hud, game.GetComponent<GameSettings>(), mainMenu, titleFont, thoughtFont);

        PutOnTheUILayer(hud);
    }

    /// <summary>
    /// The HUD of a level: the danger edges, the narrow view of low hope, the hope bar with the reason of every change,
    /// the lamp's battery, the list of tasks, the markers (the next task, and the guards he hears), the words of the action key,
    /// the eyes, the level's caption, the hero's thoughts, and the pause window.
    /// A level has no main menu of its own: the pause window leads back to the tutorial's.
    /// </summary>
    public static void BuildForLevel(GameObject game, DangerMeter danger, LevelSettings level, LevelGame built)
    {
        GameObject hud = NewCanvas();
        Font font = ThoughtFont;
        BuildDangerEdges(hud, danger);
        BuildTunnelVision(hud, built.Hope);
        BuildHopeBar(hud.transform, built.Hope);
        BuildHopeReason(hud, built.Hope, font);
        BuildBatteryBar(hud, built.Lamp, font);
        BuildTaskList(hud, built, font);
        BuildMarkers(hud, level, built, font);
        BuildPrompt(hud, built.Hands, font);
        BuildEyes(hud, GameAssets.DayLost);

        // Created after the eyes, so the caption is drawn over the black while the eyes are still opening.
        Text captionText = AddText(hud.transform, "Caption", TopCenter, new Vector2(0f, -120f), new Vector2(1400f, 110f), TitleFont, 72, TextAnchor.MiddleCenter);
        ThoughtLine captionLine = captionText.gameObject.AddComponent<ThoughtLine>();
        SetupTools.SetField(captionLine, "text", captionText);
        AddThought(hud, captionLine, GameAssets.EyesOpen, level.caption, CaptionSeconds);

        ThoughtLine thoughts = BuildThoughtLine(hud, font);
        foreach (Object thinker in built.Thinkers)
        {
            SetupTools.SetField(thinker, "thoughts", thoughts);
        }
        AddThought(hud, thoughts, GameAssets.HeroAwake, level.openingThought, StoryThoughtSeconds);
        AddThought(hud, thoughts, GameAssets.PlayerCaught, "Back on the mattress. What I carried is gone.", CaughtThoughtSeconds);
        AddThought(hud, thoughts, GameAssets.PowerOut, "A blast, far above. The lights are out.\nThe cameras are blind for a moment.", CaughtThoughtSeconds);
        AddThought(hud, thoughts, GameAssets.CellCheckComing, "A chair scrapes in the guards' room.\nHe is coming to look into the cell.", StoryThoughtSeconds);
        AddThought(hud, thoughts, GameAssets.LevelWon, level.endThought, StoryThoughtSeconds);

        // The last level goes on to the ending by itself. The others wait for Enter.
        string hint = level.isLastLevel ? "" : "Enter   continue";
        BuildNextSceneHint(hud, game, font, hint, level.nextScene, level.isLastLevel);

        MenuBuilder.AddEventSystem();
        // Without a raycaster the canvas doesn't know which button of the pause window the mouse is over.
        hud.AddComponent<GraphicRaycaster>();
        PauseMenuBuilder.Build(hud, game.GetComponent<GameSettings>(), null, TitleFont, font);
        PutOnTheUILayer(hud);
    }

    /// <summary>The line of the hero's thoughts at the bottom of the screen, with a soft dark copy behind the letters.</summary>
    private static ThoughtLine BuildThoughtLine(GameObject hud, Font font)
    {
        Text thoughtText = AddText(hud.transform, "Thought", BottomCenter, new Vector2(0f, 150f), new Vector2(1500f, 170f), font, 32, TextAnchor.MiddleCenter);
        Shadow shadow = thoughtText.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
        shadow.effectDistance = new Vector2(2f, -2f);
        ThoughtLine thoughts = thoughtText.gameObject.AddComponent<ThoughtLine>();
        SetupTools.SetField(thoughts, "text", thoughtText);
        return thoughts;
    }

    /// <summary>The line next to the hope bar that says why the hope just changed.</summary>
    private static void BuildHopeReason(GameObject hud, Hope hope, Font font)
    {
        Text reasonText = AddText(hud.transform, "Hope Reason", TopLeft, new Vector2(40f, -74f), new Vector2(700f, 34f), font, 22, TextAnchor.MiddleLeft);
        reasonText.color = HopeColor;
        ThoughtLine line = reasonText.gameObject.AddComponent<ThoughtLine>();
        SetupTools.SetField(line, "text", reasonText);
        HopeReason reason = hud.AddComponent<HopeReason>();
        SetupTools.SetField(reason, "hope", hope);
        SetupTools.SetField(reason, "line", line);
    }

    /// <summary>The lamp's battery: a small bar under the hope bar, shown only on the last night.</summary>
    private static void BuildBatteryBar(GameObject hud, Lamp lamp, Font font)
    {
        Image back = AddImage(hud.transform, "Battery Bar", Color.white);
        back.sprite = Resources.Load<Sprite>("UI/BarBack");
        Place(back.rectTransform, TopLeft, new Vector2(40f, -118f), new Vector2(220f, 14f));
        Image fill = AddImage(back.transform, "Fill", BatteryColor);
        fill.sprite = Resources.Load<Sprite>("UI/BarFill");
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        Stretch(fill.rectTransform);
        Text label = AddText(back.transform, "Label", TopLeft, new Vector2(232f, 6f), new Vector2(200f, 26f), font, 20, TextAnchor.MiddleLeft);
        label.text = "lamp";
        label.color = QuietTextColor;

        BatteryBar bar = hud.AddComponent<BatteryBar>();
        SetupTools.SetField(bar, "lamp", lamp);
        SetupTools.SetField(bar, "bar", back.gameObject);
        SetupTools.SetField(bar, "fill", fill);
    }

    // The list of the day's tasks, in the top right corner: clear enough to read at a glance, quieter than the thoughts.
    private static readonly Vector2 TaskListSize = new Vector2(900f, 260f);
    private const int TaskListFontSize = 26;
    private static readonly Color TaskListColor = new Color(0.9f, 0.87f, 0.8f, 0.85f);
    private static readonly Color TaskListEdgeColor = new Color(0f, 0f, 0f, 0.7f);

    /// <summary>The list of the level's tasks at the top right, like the headings of the journal.</summary>
    private static void BuildTaskList(GameObject hud, LevelGame built, Font font)
    {
        Text text = AddText(hud.transform, "Tasks", TopRight, new Vector2(-40f, -36f), TaskListSize, font, TaskListFontSize, TextAnchor.UpperLeft);
        text.color = TaskListColor;
        text.lineSpacing = 1.2f;
        // A thin dark edge, so the list can be read over a lit wall too.
        Outline edge = text.gameObject.AddComponent<Outline>();
        edge.effectColor = TaskListEdgeColor;
        TaskList list = hud.AddComponent<TaskList>();
        SetupTools.SetField(list, "tasks", built.Tasks);
        SetupTools.SetField(list, "round", built.Round);
        SetupTools.SetField(list, "text", text);
    }

    /// <summary>
    /// The markers on the screen: one for the next task (only in a level that shows it), and one for every guard,
    /// shown while the hero listens. Under the keys line it says what the listening key is.
    /// </summary>
    private static void BuildMarkers(GameObject hud, LevelSettings level, LevelGame built, Font font)
    {
        if (level.showsTaskMarker)
        {
            TargetIndicator taskIndicator = BuildTargetMarker(hud, "Task Marker", null, built.Hero, font, HopeColor);
            TaskMarker marker = hud.AddComponent<TaskMarker>();
            SetupTools.SetField(marker, "tasks", built.Tasks);
            SetupTools.SetField(marker, "round", built.Round);
            SetupTools.SetField(marker, "indicator", taskIndicator);
            SetupTools.SetField(marker, "mattress", built.Mattress);
            SetupTools.SetField(marker, "carrier", built.Carrier);
        }

        var guardMarkers = new Object[built.Guards.Length];
        for (int i = 0; i < built.Guards.Length; i++)
        {
            guardMarkers[i] = BuildTargetMarker(hud, "Guard Marker " + (i + 1), null, built.Hero, font, GuardMarkerColor);
        }
        Text listeningLabel = AddText(hud.transform, "Listening", TopCenter, new Vector2(0f, -40f), new Vector2(600f, 36f), font, 24, TextAnchor.MiddleCenter);
        listeningLabel.text = ". . .  listening  . . .";
        listeningLabel.color = GuardMarkerColor;
        Text keys = AddText(hud.transform, "Keys", BottomLeft, new Vector2(40f, 36f), new Vector2(900f, 30f), font, 20, TextAnchor.MiddleLeft);
        keys.text = "SHIFT  stand and listen      E  use      ESC  pause";
        keys.color = QuietTextColor;

        ListenMarkers markers = hud.AddComponent<ListenMarkers>();
        SetupTools.SetField(markers, "listening", built.Listening);
        SetupTools.SetField(markers, "hero", built.Hero);
        SetupTools.SetArray(markers, "guards", built.Guards);
        SetupTools.SetArray(markers, "markers", guardMarkers);
        SetupTools.SetField(markers, "listeningLabel", listeningLabel.gameObject);
    }

    /// <summary>The words of the action key above the thoughts ("E  take the bread"), with a bar that fills while the key is held.</summary>
    private static void BuildPrompt(GameObject hud, Interactor hands, Font font)
    {
        RectTransform box = SetupTools.Child(hud.transform, "Action Prompt").AddComponent<RectTransform>();
        Place(box, BottomCenter, new Vector2(0f, 330f), new Vector2(900f, 70f));
        Text words = AddText(box, "Words", BottomCenter, new Vector2(0f, 26f), new Vector2(900f, 40f), font, 28, TextAnchor.MiddleCenter);
        words.color = HopeColor;
        Image back = AddImage(box, "Bar", Color.white);
        back.sprite = Resources.Load<Sprite>("UI/BarBack");
        Place(back.rectTransform, BottomCenter, Vector2.zero, new Vector2(300f, 12f));
        Image fill = AddImage(back.transform, "Fill", HopeColor);
        fill.sprite = Resources.Load<Sprite>("UI/BarFill");
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        Stretch(fill.rectTransform);

        InteractionPrompt prompt = hud.AddComponent<InteractionPrompt>();
        SetupTools.SetField(prompt, "interactor", hands);
        SetupTools.SetField(prompt, "box", box.gameObject);
        SetupTools.SetField(prompt, "words", words);
        SetupTools.SetField(prompt, "bar", back.gameObject);
        SetupTools.SetField(prompt, "barFill", fill);
    }

    private static Font ThoughtFont => Resources.Load<Font>("Fonts/CourierPrime");
    private static Font TitleFont => Resources.Load<Font>("Fonts/CrimsonText");

    /// <summary>A canvas that covers the screen and scales with it, laid out for the reference screen.</summary>
    private static GameObject NewCanvas()
    {
        var hud = new GameObject("HUD");
        Canvas canvas = hud.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = hud.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceScreen;
        // Half way between following the screen's width and its height.
        scaler.matchWidthOrHeight = 0.5f;
        return hud;
    }

    /// <summary>Everything on the HUD goes on the UI layer, as Unity does for a canvas made from the menu.</summary>
    private static void PutOnTheUILayer(GameObject hud)
    {
        foreach (Transform part in hud.GetComponentsInChildren<Transform>(true))
        {
            part.gameObject.layer = LayerMask.NameToLayer("UI");
        }
    }

    /// <summary>The dark edges that close in when a flashlight is on the hero.</summary>
    private static void BuildDangerEdges(GameObject hud, DangerMeter danger)
    {
        Image edges = AddImage(hud.transform, "Danger Edges", new Color(0.12f, 0f, 0f, 0f));
        edges.sprite = Resources.Load<Sprite>("UI/Vignette");
        Stretch(edges.rectTransform);
        DangerVignette vignette = hud.AddComponent<DangerVignette>();
        SetupTools.SetField(vignette, "danger", danger);
        SetupTools.SetField(vignette, "edges", edges);
    }

    /// <summary>
    /// A small marker on the screen for one place, with the distance under it. In the tutorial the director says where it
    /// points. In a level the director is null, and other scripts point it (the next task, a guard he hears).
    /// </summary>
    private static TargetIndicator BuildTargetMarker(GameObject hud, string name, TutorialDirector director, Transform hero, Font font, Color color)
    {
        RectTransform marker = SetupTools.Child(hud.transform, name).AddComponent<RectTransform>();
        Place(marker, Center, Vector2.zero, new Vector2(120f, 90f));
        marker.pivot = Center;

        Image arrow = AddImage(marker, "Arrow", color);
        arrow.sprite = Resources.Load<Sprite>("UI/Chevron");
        Place(arrow.rectTransform, Center, new Vector2(0f, 14f), new Vector2(46f, 46f));
        arrow.rectTransform.pivot = Center;

        Text distance = AddText(marker, "Distance", Center, new Vector2(0f, -26f), new Vector2(140f, 34f), font, 26, TextAnchor.MiddleCenter);
        distance.rectTransform.pivot = Center;
        distance.color = color;

        // Every marker has its own object, so a level can have several.
        TargetIndicator indicator = hud.AddComponent<TargetIndicator>();
        SetupTools.SetField(indicator, "director", director);
        SetupTools.SetField(indicator, "hero", hero);
        SetupTools.SetField(indicator, "marker", marker);
        SetupTools.SetField(indicator, "arrow", arrow.rectTransform);
        SetupTools.SetField(indicator, "distanceText", distance);
        return indicator;
    }

    /// <summary>The black screen between the frozen days, with the day's title ("Day 2") and a smaller line under it.</summary>
    private static FrozenDaysView BuildDayScreen(GameObject hud, FrozenDays days, Font titleFont, Font smallFont)
    {
        Image black = AddImage(hud.transform, "Day Black", new Color(0f, 0f, 0f, 0f));
        Stretch(black.rectTransform);
        Text day = AddText(hud.transform, "Day Title", Center, new Vector2(0f, 60f), new Vector2(900f, 130f), titleFont, 86, TextAnchor.MiddleCenter);
        day.rectTransform.pivot = Center;
        Text place = AddText(hud.transform, "Stage Name", Center, new Vector2(0f, -30f), new Vector2(900f, 50f), smallFont, 26, TextAnchor.MiddleCenter);
        place.rectTransform.pivot = Center;
        // Both start invisible. FrozenDaysView fades them with the black.
        day.color = new Color(TextColor.r, TextColor.g, TextColor.b, 0f);
        place.color = new Color(TextColor.r, TextColor.g, TextColor.b, 0f);

        FrozenDaysView view = hud.AddComponent<FrozenDaysView>();
        SetupTools.SetField(view, "days", days);
        SetupTools.SetField(view, "black", black);
        SetupTools.SetField(view, "title", day);
        SetupTools.SetField(view, "subtitle", place);
        return view;
    }

    /// <summary>The narrow view of a hero with little hope: dark edges that close in, and a darkness over everything.</summary>
    private static void BuildTunnelVision(GameObject hud, Hope hope)
    {
        RectTransform circle = SetupTools.Child(hud.transform, "Tunnel Vision").AddComponent<RectTransform>();
        Stretch(circle);
        // Two copies of the dark-edges picture, one over the other, make the edges fully black.
        for (int i = 0; i < 2; i++)
        {
            Image edges = AddImage(circle, "Edges " + i, Color.black);
            edges.sprite = Resources.Load<Sprite>("UI/Vignette");
            Stretch(edges.rectTransform);
        }
        Image darkness = AddImage(hud.transform, "Low Hope Darkness", new Color(0f, 0f, 0f, 0f));
        Stretch(darkness.rectTransform);

        TunnelVision vision = hud.AddComponent<TunnelVision>();
        SetupTools.SetField(vision, "hope", hope);
        SetupTools.SetField(vision, "circle", circle);
        SetupTools.SetField(vision, "darkness", darkness);
    }

    /// <summary>
    /// What comes after the stage is won: a line that offers to go on, a few seconds after the end, and the key that does it.
    /// A stage that goes on by itself (the last level) shows no line.
    /// </summary>
    private static void BuildNextSceneHint(GameObject hud, GameObject game, Font font, string hintText, string nextScene, bool goesOnByItself)
    {
        Text hint = AddText(hud.transform, "Next Hint", BottomCenter, new Vector2(0f, 70f), new Vector2(800f, 40f), font, 24, TextAnchor.MiddleCenter);
        hint.text = hintText;
        hint.color = QuietTextColor;
        NextSceneKey next = game.AddComponent<NextSceneKey>();
        SetupTools.SetField(next, "levelWon", GameAssets.LevelWon);
        SetupTools.SetField(next, "hint", hint.gameObject);
        SetupTools.SetText(next, "nextScene", nextScene);
        SetupTools.SetFlag(next, "goesOnByItself", goesOnByItself);
    }

    private static void BuildHopeBar(Transform hud, Hope hope)
    {
        Image back = AddImage(hud, "Hope Bar", Color.white);
        back.sprite = Resources.Load<Sprite>("UI/BarBack");
        Place(back.rectTransform, TopLeft, new Vector2(40f, -40f), new Vector2(360f, 22f));

        Image fill = AddImage(back.transform, "Fill", HopeColor);
        fill.sprite = Resources.Load<Sprite>("UI/BarFill");
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        Stretch(fill.rectTransform);

        HopeBar bar = back.gameObject.AddComponent<HopeBar>();
        SetupTools.SetField(bar, "hope", hope);
        SetupTools.SetField(bar, "fill", fill);
    }

    /// <summary>The box at the bottom left with the keys of the current tutorial step, and a small arrow that moves.</summary>
    private static GameObject BuildKeysBox(Transform hud, Font font, out Text keysText, out RectTransform movingArrow)
    {
        Image box = AddImage(hud, "Keys Box", PanelColor);
        Place(box.rectTransform, BottomLeft, new Vector2(40f, 40f), new Vector2(760f, 64f));

        Image arrow = AddImage(box.transform, "Moving Arrow", HopeColor);
        arrow.sprite = Resources.Load<Sprite>("UI/Chevron");
        Place(arrow.rectTransform, MiddleLeft, new Vector2(18f, 0f), new Vector2(28f, 28f));
        movingArrow = arrow.rectTransform;

        keysText = AddText(box.transform, "Keys", MiddleLeft, new Vector2(70f, 0f), new Vector2(680f, 50f), font, 26, TextAnchor.MiddleLeft);
        return box.gameObject;
    }

    private static void BuildEyes(GameObject hud, GameEvent dayLost)
    {
        // The eyes start shut: the black is fully there until the opening film ends.
        Image black = AddImage(hud.transform, "Eyes", Color.black);
        Stretch(black.rectTransform);
        EyesOpening eyes = hud.AddComponent<EyesOpening>();
        SetupTools.SetField(eyes, "black", black);
        SetupTools.SetField(eyes, "openingFinished", GameAssets.OpeningFinished);
        SetupTools.SetField(eyes, "eyesOpen", GameAssets.EyesOpen);
        SetupTools.SetField(eyes, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(eyes, "heroRecovered", GameAssets.HeroRecovered);
        SetupTools.SetField(eyes, "levelWon", GameAssets.LevelWon);
        // Only a level can lose its day. The tutorial passes null.
        SetupTools.SetField(eyes, "dayLost", dayLost);

        // The eyes close, stay shut and open again: the shut part is what is left of the blows after the closing.
        var eyesFields = new UnityEditor.SerializedObject(eyes);
        float closing = eyesFields.FindProperty("secondsToClose").floatValue;
        float blows = GameAssets.Sound(GameAssets.BeatingSound).length;
        eyesFields.FindProperty("blackSecondsWhenCaught").floatValue = Mathf.Max(0f, blows - closing);
        eyesFields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AddThought(GameObject hud, ThoughtLine line, GameEvent gameEvent, string thought, float seconds)
    {
        ThoughtOnEvent onEvent = hud.AddComponent<ThoughtOnEvent>();
        SetupTools.SetField(onEvent, "gameEvent", gameEvent);
        SetupTools.SetField(onEvent, "line", line);
        var fields = new SerializedObject(onEvent);
        fields.FindProperty("thought").stringValue = thought;
        fields.FindProperty("seconds").floatValue = seconds;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Image AddImage(Transform parent, string name, Color color)
    {
        Image image = SetupTools.Child(parent, name).AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false; // Nothing on the HUD is clicked.
        return image;
    }

    private static Text AddText(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Font font, int fontSize, TextAnchor alignment)
    {
        Text text = SetupTools.Child(parent, name).AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = TextColor;
        text.raycastTarget = false;
        Place(text.rectTransform, anchor, position, size);
        return text;
    }

    /// <summary>Puts a UI rectangle at a distance from an anchor point of its parent. The pivot is the same point of the rectangle.</summary>
    private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    /// <summary>Makes a UI rectangle cover its whole parent.</summary>
    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
