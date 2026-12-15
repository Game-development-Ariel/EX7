using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The smart bot's picture of the next minute: for every short step of time and every spot, will a light fall on the spot?
/// A spot is the middle of a tile, or one of three spots on the way to the next tile (a quarter of the way, the border, three quarters):
/// the places the hero passes when he walks from tile to tile. Right under a camera a quarter of a tile decides if he is seen.
/// The forecast walks every guard and turns every camera forward in its head, step after step, and marks the spots their light reaches.
/// The test for "in the light" is the game's own rule (GuardSight.InCone and a wall between), with a margin on top,
/// because a careful player keeps a distance from the edge of a light.
/// </summary>
public class DangerForecast
{
    // The heights of the hero's head, chest and knees above the floor, in meters. A guard who sees any of them sees him.
    private static readonly float[] BodyHeights = { 1.55f, 1.2f, 0.5f };

    // Every tile has seven spots: its middle, three on the way to the tile to the east, and three on the way to the tile to the south.
    // The three on a way are a quarter of the way, the border (half), and three quarters.
    private const int SpotsPerTile = 7;
    private const int Middle = 0;
    private const int FirstEastSpot = 1;
    private const int FirstSouthSpot = 4;

    /// <summary>The spots on the way from a tile to the next, not counting the two middles.</summary>
    public const int SpotsOnAWay = 3;

    // The parts a way is cut into by its spots.
    private const float PartsOfAWay = SpotsOnAWay + 1;

    private static readonly Vector2Int East = new Vector2Int(1, 0);
    private static readonly Vector2Int South = new Vector2Int(0, 1);

    // The far end of a light is too dim to be seen in. This is the part of the light's reach that catches.
    private const float SightPartOfLight = 0.7f;

    // The bot stays this much farther from a light than it must: meters past its reach, and degrees past the edge of its cone.
    private const float RangeMargin = 0.3f;
    private const float AngleMargin = 4f;

    // A guard's body fills the corridor. Closer than this to him, in meters, there is no room to stand.
    private const float BodyBlockDistance = 1f;

    // The forecast of a walking guard is never exact, so a spot he lights in one step counts as lit in the steps next to it too.
    // A camera turns like a clock, so its forecast needs no such doubt.
    private const int StepsOfDoubt = 1;

    // The hero never stands exactly on the middle of a tile. The middle counts as lit when a light falls this far from it, in meters,
    // to any of the four sides. It is a little more than the distance at which the walker says "I am there".
    private const float StandSlack = 0.15f;

    // The middle itself and the four places next to it.
    private static readonly Vector3[] StandPlaces =
    {
        Vector3.zero,
        Vector3.right * StandSlack,
        Vector3.left * StandSlack,
        Vector3.forward * StandSlack,
        Vector3.back * StandSlack,
    };

    // An eye's place is rounded to this many meters when a line of sight is remembered.
    private const float SightGrid = 0.25f;

    // The remembered lines of sight are forgotten when there are more than this, so the memory stays small.
    private const int MostRememberedSights = 200000;

    private const string WallsLayer = "Walls";

    private readonly LevelMap map;
    private readonly List<IWatcherForecast> watchers;
    private readonly bool hasSafeTile;
    private readonly Vector2Int safeTile;
    private readonly int wallsMask;
    private readonly int columns;
    private readonly int rows;
    private readonly Dictionary<long, bool> blockedSights = new Dictionary<long, bool>();

    // The spots a hero can be on right now, and where each is in the world.
    private readonly List<int> openSpots = new List<int>();
    private readonly List<Vector3> openPlaces = new List<Vector3>();

    // Where the spots of each tile are in the two lists above: the first one, and how many.
    private int[] firstSpotOfTile = new int[0];
    private int[] spotCountOfTile = new int[0];

    // For every step and spot: is it lit, and for how many steps in a row from this one it stays dark.
    private bool[][] lit = new bool[0][];
    private int[][] safeRun = new int[0][];

    /// <summary>The safe tile is the hero's mattress: by the game's rule a hero on his mattress is never caught by an eye. Null in the tutorial.</summary>
    public DangerForecast(LevelMap map, List<IWatcherForecast> watchers, Vector2Int? safeTile)
    {
        this.map = map;
        this.watchers = watchers;
        hasSafeTile = safeTile != null;
        this.safeTile = safeTile ?? Vector2Int.zero;
        wallsMask = LayerMask.GetMask(WallsLayer);
        columns = map.Layout.ColumnCount;
        rows = map.Layout.RowCount;
    }

    /// <summary>The number of the last step. Step 0 is now.</summary>
    public int LastStep { get; private set; }

    public float StepSeconds { get; private set; }

    public float StartTime { get; private set; }

    public int TileCount => columns * rows;

