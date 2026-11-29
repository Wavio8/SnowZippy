using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

internal static class FrostlineScenes
{
    const string Scenes = FrostlineArt.Pack + "/Scenes/";

    [MenuItem("Frostline/Apply winter presentation")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Exit Play Mode before applying the winter presentation.");
        if (SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save the active scene before applying the winter presentation.");

        FrostlineArt.BuildPrefabs();
        SnowZippyAudioAssets.ConfigurePrefab();
        SnowZippyAudioAssets.ConfigureBonuses();
        ThemeData city = AssetDatabase.LoadAssetAtPath<ThemeData>(FrostlineArt.Root + "/City/Sunny City.asset");
        if (city != null)
        {
            city.displayName = "Летний город";
            city.themeIcon = FrostlineInterface.StorySprite("Summer");
            EditorUtility.SetDirty(city);
            if (city.tutorialVariant != null)
            {
                city.tutorialVariant.displayName = city.displayName;
                EditorUtility.SetDirty(city.tutorialVariant);
            }
        }
        foreach (string asset in new[] { "ItemEntry", "Header", "MissionEntry", "MissionPopup", "Score", "PowerupIcon" })
        {
            string path = FrostlineArt.Pack + "/Prefabs/UI/" + asset + ".prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                FrostlineInterface.ShopEntry(root);
                FrostlineInterface.Translate(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
        Edit("Start", Start);
        Edit("Main", Main);
        Edit("Shop", Shop);
        ConfigurePlayer();
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(Scenes + "Start.unity");
    }

    [MenuItem("SnowZippy/Apply loading, menu and intro")]
    public static void ApplySnowZippy()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Stop Play Mode and save the current scene first.");

        FrostlineArt.Prepare();
        SnowZippyAudioAssets.ConfigurePrefab();
        SnowZippyAudioAssets.ConfigureBonuses();
        SnowZippyAudioAssets.ConfigureObstacles();
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { FrostlineArt.Pack + "/Prefabs/Characters" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!asset.TryGetComponent(out Character _)) continue;
            var contents = PrefabUtility.LoadPrefabContents(path);
            try
            {
                contents.GetComponent<Character>().displayName = path.Contains("/Raccoon/") ? "Зиппи · Сияние" : "Зиппи";
                PrefabUtility.SaveAsPrefabAsset(contents,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(contents); }
        }
        foreach (string path in new[] {"/Prefabs/Themes/Default/themeData.asset","/Prefabs/Tutorial/Tutorial.asset"})
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeData>(FrostlineArt.Pack + path);
            if (theme == null) continue;
            theme.displayName = "Снежный мир";
            EditorUtility.SetDirty(theme);
        }

        foreach (string asset in new[] { "ItemEntry", "PowerupIcon", "MissionEntry", "AddMissionButton" })
        {
            string path = FrostlineArt.Pack + "/Prefabs/UI/" + asset + ".prefab";
            GameObject view = PrefabUtility.LoadPrefabContents(path);
            try
            {
                FrostlineInterface.ShopEntry(view);
                PrefabUtility.SaveAsPrefabAsset(view,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(view); }
        }
        Edit("Start", Start);
        Edit("Main", Main);
        Edit("Shop", Shop);
        ConfigurePlayer();
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(Scenes + "Start.unity");
    }

    static void Edit(string path, Action<Scene> task)
    {
        var scene = EditorSceneManager.OpenScene(Scenes + path + ".unity", OpenSceneMode.Single);
        task(scene);
        foreach (var root in scene.GetRootGameObjects()) FrostlineInterface.Translate(root);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static T Get<T>(Scene scene) where T : Component =>
        scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).First();

    static GameObject MakeRoot(Scene scene, string name)
    {
        GameObject previous = scene.GetRootGameObjects().FirstOrDefault(root => root.name == name);
        if (previous != null) Object.DestroyImmediate(previous);
        var root = new GameObject(name);
        SceneManager.MoveGameObjectToScene(root, scene);
        return root;
    }

    static void Start(Scene scene)
    {
        FrostlineInterface.SnowLoading(scene);
        FrostlineInterface.InstallOrientation(scene);
        SnowZippyAudioAssets.ConfigureMusic(scene);
    }

    static void Main(Scene scene)
    {
        FrostlineInterface.InstallOrientation(scene);
        SnowZippyAudioAssets.ConfigureMusic(scene);
        var track = Get<TrackManager>(scene);
        var loader = Get<LoadoutState>(scene);
        Camera camera = scene.GetRootGameObjects().First(root => root.CompareTag("MainCamera")).GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.transform.SetPositionAndRotation(new Vector3(0f, 3.65f, -5.45f), Quaternion.Euler(12.6f, 0, 0));
        camera.fieldOfView = 48f;
        camera.farClipPlane = 128f;
        ConfigureLighting(Get<Light>(scene));

        loader.skyMeshFilter.GetComponent<Renderer>().enabled = false;
        loader.UIGroundFilter.GetComponent<Renderer>().enabled = false;
        track.skyMeshFilter.GetComponent<Renderer>().enabled = false;
        loader.charPosition.position = new Vector3(-.79f, .18f, -.29f);
        loader.menuCamera = SnowZippySceneArt.MenuCamera(scene, camera);
        loader.gameCamera = camera;
        loader.attract = SnowZippyPortalScene.Install(scene,loader.menuCamera);
        track.countdownBeep = SnowZippyAudioAssets.Effect("Run Ready");
        track.countdownGo = SnowZippyAudioAssets.Effect("Run Go");
        track.cityStartingRoad = FrostlineCityBuilder.BuildStartingRoad();
        Transform preview = MakeRoot(scene, "Frostline Camp").transform;
        var world = new GameObject("Camp trail").transform;
        world.SetParent(preview, false);
        world.localPosition = new Vector3(0f, 0f, -6f);
        FrostlineArt.BuildTrail(world, 38, 1, false, 1, false);
        FrostlineArt.Cabin(preview, new Vector3(6.1f, -.13f, 4.0f), -25f);
        FrostlineArt.Beacon(preview, new Vector3(3.56f, -.13f, .8f));
        FrostlineArt.Prop(preview, "snowman", new Vector3(-2.65f, -.14f, 2.8f), 1.45f, 155f);
        loader.winterPreview = preview.gameObject;
        preview.gameObject.SetActive(false);

        Weather(camera.transform);
        loader.snowfall = track.snowfall = camera.transform.Find("Frostline Snowfall").GetComponent<ParticleSystem>();
        var collider = Get<CharacterCollider>(scene);
        collider.winterPickupBurst = Burst(collider.transform, "Shard sparkle", FrostlineArt.C("FFDC87"), false, 0f);
        foreach (ParticleSystem system in collider.GetComponentsInChildren<ParticleSystem>(true))
        {
            if (system == collider.winterPickupBurst) continue;
            var main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient(FrostlineArt.C("83DDF4"), Color.white);
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            if (renderer != null && renderer.renderMode == ParticleSystemRenderMode.Billboard)
                renderer.sharedMaterial = ParticleMaterial();
        }

        FrostlineInterface.SnowLoadout(loader);
        FrostlineInterface.SnowSettings(Get<SettingPopup>(scene));
        FrostlineInterface.SnowMissions(loader.missionPopup);
        loader.intro = SnowZippySceneArt.InstallIntro(scene, camera);
        FrostlineInterface.InstallDeveloperWallet(scene);
        foreach (var node in loader.inventoryCanvas.GetComponentsInChildren<RectTransform>(true))
        {
            if (node.name == "VisitGameChangerButton" || node.name == "UnityURLButton")
                node.gameObject.SetActive(false);
            if (node.name == "AboutGameChangerText" && node.TryGetComponent(out Text credits))
                credits.text = "Модели: Quaternius, Kenney и ITHappy Studios.";
        }
        var playStates = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<GameState>(true));
        foreach (var playState in playStates.GroupBy(state => state.canvas).Select(states => states.First()))
            FrostlineInterface.Game(playState);
        var result = Get<GameOverState>(scene);
        FrostlineInterface.Results(result);
        FrostlineInterface.SnowMissions(result.missionPopup);
        foreach (Leaderboard leaderboard in scene.GetRootGameObjects().SelectMany(root =>
            root.GetComponentsInChildren<Leaderboard>(true)))
            leaderboard.gameObject.SetActive(false);
    }

    static void Shop(Scene scene)
    {
        FrostlineInterface.Shop(Get<Canvas>(scene),Get<ShopUI>(scene));
    }

    static void ConfigureLighting(Light light)
    {
        RenderSettings.skybox = FrostlineArt.Sky(false);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .022f;
        RenderSettings.fogColor = FrostlineArt.C("B8DBEB");
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = FrostlineArt.C("B9CEE8");
        light.transform.rotation = Quaternion.Euler(38f, -35f, 0f);
        light.color = FrostlineArt.C("FFF0D9");
        light.intensity = .92f;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = .65f;
        RenderSettings.sun = light;
    }

    static void Weather(Transform camera)
    {
        Transform old = camera.Find("Frostline Snowfall");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var weather = new GameObject("Frostline Snowfall");
        weather.transform.SetParent(camera, false);
        weather.transform.localPosition = new Vector3(0, 3.8f, 10.7f);
        var particles = weather.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = particles.main;
        main.loop = true;
        main.prewarm = true;
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(3.6f, 6.1f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(.027f, .083f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(.75f, .90f, 1, .43f), new Color(1, 1, 1, .83f));
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 230;
        var emission = particles.emission;
        emission.rateOverTime = 35;
        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(24f, 7f, 29f);
        var velocity = particles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.x = new ParticleSystem.MinMaxCurve(.12f, .25f);
        velocity.y = new ParticleSystem.MinMaxCurve(-1.06f, -.54f);
        velocity.z = new ParticleSystem.MinMaxCurve(-1.25f, -.55f);
        SetParticleRenderer(particles);
    }

    static ParticleSystem Burst(Transform parent, string name, Color color, bool play, float rate)
    {
        Transform old = parent.Find(name);
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var effect = new GameObject(name);
        effect.transform.SetParent(parent, false);
        effect.transform.localPosition = new Vector3(0, .49f, .25f);
        var system = effect.AddComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = system.main;
        main.playOnAwake = play;
        main.startColor = color;
        main.startLifetime = new ParticleSystem.MinMaxCurve(.24f,.43f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f,2.9f);
        main.startSize = new ParticleSystem.MinMaxCurve(.038f,.095f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 72;
        var emission = system.emission;
        emission.rateOverTime = rate;
        var shape = system.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = .19f;
        SetParticleRenderer(system);
        return system;
    }

    static void SetParticleRenderer(ParticleSystem system)
    {
        var renderer = system.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = ParticleMaterial();
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }

    static Material ParticleMaterial()
    {
        Material material = FrostlineArt.GetMaterial("Snow particles", "Frostline/Snow Particles");
        material.SetTexture("_BaseMap", FrostlineInterface.ParticleTexture());
        EditorUtility.SetDirty(material);
        return material;
    }

    static void ConfigurePlayer()
    {
        PlayerSettings.productName = "SnowZippy";
        PlayerSettings.SplashScreen.show = false;
        PlayerSettings.SplashScreen.showUnityLogo = false;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = true;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.WebGL.template = "PROJECT:Frostline";
        PlayerSettings.WebGL.decompressionFallback = true;
        var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
        settings.BuildAddressablesWithPlayerBuild = UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.PlayerBuildOption.BuildWithPlayer;
        EditorUtility.SetDirty(settings);
    }
}

