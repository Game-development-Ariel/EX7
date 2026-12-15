using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the scene of the ending film from code. The scene is only a screen: a camera that shows black, and a canvas with the layers
/// of the film, from far to near: the night sky and its stars, the two hands and the black, the wall with a mark for every day
/// and the counter, the sunrise of the release, and the words on top.
/// Positions are in pixels of the reference screen (1920 by 1080), measured from the middle of the screen.
/// Run Tools > Tunnel > Build Ending Scene to build it again.
/// </summary>
public static class EndingBuilder
{
    public const string ScenePath = "Assets/Scenes/Ending.unity";
    public const string SceneName = "Ending";

    // The screen is laid out for this size and scales with the real screen.
    private static readonly Vector2 ReferenceScreen = new Vector2(1920f, 1080f);
    // The canvas follows the screen's width and its height equally: half way between the two.
    private const float MatchWidthAndHeight = 0.5f;

    private const string TitleFontPath = "Fonts/CrimsonText";
    private const string SmallFontPath = "Fonts/CourierPrime";

    // ---------------------------------------------------------------- the words

    // Psalms 118:5, in Hebrew: "From the narrow place I called to God. He answered me in the open."
    private const string Verse = "מן המצר קראתי י-ה\nענני במרחב י-ה";
    private const string VerseSource = "תהלים קיח, ה";
    // The font of the verse. The other fonts have no Hebrew letters.
    private const string VerseFontPath = "Fonts/DavidLibre";
    private const string CatchLine = "He saw the stars. Then they pulled him back.";
    private const string Message = "After 738 days in captivity,\nhe was released in a hostage deal.";
    private const string MenuHint = "Enter   main menu";

    // The quiet words under the counter, in the order they appear.
    private static readonly string[] CountWords = { "patience", "one more day", "they have not forgotten", "one more day" };

    // The count: from the day the hero saw the stars to the day he was released.
    private const int FirstDay = 141;
    private const int LastDay = 738;

    // ---------------------------------------------------------------- the times, in seconds from the start of a part

    // The verse comes when the sky is almost fully there, and leaves before the hands come (the stars last 12 seconds).
    private const float VerseAt = 4f;
    private const float VerseUntil = 10.5f;

    // The line of the catch comes when the screen is nearly black, and leaves before the wall appears (the catch lasts 7 seconds).
    private const float CatchLineAt = 2.5f;
    private const float CatchLineUntil = 5.5f;

    // The first quiet word comes a second after the counter starts to move, and every word has its own stretch of the count.
    private const float FirstWordAt = 3f;
    private const float SecondsBetweenWords = 7.5f;
    private const float SecondsAWordStays = 4.5f;

    // The message comes when the night color has covered the screen. The hint, and the key, come when the message was read.
    private const float MessageAt = 4f;
    private const float MenuHintAt = 8f;
    // A line whose hiding second is 0 never leaves.
    private const float NeverHides = 0f;

    // ---------------------------------------------------------------- the places of the words

    // The verse in the middle of the sky, and its source under it.
    private static readonly Vector2 VersePosition = new Vector2(0f, 40f);
    private static readonly Vector2 VerseSize = new Vector2(1500f, 220f);
    private const int VerseFontSize = 54;
    private static readonly Vector2 VerseSourcePosition = new Vector2(0f, -110f);
    private static readonly Vector2 VerseSourceSize = new Vector2(800f, 40f);
    private const int VerseSourceFontSize = 24;

    // The line of the catch, in the middle of the black screen.
    private static readonly Vector2 CatchLineSize = new Vector2(1500f, 120f);
    private const int CatchLineFontSize = 46;

    // The message of the release, and the hint for the key at the bottom of the screen.
    private static readonly Vector2 MessagePosition = new Vector2(0f, 40f);
    private static readonly Vector2 MessageSize = new Vector2(1500f, 240f);
    private const int MessageFontSize = 56;
    private static readonly Vector2 MenuHintPosition = new Vector2(0f, -440f);
    private static readonly Vector2 MenuHintSize = new Vector2(800f, 40f);
    private const int MenuHintFontSize = 22;

    // ---------------------------------------------------------------- the colors

    private static readonly Color NightColor = new Color(0.02f, 0.03f, 0.09f);
    private static readonly Color StarColor = new Color(1f, 0.97f, 0.9f);
    private static readonly Color TextColor = new Color(0.9f, 0.87f, 0.8f);
    private static readonly Color QuietTextColor = new Color(0.86f, 0.84f, 0.78f, 0.6f);
    private static readonly Color MessageColor = new Color(0.98f, 0.95f, 0.88f);
    private static readonly Color TextShadowColor = new Color(0f, 0f, 0f, 0.55f);
    private static readonly Vector2 TextShadowDistance = new Vector2(2f, -2f);

