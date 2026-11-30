using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Paints the game's surface textures with code, so the project needs no outside art:
/// concrete, packed earth, metal, wood and cloth, each with a color picture and a normal map (the bumps that catch the light).
/// Every texture repeats without a seam, because the noise it is made of wraps around at the edges.
/// The pictures are saved as PNG files in Assets/Textures/Generated. Run Tools > Tunnel > Paint Textures to paint them again.
/// </summary>
public static class TextureFactory
{
    public const string Folder = "Assets/Textures/Generated/";
    private const int Size = 512;

    // How strongly the height differences tilt the normals. Higher looks rougher.
    private const float BumpStrength = 2.5f;

    /// <summary>For one pixel: the color, and the height (0 low, 1 high) that the normal map is made from.</summary>
    // Bump this number after changing how a texture is painted, so the scene builder paints them again.
    private const int Version = 6;
    private const string VersionFile = Folder + "version.txt";

    private delegate void Painter(float u, float v, out Color color, out float height);

    [MenuItem("Tools/Tunnel/Paint Textures")]
    public static void PaintAll()
    {
        Directory.CreateDirectory(Folder);
        Paint("Concrete", PaintConcrete);
        Paint("Earth", PaintEarth);
        Paint("Metal", PaintMetal);
        Paint("Wood", PaintWood);
        Paint("Cloth", PaintCloth);
        Paint("Sack", PaintSack);
        Paint("PalestinianFlag", PaintPalestinianFlag);
        Paint("HamasFlag", PaintHamasFlag);
        Paint("WallMap", PaintWallMap);
        PaintTallyMarks();
        File.WriteAllText(VersionFile, Version.ToString());
        AssetDatabase.Refresh();
        foreach (string name in new[] { "Concrete", "Earth", "Metal", "Wood", "Cloth", "Sack", "PalestinianFlag", "HamasFlag", "WallMap" })
        {
            ImportAsNormalMap(Folder + name + "_Normal.png");
        }
    }

    /// <summary>True when the textures were not painted yet, or were painted by an older version of this file, so the scene builder knows to paint them first.</summary>
    public static bool IsMissing => !File.Exists(VersionFile) || File.ReadAllText(VersionFile) != Version.ToString();

