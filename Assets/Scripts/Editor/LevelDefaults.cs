using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The first values of the level assets: the maps of the three levels as drawn in the vision document
/// (Light-in-the-Tunnel/story-and-levels.md, stages 2 to 4), the guards' routes from the text under each map,
/// and the dressing of every area from topic 8 of the design (world building).
/// An asset is created from these only when it is missing. After that the asset is the truth: changes made in the
/// Inspector are kept, and nothing here runs again.
///
/// Two symbols differ from the vision's drawings, because the shared legend already uses them:
/// the two cables (1 and 2 in the drawings) are 'c', and the broken lamp (L in the drawing) is 'M'.
/// </summary>
public static class LevelDefaults
{
    private const string LevelsFolder = "Assets/Data/Levels/";
    private const string DressingPath = LevelsFolder + "LevelDressing.asset";

    // How long the guards stand, in seconds.
    // The vision: the patrolling guard "stops five seconds at every end".
    private const float PatrolEndSeconds = 5f;
    // The vision: the guard of the electrical room "sits twenty seconds" before he walks.
    private const float SeatedSeconds = 20f;
    // The guard who checks the cell waits in the guards' room this long, so with his walk there and back
    // his whole round is about sixty seconds, as in the vision.
    private const float CellCheckWaitSeconds = 27f;
    // He looks at the cell door this long before he goes back.
    private const float AtTheDoorSeconds = 3f;
    // The tutorial's guard stands a moment at every corner of the ring.
    private const float TutorialStopSeconds = 1.5f;
    private const float WalkingSpeed = 1.4f;

    // The cameras of each level. The cone angles are from topic 1.2 of the design (45, 60, 75 degrees).
    // The hardest level's camera turns fastest: the design has a camera that turns every eight seconds.
    private const float EasyCone = 45f;
    private const float MediumCone = 60f;
    private const float HardCone = 75f;
    private const float NormalSweep = 90f;
    private const float WideSweep = 120f;
    private const float EasySweepSeconds = 12f;
    private const float MediumSweepSeconds = 10f;
    private const float HardSweepSeconds = 8f;

    private static readonly string[] TutorialRows =
    {
        "#######################",
        "###########.###########",
        "#S@L.#...........######",
        "#....#.#########.######",
        "#N...D.#########L.W####",
        "#K...#.#########.######",
        "#....#..P..L.....######",
        "###########.###########",
        "#######################",
    };

    // Stage 2, "day 23": the cell, the corridor, the guards' room, the storeroom, and a turn with a wall of sandbags.
    private static readonly string[] EasyRows =
    {
        "##########################",
        "#......###########rrrrrr##",
        "#.S....####C######rrrrrr##",
        "#......D.H........rrrrrr##",
        "#......####.##############",
        "#......####.##############",
        "###########.H#############",
        "##########BQ.....#########",
        "###############T.#########",
        "#############ssssss#######",
        "#############sFWssQ#######",
        "#############ssssss#######",
        "##########################",
    };

    // Stage 3, "day 140": the same tunnel two rows lower, with the electrical room and the corridor that fell in.
    private static readonly string[] MediumRows =
    {
        "##################################",
        "############ceee##################",
        "############eeeg##################",
        "#......######d####rrrMrr##########",
        "#.S....####C#.####rrrrrr##########",
        "#......D.H........rrrrrr##########",
        "#......####.######################",
        "#......####.######################",
        "###########.H###########V#########",
        "#######~~~B..........xxx......c###",
        "###############T.#################",
        "#############ssssss###############",
        "#############sFWssQ###############",
        "#############ssssss###############",
        "##################################",
        "##################################",
    };

    // Stage 4, "the night": the same tunnel, and the tunnel he digs west from the sandbags. The mattress is the only quiet place.
    private static readonly string[] HardRows =
    {
        "##################################",
        "############ceee##################",
        "############eeeg##################",
        "#......######d####rrrMrr##########",
        "#.S....####C#.####rrrrrr##########",
        "#......D.H........rrrrrr##########",
        "#......####.######################",
        "#......####.######################",
        "###########.H###########V#########",
        "###~~~~===B..........xxx......c###",
        "#~~~###########T.#################",
        "#Y###########ssssss###############",
        "#O###########sFWsss###############",
        "#############ssssss###############",
        "##################################",
        "##################################",
    };

