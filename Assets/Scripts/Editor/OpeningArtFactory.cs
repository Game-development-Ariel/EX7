using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Paints the pictures of the opening film with code: the dancing figures, a reaching hand, the arm with its bracelet,
/// a stage light beam, a rocket trail and the glow of the horizon. All of them are white shapes on a see-through background,
/// so the film colors them as it likes. Every shape is built from "capsules": lines with a thickness and round ends.
/// The pictures are saved as sprites in Assets/Resources/Opening.
/// </summary>
public static class OpeningArtFactory
{
    public const string Folder = "Assets/Resources/Opening/";

    // Where the bracelet sits on the raised arm, in units from the bottom of the picture. OpeningBuilder puts the glow there.
    public const float WristHeight = 1.03f;

    // The edge of a shape fades over this many pixels, so it is smooth and not jagged.
    private const float SoftEdgePixels = 1.5f;

    // Bump this number after changing a picture, so the scene builder paints them again.
    private const int Version = 2;
    private const string VersionFile = Folder + "version.txt";

    // ---- the size of each picture in pixels, and how many pixels one "unit" of its figure takes
    private const int DancerWidth = 128;
    private const int DancerHeight = 256;
    private const float DancerPixelsPerUnit = 128f;
    private const int HandWidth = 256;
    private const int HandHeight = 256;
    private const float HandPixelsPerUnit = 256f;
    // The arm and its bracelet are two pictures of the same size, so one lies exactly over the other.
    private const int ArmWidth = 256;
    private const int ArmHeight = 512;
    private const float ArmPixelsPerUnit = 256f;
    private const int BeamWidth = 64;
    private const int BeamHeight = 512;
    private const int TrailWidth = 256;
    private const int TrailHeight = 16;
    private const int HorizonWidth = 8;
    private const int HorizonHeight = 256;

    // ---- the beam, the trail and the horizon
    private const float BeamTopWidth = 0.1f;            // The beam's width at its top, where 1 is the whole picture.
    private const float BeamWidening = 0.9f;            // How much wider it gets by the bottom.
    private const float BeamBrightnessCurve = 0.7f;     // The power that makes the beam fade towards the bottom.
    private const float HorizonFalloff = 1.6f;          // The power that makes the glow fade as it rises.

    /// <summary>A line from a to b with a thickness: the building block of every figure. Coordinates are in "units" of the picture.</summary>
    private struct Capsule
    {
        public Vector2 A;
        public Vector2 B;
        public float Radius;

        public Capsule(float ax, float ay, float bx, float by, float radius)
        {
            A = new Vector2(ax, ay);
            B = new Vector2(bx, by);
            Radius = radius;
        }
    }

    // Every row of the tables below is one capsule: where it starts (x, y), where it ends (x, y), and its thickness.

    // ---- the dancer: a figure seen from far. The unit is the figure's width, so it is 1 wide and 2 tall.
    private static readonly Capsule[] DancerBody =
    {
        new Capsule(0.5f, 1.78f, 0.5f, 1.78f, 0.12f), // head
        new Capsule(0.5f, 1.5f, 0.5f, 1.02f, 0.15f), // body
        new Capsule(0.37f, 1.54f, 0.63f, 1.54f, 0.075f), // shoulders
        new Capsule(0.45f, 0.98f, 0.36f, 0.08f, 0.078f), // left leg
        new Capsule(0.55f, 0.98f, 0.64f, 0.08f, 0.078f), // right leg
    };

    // The three ways a dancer holds the arms, so the crowd is not a row of copies.
    private static readonly Capsule[] DancerArmsBothUp =
    {
        new Capsule(0.37f, 1.52f, 0.22f, 1.72f, 0.066f), // left upper arm
        new Capsule(0.22f, 1.72f, 0.17f, 1.93f, 0.058f), // left forearm
        new Capsule(0.63f, 1.52f, 0.78f, 1.72f, 0.066f), // right upper arm
        new Capsule(0.78f, 1.72f, 0.83f, 1.93f, 0.058f), // right forearm
    };

