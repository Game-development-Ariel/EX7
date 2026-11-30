using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds the scene of every level (easy, medium, hard) from its LevelSettings asset, the same way the tutorial is built:
/// the tunnel with a floor color for every area, the things on the map and the dressing of the areas, the hero on his mattress,
/// the doors, the guards on their routes, the security cameras, the sounds and the HUD.
/// A level is a map to walk through: there are no tasks yet. The guards and the cameras catch, and a catch takes the hero
/// back to his mattress. Run it from Tools > Tunnel > Build Level Scenes after changing a level asset or a builder.
/// </summary>
public static class LevelSceneBuilder
{
    private const string MeshesFolder = "Assets/Meshes/";
    private const float AmbienceVolume = 0.45f;
    // The electrical room's door stands open this wide, as wide as the cell door swings when it opens.
    private const float InnerDoorOpenAngle = 100f;

    [MenuItem("Tools/Tunnel/Build Level Scenes")]
    public static void BuildAll()
    {
        if (TextureFactory.IsMissing)
        {
            TextureFactory.PaintAll();
        }
        foreach (LevelSettings level in GameAssets.Levels)
        {
            Build(level);
        }
        GameAssets.PutScenesInTheBuild();
        AssetDatabase.SaveAssets();
        // Back to the tutorial, where the game starts.
        EditorSceneManager.OpenScene(GameAssets.ScenePath);
    }

    /// <summary>
    /// Checks a map before building it, and writes every problem as an error: rows of different lengths, characters
    /// that are not in the legend, a missing mattress or cell door, and guard routes that go through rock.
    /// </summary>
    public static bool IsReadyToBuild(LevelLayout layout)
    {
        var problems = new List<string>();
        foreach (int row in layout.RowsOfWrongLength())
        {
            problems.Add($"row {row} is {layout.rows[row].Length} characters long instead of {layout.rows[0].Length}");
        }
        foreach (char symbol in layout.UnknownSymbols())
        {
            problems.Add($"'{symbol}' is not in the legend");
        }
        foreach (char needed in new[] { LevelLayout.Mattress, LevelLayout.Door })
        {
            if (layout.FindAll(needed).Count == 0)
            {
                problems.Add($"there is no '{needed}'");
            }
        }
        for (int i = 0; i < layout.guards.Count; i++)
        {
            foreach (string problem in layout.guards[i].Problems(layout))
            {
                problems.Add($"guard {i + 1}: {problem}");
            }
        }
        foreach (string problem in problems)
        {
            Debug.LogError($"{layout.name}: {problem}");
        }
        return problems.Count == 0;
    }

    private static void Build(LevelSettings level)
    {
        LevelLayout layout = level.layout;
        if (!IsReadyToBuild(layout))
        {
            return;
        }
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SceneBuilder.SetDarkness();
        LevelDressing dressing = GameAssets.Dressing;
        Dictionary<Vector2Int, int> digLayers = DigLayers(layout, dressing);
        Dictionary<Vector2Int, Zone> zones = LevelZones.Map(layout);

        GameObject tunnel = TunnelBuilder.Build(layout, MeshesFolder + level.sceneName + "Tunnel.asset",
            tile => MaterialsOf(tile, zones, dressing, digLayers));
        var guardsWay = new HashSet<Vector2Int>();
        foreach (GuardRoute route in layout.guards)
        {
            guardsWay.UnionWith(route.WalkedTiles(layout));
        }
        LevelPropBuilder.MapProps(layout, tunnel.transform);
        LevelPropBuilder.SymbolProps(layout, dressing, digLayers, tunnel.transform);
        LevelPropBuilder.Dress(layout, dressing, guardsWay, tunnel.transform);

        Vector3 start = layout.TileCenter(layout.HeroStartTile());
        // He wakes up on his mattress, facing the cell door, as in every stage of the design.
        Vector3 cellDoor = layout.TileCenter(layout.FindAll(LevelLayout.Door)[0]);
        GameObject hero = HeroBuilder.Build(start, cellDoor - start, out Transform head);
        BuildMattress(layout, tunnel.transform);
        MarkStillThings(tunnel.transform);
        BuildDoors(layout, hero.transform);

        var eyes = new List<Object>();
        for (int i = 0; i < layout.guards.Count; i++)
        {
            eyes.Add(GuardBuilder.Build(layout, layout.guards[i], "Guard " + (i + 1), head));
        }
        int cameraNumber = 0;
        foreach (char camera in new[] { LevelLayout.CameraOne, LevelLayout.CameraTwo })
        {
            foreach (Vector2Int wallTile in layout.FindAll(camera))
            {
                eyes.Add(CameraBuilder.Build(layout, wallTile, cameraNumber, level, head));
                cameraNumber++;
            }
        }

        var game = new GameObject("Game");
        LevelStart levelStart = game.AddComponent<LevelStart>();
        SetupTools.SetField(levelStart, "openingFinished", GameAssets.OpeningFinished);
        SetupTools.SetField(levelStart, "eyesOpen", GameAssets.EyesOpen);
        SetupTools.SetField(levelStart, "heroAwake", GameAssets.HeroAwake);
        DangerMeter danger = game.AddComponent<DangerMeter>();
        SetupTools.SetArray(danger, "guards", eyes.ToArray());
        GameSettings settings = game.AddComponent<GameSettings>();
        SetupTools.SetField(settings, "mouseLook", hero.GetComponent<MouseLook>());
        SetupTools.SetField(settings, "pictureLook", PostFxBuilder.Build(head.GetComponent<Camera>()));
        BuildSounds(danger);
        HudBuilder.BuildForLevel(game, danger, level.caption);

        EditorSceneManager.SaveScene(scene, GameAssets.LevelScenePath(level));
        Debug.Log("Level built and saved: " + GameAssets.LevelScenePath(level));
    }