    public static void FillTutorial(LevelLayout layout)
    {
        layout.rows = TutorialRows;
        // Around the ring, standing a moment at every corner.
        layout.guards = new List<GuardRoute>
        {
            Route((6, 2, TutorialStopSeconds), (16, 2, TutorialStopSeconds), (16, 6, TutorialStopSeconds), (6, 6, TutorialStopSeconds)),
        };
    }

    /// <summary>The three levels, easy first. Each asset is created from the design if it is missing.</summary>
    public static LevelSettings[] Levels()
    {
        LevelSettings easy = Level("Easy", "Day 23  ·  easy", "Day 23.", EasyRows, EasyGuards(), EasyCone, NormalSweep, EasySweepSeconds, FillEasy);
        LevelSettings medium = Level("Medium", "Day 140  ·  medium", "Day 140.", MediumRows, MediumGuards(), MediumCone, NormalSweep, MediumSweepSeconds, FillMedium);
        LevelSettings hard = Level("Hard", "The night  ·  hard", "Tonight.", HardRows, HardGuards(), HardCone, WideSweep, HardSweepSeconds, FillHard);
        return new[] { easy, medium, hard };
    }

    // The verses of the design's table, in English. Each level says its own, in this order.
    private const string WaitForTheLord = "\"Wait for the Lord. Be strong, and let your heart take courage.\"\nPsalms 27:14";
    private const string KeeperOfIsrael = "\"Behold, He who keeps Israel will neither slumber nor sleep.\"\nPsalms 121:4";
    private const string LiftMyEyes = "\"I lift up my eyes to the mountains. From where will my help come?\nMy help comes from the Lord, maker of heaven and earth.\"\nPsalms 121:1-2";
    private const string HopeForYourFuture = "\"There is hope for your future, says the Lord,\nand your children will come back to their own border.\"\nJeremiah 31:17";

    // Stage 2 of the design, "day 23": learn the guard, find the marks and the soft wall, and bring food. One guard, one camera.
    // The hope numbers are the design's table "the progress between the stages", and the price of a catch is topic 1.2 (5, 10, 20).
    // The fall of the hope per minute is lower than the design's first guess (5, 7, 10): with those a careful player lost
    // the day before he could finish. The design says these numbers are tuned after playing.
    private static void FillEasy(LevelSettings level)
    {
        level.openingThought = "No tray today. If I don't go, I don't eat.\nAnd the journal says: \"We counted too. Find us.\"";
        level.endThought = "Day 23. There is a place to dig.\nBut in the dark I can't. I need light.";
        level.nextScene = "LevelMedium";
        level.showsTaskMarker = true;
        level.findTheMarks = true;
        level.bringFood = true;
        level.hopeAtStart = 50;
        level.hopeCeiling = 90;
        level.hopeLostPerMinute = 3f;
        level.hopeLostWhenCaught = 5;
        level.prayerSeconds = 4f;
        level.secondsBetweenPrayers = 60f;
        level.verses = new[] { WaitForTheLord, KeeperOfIsrael };
    }

    // Stage 3, "day 140": build the lamp from two cables and a bulb, and dig the first three meters. Two guards, two cameras,
    // a bombing every minute and a half, and the breaking point in the middle.
    private static void FillMedium(LevelSettings level)
    {
        level.openingThought = "Day 140. I am weaker. But I have a plan.\nTwo cables and a bulb, and then: the sandbags.";
        level.endThought = "Day 140. Three meters. The light holds.";
        level.nextScene = "LevelHard";
        level.bringFood = true;
        level.foodIsOptional = true;
        level.buildTheLamp = true;
        level.hasBreakingPoint = true;
        level.hopeAtStart = 40;
        level.hopeCeiling = 75;
        level.hopeLostPerMinute = 3f;
        level.hopeLostWhenCaught = 10;
        level.prayerSeconds = 5f;
        level.secondsBetweenPrayers = 90f;
        level.verses = new[] { LiftMyEyes, WaitForTheLord };
        level.digSecondsPerMeter = 6f;
        level.secondsBetweenBombings = 90f;
        level.secondsWithoutPower = 5f;
    }