    private static readonly Capsule[] DancerArmsOneUpOneBent =
    {
        new Capsule(0.37f, 1.52f, 0.24f, 1.74f, 0.066f), // left upper arm, raised
        new Capsule(0.24f, 1.74f, 0.26f, 1.94f, 0.058f), // left forearm
        new Capsule(0.63f, 1.52f, 0.8f, 1.32f, 0.066f), // right upper arm, at the side
        new Capsule(0.8f, 1.32f, 0.9f, 1.5f, 0.058f), // right forearm, bent up
    };

    private static readonly Capsule[] DancerArmsBothOut =
    {
        new Capsule(0.37f, 1.52f, 0.16f, 1.46f, 0.066f), // left upper arm
        new Capsule(0.16f, 1.46f, 0.07f, 1.62f, 0.058f), // left forearm
        new Capsule(0.63f, 1.52f, 0.84f, 1.46f, 0.066f), // right upper arm
        new Capsule(0.84f, 1.46f, 0.93f, 1.62f, 0.058f), // right forearm
    };

    // One dancer picture is painted for every row here.
    private static readonly Capsule[][] DancerArmPoses = { DancerArmsBothUp, DancerArmsOneUpOneBent, DancerArmsBothOut };

    // ---- the hand that reaches to the right. 1 unit is the whole picture.
    private static readonly Capsule[] Hand =
    {
        new Capsule(-0.1f, 0.5f, 0.25f, 0.5f, 0.17f), // wrist
        new Capsule(0.3f, 0.5f, 0.5f, 0.5f, 0.21f), // palm
        new Capsule(0.6f, 0.7f, 0.93f, 0.8f, 0.066f), // index finger
        new Capsule(0.62f, 0.57f, 0.95f, 0.6f, 0.058f), // middle finger
        new Capsule(0.62f, 0.44f, 0.94f, 0.41f, 0.056f), // ring finger
        new Capsule(0.58f, 0.31f, 0.88f, 0.24f, 0.058f), // little finger
        new Capsule(0.4f, 0.7f, 0.58f, 0.93f, 0.06f), // thumb
    };

    // ---- the arm raised to the sky, as people raise them at a party. 1 unit is the picture's width, so it is 2 tall.
    private static readonly Capsule[] Arm =
    {
        new Capsule(0.5f, -0.3f, 0.5f, 0.55f, 0.2f), // the thick part of the forearm
        new Capsule(0.5f, 0.55f, 0.5f, 1.08f, 0.15f), // the thin part, up to the wrist
        new Capsule(0.5f, 1.22f, 0.5f, 1.36f, 0.2f), // palm
        new Capsule(0.36f, 1.5f, 0.27f, 1.84f, 0.052f), // little finger
        new Capsule(0.45f, 1.55f, 0.42f, 1.95f, 0.054f), // ring finger
        new Capsule(0.55f, 1.55f, 0.58f, 1.94f, 0.054f), // middle finger
        new Capsule(0.64f, 1.5f, 0.73f, 1.8f, 0.058f), // index finger
        new Capsule(0.68f, 1.26f, 0.9f, 1.44f, 0.058f), // thumb
    };

    // ---- the bracelet: one short line across the wrist of the arm
    private static readonly Capsule[] Band =
    {
        new Capsule(0.33f, WristHeight, 0.67f, WristHeight, 0.045f), // bracelet
    };

    /// <summary>True when the pictures were not painted yet, or were painted by an older version of this file.</summary>
    public static bool IsMissing => !File.Exists(VersionFile) || File.ReadAllText(VersionFile) != Version.ToString();

