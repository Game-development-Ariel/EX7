using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the guard: a dark figure without a face, made of simple shapes, with a flashlight whose beam is seen in the air.
/// The legs and one arm hang from pivots (the hip and the shoulder) so GuardBody can swing them.
/// Sizes are in meters.
/// </summary>
public static class GuardBuilder
{
    private const string BeamMeshPath = "Assets/Meshes/FlashlightBeam.asset";

    private static readonly Color ClothColor = new Color(0.07f, 0.08f, 0.07f);
    private static readonly Color VestColor = new Color(0.045f, 0.05f, 0.045f);
    private static readonly Color HeadColor = new Color(0.05f, 0.05f, 0.05f);

    private const float HipHeight = 0.9f;
    private const float ShoulderHeight = 0.55f; // Above the hip.
    private const float ShoulderWidth = 0.24f;
    private const float HipWidth = 0.11f;
    private static readonly Vector3 TorsoScale = new Vector3(0.36f, 0.34f, 0.24f);
    private static readonly Vector3 VestScale = new Vector3(0.5f, 0.3f, 0.27f);
    private static readonly Vector3 ShouldersScale = new Vector3(0.58f, 0.11f, 0.2f);
    private static readonly Vector3 FootScale = new Vector3(0.11f, 0.07f, 0.27f);
    // The vest sits a little above the middle of the torso, and a foot points this far forward of the leg.
    private const float VestAboveTorsoMiddle = 0.02f;
    private const float FootForward = 0.07f;
    // The rifle hangs across his back, from the left hip up to the right shoulder.
    private static readonly Vector3 RifleScale = new Vector3(0.05f, 0.95f, 0.07f);
    private static readonly Vector3 RiflePlace = new Vector3(0f, 0.35f, -0.17f);
    private const float RifleLean = 35f;
    private static readonly Vector3 LimbScale = new Vector3(0.16f, 0.45f, 0.16f);
    private static readonly Vector3 ArmScale = new Vector3(0.1f, 0.3f, 0.1f);
    private const float HeadSize = 0.23f;
    private const float HeadHeight = 0.82f;     // Above the hip.

    // The arm with the flashlight is held forward, and the flashlight points a little down from it.
    private const float FlashlightArmAngle = -65f;
    private static readonly Vector3 FlashlightPlace = new Vector3(ShoulderWidth, HipHeight + 0.38f, 0.5f);
    private const float FlashlightTiltDown = 7f;
    private static readonly Color FlashlightColor = new Color(1f, 0.93f, 0.78f);
    private const float FlashlightRange = 10f;
    private const float FlashlightAngle = 56f;
    // The part of the flashlight's cone, from its middle outward, that is fully bright. The rest fades to the edge.
    private const float BrightPartOfFlashlight = 0.6f;
    private const float FlashlightIntensity = 16f;

    // The beam in the air: a see-through cone that is brightest at the flashlight and fades to nothing at its end.
    private const int BeamSides = 28;
    // The beam in the air is much shorter than the light's reach. A long cone would poke through a wall and be seen in the next room,
    // because nothing cuts it where the wall stops the real light.
    private const float BeamLength = 2.4f;
    private const float BeamAlphaAtStart = 0.1f;
    private static readonly Color LensColor = new Color(4f, 3.6f, 2.8f); // Above 1, so it glares.
    private const float LensSize = 0.07f;

    // His boots are heard at full strength up to the first distance, and not at all from the second, in meters.
    private const float StepsFullDistance = 2.5f;
    private const float StepsMaxDistance = 22f;
    private const float StepsVolume = 1f;

    private const float BodyHeight = 1.8f;
    private const float BodyRadius = 0.28f;

