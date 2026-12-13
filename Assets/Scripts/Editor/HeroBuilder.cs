using UnityEngine;

/// <summary>
/// Builds the hero that every scene shares: his body (a CharacterController), his eyes (the camera), walking and looking,
/// his hope and the weak light around him, his steps, going back to the start when caught, his hands (the action key), and standing still until he wakes up.
/// What only the tutorial needs (carrying the water) is added by the tutorial's builder.
/// </summary>
public static class HeroBuilder
{
    // The hero: 1.7 meters tall, with his eyes a little below the top of his head.
    private const float HeroHeight = 1.7f;
    private const float HeroRadius = 0.3f;
    private const float EyeHeight = 1.55f;
    private const float FieldOfView = 68f;
    private const float NearClip = 0.05f;
    private static readonly Color HeroLightColor = new Color(1f, 0.9f, 0.76f);

    /// <summary>Builds the hero standing at a place and facing a direction. The head is the camera, which other parts follow.</summary>
    public static GameObject Build(Vector3 place, Vector3 facing, out Transform head)
    {
        var hero = new GameObject("Hero");
        hero.transform.SetPositionAndRotation(place, Quaternion.LookRotation(facing));
        CharacterController controller = hero.AddComponent<CharacterController>();
        controller.height = HeroHeight;
        controller.radius = HeroRadius;
        // The object's position is at his feet, so the middle of the capsule is half his height up.
        controller.center = new Vector3(0f, HeroHeight / 2f, 0f);
        // The default (0.001) ignores any move shorter than a millimeter. On a very fast computer one frame's step
        // is shorter than that, and the hero would not move at all.
        controller.minMoveDistance = 0f;

        GameObject cameraObject = SetupTools.Child(hero.transform, "Head");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.localPosition = new Vector3(0f, EyeHeight, 0f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.fieldOfView = FieldOfView;
        camera.nearClipPlane = NearClip;
        camera.allowHDR = true; // Needed for colors brighter than white, which is what glows.
        cameraObject.AddComponent<AudioListener>();
        head = cameraObject.transform;

        FirstPersonMovement movement = hero.AddComponent<FirstPersonMovement>();
        MouseLook look = hero.AddComponent<MouseLook>();
        SetupTools.SetField(look, "head", head);
        Hope hope = hero.AddComponent<Hope>();

        HeadBob bob = cameraObject.AddComponent<HeadBob>();
        SetupTools.SetField(bob, "movement", movement);
        AudioSource stepsSource = hero.AddComponent<AudioSource>();
        stepsSource.playOnAwake = false;
        HeroSteps steps = hero.AddComponent<HeroSteps>();
        SetupTools.SetField(steps, "headBob", bob);
        SetupTools.SetArray(steps, "steps", new Object[]
        {
            GameAssets.Sound("Step1"), GameAssets.Sound("Step2"), GameAssets.Sound("Step3"), GameAssets.Sound("Step4"),
        });

        // The weak light around the hero. It has no shadows, so it never draws the hero's own shadow on the wall.
        Light light = SetupTools.Child(head, "Light Around Hero").AddComponent<Light>();
        light.type = LightType.Point;
        light.color = HeroLightColor;
        HopeLight hopeLight = hero.AddComponent<HopeLight>();
        SetupTools.SetField(hopeLight, "hope", hope);
        SetupTools.SetField(hopeLight, "lightAroundHero", light);

        SetupTools.SetField(hero.AddComponent<PlayerRespawn>(), "playerCaught", GameAssets.PlayerCaught);

        PlayerFreeze freeze = hero.AddComponent<PlayerFreeze>();
        // His hands: the action key uses the closest thing in front of him (a door, food, earth to dig).
        Interactor hands = hero.AddComponent<Interactor>();
        SetupTools.SetField(hands, "head", head);
        SetupTools.SetField(freeze, "movement", movement);
        SetupTools.SetField(freeze, "look", look);
        SetupTools.SetField(freeze, "hands", hands);
        SetupTools.SetField(freeze, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(freeze, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(freeze, "heroRecovered", GameAssets.HeroRecovered);
        SetupTools.SetField(freeze, "levelWon", GameAssets.LevelWon);
        return hero;
    }
}
