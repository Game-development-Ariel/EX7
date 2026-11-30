using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The map of one level as text: every character is one tile. The level builder reads it and builds the 3D tunnel.
/// It is an asset, so a new level is a new asset and not new code.
///
///  #  wall                 .  floor
///  @  where the hero wakes up        S  the mattress
///  N  the journal          D  the cell door          W  the water bottle
///  L  floor with a bulb above it          K  the bucket          P  a puddle
///  1 2 3 ...  the points of the guard's route, in order
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Level Layout")]
public class LevelLayout : ScriptableObject
{
    public const char Wall = '#';
    public const char HeroStart = '@';
    public const char Mattress = 'S';
    public const char Journal = 'N';
    public const char Door = 'D';
    public const char Water = 'W';
    public const char Bulb = 'L';
    public const char Bucket = 'K';
    public const char Puddle = 'P';

    // The guard's route is the digits 1 to 9 on the map, so a route has up to nine points.
    public const char FirstRouteDigit = '1';
    public const char LastRouteDigit = '9';

    [Tooltip("The rows of the map. Row 0 is the north side. All the rows have the same length")]
    public string[] rows = new string[0];

    [Tooltip("The side of one tile, in meters")]
    public float tileSize = 1.5f;

    [Tooltip("The height of the walls, in meters")]
    public float wallHeight = 2.5f;

    public int RowCount => rows.Length;
    public int ColumnCount => rows.Length == 0 ? 0 : rows[0].Length;

    /// <summary>The symbol at a column and row. Anything outside the map counts as wall.</summary>
    public char SymbolAt(int column, int row)
    {
        if (row < 0 || row >= rows.Length || column < 0 || column >= rows[row].Length)
        {
            return Wall;
        }
        return rows[row][column];
    }

    public bool IsWall(int column, int row)
    {
        return SymbolAt(column, row) == Wall;
    }

    /// <summary>True if one of the 8 tiles around this place is not a wall. A wall deep inside the rock is never seen.</summary>
    public bool TouchesFloor(int column, int row)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (!IsWall(column + dx, row + dy))
                {
                    return true;
                }
            }
        }
        return false;
    }

    /// <summary>
    /// The world position of the middle of a tile, on the floor.
    /// Columns go along X. Rows go down in the text but north is +Z in the world, so the row is flipped.
    /// </summary>
    public Vector3 TileCenter(int column, int row)
    {
        return new Vector3(column * tileSize, 0f, -row * tileSize);
    }

    /// <summary>Every place in the map that has this symbol, as (column, row), from the top row down.</summary>
    public List<Vector2Int> FindAll(char symbol)
    {
        var places = new List<Vector2Int>();
        for (int row = 0; row < rows.Length; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                if (rows[row][column] == symbol)
                {
                    places.Add(new Vector2Int(column, row));
                }
            }
        }
        return places;
    }

    /// <summary>The places of the guard's route: the digits 1, 2, 3... in order, until a digit is missing.</summary>
    public List<Vector2Int> GuardRoute()
    {
        var route = new List<Vector2Int>();
        for (char digit = FirstRouteDigit; digit <= LastRouteDigit; digit++)
        {
            List<Vector2Int> places = FindAll(digit);
            if (places.Count == 0)
            {
                break;
            }
            route.Add(places[0]);
        }
        return route;
    }
}