    // The wall is the tunnel's concrete, darkened, as if a weak bulb lights it.
    private static readonly Color WallColor = new Color(0.3f, 0.29f, 0.28f);
    private static readonly Color MarkColor = new Color(0.85f, 0.82f, 0.75f, 0.45f);
    // A soft dark patch behind the counter, so the number is readable over the marks.
    private static readonly Color CounterShadeColor = new Color(0f, 0f, 0f, 0.9f);

    // ---------------------------------------------------------------- the sky

    // The sky is bigger than the screen, so it also covers a screen that is wider or taller than the reference screen.
    private static readonly Vector2 SkySize = new Vector2(3200f, 1500f);

    // The same seed every time, so the stars are in the same places after every rebuild.
    private const int StarSeed = 738;
    private const int StarCount = 240;
    // The star's picture is a soft glow, so its bright middle looks much smaller than these sizes.
    private const float SmallestStar = 7f;
    private const float BiggestStar = 26f;
    private const float FaintestStar = 0.3f;

    // ---------------------------------------------------------------- the hands

    private static readonly Vector2 HandSize = new Vector2(1100f, 1100f);
    // How far from the middle of the screen a hand is, to the left or to the right.
    private const float HandDistance = 520f;
    // A hand waits this far below the middle of the screen, where it can't be seen. EndingHands raises it.
    private const float HandWaitingHeight = -1500f;
    // The hand's picture reaches to the right. Turned by this many degrees it reaches up and toward the middle.
    private const float HandAngle = 55f;
    // A scale that flips a picture from left to right.
    private static readonly Vector3 Mirrored = new Vector3(-1f, 1f, 1f);

    // ---------------------------------------------------------------- the wall

    // How many times the concrete picture repeats across the wall and down it. The same ratio as the screen, so it is not stretched.
    private static readonly Rect WallTiling = new Rect(0f, 0f, 3.2f, 1.8f);

    // The marks are in groups of five: four upright lines and one line across them.
    private const int MarksInGroup = 5;
    private const int UprightLines = MarksInGroup - 1;
    private const int GroupsInRow = 15;
    private const int GroupRows = 10;
    // The room every group gets on the wall.
    private static readonly Vector2 GroupRoom = new Vector2(118f, 96f);
    private const float LineWidth = 4f;
    private const float LineHeight = 54f;
    private const float LineSpacing = 14f;
    private const float CrossLineLength = 80f;
    // An upright line turned by this many degrees lies across the other four, from the bottom left to the top right.
    private const float CrossLineAngle = -62f;
    // Every line leans a little and every group is a little out of place, like a hand scratched them: in degrees and in pixels.
    private const float LineLean = 5f;
    private const float GroupShift = 5f;
    private const float LineHeightChange = 8f;
    private const int MarkSeed = 141;

    // A few soft shades, one on the other, so the marks behind the number are dark enough for it to be read.
    private static readonly Vector2 CounterShadePosition = new Vector2(0f, 20f);
    private static readonly Vector2 CounterShadeSize = new Vector2(1500f, 760f);
    private const int CounterShades = 3;

    // The big number of the day, and the quiet words under it.
    private static readonly Vector2 CounterPosition = new Vector2(0f, 60f);
    private static readonly Vector2 CounterSize = new Vector2(1000f, 220f);
    private const int CounterFontSize = 150;
    private static readonly Vector2 CountWordPosition = new Vector2(0f, -100f);
    private static readonly Vector2 CountWordSize = new Vector2(1000f, 50f);
    private const int CountWordFontSize = 30;

    // The light of the sunrise: warm and pale, with no alpha at the start (Sunrise raises it).
    private static readonly Color HorizonLightColor = new Color(1f, 0.86f, 0.62f, 0f);
    private static readonly Vector2 HorizonLightPlace = new Vector2(0f, -620f);
    private static readonly Vector2 HorizonLightSize = new Vector2(3600f, 1500f);