    private static void Paint(string name, Painter painter)
    {
        var colors = new Color[Size * Size];
        var heights = new float[Size * Size];
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                painter((float)x / Size, (float)y / Size, out colors[y * Size + x], out heights[y * Size + x]);
            }
        }
        Save(name + ".png", colors);
        Save(name + "_Normal.png", NormalsFrom(heights));
    }

    /// <summary>
    /// Turns heights into a normal map. The slope of the height in X and in Y tilts the normal away from "straight out".
    /// A normal (x, y, z) between -1 and 1 is stored as a color between 0 and 1.
    /// </summary>
    private static Color[] NormalsFrom(float[] heights)
    {
        var normals = new Color[Size * Size];
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                // % Size wraps around the edge, so the normal map repeats without a seam too.
                float left = heights[y * Size + (x + Size - 1) % Size];
                float right = heights[y * Size + (x + 1) % Size];
                float down = heights[((y + Size - 1) % Size) * Size + x];
                float up = heights[((y + 1) % Size) * Size + x];
                Vector3 normal = new Vector3((left - right) * BumpStrength, (down - up) * BumpStrength, 1f).normalized;
                normals[y * Size + x] = new Color(normal.x * 0.5f + 0.5f, normal.y * 0.5f + 0.5f, normal.z * 0.5f + 0.5f, 1f);
            }
        }
        return normals;
    }

    private static void Save(string fileName, Color[] pixels)
    {
        var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        texture.SetPixels(pixels);
        texture.Apply();
        File.WriteAllBytes(Folder + fileName, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
    }

    private static void ImportAsNormalMap(string path)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer != null && importer.textureType != TextureImporterType.NormalMap)
        {
            importer.textureType = TextureImporterType.NormalMap;
            importer.SaveAndReimport();
        }
    }

    // ---------------------------------------------------------------- the surfaces

    /// <summary>Poured concrete: cloudy gray, lines where the casting boards met, dark streaks of damp, and small holes.</summary>
    private static void PaintConcrete(float u, float v, out Color color, out float height)
    {
        float clouds = Fbm(u, v, 3, 3, 11);
        float mottle = Fbm(u, v, 20, 3, 15);
        float grain = Fbm(u, v, 96, 2, 12);
        // Four board lines across the texture. Groove is 1 on a line and falls to 0 next to it.
        float groove = Line(v * 4f, 0.05f);
        // Thinner lines the other way, where one casting board ended and the next began. Two across the texture.
        float joint = Line(u * 2f, 0.012f);
        // Damp runs down the wall: noise that changes fast sideways and slowly downwards.
        float damp = Ramp(0.52f, 0.8f, StretchedNoise(u, v, 16, 2, 13));
        // A few small air holes, as real poured concrete has.
        float hole = Ramp(0.86f, 0.9f, Fbm(u, v, 110, 1, 14));

        height = 0.5f + 0.12f * (clouds - 0.5f) + 0.2f * (mottle - 0.5f) + 0.1f * (grain - 0.5f) - 0.4f * groove - 0.25f * joint - 0.2f * hole;
        float shade = 0.82f + 0.2f * (clouds - 0.5f) + 0.3f * (mottle - 0.5f) + 0.16f * (grain - 0.5f)
            - 0.3f * groove - 0.2f * joint - 0.15f * hole - 0.22f * damp;
        color = Tint(new Color(0.56f, 0.55f, 0.52f), shade);
    }

    /// <summary>The floor: packed earth with small stones.</summary>
    private static void PaintEarth(float u, float v, out Color color, out float height)
    {
        float lumps = Fbm(u, v, 6, 5, 21);
        float grit = Fbm(u, v, 64, 2, 22);
        float stone = Ramp(0.84f, 0.9f, Fbm(u, v, 40, 1, 23));

        height = 0.4f + 0.35f * (lumps - 0.5f) + 0.15f * (grit - 0.5f) + 0.4f * stone;
        float shade = 0.7f + 0.5f * lumps + 0.25f * (grit - 0.5f);
        color = Color.Lerp(Tint(new Color(0.37f, 0.3f, 0.22f), shade), new Color(0.5f, 0.48f, 0.44f), stone * 0.7f);
    }

    /// <summary>The door: dark painted metal with scratches, rust at the edges and a row of rivets around it.</summary>
    private static void PaintMetal(float u, float v, out Color color, out float height)
    {
        float wear = Fbm(u, v, 5, 4, 31);
        float scratch = Ramp(0.7f, 0.9f, StretchedNoise(v, u, 40, 1, 32));
        float rust = Ramp(0.55f, 0.75f, Fbm(u, v, 7, 4, 33));
        float rivet = Rivets(u, v);

        height = 0.5f + 0.05f * (wear - 0.5f) - 0.1f * scratch + 0.5f * rivet - 0.1f * rust;
        Color paint = Tint(new Color(0.2f, 0.23f, 0.22f), 0.8f + 0.4f * wear + 0.5f * scratch);
        color = Color.Lerp(paint, Tint(new Color(0.35f, 0.2f, 0.12f), 0.7f + 0.6f * wear), rust * 0.75f);
    }

    /// <summary>A crate: four planks with grain along them and dark gaps between.</summary>
    private static void PaintWood(float u, float v, out Color color, out float height)
    {
        float plank = Mathf.Floor(v * 4f);
        // Every plank gets its own shade and its own grain, by giving the noise a different seed.
        float grain = StretchedNoise(v + plank * 0.37f, u, 32, 3, 41 + (int)plank);
        float gap = Line(v * 4f, 0.04f);
        float plankShade = 0.85f + 0.3f * Hash((int)plank, 7, 42);

        height = 0.5f + 0.15f * (grain - 0.5f) - 0.5f * gap;
        color = Tint(new Color(0.42f, 0.31f, 0.2f), plankShade * (0.75f + 0.5f * grain) * (1f - 0.7f * gap));
    }

    /// <summary>The mattress: thin striped cloth, worn and stained.</summary>
    private static void PaintCloth(float u, float v, out Color color, out float height)
    {
        float weave = 0.5f + 0.5f * Mathf.Sin(u * Size * 0.8f) * Mathf.Sin(v * Size * 0.8f);
        float stain = Fbm(u, v, 4, 4, 51);
        float crease = Fbm(u, v, 10, 3, 52);
        // Thin pale-blue stripes along the cloth, sixteen across. The edge of a stripe is soft, like a printed pattern.
        float stripe = Ramp(0.36f, 0.44f, Mathf.Abs(Mathf.Repeat(u * 16f, 1f) - 0.5f));

        height = 0.5f + 0.06f * (weave - 0.5f) + 0.35f * (crease - 0.5f);
        Color cloth = Color.Lerp(new Color(0.55f, 0.53f, 0.48f), new Color(0.36f, 0.4f, 0.46f), stripe);
        color = Tint(cloth, 0.7f + 0.45f * stain + 0.2f * (crease - 0.5f));
    }

    /// <summary>A sandbag: rough woven sack.</summary>
    private static void PaintSack(float u, float v, out Color color, out float height)
    {
        float weave = 0.5f + 0.25f * Mathf.Sin(u * Size * 0.5f) + 0.25f * Mathf.Sin(v * Size * 0.5f);
        float dirt = Fbm(u, v, 5, 4, 61);

        height = 0.5f + 0.35f * (weave - 0.5f) + 0.2f * (dirt - 0.5f);
        color = Tint(new Color(0.55f, 0.48f, 0.36f), 0.65f + 0.5f * dirt + 0.15f * (weave - 0.5f));
    }

    /// <summary>
    /// The Palestinian flag, hung on the walls of the corridors and the guards' room (topic 8 of the design):
    /// black, white and green stripes from the top down, and a red triangle at the side of the pole.
    /// The texture is square and the flag's shape is twice as wide as tall, so the picture is stretched across it.
    /// </summary>
    private static void PaintPalestinianFlag(float u, float v, out Color color, out float height)
    {
        // The triangle's point is a third of the way across, in the middle of the height.
        const float trianglePoint = 1f / 3f;
        float cloth = Fbm(u, v, 6, 3, 83);
        height = 0.5f + 0.1f * (cloth - 0.5f);
        Color stripe;
        if (u < trianglePoint * (1f - Mathf.Abs(v - 0.5f) * 2f))
        {
            stripe = new Color(0.8f, 0.08f, 0.14f);
        }
        else if (v > 2f / 3f)
        {
            stripe = new Color(0.06f, 0.06f, 0.06f);
        }
        else if (v > 1f / 3f)
        {
            stripe = new Color(0.93f, 0.92f, 0.88f);
        }
        else
        {
            stripe = new Color(0.02f, 0.47f, 0.24f);
        }
        color = Tint(stripe, 0.85f + 0.3f * cloth);
    }

    /// <summary>
    /// The green flag of Hamas: a green cloth with a band of white writing across the middle.
    /// The writing is drawn as white strokes, not as real letters (real Arabic writing is checked with an Arabic speaker first, as the design says).
    /// </summary>
    private static void PaintHamasFlag(float u, float v, out Color color, out float height)
    {
        const float bandBottom = 0.38f;
        const float bandTop = 0.62f;
        float cloth = Fbm(u, v, 6, 3, 97);
        // Thin wavy strokes inside the band, like a line of handwriting.
        float strokes = StretchedNoise(u, v, 24, 2, 101);
        bool writing = v > bandBottom && v < bandTop && strokes > 0.62f;
        height = 0.5f + 0.1f * (cloth - 0.5f);
        color = Tint(writing ? new Color(0.95f, 0.95f, 0.92f) : new Color(0.04f, 0.5f, 0.24f), 0.85f + 0.3f * cloth);
    }

    /// <summary>The map on the guards' wall: old paper with a grid and the lines of roads and borders.</summary>
    private static void PaintWallMap(float u, float v, out Color color, out float height)
    {
        const float gridLines = 8f;
        const float gridWidth = 0.04f;
        float paper = Fbm(u, v, 5, 4, 113);
        float grid = Mathf.Max(Line(u * gridLines, gridWidth), Line(v * gridLines, gridWidth));
        // The roads and borders: where a smooth noise crosses a level.
        float roads = 1f - Ramp(0f, 0.012f, Mathf.Abs(Noise(u, v, 4, 127) - 0.5f));
        height = 0.5f;
        Color ink = new Color(0.35f, 0.22f, 0.15f);
        Color baseColor = Tint(new Color(0.86f, 0.8f, 0.64f), 0.85f + 0.25f * paper);
        color = Color.Lerp(baseColor, ink, Mathf.Max(grid * 0.35f, roads * 0.8f));
    }

    /// <summary>
    /// The counting wall: scratched lines in groups of five (four lines and one across them), on a see-through picture.
    /// The marks of the captives who were here before, and the first five of the hero.
    /// </summary>
    private static void PaintTallyMarks()
    {
        const int groups = 6;
        var pixels = new Color[Size * Size];
        var random = new System.Random(738);
        Color scratchColor = new Color(1f, 0.98f, 0.92f);

        for (int group = 0; group < groups; group++)
        {
            // Three groups in a row, two rows. Every line is a little crooked, like a hand made it.
            float left = 0.08f + (group % 3) * 0.31f;
            float bottom = group < 3 ? 0.58f : 0.14f;
            for (int line = 0; line < 4; line++)
            {
                float x = left + line * 0.05f;
                float lean = ((float)random.NextDouble() - 0.5f) * 0.03f;
                DrawScratch(pixels, new Vector2(x, bottom), new Vector2(x + lean, bottom + 0.26f + (float)random.NextDouble() * 0.04f), scratchColor);
            }
            DrawScratch(pixels, new Vector2(left - 0.03f, bottom + 0.06f), new Vector2(left + 0.19f, bottom + 0.22f), scratchColor);
        }
        Save("TallyMarks.png", pixels);
    }

    /// <summary>Draws one scratched line into a see-through picture. The ends are given from 0 to 1 across the picture.</summary>
    private static void DrawScratch(Color[] pixels, Vector2 from, Vector2 to, Color color)
    {
        const float halfWidth = 3f;
        Vector2 a = from * Size;
        Vector2 b = to * Size;
        int steps = Mathf.CeilToInt(Vector2.Distance(a, b));
        for (int i = 0; i <= steps; i++)
        {
            Vector2 point = Vector2.Lerp(a, b, (float)i / steps);
            for (int dy = -4; dy <= 4; dy++)
            {
                for (int dx = -4; dx <= 4; dx++)
                {
                    int x = Mathf.RoundToInt(point.x) + dx;
                    int y = Mathf.RoundToInt(point.y) + dy;
                    if (x < 0 || x >= Size || y < 0 || y >= Size)
                    {
                        continue;
                    }
                    // The line is solid in its middle and fades out at its edge.
                    float alpha = Mathf.Clamp01(halfWidth - new Vector2(dx, dy).magnitude) * 0.9f;
                    if (alpha > pixels[y * Size + x].a)
                    {
                        pixels[y * Size + x] = new Color(color.r, color.g, color.b, alpha);
                    }
                }
            }
        }
    }

    // ---------------------------------------------------------------- the noise

    /// <summary>
    /// 0 when x is below "low", 1 when it is above "high", and a soft S-shaped rise between them.
    /// (Unity's own Mathf.SmoothStep is a different thing: it blends between two numbers.)
    /// </summary>
    private static float Ramp(float low, float high, float x)
    {
        float t = Mathf.Clamp01((x - low) / (high - low));
        return t * t * (3f - 2f * t);
    }

    private static Color Tint(Color color, float shade)
    {
        return new Color(Mathf.Clamp01(color.r * shade), Mathf.Clamp01(color.g * shade), Mathf.Clamp01(color.b * shade), 1f);
    }

    /// <summary>1 exactly on a whole number of "position", falling to 0 at "width" away from it. Used for grooves and gaps.</summary>
    private static float Line(float position, float width)
    {
        float distance = Mathf.Abs(Mathf.Repeat(position + 0.5f, 1f) - 0.5f);
        return 1f - Ramp(0f, width, distance);
    }

    /// <summary>A bump near every corner of a 4 by 4 grid: the rivets of the door.</summary>
    private static float Rivets(float u, float v)
    {
        float x = Mathf.Repeat(u * 4f, 1f) - 0.5f;
        float y = Mathf.Repeat(v * 4f, 1f) - 0.5f;
        bool nearEdge = u < 0.25f || u > 0.75f || v < 0.25f || v > 0.75f;
        float distance = new Vector2(x, y).magnitude;
        return nearEdge ? 1f - Ramp(0.06f, 0.1f, distance) : 0f;
    }

    /// <summary>A repeatable "random" number from 0 to 1 for a grid point. The same input always gives the same number.</summary>
    private static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xFFFFFF) / (float)0xFFFFFF;
        }
    }

    /// <summary>
    /// Smooth noise that repeats: random numbers on a grid of "cells" by "cells" points across the texture, blended softly between the points.
    /// The grid wraps around, so the right edge continues into the left edge.
    /// </summary>
    private static float Noise(float u, float v, int cells, int seed)
    {
        float x = u * cells;
        float y = v * cells;
        int x0 = Mathf.FloorToInt(x);
        int y0 = Mathf.FloorToInt(y);
        float tx = Mathf.SmoothStep(0f, 1f, x - x0);
        float ty = Mathf.SmoothStep(0f, 1f, y - y0);
        int xa = ((x0 % cells) + cells) % cells;
        int ya = ((y0 % cells) + cells) % cells;
        int xb = (xa + 1) % cells;
        int yb = (ya + 1) % cells;
        float bottom = Mathf.Lerp(Hash(xa, ya, seed), Hash(xb, ya, seed), tx);
        float top = Mathf.Lerp(Hash(xa, yb, seed), Hash(xb, yb, seed), tx);
        return Mathf.Lerp(bottom, top, ty);
    }

    /// <summary>Several layers of noise, each twice as fine and half as strong as the one before. It gives a natural, cloudy look.</summary>
    private static float Fbm(float u, float v, int cells, int layers, int seed)
    {
        float sum = 0f;
        float strength = 0.5f;
        float total = 0f;
        for (int i = 0; i < layers; i++)
        {
            sum += Noise(u, v, cells, seed + i) * strength;
            total += strength;
            cells *= 2;
            strength *= 0.5f;
        }
        return sum / total;
    }

    /// <summary>Noise that changes quickly along u and slowly along v: streaks. Used for damp on walls, scratches and wood grain.</summary>
    private static float StretchedNoise(float u, float v, int cells, int layers, int seed)
    {
        float sum = 0f;
        float strength = 0.5f;
        float total = 0f;
        for (int i = 0; i < layers; i++)
        {
            // The grid has one eighth of the points along v, so the pattern is eight times longer that way.
            sum += StretchedSample(u, v, cells, Math.Max(1, cells / 8), seed + i) * strength;
            total += strength;
            cells *= 2;
            strength *= 0.5f;
        }
        return sum / total;
    }

    /// <summary>The same blend as Noise, on a grid that has a different number of points along u and along v.</summary>
    private static float StretchedSample(float u, float v, int cellsU, int cellsV, int seed)
    {
        float x = u * cellsU;
        float y = v * cellsV;
        int x0 = Mathf.FloorToInt(x);
        int y0 = Mathf.FloorToInt(y);
        float tx = Mathf.SmoothStep(0f, 1f, x - x0);
        float ty = Mathf.SmoothStep(0f, 1f, y - y0);
        int xa = ((x0 % cellsU) + cellsU) % cellsU;
        int ya = ((y0 % cellsV) + cellsV) % cellsV;
        int xb = (xa + 1) % cellsU;
        int yb = (ya + 1) % cellsV;
        float bottom = Mathf.Lerp(Hash(xa, ya, seed), Hash(xb, ya, seed), tx);
        float top = Mathf.Lerp(Hash(xa, yb, seed), Hash(xb, yb, seed), tx);
        return Mathf.Lerp(bottom, top, ty);
    }
}