    /// <summary>The number of a tile in the tables.</summary>
    public int IndexOf(Vector2Int tile)
    {
        return tile.y * columns + tile.x;
    }

    /// <summary>For how many steps in a row, starting at this step, the middle of the tile stays out of every light. 0 when it is lit at this step.</summary>
    public int SafeSteps(int step, Vector2Int tile)
    {
        return safeRun[step][IndexOf(tile) * SpotsPerTile + Middle];
    }

    /// <summary>
    /// The same for a spot on the way from a tile to a tile next to it. spotOnWay counts from the first tile:
    /// 1 is a quarter of the way, 2 is the border, 3 is three quarters.
    /// </summary>
    public int SafeStepsOnWay(int step, Vector2Int tile, Vector2Int next, int spotOnWay)
    {
        return safeRun[step][WaySpot(tile, next, spotOnWay)];
    }

    /// <summary>Things changed in the tunnel (a door opened, earth was dug): lines of sight have to be checked again.</summary>
    public void ForgetSights()
    {
        blockedSights.Clear();
    }

    /// <summary>Imagines the time from now on, in steps of stepSeconds, and fills the tables.</summary>
    public void Build(float stepSeconds, int lastStep)
    {
        StepSeconds = stepSeconds;
        LastStep = lastStep;
        StartTime = Time.time;
        MakeRoom();
        ListOpenSpots();
        if (blockedSights.Count > MostRememberedSights)
        {
            blockedSights.Clear();
        }
        foreach (IWatcherForecast watcher in watchers)
        {
            watcher.Sync();
            for (int step = 0; step <= lastStep; step++)
            {
                Mark(watcher.Pose, step);
                watcher.Advance(stepSeconds);
            }
        }
        CountSafeRuns();
    }

    /// <summary>The number of a spot on the way between two tiles next to each other. A way belongs to its west or north tile.</summary>
    private int WaySpot(Vector2Int tile, Vector2Int next, int spotOnWay)
    {
        Vector2Int side = next - tile;
        if (side == East)
        {
            return IndexOf(tile) * SpotsPerTile + FirstEastSpot + spotOnWay - 1;
        }
        if (side == South)
        {
            return IndexOf(tile) * SpotsPerTile + FirstSouthSpot + spotOnWay - 1;
        }
        // The other tile is to the west or the north. The way is the other tile's, counted from its side.
        return WaySpot(next, tile, SpotsOnAWay + 1 - spotOnWay);
    }

    private void MakeRoom()
    {
        int spotCount = TileCount * SpotsPerTile;
        if (lit.Length < LastStep + 1)
        {
            lit = new bool[LastStep + 1][];
            safeRun = new int[LastStep + 1][];
            for (int step = 0; step <= LastStep; step++)
            {
                lit[step] = new bool[spotCount];
                safeRun[step] = new int[spotCount];
            }
        }
        for (int step = 0; step <= LastStep; step++)
        {
            System.Array.Clear(lit[step], 0, spotCount);
        }
    }

