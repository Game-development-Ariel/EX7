using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The paths of the assets the builders use, and the data assets (events, the level layout, the opening timeline, materials)
/// that are created if they are missing. An asset that already exists is kept, so changes made in the Inspector survive a rebuild.
/// </summary>
public static class GameAssets
{
    public const string ScenePath = "Assets/Scenes/Tutorial.unity";
    private const string ScenesFolder = "Assets/Scenes/";
    public const string WallsLayer = "Walls";

    private const string EventsFolder = "Assets/Data/Events/";
    private const string MaterialsFolder = "Assets/Materials/";
    public const string AudioFolder = "Assets/Resources/Audio/";
    private const string LitShader = "Universal Render Pipeline/Lit";
    private const string UnlitShader = "Universal Render Pipeline/Unlit";
    private const string ParticleShader = "Universal Render Pipeline/Particles/Unlit";

    private static readonly Color EarthTint = new Color(0.95f, 0.9f, 0.85f);
    private static readonly Color ConcreteTint = new Color(0.9f, 0.88f, 0.84f);
    private const float EarthSmoothness = 0.12f;
    private const float ConcreteSmoothness = 0.15f;

    public static GameEvent GameStarted => Event("GameStarted");
    public static GameEvent OpeningFinished => Event("OpeningFinished");
    public static GameEvent EyesOpen => Event("EyesOpen");
    public static GameEvent HeroAwake => Event("HeroAwake");
    public static GameEvent DoorOpened => Event("DoorOpened");
    public static GameEvent PlayerCaught => Event("PlayerCaught");
    public static GameEvent HeroRecovered => Event("HeroRecovered");
    public static GameEvent BottlePicked => Event("BottlePicked");
    public static GameEvent BottleDropped => Event("BottleDropped");
    public static GameEvent BottleDelivered => Event("BottleDelivered");
    public static GameEvent LevelWon => Event("LevelWon");

    // The events of the levels.
    public static GameEvent DayLost => Event("DayLost");
    public static GameEvent ItemTaken => Event("ItemTaken");
    public static GameEvent TaskDone => Event("TaskDone");
    public static GameEvent Prayed => Event("Prayed");
    public static GameEvent MeterDug => Event("MeterDug");
    public static GameEvent LampBuilt => Event("LampBuilt");
    public static GameEvent PowerOut => Event("PowerOut");
    public static GameEvent PowerBack => Event("PowerBack");
    public static GameEvent CellCheckComing => Event("CellCheckComing");

    // The blows heard in the dark when the hero is caught. The eyes stay shut for as long as it plays.
    public const string BeatingSound = "Beating";

    private static GameEvent Event(string name)
    {
        return SetupTools.Asset<GameEvent>(EventsFolder + name + ".asset");
    }