    // Stage 4, "the night": dig the last seven meters and the root, in a few trips. Three guards, and the third checks the cell
    // about every minute: whoever is not on the mattress then is caught. The lamp has a battery of 65 seconds.
    private static void FillHard(LevelSettings level)
    {
        level.openingThought = "Tonight. Seven meters, and I am out.\nHe looks into the cell every minute. I must be on the mattress when he does.";
        level.endThought = "The earth opens. Cold air.";
        level.nextScene = EndingBuilder.SceneName;
        level.isLastLevel = true;
        level.bringFood = true;
        level.foodIsOptional = true;
        level.canWriteOnSandbag = true;
        level.hopeAtStart = 50;
        level.hopeCeiling = 60;
        level.hopeLostPerMinute = 3f;
        level.hopeLostWhenCaught = 20;
        level.prayerSeconds = 6f;
        level.secondsBetweenPrayers = 120f;
        level.verses = new[] { HopeForYourFuture, LiftMyEyes };
        level.digSecondsPerMeter = 6f;
        level.startsWithLamp = true;
        level.lampBatterySeconds = 65f;
        level.secondsBetweenBombings = 70f;
        level.secondsWithoutPower = 6f;
        // The third guard of the list checks the cell, and the third stop of his route is the cell door.
        level.guardWhoChecksTheCell = 3;
        level.cellDoorStop = 3;
    }

    // The vision: one guard leaves the guards' room, walks west to the junction, south, east, and south to the storeroom,
    // stopping five seconds at every end. The way back is listed too, because a route goes back to its first stop.
    private static List<GuardRoute> EasyGuards()
    {
        return new List<GuardRoute>
        {
            Route((18, 3, PatrolEndSeconds), (11, 3, 0f), (11, 7, 0f), (16, 7, 0f), (16, 9, PatrolEndSeconds), (16, 7, 0f), (11, 7, 0f), (11, 3, 0f)),
        };
    }

    // The vision: the first guard walks the same route two rows lower. The second sits in the electrical room,
    // then walks out through its door to the turn by the sandbags and back.
    private static List<GuardRoute> MediumGuards()
    {
        return new List<GuardRoute>
        {
            Route((18, 5, PatrolEndSeconds), (11, 5, 0f), (11, 9, 0f), (16, 9, 0f), (16, 11, PatrolEndSeconds), (16, 9, 0f), (11, 9, 0f), (11, 5, 0f)),
            Route((15, 2, SeatedSeconds), (13, 2, 0f), (13, 5, 0f), (11, 5, 0f), (11, 9, 0f), (11, 5, 0f), (13, 5, 0f), (13, 2, 0f)),
        };
    }

    // The vision: the two guards of the medium level, and a third who leaves the guards' room about every sixty seconds
    // to check the cell.
    private static List<GuardRoute> HardGuards()
    {
        List<GuardRoute> guards = MediumGuards();
        guards.Add(Route((20, 4, CellCheckWaitSeconds), (20, 5, 0f), (8, 5, AtTheDoorSeconds), (20, 5, 0f)));
        return guards;
    }

    private static GuardRoute Route(params (int Column, int Row, float Seconds)[] stops)
    {
        var route = new GuardRoute { speed = WalkingSpeed };
        foreach ((int column, int row, float seconds) in stops)
        {
            route.stops.Add(new RouteStop { tile = new Vector2Int(column, row), seconds = seconds });
        }
        return route;
    }