    /// <summary>Lists the spots a hero can be on: the middle of every open tile, and the spots on its ways to open tiles to the east and south.</summary>
    private void ListOpenSpots()
    {
        openSpots.Clear();
        openPlaces.Clear();
        if (firstSpotOfTile.Length < TileCount)
        {
            firstSpotOfTile = new int[TileCount];
            spotCountOfTile = new int[TileCount];
        }
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                var tile = new Vector2Int(column, row);
                // On and around the mattress no eye catches the hero, so its spots are never listed and stay dark.
                firstSpotOfTile[IndexOf(tile)] = openSpots.Count;
                spotCountOfTile[IndexOf(tile)] = 0;
                if (!map.CanPass(tile) || IsSafe(tile))
                {
                    continue;
                }
                AddSpot(IndexOf(tile) * SpotsPerTile + Middle, map.Center(tile));
                foreach (Vector2Int side in new[] { East, South })
                {
                    if (!map.CanPass(tile + side) || IsSafe(tile + side))
                    {
                        continue;
                    }
                    for (int spotOnWay = 1; spotOnWay <= SpotsOnAWay; spotOnWay++)
                    {
                        Vector3 place = Vector3.Lerp(map.Center(tile), map.Center(tile + side), spotOnWay / PartsOfAWay);
                        AddSpot(WaySpot(tile, tile + side, spotOnWay), place);
                    }
                }
                spotCountOfTile[IndexOf(tile)] = openSpots.Count - firstSpotOfTile[IndexOf(tile)];
            }
        }
    }

    private bool IsSafe(Vector2Int tile)
    {
        return hasSafeTile && tile == safeTile;
    }

    private void AddSpot(int spot, Vector3 place)
    {
        openSpots.Add(spot);
        openPlaces.Add(place);
    }

    /// <summary>Marks the spots that this eye lights at this step, and the spots its body fills. Only the tiles close enough to the eye are looked at.</summary>
    private void Mark(EyePose eye, int step)
    {
        float reach = eye.Range * SightPartOfLight + RangeMargin;
        int doubt = eye.HasBody ? StepsOfDoubt : 0;
        int from = Mathf.Max(0, step - doubt);
        int to = Mathf.Min(LastStep, step + doubt);
        Vector2Int eyeTile = map.TileOf(eye.Position);
        // One tile more than the reach, because a tile's spots go half a tile past its middle.
        int tilesAround = Mathf.CeilToInt(reach / map.Layout.tileSize) + 1;
        for (int row = Mathf.Max(0, eyeTile.y - tilesAround); row <= Mathf.Min(rows - 1, eyeTile.y + tilesAround); row++)
        {
            for (int column = Mathf.Max(0, eyeTile.x - tilesAround); column <= Mathf.Min(columns - 1, eyeTile.x + tilesAround); column++)
            {
                int tile = row * columns + column;
                for (int i = firstSpotOfTile[tile]; i < firstSpotOfTile[tile] + spotCountOfTile[tile]; i++)
                {
                    MarkSpot(eye, i, reach, from, to);
                }
            }
        }
    }

    private void MarkSpot(EyePose eye, int i, float reach, int from, int to)
    {
        Vector3 place = openPlaces[i];
        Vector3 away = place - eye.Position;
        away.y = 0f;
        bool isLit = eye.IsOn && away.magnitude <= reach && SeesSpot(eye, place, reach, openSpots[i]);
        bool isFilled = eye.HasBody && (place - eye.BodyPosition).magnitude < BodyBlockDistance;
        if (isLit || isFilled)
        {
            for (int marked = from; marked <= to; marked++)
            {
                lit[marked][openSpots[i]] = true;
            }
        }
    }

    /// <summary>True when the eye would see a hero on the spot. On the middle of a tile he stands, so the places next to it are checked too.</summary>
    private bool SeesSpot(EyePose eye, Vector3 floorPlace, float reach, int spot)
    {
        int places = spot % SpotsPerTile == Middle ? StandPlaces.Length : 1;
        for (int i = 0; i < places; i++)
        {
            if (Sees(eye, floorPlace + StandPlaces[i], reach, spot * StandPlaces.Length + i))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>True when the eye would see a hero who stands on the place: a part of his body is in the cone, and no wall is between.</summary>
    private bool Sees(EyePose eye, Vector3 floorPlace, float reach, int spot)
    {
        for (int part = 0; part < BodyHeights.Length; part++)
        {
            Vector3 place = floorPlace + Vector3.up * BodyHeights[part];
            bool isInCone = GuardSight.InCone(eye.Forward, place - eye.Position, reach, eye.Angle + AngleMargin);
            if (isInCone && !IsBlocked(eye.Position, place, spot * BodyHeights.Length + part))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// True when a wall is on the straight line from the eye to the place. The answer is remembered under the number of the place
    /// (spot and part of the body) and the eye's rounded position, because guards walk the same round again and again.
    /// </summary>
    private bool IsBlocked(Vector3 eyePosition, Vector3 place, int placeNumber)
    {
        long key = SightKey(eyePosition, placeNumber);
        if (!blockedSights.TryGetValue(key, out bool isBlocked))
        {
            isBlocked = Physics.Linecast(eyePosition, place, wallsMask);
            blockedSights[key] = isBlocked;
        }
        return isBlocked;
    }

    /// <summary>One number for "from this eye place to this place". The eye's position is rounded to a small grid.</summary>
    private static long SightKey(Vector3 eyePosition, int placeNumber)
    {
        // Room for each rounded coordinate, and for the number of the place.
        const long Room = 4096;
        // Added to every number, so places on both sides of zero fit in the room.
        const long MiddleOfRoom = Room / 2;
        const long RoomForPlace = Room * Room;
        long x = Mathf.RoundToInt(eyePosition.x / SightGrid) + MiddleOfRoom;
        long y = Mathf.RoundToInt(eyePosition.y / SightGrid) + MiddleOfRoom;
        long z = Mathf.RoundToInt(eyePosition.z / SightGrid) + MiddleOfRoom;
        return ((x * Room + y) * Room + z) * RoomForPlace + placeNumber;
    }

    /// <summary>Goes back from the last step to the first, and counts for every spot how long it stays dark from each step.</summary>
    private void CountSafeRuns()
    {
        int spotCount = TileCount * SpotsPerTile;
        for (int step = LastStep; step >= 0; step--)
        {
            for (int spot = 0; spot < spotCount; spot++)
            {
                if (lit[step][spot])
                {
                    safeRun[step][spot] = 0;
                }
                else
                {
                    safeRun[step][spot] = step == LastStep ? 1 : safeRun[step + 1][spot] + 1;
                }
            }
        }
    }
}
