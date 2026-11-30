using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the picture of the opening film on the HUD, layer over layer, from far to near:
/// the sky, the sun, the stage beams, the rocket trails, the ground, three rows of dancing figures with smoke between them,
/// the close look at the bracelet, and on top the hands, the black, the dark edges and the caption.
/// Positions are in pixels of the reference screen (1920 by 1080), measured from the middle of the screen.
/// </summary>
public static class OpeningBuilder
{
    private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

    // The picture is tipped over and zoomed during the fall, so its layers are much bigger than the screen.
    private static readonly Vector2 Huge = new Vector2(5000f, 4000f);

    // The line where the ground meets the sky.
    private const float Horizon = -270f;

    private static readonly Color GroundColor = new Color(0.02f, 0.015f, 0.035f);
    private static readonly Color SunColor = new Color(1f, 0.62f, 0.3f);
    private static readonly Color TrailColor = new Color(1f, 0.9f, 0.75f);
    private static readonly Color CloudColor = new Color(0.17f, 0.15f, 0.15f, 0f);
    private static readonly Color WashColor = new Color(0.3f, 0.29f, 0.3f, 0f);
    private static readonly Color SkinShadow = new Color(0.07f, 0.05f, 0.09f);
    private static readonly Color CaptionColor = new Color(0.86f, 0.84f, 0.78f);

    // The colors of the party: magenta, purple and turquoise, as in the design document.
    private static readonly Color[] PartyColors =
    {
        new Color(1f, 0.2f, 0.75f), new Color(0.55f, 0.3f, 1f), new Color(0.2f, 0.9f, 0.9f), new Color(1f, 0.5f, 0.2f),
    };

    // A row of the crowd: how many figures, how tall they are, where their feet stand, how wide the row is, and their color.
    // The far row is small and a little lighter (there is air in between), and the near row is big and black.
    private static readonly (int Count, float Height, float Feet, float Width, Color Color)[] CrowdRows =
    {
        (16, 170f, Horizon - 6f, 2300f, new Color(0.11f, 0.07f, 0.17f)),
        (11, 310f, Horizon - 90f, 2500f, new Color(0.055f, 0.035f, 0.09f)),
        // The near row stands lower than the bottom of the screen, as if the viewer is inside the crowd.
        (7, 560f, Horizon - 330f, 2700f, new Color(0.015f, 0.01f, 0.03f)),
    };

    private const int BeamCount = 6;
    private static readonly Vector2 BeamSize = new Vector2(560f, 1500f);
    private const float BeamTop = 620f;
    private const int TrailCount = 8;
    private static readonly Vector2 TrailSize = new Vector2(950f, 15f);
    private const int CloudCount = 8;

    /// <summary>Builds everything under the HUD and connects it to the film.</summary>
    public static void Build(GameObject hud, OpeningFilm film, Font titleFont, Font smallFont)
    {
        if (OpeningArtFactory.IsMissing)
        {
            OpeningArtFactory.PaintAll();
        }

        // Black behind everything, so nothing of the tunnel shows through while the film plays.
        Image screen = AddImage(hud.transform, "Opening Screen", null, Color.black, Vector2.zero, Huge);
        RectTransform picture = SetupTools.Child(screen.transform, "Picture").AddComponent<RectTransform>();
        Place(picture, Vector2.zero, Vector2.zero);

        BuildSky(hud, film, picture);
        BuildBeams(hud, film, picture);
        BuildTrails(hud, film, picture);
        AddImage(picture, "Ground", null, GroundColor, new Vector2(0f, Horizon - Huge.y / 2f), Huge);
        BuildCrowdAndSmoke(hud, film, picture);
        BuildBracelet(hud, film, picture);

        OpeningCamera camera = hud.AddComponent<OpeningCamera>();
        SetupTools.SetField(camera, "film", film);
        SetupTools.SetField(camera, "picture", picture);

        BuildHands(hud, film, screen.transform);

        Image edges = AddImage(screen.transform, "Edges", Resources.Load<Sprite>("UI/Vignette"), new Color(0f, 0f, 0f, 0f), Vector2.zero, new Vector2(1920f, 1080f));
        Stretch(edges.rectTransform);
        Text caption = AddText(screen.transform, "Caption", titleFont, 56, Vector2.zero, new Vector2(1500f, 200f), TextAnchor.MiddleCenter);
        Text skip = AddText(screen.transform, "Skip Hint", smallFont, 22, new Vector2(700f, -490f), new Vector2(400f, 40f), TextAnchor.MiddleRight);
        skip.text = "Enter   skip";
        skip.color = new Color(CaptionColor.r, CaptionColor.g, CaptionColor.b, 0.6f);

        OpeningScreen frame = hud.AddComponent<OpeningScreen>();
        SetupTools.SetField(frame, "film", film);
        SetupTools.SetField(frame, "openingFinished", GameAssets.OpeningFinished);
        SetupTools.SetField(frame, "screen", screen.gameObject);
        SetupTools.SetField(frame, "caption", caption);
        SetupTools.SetField(frame, "skipHint", skip);
        SetupTools.SetField(frame, "edges", edges);
    }