    [MenuItem("Tools/Tunnel/Build Ending Scene")]
    public static void Build()
    {
        if (TextureFactory.IsMissing)
        {
            TextureFactory.PaintAll();
        }
        if (OpeningArtFactory.IsMissing)
        {
            OpeningArtFactory.PaintAll();
        }
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        BuildCamera();
        EndingFilm film = new GameObject("Ending Film").AddComponent<EndingFilm>();
        var filmFields = new SerializedObject(film);
        filmFields.FindProperty("firstDay").intValue = FirstDay;
        filmFields.FindProperty("lastDay").intValue = LastDay;
        filmFields.FindProperty("secondsBeforeKeyWorks").floatValue = MenuHintAt;
        filmFields.ApplyModifiedPropertiesWithoutUndo();

        Font titleFont = Resources.Load<Font>(TitleFontPath);
        Font smallFont = Resources.Load<Font>(SmallFontPath);
        GameObject screen = NewCanvas();

        // The order here is the drawing order: what is created later is drawn on top.
        BuildSky(screen, film);
        BuildHands(screen, film);
        BuildWall(screen, film, titleFont, smallFont);
        BuildSunrise(screen, film);
        BuildWords(screen, film, titleFont, smallFont);
        PutOnTheUILayer(screen);

        System.IO.Directory.CreateDirectory(GameAssets.ScenesFolder);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        GameAssets.PutScenesInTheBuild();
        Debug.Log("Scene built and saved: " + ScenePath);
    }

    /// <summary>The film is drawn on the canvas, so the camera only shows black behind it. It also carries the scene's ears.</summary>
    private static void BuildCamera()
    {
        var cameraObject = new GameObject("Camera");
        cameraObject.tag = GameAssets.MainCameraTag;
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        cameraObject.AddComponent<AudioListener>();
    }

    /// <summary>A canvas that covers the screen and scales with it, laid out for the reference screen.</summary>
    private static GameObject NewCanvas()
    {
        var screen = new GameObject("Ending Screen");
        Canvas canvas = screen.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = screen.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceScreen;
        scaler.matchWidthOrHeight = MatchWidthAndHeight;
        return screen;
    }

    /// <summary>The night sky: a dark blue rectangle, and stars scattered over it. All of it is one group that fades and slides together.</summary>
    private static void BuildSky(GameObject screen, EndingFilm film)
    {
        RectTransform sky = SetupTools.Child(screen.transform, "Sky").AddComponent<RectTransform>();
        MenuBuilder.Place(sky, Vector2.zero, Vector2.zero);
        // The film starts in black: the sky is there, but it can't be seen yet.
        CanvasGroup group = sky.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        MenuBuilder.AddImage(sky, "Night", null, NightColor, Vector2.zero, SkySize);

        Sprite glow = GameAssets.GlowSprite;
        var random = new System.Random(StarSeed);
        var stars = new Object[StarCount];
        for (int i = 0; i < StarCount; i++)
        {
            // Anywhere in the sky: a random number from 0 to 1, moved to go from minus half to half, times the sky's size.
            float x = ((float)random.NextDouble() - Proportions.Half) * SkySize.x;
            float y = ((float)random.NextDouble() - Proportions.Half) * SkySize.y;
            // A number from 0 to 1 that says how strong this star is. Squared, most of the stars come out small and faint.
            float strength = (float)random.NextDouble();
            strength *= strength;
            float size = Mathf.Lerp(SmallestStar, BiggestStar, strength);
            Color color = StarColor;
            color.a = Mathf.Lerp(FaintestStar, 1f, strength);
            stars[i] = MenuBuilder.AddImage(sky, "Star", glow, color, new Vector2(x, y), Vector2.one * size);
        }

        StarSky script = screen.AddComponent<StarSky>();
        SetupTools.SetField(script, "film", film);
        SetupTools.SetField(script, "group", group);
        SetupTools.SetField(script, "sky", sky);
        SetupTools.SetArray(script, "stars", stars);
    }

    /// <summary>The two hands that wait below the screen, and the black that closes with them. The same hand picture as in the opening film.</summary>
    private static void BuildHands(GameObject screen, EndingFilm film)
    {
        Sprite hand = SetupTools.Load<Sprite>(OpeningArtFactory.Folder + "Hand.png");
        Image left = MenuBuilder.AddImage(screen.transform, "Left Hand", hand, Color.black, new Vector2(-HandDistance, HandWaitingHeight), HandSize);
        left.rectTransform.localRotation = Quaternion.Euler(0f, 0f, HandAngle);
        Image right = MenuBuilder.AddImage(screen.transform, "Right Hand", hand, Color.black, new Vector2(HandDistance, HandWaitingHeight), HandSize);
        // The right hand is mirrored so it reaches to the left, and turned the other way so it also reaches up and toward the middle.
        right.rectTransform.localScale = Mirrored;
        right.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -HandAngle);

        Image black = MenuBuilder.AddImage(screen.transform, "Black", null, Color.clear, Vector2.zero, Vector2.zero);
        Stretch(black.rectTransform);