    /// <summary>
    /// The earth layer of every tile of the tunnel he digs, by how far it is from the sandbags where the tunnel starts:
    /// the first part of the way is sand, then wet brown earth, then dark earth.
    /// </summary>
    private static Dictionary<Vector2Int, int> DigLayers(LevelLayout layout, LevelDressing dressing)
    {
        var layers = new Dictionary<Vector2Int, int>();
        List<Vector2Int> sandbags = layout.FindAll(LevelLayout.Sandbags);
        if (sandbags.Count == 0)
        {
            return layers;
        }
        Dictionary<Vector2Int, int> steps = layout.StepsFrom(sandbags[0], layout.IsDigTile);
        int longest = 0;
        foreach (int count in steps.Values)
        {
            longest = Mathf.Max(longest, count);
        }
        foreach (KeyValuePair<Vector2Int, int> entry in steps)
        {
            // The sandbags themselves are step 0, and they are not part of the tunnel.
            if (entry.Value > 0)
            {
                layers[entry.Key] = LevelDressing.LayerAt(entry.Value, longest, dressing.earthLayers.Length);
            }
        }
        return layers;
    }

    /// <summary>The floor and wall materials of a tile: the area's floor and concrete walls, or bare earth in the tunnel he dug.</summary>
    private static Material[] MaterialsOf(Vector2Int tile, Dictionary<Vector2Int, Zone> zones, LevelDressing dressing, Dictionary<Vector2Int, int> digLayers)
    {
        if (digLayers.TryGetValue(tile, out int layer) && dressing.earthLayers.Length > 0)
        {
            Material earth = GameAssets.EarthLayer(layer, dressing.earthLayers[layer]);
            return new[] { earth, earth };
        }
        Zone zone = zones.TryGetValue(tile, out Zone found) ? found : Zone.Corridor;
        ZoneDressing look = dressing.For(zone);
        Material floor = look != null ? GameAssets.ZoneFloor(zone, look.floorTint) : GameAssets.EarthFloor;
        return new[] { floor, GameAssets.ConcreteWall };
    }

    /// <summary>
    /// Marks every part of the tunnel that never moves for static batching: when the game is built, Unity joins the parts
    /// that share a material into one big mesh, and draws it at once instead of part after part. A level has hundreds of
    /// small parts (the legs of a chair, a glass of tea), so this is what keeps it fast in the browser. Nothing changes in the look.
    /// The halos of the bulbs turn to face the player (Billboard), so they and their children are left out.
    /// A thing that will move later (a cable he picks up, earth he digs) must be built outside the tunnel, or be left out here too.
    /// </summary>
    private static void MarkStillThings(Transform tunnel)
    {
        foreach (Transform part in tunnel.GetComponentsInChildren<Transform>(true))
        {
            if (part.GetComponentInParent<Billboard>(true) != null)
            {
                continue;
            }
            StaticEditorFlags flags = GameObjectUtility.GetStaticEditorFlags(part.gameObject);
            GameObjectUtility.SetStaticEditorFlags(part.gameObject, flags | StaticEditorFlags.BatchingStatic);
        }
    }

    private static void BuildMattress(LevelLayout layout, Transform tunnel)
    {
        var mattress = SetupTools.Child(tunnel, "Mattress");
        mattress.transform.position = layout.TileCenter(layout.FindAll(LevelLayout.Mattress)[0]);
        PropBuilder.MattressShapes(mattress.transform);
    }

    /// <summary>
    /// The cell door opens with E, as in the tutorial. The electrical room's door stands open: the guard of that room
    /// walks in and out through it all the time.
    /// </summary>
    private static void BuildDoors(LevelLayout layout, Transform hero)
    {
        foreach (Vector2Int place in layout.FindAll(LevelLayout.Door))
        {
            GameObject hinge = PropBuilder.Door(layout, place);
            Door door = hinge.AddComponent<Door>();
            SetupTools.SetField(door, "hero", hero);
            SetupTools.SetField(door, "doorOpened", GameAssets.DoorOpened);
        }
        foreach (Vector2Int place in layout.FindAll(LevelLayout.InnerDoor))
        {
            GameObject hinge = PropBuilder.Door(layout, place, "Electrical Room Door");
            hinge.transform.rotation *= Quaternion.Euler(0f, InnerDoorOpenAngle, 0f);
        }
    }

    private static void BuildSounds(DangerMeter danger)
    {
        var sounds = new GameObject("Sounds");
        AudioSource ambience = SceneBuilder.AddSource(sounds.transform, "Ambience", GameAssets.Sound("Ambience"), AmbienceVolume);
        SetupTools.SetField(ambience.gameObject.AddComponent<LoopOnEvent>(), "gameEvent", GameAssets.OpeningFinished);

        AudioSource heart = SceneBuilder.AddSource(sounds.transform, "Heartbeat", GameAssets.Sound("Heartbeat"), 0f);
        SetupTools.SetField(heart.gameObject.AddComponent<Heartbeat>(), "danger", danger);

        GameObject effects = SceneBuilder.AddSource(sounds.transform, "Effects", null, 1f).gameObject;
        SceneBuilder.AddSound(effects, GameAssets.OpeningFinished, "Wake");
        SceneBuilder.AddSound(effects, GameAssets.PlayerCaught, GameAssets.BeatingSound);
        SceneBuilder.AddSound(effects, GameAssets.DoorOpened, "CrateTouch");
    }
}