    private static void BuildSky(GameObject hud, OpeningFilm film, RectTransform picture)
    {
        Image top = AddImage(picture, "Sky", null, Color.black, Vector2.zero, Huge);
        // The horizon glow is solid at its bottom edge, which sits on the horizon, and fades out 900 pixels up.
        Image bottom = AddImage(picture, "Horizon Glow", Art("Horizon"), Color.black, new Vector2(0f, Horizon + 450f), new Vector2(Huge.x, 900f));
        RectTransform sun = SetupTools.Child(picture, "Sun").AddComponent<RectTransform>();
        Place(sun, new Vector2(260f, Horizon), Vector2.zero);
        Image glow = AddImage(sun, "Glow", Resources.Load<Sprite>("UI/Glow"), SunColor, Vector2.zero, Vector2.one * 1300f);
        AddImage(sun, "Disc", Resources.Load<Sprite>("UI/Glow"), new Color(1f, 0.9f, 0.7f), Vector2.zero, Vector2.one * 330f);

        OpeningSky sky = hud.AddComponent<OpeningSky>();
        SetupTools.SetField(sky, "film", film);
        SetupTools.SetField(sky, "skyTop", top);
        SetupTools.SetField(sky, "skyBottom", bottom);
        SetupTools.SetField(sky, "sun", sun);
        SetupTools.SetField(sky, "sunGlow", glow);
    }

    private static void BuildBeams(GameObject hud, OpeningFilm film, RectTransform picture)
    {
        var beams = new Object[BeamCount];
        for (int i = 0; i < BeamCount; i++)
        {
            // Spread evenly from left to right, each leaning a little toward the middle.
            float across = (i + 0.5f) / BeamCount - 0.5f;
            Color color = PartyColors[i % PartyColors.Length];
            color.a = 0f;
            Image beam = AddImage(picture, "Beam " + i, Art("Beam"), color, new Vector2(across * 2100f, BeamTop), BeamSize);
            // The beam turns around its top end, where the lamp is.
            beam.rectTransform.pivot = new Vector2(0.5f, 1f);
            beam.rectTransform.localRotation = Quaternion.Euler(0f, 0f, across * 40f);
            beams[i] = beam;
        }
        OpeningBeams script = hud.AddComponent<OpeningBeams>();
        SetupTools.SetField(script, "film", film);
        SetupTools.SetArray(script, "beams", beams);
    }

    private static void BuildTrails(GameObject hud, OpeningFilm film, RectTransform picture)
    {
        var trails = new Object[TrailCount];
        for (int i = 0; i < TrailCount; i++)
        {
            Image trail = AddImage(picture, "Rocket Trail " + i, Art("Trail"), new Color(TrailColor.r, TrailColor.g, TrailColor.b, 0f), new Vector2(0f, Horizon), TrailSize);
            // The picture's bright head is at its right end, and that end is the point that flies.
            trail.rectTransform.pivot = new Vector2(1f, 0.5f);
            trails[i] = trail;
        }
        OpeningRockets rockets = hud.AddComponent<OpeningRockets>();
        SetupTools.SetField(rockets, "film", film);
        SetupTools.SetArray(rockets, "trails", trails);
    }

    private static void BuildCrowdAndSmoke(GameObject hud, OpeningFilm film, RectTransform picture)
    {
        var dancers = new System.Collections.Generic.List<Object>();
        var clouds = new System.Collections.Generic.List<Object>();
        // The same seed every time, so the crowd stands the same way after every rebuild.
        var random = new System.Random(7);

        for (int row = 0; row < CrowdRows.Length; row++)
        {
            (int count, float height, float feet, float width, Color color) = CrowdRows[row];
            for (int i = 0; i < count; i++)
            {
                // Evenly spread, then pushed a little to the side and up or down, so the row is not a ruler.
                float x = ((i + 0.5f) / count - 0.5f) * width + ((float)random.NextDouble() - 0.5f) * width / count * 0.7f;
                float y = feet + ((float)random.NextDouble() - 0.5f) * height * 0.12f;
                float size = height * (0.9f + 0.2f * (float)random.NextDouble());
                Image dancer = AddImage(picture, "Dancer", Art("Dancer" + random.Next(3)), color, new Vector2(x, y), new Vector2(size / 2f, size));
                // The figure stands on its feet: it jumps and leans from the middle of its bottom edge.
                dancer.rectTransform.pivot = new Vector2(0.5f, 0f);
                dancers.Add(dancer.rectTransform);
            }

            // Smoke rises between the rows, so the near figures stay dark in front of it.
            if (row < CrowdRows.Length - 1)
            {
                for (int i = 0; i < CloudCount / 2; i++)
                {
                    float x = ((float)random.NextDouble() - 0.5f) * 2400f;
                    float size = 700f + 500f * (float)random.NextDouble();
                    clouds.Add(AddImage(picture, "Smoke", Resources.Load<Sprite>("UI/Glow"), CloudColor, new Vector2(x, feet + 60f), Vector2.one * size));
                }
            }
        }

        Image wash = AddImage(picture, "Wash", null, WashColor, Vector2.zero, Huge);

        OpeningCrowd crowd = hud.AddComponent<OpeningCrowd>();
        SetupTools.SetField(crowd, "film", film);
        SetupTools.SetArray(crowd, "dancers", dancers.ToArray());

        OpeningSmoke smoke = hud.AddComponent<OpeningSmoke>();
        SetupTools.SetField(smoke, "film", film);
        SetupTools.SetArray(smoke, "clouds", clouds.ToArray());
        SetupTools.SetField(smoke, "wash", wash);
    }