    [MenuItem("Tools/Tunnel/Paint Opening Pictures")]
    public static void PaintAll()
    {
        Directory.CreateDirectory(Folder);
        for (int variant = 0; variant < DancerArmPoses.Length; variant++)
        {
            SaveShape("Dancer" + variant, DancerWidth, DancerHeight, DancerPixelsPerUnit, Dancer(variant));
        }
        SaveShape("Hand", HandWidth, HandHeight, HandPixelsPerUnit, Hand);
        SaveShape("Arm", ArmWidth, ArmHeight, ArmPixelsPerUnit, Arm);
        SaveShape("Band", ArmWidth, ArmHeight, ArmPixelsPerUnit, Band);
        SavePixels("Beam", BeamWidth, BeamHeight, BeamAlpha);
        SavePixels("Trail", TrailWidth, TrailHeight, TrailAlpha);
        SavePixels("Horizon", HorizonWidth, HorizonHeight, (u, v) => Mathf.Pow(1f - v, HorizonFalloff));
        File.WriteAllText(VersionFile, Version.ToString());
        AssetDatabase.Refresh();
    }

    /// <summary>All the capsules of one dancer: the body that every dancer shares, and the arms of the given variant.</summary>
    private static Capsule[] Dancer(int variant)
    {
        Capsule[] arms = DancerArmPoses[variant];
        var all = new Capsule[DancerBody.Length + arms.Length];
        DancerBody.CopyTo(all, 0);
        arms.CopyTo(all, DancerBody.Length);
        return all;
    }

    /// <summary>A stage light beam: narrow and bright at the top, wide and faint at the bottom.</summary>
    private static float BeamAlpha(float u, float v)
    {
        float width = BeamTopWidth + BeamWidening * (1f - v);
        float acrossTheBeam = Mathf.Clamp01(1f - FromMiddle(u) / width);
        return acrossTheBeam * acrossTheBeam * Mathf.Pow(v, BeamBrightnessCurve);
    }

    /// <summary>A rocket trail: bright at its head (the right end), fading back to nothing, and soft at its sides.</summary>
    private static float TrailAlpha(float u, float v)
    {
        float acrossTheTrail = Mathf.Clamp01(1f - FromMiddle(v));
        return u * u * u * acrossTheTrail * acrossTheTrail;
    }

    private static void SaveShape(string name, int width, int height, float pixelsPerUnit, Capsule[] capsules)
    {
        SavePixels(name, width, height, (u, v) =>
        {
            var point = new Vector2(u * width / pixelsPerUnit, v * height / pixelsPerUnit);
            float alpha = 0f;
            foreach (Capsule capsule in capsules)
            {
                // Inside the capsule the distance to its edge is positive. Over a pixel and a half it goes from clear to solid.
                float inside = capsule.Radius - DistanceToLine(point, capsule.A, capsule.B);
                alpha = Mathf.Max(alpha, Mathf.Clamp01(inside * pixelsPerUnit / SoftEdgePixels));
            }
            return alpha;
        });
    }

    /// <summary>The distance from a point to the nearest point of the line between a and b.</summary>
    private static float DistanceToLine(Vector2 point, Vector2 a, Vector2 b)
    {
        Vector2 line = b - a;
        // How far along the line the nearest point is, from 0 (at a) to 1 (at b). A line of length 0 is just the point a.
        float along = line.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(point - a, line) / line.sqrMagnitude) : 0f;
        return Vector2.Distance(point, a + line * along);
    }

    /// <summary>Saves a white picture whose transparency comes from a function of the place in it (u and v from 0 to 1), as a sprite.</summary>
    private static void SavePixels(string name, int width, int height, System.Func<float, float, float> alphaAt)
    {
        var pixels = new Color[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                pixels[y * width + x] = new Color(1f, 1f, 1f, alphaAt((x + Proportions.Half) / width, (y + Proportions.Half) / height));
            }
        }
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.SetPixels(pixels);
        texture.Apply();
        string path = Folder + name + ".png";
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }

    /// <summary>How far a place on the picture is from its middle: 0 in the middle, and 1 at the edge.</summary>
    private static float FromMiddle(float place)
    {
        return Mathf.Abs(place - Proportions.Half) / Proportions.Half;
    }
}
