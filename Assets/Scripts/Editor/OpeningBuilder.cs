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
    // Points of a rectangle: (0,0) is its bottom left corner and (1,1) its top right.
    private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 TopMiddle = new Vector2(0.5f, 1f);
    private static readonly Vector2 BottomMiddle = new Vector2(0.5f, 0f);
    private static readonly Vector2 MiddleRight = new Vector2(1f, 0.5f);

    // The screen the film is laid out for.
    private static readonly Vector2 ReferenceScreen = new Vector2(1920f, 1080f);

    // The picture is tipped over and zoomed during the fall, so its layers are much bigger than the screen.
    private static readonly Vector2 Huge = new Vector2(5000f, 4000f);

    // The line where the ground meets the sky.
    private const float Horizon = -270f;

    private static readonly Color GroundColor = new Color(0.02f, 0.015f, 0.035f);
    private static readonly Color SunColor = new Color(1f, 0.62f, 0.3f);
    private static readonly Color SunDiscColor = new Color(1f, 0.9f, 0.7f);
    // A rocket's trail is a pale warm white. It has no alpha at the start (OpeningRockets raises it).
    private static readonly Color HiddenTrailColor = new Color(1f, 0.9f, 0.75f, 0f);
    private static readonly Color CloudColor = new Color(0.17f, 0.15f, 0.15f, 0f);
    private static readonly Color WashColor = new Color(0.3f, 0.29f, 0.3f, 0f);
    private static readonly Color SkinShadow = new Color(0.07f, 0.05f, 0.09f);
    private static readonly Color CaptionColor = new Color(0.86f, 0.84f, 0.78f);
    // The caption's color, a little see-through.
    private static readonly Color SkipHintColor = new Color(0.86f, 0.84f, 0.78f, 0.6f);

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

    // Every figure is one of this many pictures, and half as wide as it is tall.
    private const int DancerPictures = 3;
    // The same seed every time, so the crowd stands the same way after every rebuild.
    private const int CrowdSeed = 7;
    // A figure is pushed to the side by up to this part of its room in the row, and up or down by this part of its height.
    private const float DancerSideShift = 0.7f;
    private const float DancerHeightShift = 0.12f;
    // A figure's size is its row's height times a number from the smallest up to the smallest plus the spread.
    private const float SmallestDancer = 0.9f;
    private const float DancerSizeSpread = 0.2f;

    // The smoke between two rows of the crowd: a few clouds, anywhere across this width, a little above the feet of the row.
    private const int CloudsBetweenRows = 4;
    private const float SmokeWidth = 2400f;
    private const float SmokeAboveFeet = 60f;
    private const float SmallestCloud = 700f;
    private const float CloudSizeSpread = 500f;

    // The horizon glow fades out this many pixels above the horizon.
    private const float HorizonGlowHeight = 900f;

    // The sun rises at this point of the horizon. It is a small bright disc inside a big soft glow.
    private static readonly Vector2 SunPlace = new Vector2(260f, Horizon);
    private const float SunGlowWidth = 1300f;
    private const float SunDiscWidth = 330f;

    // The stage beams: their lamps are in a line this wide, high above the stage,
    // and the beams at the two ends lean toward the middle by half of the lean, in degrees.
    private const int BeamCount = 6;
    private static readonly Vector2 BeamSize = new Vector2(560f, 1500f);
    private const float BeamTop = 620f;
    private const float BeamLineWidth = 2100f;
    private const float BeamLean = 40f;

    // The rocket trails wait on the horizon until OpeningRockets launches them.
    private const int TrailCount = 8;
    private static readonly Vector2 TrailSize = new Vector2(950f, 15f);
    private static readonly Vector2 TrailStart = new Vector2(0f, Horizon);

    // The close look at the bracelet: an arm, tilted a little (in degrees), with a glow around the band on its wrist.
    private static readonly Vector2 BraceletPlace = new Vector2(-330f, -260f);
    private const float BraceletAngle = 7f;
    private static readonly Vector2 ArmSize = new Vector2(640f, 1280f);
    // The arm's picture is 1 unit wide and 2 high, so its middle is 1 unit up.
    private const float ArmPictureMiddle = 1f;
    private const float BraceletGlowWidth = 460f;

    // The two hands wait far outside the screen, to the left and to the right. OpeningHands brings them in.
    private const float HandWidth = 1250f;
    private static readonly Vector2 LeftHandPlace = new Vector2(-2000f, 60f);
    private static readonly Vector2 RightHandPlace = new Vector2(2000f, -90f);
    // A scale that flips a picture from left to right.
    private static readonly Vector3 Mirrored = new Vector3(-1f, 1f, 1f);

    // The caption in the middle of the screen, and the hint for the skip key in the bottom right corner.
    private static readonly Vector2 CaptionSize = new Vector2(1500f, 200f);
    private const int CaptionFontSize = 56;
    private static readonly Vector2 SkipHintPosition = new Vector2(700f, -490f);
    private static readonly Vector2 SkipHintSize = new Vector2(400f, 40f);
    private const int SkipHintFontSize = 22;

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
        AddImage(picture, "Ground", null, GroundColor, new Vector2(0f, Horizon - Huge.y * Proportions.Half), Huge);
        BuildCrowdAndSmoke(hud, film, picture);
        BuildBracelet(hud, film, picture);

        OpeningCamera camera = hud.AddComponent<OpeningCamera>();
        SetupTools.SetField(camera, "film", film);
        SetupTools.SetField(camera, "picture", picture);

        BuildHands(hud, film, screen.transform);

        Image edges = AddImage(screen.transform, "Edges", GameAssets.VignetteSprite, Color.clear, Vector2.zero, ReferenceScreen);
        Stretch(edges.rectTransform);
        Text caption = AddText(screen.transform, "Caption", titleFont, CaptionFontSize, Vector2.zero, CaptionSize, TextAnchor.MiddleCenter);
        Text skip = AddText(screen.transform, "Skip Hint", smallFont, SkipHintFontSize, SkipHintPosition, SkipHintSize, TextAnchor.MiddleRight);
        skip.text = "Enter   skip";
        skip.color = SkipHintColor;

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
        // The horizon glow is solid at its bottom edge, which sits on the horizon, so its middle is half of its height above it.
        Image bottom = AddImage(picture, "Horizon Glow", Art("Horizon"), Color.black, new Vector2(0f, Horizon + HorizonGlowHeight * Proportions.Half), new Vector2(Huge.x, HorizonGlowHeight));
        RectTransform sun = SetupTools.Child(picture, "Sun").AddComponent<RectTransform>();
        Place(sun, SunPlace, Vector2.zero);
        Image glow = AddImage(sun, "Glow", GameAssets.GlowSprite, SunColor, Vector2.zero, Vector2.one * SunGlowWidth);
        AddImage(sun, "Disc", GameAssets.GlowSprite, SunDiscColor, Vector2.zero, Vector2.one * SunDiscWidth);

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
            float across = (i + Proportions.Half) / BeamCount - Proportions.Half;
            Color color = PartyColors[i % PartyColors.Length];
            color.a = 0f;
            Image beam = AddImage(picture, "Beam " + i, Art("Beam"), color, new Vector2(across * BeamLineWidth, BeamTop), BeamSize);
            // The beam turns around its top end, where the lamp is.
            beam.rectTransform.pivot = TopMiddle;
            beam.rectTransform.localRotation = Quaternion.Euler(0f, 0f, across * BeamLean);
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
            Image trail = AddImage(picture, "Rocket Trail " + i, Art("Trail"), HiddenTrailColor, TrailStart, TrailSize);
            // The picture's bright head is at its right end, and that end is the point that flies.
            trail.rectTransform.pivot = MiddleRight;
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
        var random = new System.Random(CrowdSeed);

        for (int row = 0; row < CrowdRows.Length; row++)
        {
            (int count, float height, float feet, float width, Color color) = CrowdRows[row];
            for (int i = 0; i < count; i++)
            {
                // Evenly spread, then pushed a little to the side and up or down, so the row is not a ruler.
                float x = ((i + Proportions.Half) / count - Proportions.Half) * width + ((float)random.NextDouble() - Proportions.Half) * width / count * DancerSideShift;
                float y = feet + ((float)random.NextDouble() - Proportions.Half) * height * DancerHeightShift;
                float size = height * (SmallestDancer + DancerSizeSpread * (float)random.NextDouble());
                Image dancer = AddImage(picture, "Dancer", Art("Dancer" + random.Next(DancerPictures)), color, new Vector2(x, y), new Vector2(size * Proportions.Half, size));
                // The figure stands on its feet: it jumps and leans from the middle of its bottom edge.
                dancer.rectTransform.pivot = BottomMiddle;
                dancers.Add(dancer.rectTransform);
            }

            // Smoke rises between the rows, so the near figures stay dark in front of it.
            if (row < CrowdRows.Length - 1)
            {
                for (int i = 0; i < CloudsBetweenRows; i++)
                {
                    float x = ((float)random.NextDouble() - Proportions.Half) * SmokeWidth;
                    float size = SmallestCloud + CloudSizeSpread * (float)random.NextDouble();
                    clouds.Add(AddImage(picture, "Smoke", GameAssets.GlowSprite, CloudColor, new Vector2(x, feet + SmokeAboveFeet), Vector2.one * size));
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
        Place(group, BraceletPlace, Vector2.zero);
        group.localRotation = Quaternion.Euler(0f, 0f, BraceletAngle);
        CanvasGroup fade = group.gameObject.AddComponent<CanvasGroup>();
        fade.alpha = 0f;

        // The wrist's height in pixels is counted from the middle of the arm's picture. One unit of the picture is the arm's width.
        var wrist = new Vector2(0f, (OpeningArtFactory.WristHeight - ArmPictureMiddle) * ArmSize.x);
        AddImage(group, "Arm", Art("Arm"), SkinShadow, Vector2.zero, ArmSize);
        Image glow = AddImage(group, "Glow", GameAssets.GlowSprite, Color.white, wrist, Vector2.one * BraceletGlowWidth);
        Image band = AddImage(group, "Band", Art("Band"), Color.white, Vector2.zero, ArmSize);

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
        Vector2 handSize = Vector2.one * HandWidth;
        Image left = AddImage(screen, "Left Hand", Art("Hand"), Color.black, LeftHandPlace, handSize);
        Image right = AddImage(screen, "Right Hand", Art("Hand"), Color.black, RightHandPlace, handSize);
        // The hand's picture reaches to the right. The right hand is mirrored so it reaches to the left.
        right.rectTransform.localScale = Mirrored;
        Image black = AddImage(screen, "Black", null, Color.clear, Vector2.zero, Huge);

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