    private static void BuildBracelet(GameObject hud, OpeningFilm film, RectTransform picture)
    {
        RectTransform group = SetupTools.Child(picture, "Bracelet").AddComponent<RectTransform>();
        Place(group, new Vector2(-330f, -260f), Vector2.zero);
        group.localRotation = Quaternion.Euler(0f, 0f, 7f);
        CanvasGroup fade = group.gameObject.AddComponent<CanvasGroup>();
        fade.alpha = 0f;

        // The arm's picture is 1 unit wide and 2 high, so the wrist's height in pixels is counted from the picture's middle (1 unit up).
        var armSize = new Vector2(640f, 1280f);
        var wrist = new Vector2(0f, (OpeningArtFactory.WristHeight - 1f) * armSize.x);
        AddImage(group, "Arm", Art("Arm"), SkinShadow, Vector2.zero, armSize);
        Image glow = AddImage(group, "Glow", Resources.Load<Sprite>("UI/Glow"), Color.white, wrist, Vector2.one * 460f);
        Image band = AddImage(group, "Band", Art("Band"), Color.white, Vector2.zero, armSize);

        OpeningBracelet bracelet = hud.AddComponent<OpeningBracelet>();
        SetupTools.SetField(bracelet, "film", film);
        SetupTools.SetField(bracelet, "group", fade);
        SetupTools.SetField(bracelet, "band", band);
        SetupTools.SetField(bracelet, "glow", glow);
        var fields = new UnityEditor.SerializedObject(bracelet);
        UnityEditor.SerializedProperty colors = fields.FindProperty("partyColors");
        colors.arraySize = PartyColors.Length;
        for (int i = 0; i < PartyColors.Length; i++)
        {
            colors.GetArrayElementAtIndex(i).colorValue = PartyColors[i];
        }
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildHands(GameObject hud, OpeningFilm film, Transform screen)
    {
        var handSize = Vector2.one * 1250f;
        Image left = AddImage(screen, "Left Hand", Art("Hand"), Color.black, new Vector2(-2000f, 60f), handSize);
        Image right = AddImage(screen, "Right Hand", Art("Hand"), Color.black, new Vector2(2000f, -90f), handSize);
        // The hand's picture reaches to the right. The right hand is mirrored so it reaches to the left.
        right.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
        Image black = AddImage(screen, "Black", null, new Color(0f, 0f, 0f, 0f), Vector2.zero, Huge);

        OpeningHands hands = hud.AddComponent<OpeningHands>();
        SetupTools.SetField(hands, "film", film);
        SetupTools.SetField(hands, "leftHand", left.rectTransform);
        SetupTools.SetField(hands, "rightHand", right.rectTransform);
        SetupTools.SetField(hands, "black", black);
    }

    private static Sprite Art(string name)
    {
        return SetupTools.Load<Sprite>(OpeningArtFactory.Folder + name + ".png");
    }

    /// <summary>A picture at a distance from the middle of its parent. With no sprite it is a plain rectangle of one color.</summary>
    private static Image AddImage(Transform parent, string name, Sprite sprite, Color color, Vector2 position, Vector2 size)
    {
        Image image = SetupTools.Child(parent, name).AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        Place(image.rectTransform, position, size);
        return image;
    }

    private static Text AddText(Transform parent, string name, Font font, int fontSize, Vector2 position, Vector2 size, TextAnchor alignment)
    {
        Text text = SetupTools.Child(parent, name).AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = CaptionColor;
        text.raycastTarget = false;
        Place(text.rectTransform, position, size);
        return text;
    }

    private static void Place(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = Middle;
        rect.anchorMax = Middle;
        rect.pivot = Middle;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