    public static AudioClip Sound(string name)
    {
        // Most sounds are .wav files, and a few are .ogg.
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + name + ".wav");
        return clip != null ? clip : SetupTools.Load<AudioClip>(AudioFolder + name + ".ogg");
    }

    /// <summary>
    /// The tutorial map: the cell, and a ring corridor that the guard walks around. The water is in a nook on the far side.
    /// The two one-tile alcoves, north and south of the ring, are places to hide while the guard passes.
    /// </summary>
    public static LevelLayout TutorialLayout
    {
        get
        {
            const string path = "Assets/Data/TutorialLayout.asset";
            LevelLayout layout = AssetDatabase.LoadAssetAtPath<LevelLayout>(path);
            if (layout == null)
            {
                layout = SetupTools.Asset<LevelLayout>(path);
                LevelDefaults.FillTutorial(layout);
                EditorUtility.SetDirty(layout);
            }
            return layout;
        }
    }

    /// <summary>The three levels after the tutorial, easy first. Each is created from the design's stages if it is missing.</summary>
    public static LevelSettings[] Levels => LevelDefaults.Levels();

    /// <summary>The dressing that all the levels share (see LevelDressing).</summary>
    public static LevelDressing Dressing => LevelDefaults.Dressing();

    /// <summary>The scene file of a level.</summary>
    public static string LevelScenePath(LevelSettings level)
    {
        return ScenesFolder + level.sceneName + ".unity";
    }

    /// <summary>
    /// Puts the tutorial and every level that has a scene file in the build's list of scenes. The tutorial is first,
    /// because the game opens with its main menu, and the levels' pause window goes back to scene 0.
    /// </summary>
    public static void PutScenesInTheBuild()
    {
        var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
        foreach (LevelSettings level in Levels)
        {
            string path = LevelScenePath(level);
            if (File.Exists(path))
            {
                scenes.Add(new EditorBuildSettingsScene(path, true));
            }
        }
        // The ending comes last: the last level opens it.
        if (File.Exists(EndingBuilder.ScenePath))
        {
            scenes.Add(new EditorBuildSettingsScene(EndingBuilder.ScenePath, true));
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    /// <summary>The paths of all the scenes in the build, in order.</summary>
    public static string[] ScenesInTheBuild()
    {
        var paths = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            paths.Add(scene.path);
        }
        return paths.ToArray();
    }

    // The tunnel's own surfaces: earth on the floor and concrete on the walls and the ceiling.
    public static Material EarthFloor => Surface("Earth", "Earth", EarthTint, EarthSmoothness);
    public static Material ConcreteWall => Surface("Concrete", "Concrete", ConcreteTint, ConcreteSmoothness);

    /// <summary>The earth floor of one area, in that area's color.</summary>
    public static Material ZoneFloor(Zone zone, Color tint)
    {
        return Surface("Floor" + zone, "Earth", tint, EarthSmoothness);
    }

    /// <summary>The earth of the tunnel the hero digs, in the color of one layer (0 is the first, the sand).</summary>
    public static Material EarthLayer(int layer, Color tint)
    {
        return Surface("EarthLayer" + layer, "Earth", tint, EarthSmoothness);
    }

    /// <summary>
    /// The frozen days, as in the design document: five days on the mattress, one action a day, and the hope goes from 15 to 30.
    /// </summary>
    public static FrozenDaysPlan FrozenDays
    {
        get
        {
            const string path = "Assets/Data/FrozenDays.asset";
            FrozenDaysPlan plan = AssetDatabase.LoadAssetAtPath<FrozenDaysPlan>(path);
            if (plan != null)
            {
                return plan;
            }
            plan = SetupTools.Asset<FrozenDaysPlan>(path);
            plan.days.Add(new FrozenDay
            {
                title = "Day 1",
                whatHappens = "A mattress. A rope on my leg.\nSteps come close, and go away.",
                hopeChangeByItself = -5,
                reasonByItself = "laughter behind the door",
                action = "close your eyes",
                thoughtAfterAction = "They are laughing. I shut my eyes.",
                thoughtWhenTryingToWalk = "No. Not now.",
            });
            plan.days.Add(new FrozenDay
            {
                title = "Day 2",
                whatHappens = "The door opens. A tray on the floor:\nhalf a pita, a small bottle of salty water.",
                action = "eat and drink",
                hopeChangeFromAction = 5,
                reasonFromAction = "food and water",
                thoughtAfterAction = "They hear everything.",
                thoughtWhenTryingToWalk = "They hear everything.",
            });
            plan.days.Add(new FrozenDay
            {
                title = "Day 3",
                whatHappens = "The tray again. The water is salty,\nand my throat still burns.",
                action = "eat, and scratch a line on the wall",
                hopeChangeFromAction = 5,
                reasonFromAction = "food and water",
                thoughtAfterAction = "One line on the wall, next to theirs.\nSomeone counted here before me.",
                thoughtWhenTryingToWalk = "I can't.",
            });
            plan.days.Add(new FrozenDay
            {
                title = "Day 4",
                whatHappens = "The tray. A guard walks by in the corridor.",
                action = "eat, and listen",
                hopeChangeFromAction = 5,
                reasonFromAction = "food and water",
                thoughtAfterAction = "One... two... three...\nHe walks around, and he always comes back.",
                thoughtWhenTryingToWalk = "Maybe. A little more.",
            });
            plan.days.Add(new FrozenDay
            {
                title = "Day 5",
                subtitle = "T H E   P I T",
                whatHappens = "No tray today. My mouth is dry.\nThe rope on my leg is loose.",
                action = "look at the bracelet",
                hopeChangeFromAction = 5,
                reasonFromAction = "the bracelet from the festival",
                thoughtAfterAction = "If I don't move today, I will never move.",
                thoughtWhenTryingToWalk = "",
            });
            EditorUtility.SetDirty(plan);
            return plan;
        }
    }

    /// <summary>
    /// The opening film, part by part, as in the design document ("the opening, second by second"):
    /// the party before sunrise, the sunrise and the bracelet, the moment everything stops, the attack, the fall, and the dark.
    /// </summary>
    public static OpeningTimeline Opening
    {
        get
        {
            const string path = "Assets/Data/OpeningTimeline.asset";
            OpeningTimeline timeline = AssetDatabase.LoadAssetAtPath<OpeningTimeline>(path);
            if (timeline != null)
            {
                return timeline;
            }
            timeline = SetupTools.Asset<OpeningTimeline>(path);
            AudioClip heartbeat = Sound("Heartbeat");
            AudioClip breathing = Sound("Breathing");

            var black = new OpeningLook();
            var night = new OpeningLook
            {
                skyTop = new Color(0.03f, 0.02f, 0.1f),
                skyBottom = new Color(0.3f, 0.08f, 0.34f),
                dance = 1f,
                beams = 1f,
                edges = 0.4f,
            };
            var dawn = new OpeningLook
            {
                skyTop = new Color(0.1f, 0.09f, 0.28f),
                skyBottom = new Color(0.9f, 0.4f, 0.36f),
                sun = 0.45f,
                dance = 1f,
                beams = 0.8f,
                edges = 0.3f,
            };
            var sunrise = new OpeningLook
            {
                skyTop = new Color(0.3f, 0.36f, 0.62f),
                skyBottom = new Color(1f, 0.68f, 0.42f),
                sun = 1f,
                dance = 1f,
                beams = 0.45f,
                bracelet = 1f,
                edges = 0.25f,
            };
            var attack = new OpeningLook
            {
                skyTop = new Color(0.2f, 0.2f, 0.25f),
                skyBottom = new Color(0.5f, 0.38f, 0.32f),
                sun = 1f,
                panic = 1f,
                rockets = 1f,
                smoke = 0.7f,
                shake = 0.6f,
                edges = 0.6f,
            };
            var falling = new OpeningLook
            {
                skyTop = new Color(0.16f, 0.16f, 0.19f),
                skyBottom = new Color(0.42f, 0.32f, 0.28f),
                sun = 1f,
                panic = 1f,
                rockets = 0.4f,
                smoke = 0.9f,
                fall = 1f,
                shake = 0.35f,
                edges = 0.85f,
            };
            var taken = new OpeningLook
            {
                skyTop = new Color(0.12f, 0.12f, 0.14f),
                skyBottom = new Color(0.3f, 0.24f, 0.22f),
                sun = 1f,
                panic = 1f,
                smoke = 1f,
                fall = 1f,
                hands = 1f,
                shake = 1f,
                edges = 1f,
            };
            var dark = new OpeningLook { fall = 1f, hands = 1f, edges = 1f, panic = 1f, smoke = 1f };

            timeline.beats.Add(Beat("Headphones", 0f, "Play with headphones, in the dark.", black, 1f, 0f, null));
            timeline.beats.Add(Beat("The party", 3f, "", night, 0.8f, 0.8f, null));
            timeline.beats.Add(Beat("Dawn", 9f, "", dawn, 0.2f, 0.9f, null));
            timeline.beats.Add(Beat("Sunrise and the bracelet", 15f, "", sunrise, 0.5f, 1f, null));
            OpeningBeat stop = Beat("Everything stops", 18f, "", sunrise, 0f, 0f, null);
            stop.freeze = true;
            timeline.beats.Add(stop);
            timeline.beats.Add(Beat("The attack", 19f, "", attack, 0.9f, 0f, heartbeat));
            timeline.beats.Add(Beat("He falls", 30f, "", falling, 0.3f, 0f, breathing));
            timeline.beats.Add(Beat("Taken", 40f, "", taken, 0.35f, 0f, breathing));
            timeline.beats.Add(Beat("Black", 45f, "", dark, 1f, 0f, breathing));
            timeline.beats.Add(Beat("The date", 50f, "The seventh of October.", dark, 1f, 0f, null));
            timeline.totalSeconds = 55f;
            EditorUtility.SetDirty(timeline);
            return timeline;
        }
    }

    private static OpeningBeat Beat(string name, float start, string caption, OpeningLook look, float changeSpeed, float music, AudioClip loop)
    {
        return new OpeningBeat
        {
            name = name,
            startSecond = start,
            caption = caption,
            look = look,
            changeSpeed = changeSpeed,
            musicVolume = music,
            loopingSound = loop,
        };
    }

    /// <summary>
    /// A material with one of the painted textures (see TextureFactory) and its normal map.
    /// Smoothness says how shiny it is (0 is chalk, 1 is a mirror), and metallic is 1 only for bare metal.
    /// </summary>
    public static Material Surface(string name, string textureName, Color tint, float smoothness, float metallic = 0f)
    {
        Material material = Material(name, LitShader, tint);
        material.mainTexture = SetupTools.Load<Texture2D>(TextureFactory.Folder + textureName + ".png");
        material.SetTexture("_BumpMap", SetupTools.Load<Texture2D>(TextureFactory.Folder + textureName + "_Normal.png"));
        material.EnableKeyword("_NORMALMAP"); // Without the keyword the shader ignores the normal map.
        material.SetFloat("_Smoothness", smoothness);
        material.SetFloat("_Metallic", metallic);
        return material;
    }

    /// <summary>
    /// A see-through material that adds its light to what is behind it and ignores the scene's lights.
    /// For the glow around a bulb and the beam of the flashlight. It also uses the color of every corner of the mesh,
    /// so a beam can fade out along its length.
    /// </summary>
    public static Material Additive(string name, Texture texture, Color color)
    {
        Material material = Material(name, ParticleShader, color);
        material.mainTexture = texture;
        // The same settings the Inspector makes when Surface Type is Transparent and Blending Mode is Additive.
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 2f);
        material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
        material.SetFloat("_ZWrite", 0f);
        material.SetFloat("_Cull", 0f);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        return material;
    }

    /// <summary>
    /// A material for a picture with transparent parts (the marks scratched on the wall): the lights light it up,
    /// and the pixels that are more see-through than the cutoff are not drawn at all.
    /// </summary>
    public static Material Decal(string name, string textureName)
    {
        Material material = Material(name, LitShader, Color.white);
        material.mainTexture = SetupTools.Load<Texture2D>(TextureFactory.Folder + textureName + ".png");
        material.SetFloat("_AlphaClip", 1f);
        material.SetFloat("_Cutoff", 0.35f);
        material.EnableKeyword("_ALPHATEST_ON");
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        return material;
    }

    public static Texture2D GlowTexture => SetupTools.Load<Texture2D>("Assets/Resources/UI/Glow.png");

    /// <summary>A plain material of one color that the lights light up.</summary>
    public static Material Plain(string name, Color color)
    {
        return Material(name, LitShader, color);
    }

    /// <summary>A material that shines by itself and ignores the lights. For the arrow and the bottle.</summary>
    public static Material Glowing(string name, Color color)
    {
        return Material(name, UnlitShader, color);
    }

    private static Material Material(string name, string shader, Color color)
    {
        string path = MaterialsFolder + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Directory.CreateDirectory(MaterialsFolder);
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        // Rough by default. Surface() sets its own value after this.
        if (material.HasProperty("_Smoothness"))
        {
            material.SetFloat("_Smoothness", 0.1f);
        }
        EditorUtility.SetDirty(material);
        return material;
    }
}