    private static LevelSettings Level(string name, string menuLabel, string caption, string[] rows, List<GuardRoute> guards,
        float cone, float sweep, float sweepSeconds, System.Action<LevelSettings> fillTheGame)
    {
        string layoutPath = LevelsFolder + name + "Layout.asset";
        LevelLayout layout = AssetDatabase.LoadAssetAtPath<LevelLayout>(layoutPath);
        if (layout == null)
        {
            layout = SetupTools.Asset<LevelLayout>(layoutPath);
            layout.rows = rows;
            layout.guards = guards;
            EditorUtility.SetDirty(layout);
        }

        string settingsPath = LevelsFolder + name + "Level.asset";
        LevelSettings level = AssetDatabase.LoadAssetAtPath<LevelSettings>(settingsPath);
        if (level == null)
        {
            level = SetupTools.Asset<LevelSettings>(settingsPath);
            level.menuLabel = menuLabel;
            level.sceneName = "Level" + name;
            level.caption = caption;
            level.layout = layout;
            level.cameraConeAngle = cone;
            level.cameraSweepAngle = sweep;
            level.cameraSweepSeconds = sweepSeconds;
            fillTheGame(level);
            EditorUtility.SetDirty(level);
        }
        return level;
    }

    /// <summary>The dressing that all the levels share. Created from topic 8 of the design if it is missing.</summary>
    public static LevelDressing Dressing()
    {
        LevelDressing dressing = AssetDatabase.LoadAssetAtPath<LevelDressing>(DressingPath);
        if (dressing != null)
        {
            return dressing;
        }
        dressing = SetupTools.Asset<LevelDressing>(DressingPath);
        // Soft colors, as decided for the game: every area has its own floor, so the player knows where he is.
        dressing.zones = new List<ZoneDressing>
        {
            Dress(Zone.Cell, new Color(0.78f, 0.74f, 0.7f),
                (PropKind.Bucket, 1), (PropKind.Journal, 1)),
            // Topic 8: hanging lamps, Palestinian flags and Hamas symbols along the corridors. The pipes and cables are on every corridor tile anyway.
            // Four bulbs and not more: every light is worked out again in every frame, and in the browser that is what slows a level down.
            Dress(Zone.Corridor, new Color(0.95f, 0.9f, 0.85f),
                (PropKind.HangingBulb, 4), (PropKind.PalestinianFlag, 3), (PropKind.HamasFlag, 2)),
            // Topic 8: a strong light, plastic chairs, tea, a radio, a fan, a weapon against the wall, mattresses, snacks, flags and a map.
            Dress(Zone.GuardRoom, new Color(1f, 0.86f, 0.7f),
                (PropKind.StrongLamp, 1), (PropKind.PlasticChair, 3), (PropKind.TeaTable, 1), (PropKind.Radio, 1), (PropKind.Fan, 1),
                (PropKind.Rifle, 1), (PropKind.GuardMattress, 2), (PropKind.SnackBags, 1),
                (PropKind.PalestinianFlag, 1), (PropKind.HamasFlag, 1), (PropKind.WallMap, 1)),
            // Topic 8: humanitarian aid crates, bottles of water and sacks of flour.
            Dress(Zone.Storeroom, new Color(0.92f, 0.85f, 0.68f),
                (PropKind.HangingBulb, 1), (PropKind.AidCrate, 3), (PropKind.WaterPack, 2), (PropKind.FlourSack, 2)),
            // Topic 8: old electric panels and broken lamps.
            Dress(Zone.ElectricalRoom, new Color(0.7f, 0.76f, 0.82f),
                (PropKind.BrokenLamp, 1), (PropKind.ElectricPanel, 3)),
            Dress(Zone.DugTunnel, new Color(0.85f, 0.75f, 0.55f)),
        };
        // Topic 8: "sand, then wet brown earth, then dark earth, and at the end the root".
        dressing.earthLayers = new[] { new Color(0.85f, 0.75f, 0.55f), new Color(0.48f, 0.34f, 0.24f), new Color(0.25f, 0.19f, 0.15f) };
        dressing.quietLightColor = new Color(1f, 0.8f, 0.55f);
        dressing.quietLightIntensity = 0.6f;
        dressing.quietLightRange = 2.2f;
        EditorUtility.SetDirty(dressing);
        return dressing;
    }

    private static ZoneDressing Dress(Zone zone, Color floorTint, params (PropKind Kind, int Count)[] props)
    {
        var dressing = new ZoneDressing { zone = zone, floorTint = floorTint };
        foreach ((PropKind kind, int count) in props)
        {
            dressing.props.Add(new PropCount { kind = kind, count = count });
        }
        return dressing;
    }
}