    /// <summary>Builds one guard, who walks the given route over the layout. The name tells the guards of a level apart.</summary>
    public static GuardVision Build(LevelLayout layout, GuardRoute route, string name, Transform heroHead)
    {
        Transform routeParent = new GameObject(name + " Route").transform;
        var points = new Object[route.stops.Count];
        var seconds = new float[route.stops.Count];
        for (int i = 0; i < route.stops.Count; i++)
        {
            Transform point = SetupTools.Child(routeParent, "Point " + (i + 1)).transform;
            point.position = layout.TileCenter(route.stops[i].tile);
            points[i] = point;
            seconds[i] = route.stops[i].seconds;
        }

        var guard = new GameObject(name);
        // He starts at the first point of his route and walks to the second.
        guard.transform.position = layout.TileCenter(route.stops[0].tile);
        CapsuleCollider body = guard.AddComponent<CapsuleCollider>();
        body.height = BodyHeight;
        body.radius = BodyRadius;
        body.center = Vector3.up * (BodyHeight * Proportions.Half);
        GuardWalk walk = guard.AddComponent<GuardWalk>();
        SetupTools.SetArray(walk, "route", points);
        SetupTools.SetField(walk, "startWalking", GameAssets.OpeningFinished);
        var walkFields = new SerializedObject(walk);
        walkFields.FindProperty("speed").floatValue = route.speed;
        SerializedProperty stand = walkFields.FindProperty("secondsAtPoints");
        stand.arraySize = seconds.Length;
        for (int i = 0; i < seconds.Length; i++)
        {
            stand.GetArrayElementAtIndex(i).floatValue = seconds[i];
        }
        walkFields.ApplyModifiedPropertiesWithoutUndo();

        BuildBody(guard);
        Light flashlight = BuildFlashlight(guard.transform);

        GuardVision vision = guard.AddComponent<GuardVision>();
        SetupTools.SetField(vision, "target", heroHead);
        SetupTools.SetField(vision, "flashlight", flashlight);
        SetupTools.SetField(vision, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(vision, "heroAwake", GameAssets.HeroAwake);
        var visionFields = new SerializedObject(vision);
        visionFields.FindProperty("walls").intValue = LayerMask.GetMask(GameAssets.WallsLayer);
        visionFields.ApplyModifiedPropertiesWithoutUndo();

        // A 3D sound: it gets weaker with distance and comes from the guard's direction.
        AudioSource stepsSource = guard.AddComponent<AudioSource>();
        stepsSource.playOnAwake = false;
        stepsSource.spatialBlend = 1f;
        stepsSource.rolloffMode = AudioRolloffMode.Linear;
        stepsSource.minDistance = StepsFullDistance;
        stepsSource.maxDistance = StepsMaxDistance;
        // Boots on concrete: heavier than the hero's own soft steps, so the player knows whose steps he hears.
        WalkingSteps steps = guard.AddComponent<WalkingSteps>();
        SetupTools.SetArray(steps, "steps", new Object[]
        {
            GameAssets.Sound("GuardStep1"), GameAssets.Sound("GuardStep2"), GameAssets.Sound("GuardStep3"), GameAssets.Sound("GuardStep4"),
        });
        SetupTools.SetNumber(steps, "volume", StepsVolume);
        return vision;
    }

    private static void BuildBody(GameObject guard)
    {
        Material cloth = GameAssets.Plain("GuardCloth", ClothColor);
        Material vest = GameAssets.Plain("GuardVest", VestColor);

        Transform upper = SetupTools.Child(guard.transform, "Upper Body").transform;
        upper.localPosition = Vector3.up * HipHeight;
        // A capsule primitive is 2 units tall, so its Y scale is half its height, and its middle is that far above the hip.
        PropBuilder.Shape(upper, "Torso", PrimitiveType.Capsule, Vector3.up * TorsoScale.y, TorsoScale, cloth);
        PropBuilder.Shape(upper, "Vest", PrimitiveType.Cube, Vector3.up * (TorsoScale.y + VestAboveTorsoMiddle), VestScale, vest);
        PropBuilder.Shape(upper, "Shoulders", PrimitiveType.Cube, Vector3.up * ShoulderHeight, ShouldersScale, cloth);
        PropBuilder.Shape(upper, "Rifle", PrimitiveType.Cube, RiflePlace, RifleScale, vest).transform.localRotation = Quaternion.Euler(0f, 0f, RifleLean);
        PropBuilder.Shape(upper, "Head", PrimitiveType.Sphere, Vector3.up * HeadHeight, Vector3.one * HeadSize, GameAssets.Plain("GuardHead", HeadColor));

        Transform freeArm = Limb(upper, "Free Arm", new Vector3(-ShoulderWidth, ShoulderHeight, 0f), ArmScale, cloth);
        Transform flashlightArm = Limb(upper, "Flashlight Arm", new Vector3(ShoulderWidth, ShoulderHeight, 0f), ArmScale, cloth);
        flashlightArm.localRotation = Quaternion.Euler(FlashlightArmAngle, 0f, 0f);

        Transform leftLeg = Limb(guard.transform, "Left Leg", new Vector3(-HipWidth, HipHeight, 0f), LimbScale, cloth);
        Transform rightLeg = Limb(guard.transform, "Right Leg", new Vector3(HipWidth, HipHeight, 0f), LimbScale, cloth);
        foreach (Transform leg in new[] { leftLeg, rightLeg })
        {
            // The foot is at the bottom of the leg (a capsule of Y scale s is 2s long) and points forward.
            PropBuilder.Shape(leg, "Foot", PrimitiveType.Cube, new Vector3(0f, -LimbScale.y * Proportions.CylinderHeight + FootScale.y * Proportions.Half, FootForward), FootScale, vest);
        }

        GuardBody body = guard.AddComponent<GuardBody>();
        SetupTools.SetField(body, "leftLeg", leftLeg);
        SetupTools.SetField(body, "rightLeg", rightLeg);
        SetupTools.SetField(body, "freeArm", freeArm);
        SetupTools.SetField(body, "upperBody", upper);
    }

    /// <summary>A limb that hangs from a pivot: the pivot is at the joint, and the capsule's middle is half its length below it.</summary>
    private static Transform Limb(Transform parent, string name, Vector3 joint, Vector3 scale, Material material)
    {
        Transform pivot = SetupTools.Child(parent, name).transform;
        pivot.localPosition = joint;
        PropBuilder.Shape(pivot, "Shape", PrimitiveType.Capsule, Vector3.down * scale.y, scale, material);
        return pivot;
    }

    private static Light BuildFlashlight(Transform guard)
    {
        Light flashlight = SetupTools.Child(guard, "Flashlight").AddComponent<Light>();
        flashlight.transform.localPosition = FlashlightPlace;
        flashlight.transform.localRotation = Quaternion.Euler(FlashlightTiltDown, 0f, 0f);
        flashlight.type = LightType.Spot;
        flashlight.color = FlashlightColor;
        flashlight.range = FlashlightRange;
        flashlight.spotAngle = FlashlightAngle;
        flashlight.innerSpotAngle = FlashlightAngle * BrightPartOfFlashlight;
        flashlight.intensity = FlashlightIntensity;
        flashlight.shadows = LightShadows.Soft;

        GameObject beam = SetupTools.Child(flashlight.transform, "Beam");
        beam.AddComponent<MeshFilter>().sharedMesh = BeamMesh(BeamMeshPath, FlashlightAngle, BeamLength);
        beam.AddComponent<MeshRenderer>().sharedMaterial = GameAssets.Additive("Beam", null, FlashlightColor);

        PropBuilder.Shape(flashlight.transform, "Lens", PrimitiveType.Sphere, Vector3.zero, Vector3.one * LensSize, GameAssets.Glowing("Lens", LensColor));
        return flashlight;
    }

    /// <summary>
    /// A cone along +Z, as wide as a spot light of this angle and this long, saved as an asset at the path.
    /// The color of every corner carries the brightness: the corners at the tip are a little bright and the corners
    /// at the wide end are fully see-through. The guards' flashlights and the security cameras both use it.
    /// If the asset is already there, its shape is replaced in place, so every guard already built with it keeps it.
    /// </summary>
    public static Mesh BeamMesh(string path, float angle, float length)
    {
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool isNew = mesh == null;
        if (isNew)
        {
            mesh = new Mesh { name = System.IO.Path.GetFileNameWithoutExtension(path) };
        }
        else
        {
            mesh.Clear();
        }
        // Half the cone's angle and its length give the radius of its wide end.
        float radius = Mathf.Tan(angle * Proportions.Half * Mathf.Deg2Rad) * length;
        var vertices = new List<Vector3>();
        var colors = new List<Color>();
        var triangles = new List<int>();
        var bright = new Color(1f, 1f, 1f, BeamAlphaAtStart);
        var clear = new Color(1f, 1f, 1f, 0f);

        for (int i = 0; i < BeamSides; i++)
        {
            float angleA = Waves.FullTurn * i / BeamSides;
            float angleB = Waves.FullTurn * (i + 1) / BeamSides;
            int first = vertices.Count;
            vertices.Add(Vector3.zero);
            vertices.Add(new Vector3(Mathf.Cos(angleA) * radius, Mathf.Sin(angleA) * radius, length));
            vertices.Add(new Vector3(Mathf.Cos(angleB) * radius, Mathf.Sin(angleB) * radius, length));
            colors.AddRange(new[] { bright, clear, clear });
            // The three corners that were just added: the eye, and the two on the far circle.
            for (int corner = first; corner < vertices.Count; corner++)
            {
                triangles.Add(corner);
            }
        }
        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        if (isNew)
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            AssetDatabase.CreateAsset(mesh, path);
        }
        else
        {
            EditorUtility.SetDirty(mesh);
        }
        return mesh;
    }
}