        EndingHands hands = screen.AddComponent<EndingHands>();
        SetupTools.SetField(hands, "film", film);
        SetupTools.SetField(hands, "leftHand", left.rectTransform);
        SetupTools.SetField(hands, "rightHand", right.rectTransform);
        SetupTools.SetField(hands, "black", black);
    }

    /// <summary>The wall of the count: concrete, a mark for every day, the big counter, and the quiet words under it.</summary>
    private static void BuildWall(GameObject screen, EndingFilm film, Font titleFont, Font smallFont)
    {
        RectTransform wall = SetupTools.Child(screen.transform, "Wall").AddComponent<RectTransform>();
        Stretch(wall);
        // The wall is hidden until the count starts.
        CanvasGroup group = wall.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        // The concrete picture is a texture and not a sprite, so it is shown with a RawImage, which can also repeat it.
        RawImage concrete = SetupTools.Child(wall, "Concrete").AddComponent<RawImage>();
        concrete.texture = SetupTools.Load<Texture2D>(TextureFactory.Folder + "Concrete.png");
        concrete.uvRect = WallTiling;
        concrete.color = WallColor;
        concrete.raycastTarget = false;
        Stretch(concrete.rectTransform);

        Object[] marks = BuildMarks(wall);

        for (int i = 0; i < CounterShades; i++)
        {
            MenuBuilder.AddImage(wall, "Counter Shade", GameAssets.GlowSprite, CounterShadeColor, CounterShadePosition, CounterShadeSize);
        }
        Text counter = MenuBuilder.AddText(wall, "Counter", titleFont, CounterFontSize, TextColor, CounterPosition, CounterSize);

        for (int i = 0; i < CountWords.Length; i++)
        {
            Text word = MenuBuilder.AddText(wall, "Word " + i, smallFont, CountWordFontSize, QuietTextColor, CountWordPosition, CountWordSize);
            word.text = CountWords[i];
            float showAt = FirstWordAt + i * SecondsBetweenWords;
            AddLine(word, film, EndingPart.Count, showAt, showAt + SecondsAWordStays);
        }

        TallyWall script = screen.AddComponent<TallyWall>();
        SetupTools.SetField(script, "film", film);
        SetupTools.SetField(script, "group", group);
        SetupTools.SetArray(script, "marks", marks);
        SetupTools.SetField(script, "counter", counter);
    }

    /// <summary>
    /// One thin line for every day until the last, in the order the days are counted: row after row from the top,
    /// and in every row group after group from the left. Returns the lines in that order.
    /// </summary>
    private static Object[] BuildMarks(RectTransform wall)
    {
        int room = MarksInGroup * GroupsInRow * GroupRows;
        if (LastDay > room)
        {
            Debug.LogError("The wall has no room for a mark for every day. Add rows or groups in EndingBuilder.");
        }
        RectTransform parent = SetupTools.Child(wall, "Marks").AddComponent<RectTransform>();
        MenuBuilder.Place(parent, Vector2.zero, Vector2.zero);

        // The same seed every time, so the marks lean the same way after every rebuild.
        var random = new System.Random(MarkSeed);
        var marks = new Object[LastDay];
        Vector2 groupPlace = Vector2.zero;
        for (int day = 0; day < LastDay; day++)
        {
            int group = day / MarksInGroup;
            int placeInGroup = day % MarksInGroup;
            if (placeInGroup == 0)
            {
                // A new group starts. Its room is counted from the middle of the wall: the middle column and the middle row are at 0.
                float column = group % GroupsInRow - (GroupsInRow - 1) * Proportions.Half;
                float row = (GroupRows - 1) * Proportions.Half - group / GroupsInRow;
                groupPlace = new Vector2(column * GroupRoom.x + Shake(random, GroupShift), row * GroupRoom.y + Shake(random, GroupShift));
            }

            Image mark;
            if (placeInGroup < UprightLines)
            {
                // One of the four upright lines, side by side around the middle of the group.
                float x = (placeInGroup - (UprightLines - 1) * Proportions.Half) * LineSpacing;
                var size = new Vector2(LineWidth, LineHeight + Shake(random, LineHeightChange));
                mark = MenuBuilder.AddImage(parent, "Mark", null, MarkColor, groupPlace + new Vector2(x, 0f), size);
                mark.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Shake(random, LineLean));
            }
            else
            {
                // The fifth line lies across the four.
                mark = MenuBuilder.AddImage(parent, "Cross Mark", null, MarkColor, groupPlace, new Vector2(LineWidth, CrossLineLength));
                mark.rectTransform.localRotation = Quaternion.Euler(0f, 0f, CrossLineAngle + Shake(random, LineLean));
            }
            marks[day] = mark;
        }
        return marks;
    }

    /// <summary>A random number between minus the amount and plus the amount.</summary>
    private static float Shake(System.Random random, float amount)
    {
        // NextDouble is from 0 to 1. Doubled and moved down by 1 it is from -1 to 1.
        return ((float)random.NextDouble() - Proportions.Half) / Proportions.Half * amount;
    }

    /// <summary>The background of the release. It starts see-through, and the Sunrise script gives it its colors.</summary>
    private static void BuildSunrise(GameObject screen, EndingFilm film)
    {
        Image background = MenuBuilder.AddImage(screen.transform, "Sunrise", null, Color.clear, Vector2.zero, Vector2.zero);
        Stretch(background.rectTransform);
        Sunrise sunrise = screen.AddComponent<Sunrise>();
        SetupTools.SetField(sunrise, "film", film);
        SetupTools.SetField(sunrise, "background", background);

        // The sun itself is never seen: only its light, low and wide, behind the horizon at the bottom of the screen.
        Image horizon = MenuBuilder.AddImage(screen.transform, "Horizon Light", GameAssets.GlowSprite, HorizonLightColor,
            HorizonLightPlace, HorizonLightSize);
        SetupTools.SetField(sunrise, "horizonLight", horizon);
    }

    /// <summary>The words over the picture: the verse and its source, the line of the catch, the message of the release, and the hint for the key.</summary>
    private static void BuildWords(GameObject screen, EndingFilm film, Font titleFont, Font smallFont)
    {
        Transform parent = screen.transform;
        Font verseFont = Resources.Load<Font>(VerseFontPath);
        Text verse = MenuBuilder.AddText(parent, "Verse", verseFont, VerseFontSize, TextColor, VersePosition, VerseSize);
        verse.text = HebrewLine.ForScreen(Verse);
        AddLine(verse, film, EndingPart.Stars, VerseAt, VerseUntil);
        Text source = MenuBuilder.AddText(parent, "Verse Source", verseFont, VerseSourceFontSize, QuietTextColor, VerseSourcePosition, VerseSourceSize);
        source.text = HebrewLine.ForScreen(VerseSource);
        AddLine(source, film, EndingPart.Stars, VerseAt, VerseUntil);

        Text catchLine = MenuBuilder.AddText(parent, "Catch Line", titleFont, CatchLineFontSize, TextColor, Vector2.zero, CatchLineSize);
        catchLine.text = CatchLine;
        AddLine(catchLine, film, EndingPart.Catch, CatchLineAt, CatchLineUntil);

        // The message and the hint stay until the film ends.
        Text message = MenuBuilder.AddText(parent, "Message", titleFont, MessageFontSize, MessageColor, MessagePosition, MessageSize);
        message.text = Message;
        AddTextShadow(message);
        AddLine(message, film, EndingPart.Release, MessageAt, NeverHides);
        Text hint = MenuBuilder.AddText(parent, "Menu Hint", smallFont, MenuHintFontSize, MessageColor, MenuHintPosition, MenuHintSize);
        hint.text = MenuHint;
        AddTextShadow(hint);
        AddLine(hint, film, EndingPart.Release, MenuHintAt, NeverHides);
    }

    /// <summary>Makes a text one line of the film: it is shown from one second of a part to another, and fades in and out.</summary>
    private static void AddLine(Text text, EndingFilm film, EndingPart part, float showAtSecond, float hideAtSecond)
    {
        EndingLine line = text.gameObject.AddComponent<EndingLine>();
        SetupTools.SetField(line, "film", film);
        SetupTools.SetField(line, "text", text);
        var fields = new SerializedObject(line);
        // An enum is saved as the place of its value in the list.
        fields.FindProperty("part").enumValueIndex = (int)part;
        fields.FindProperty("showAtSecond").floatValue = showAtSecond;
        fields.FindProperty("hideAtSecond").floatValue = hideAtSecond;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>A soft dark copy behind the letters keeps them readable over the bright sunrise.</summary>
    private static void AddTextShadow(Text text)
    {
        Shadow shadow = text.gameObject.AddComponent<Shadow>();
        shadow.effectColor = TextShadowColor;
        shadow.effectDistance = TextShadowDistance;
    }

    /// <summary>Makes a UI rectangle cover its whole parent.</summary>
    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    /// <summary>Everything on the canvas goes on the UI layer, as Unity does for a canvas made from the menu.</summary>
    private static void PutOnTheUILayer(GameObject screen)
    {
        foreach (Transform part in screen.GetComponentsInChildren<Transform>(true))
        {
            part.gameObject.layer = LayerMask.NameToLayer(GameAssets.UiLayer);
        }
    }
}
