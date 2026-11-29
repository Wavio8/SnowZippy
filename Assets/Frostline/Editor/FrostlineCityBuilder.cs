using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

internal static class FrostlineCityBuilder
{
    const string City = "Assets/Frostline/City";
    const string Art = "Assets/Frostline/Art/CartoonCity";
    const string Main = FrostlineArt.Pack + "/Scenes/Main.unity";
    const string DefaultTheme = FrostlineArt.Pack + "/Prefabs/Themes/Default/themeData.asset";
    const string OriginalTutorial = FrostlineArt.Pack + "/Prefabs/Tutorial/Tutorial.asset";
    const string Sedan = "City Parked Coupe";
    const string Van = "City Delivery Van";
    const string Planter = "City Street Planter";
    const string Crossing = "City Crossing Car";
    const string LowGate = "City Low Gate";
    const string HighGate = "City High Gate";
    const float RoadWidth = 7.4f;
    static readonly Dictionary<string, GameObject> Models = new();
    static readonly Dictionary<string, Material> CityMaterials = new();

    [MenuItem("Frostline/Apply Sunny City map")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Stop Play Mode before applying Sunny City.");

        Scene openMain = SceneManager.GetSceneByPath(Main);
        if (openMain.IsValid() && openMain.isDirty)
            throw new InvalidOperationException("Save Main before applying Sunny City.");

        FrostlineArt.Prepare();
        Models.Clear();
        CityMaterials.Clear();
        if (!AssetDatabase.IsValidFolder(City))
            AssetDatabase.CreateFolder("Assets/Frostline", "City");

        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null || settings.DefaultGroup == null)
            throw new InvalidOperationException("Sunny City requires the project's Addressables settings.");

        var obstacles = CreateObstacles(settings);
        ThemeData source = AssetDatabase.LoadAssetAtPath<ThemeData>(DefaultTheme);
        ThemeData originalTutorial = AssetDatabase.LoadAssetAtPath<ThemeData>(OriginalTutorial);
        ThemeData city = MakeTheme("Sunny City", source);
        city.themeName = ThemeDatabase.CityMap;
        city.displayName = "Летний город";
        city.hideSnowfall = true;
        city.distanceDistricts = false;
        city.fogColor = FrostlineArt.C("C8EEEF");
        city.fogDensity = .012f;
        city.winterSky = CreateSky();
        city.themeIcon = FrostlineInterface.StorySprite("Summer");
        city.cost = city.premiumCost = 0;
        city.zones = MakeCityZones(settings, obstacles);
        city.tutorialVariant = MakeTutorial(settings, obstacles, city, originalTutorial);
        EditorUtility.SetDirty(city);

        var theme = Register(settings, city);
        theme.SetLabel("themeData", true);
        UpdateCamp(openMain);
        AssetDatabase.SaveAssets();
    }

    static AddressableAssetEntry Register(AddressableAssetSettings settings, Object asset)
    {
        string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(asset));
        var entry = settings.CreateOrMoveEntry(guid, settings.DefaultGroup);
        entry.SetAddress(asset.name);
        return entry;
    }

    static ThemeData MakeTheme(string name, ThemeData source)
    {
        string file = City + "/" + name + ".asset";
        var value = AssetDatabase.LoadAssetAtPath<ThemeData>(file);
        if (value == null)
        {
            value = ScriptableObject.CreateInstance<ThemeData>();
            AssetDatabase.CreateAsset(value, file);
        }
        EditorUtility.CopySerialized(source, value);
        value.name = name;
        return value;
    }

    static Material CreateSky()
    {
        Material sky = FrostlineArt.GetMaterial("Sunny City Sky", "Frostline/Alpine Sky");
        sky.SetColor("_Zenith", FrostlineArt.C("51AAD6"));
        sky.SetColor("_Horizon", FrostlineArt.C("C8ECEE"));
        sky.SetColor("_Sun", FrostlineArt.C("FFF0BF"));
        EditorUtility.SetDirty(sky);
        return sky;
    }

    static Dictionary<string, AssetReference> CreateObstacles(AddressableAssetSettings settings)
    {
        var plotted = new Dictionary<string, AssetReference>();
        void Add(string name, Type behaviour, float width, float height, float length, Action<Transform> draw, float bottom = 0)
        {
            GameObject root = new GameObject(name);
            try
            {
                root.layer = LayerMask.NameToLayer("Obstacle");
                var obstacle = (Obstacle)root.AddComponent(behaviour);
                SnowZippyAudioAssets.ConfigureObstacleSound(obstacle, false);
                var box = root.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = new Vector3(width, height, length);
                box.center = Vector3.up * (bottom + height / 2f);
                draw(root.transform);
                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, City + "/" + name + ".prefab");
                plotted.Add(name, new AssetReference(Register(settings, prefab).guid));
            }
            finally { Object.DestroyImmediate(root); }
        }

        Add(Sedan, typeof(SimpleBarricade), 1.13f, 1.02f, 1.63f,
            t => PlaceModel(t, "Car_19", Vector3.zero, 180f, new Vector3(1.13f, 1.02f, 1.63f)));
        Add(Van, typeof(SimpleBarricade), 1.19f, 1.58f, 1.94f,
            t => PlaceModel(t, "Van", Vector3.zero, 0f, new Vector3(1.19f, 1.58f, 1.94f)));
        Add(Planter, typeof(SimpleBarricade), 1.04f, 1.09f, 1.02f,
            t =>
            {
                FrostlineArt.Box(t, "Concrete planter", new Vector3(0, .15f, 0),
                    new Vector3(1.04f, .3f, 1.02f), FrostlineArt.Lit("City planter concrete", "D2DBD5"));
                PlaceModel(t, "Bush_06", Vector3.up * .26f, 0f, new Vector3(.98f, .83f, .96f));
            });
        Add(Crossing, typeof(PatrollingObstacle), 1.36f, .85f, .79f,
            t => PlaceModel(t, "Futuristic_Car_1", Vector3.zero, 90f, new Vector3(.79f, .85f, 1.36f)));
        Add(LowGate, typeof(AllLaneObstacle), 5.15f, .53f, .28f, t => Gate(t, false));
        Add(HighGate, typeof(AllLaneObstacle), 5.15f, .47f, .28f, t => Gate(t, true), 1.01f);
        return plotted;
    }

    static void Gate(Transform root, bool overhead)
    {
        float y = overhead ? 1.245f : .265f;
        float height = overhead ? .47f : .53f;
        Material beam = FrostlineArt.Lit(overhead ? "City orange signal" : "City coral signal", overhead ? "FBA94D" : "F47B58");
        var stripe = FrostlineArt.Lit("City reflective paint", "FFF5CE");
        FrostlineArt.Box(root, "Safety beam", new Vector3(0, y, 0), new Vector3(5.15f, height, .25f), beam);
        for (int i = -3; i <= 3; i++)
        {
            var bar = FrostlineArt.Box(root, "Reflective stripe", new Vector3(i * .67f, y, -.13f),
                new Vector3(.17f, height * .84f, .015f), stripe);
            bar.transform.localRotation = Quaternion.Euler(0, 0, -21f);
        }
        if (!overhead) return;
        foreach (int side in new[] { -1, 1 })
        {
            var support = FrostlineArt.Lit("City painted steel", "3D5265");
            FrostlineArt.Box(root, "Support", new Vector3(side * 2.52f, .53f, 0),
                new Vector3(.11f, 1.06f, .18f), support);
        }
    }

    static AssetReference[][] CityObstacleSets(Dictionary<string, AssetReference> obstacles) => new[]
    {
        new[] { obstacles[Sedan], obstacles[Van], obstacles[LowGate] },
        new[] { obstacles[Van], obstacles[Planter], obstacles[HighGate], obstacles[Crossing] },
        new[] { obstacles[Sedan], obstacles[LowGate], obstacles[HighGate], obstacles[Planter] }
    };

    static ThemeZone[] MakeCityZones(AddressableAssetSettings settings, Dictionary<string, AssetReference> obstacles)
    {
        var zones = new ThemeZone[3];
        var obstacleSets = CityObstacleSets(obstacles);
        for (int district = 0; district < zones.Length; district++)
        {
            var entries = new AssetReference[3];
            for (int variant = 0; variant < entries.Length; variant++)
            {
                int length = 24 + (variant == 1 ? 4 : 0);
                entries[variant] = MakeSegment(settings, "Sunny City " + (district + 1) + "-" + (variant + 1),
                    new[] { Vector3.zero, Vector3.forward * length }, new[] { .26f, .64f },
                    obstacleSets[district], district, variant);
            }
            zones[district] = new ThemeZone { length = 220, prefabList = entries };
        }
        return zones;
    }

    static ThemeData MakeTutorial(AddressableAssetSettings settings, Dictionary<string, AssetReference> obstacles,
        ThemeData city, ThemeData original)
    {
        ThemeData variant = MakeTheme("Sunny City Training", city);
        variant.themeName = "CityTraining";
        variant.tutorialVariant = null;
        var zones = new ThemeZone[original.zones.Length];
        for (int step = 0; step < zones.Length; step++)
        {
            var references = original.zones[step].prefabList;
            var entries = new AssetReference[references.Length];
            var target = obstacles[step == 0 ? Planter : step == 1 ? LowGate : HighGate];
            for (int i = 0; i < entries.Length; i++)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(references[i].AssetGUID));
                var track = prefab.GetComponent<TrackSegment>();
                var nodes = track.pathParent.Cast<Transform>().Select(t => track.transform.InverseTransformPoint(t.position)).ToArray();
                entries[i] = MakeSegment(settings, "Sunny City Training " + (step + 1) + "-" + (i + 1),
                    nodes, track.obstaclePositions, new[] { target }, step % 3, i);
            }
            zones[step] = new ThemeZone { length = original.zones[step].length, prefabList = entries };
        }
        variant.zones = zones;
        EditorUtility.SetDirty(variant);
        return variant;
    }

    static AssetReference MakeSegment(AddressableAssetSettings settings, string name, Vector3[] nodes,
        float[] positions, AssetReference[] obstacles, int district, int variant)
    {
        var root = new GameObject(name);
        try
        {
            var path = Group(root.transform, "Path");
            foreach (Vector3 position in nodes)
                Group(path, "Waypoint").localPosition = position;
            var track = root.AddComponent<TrackSegment>();
            track.pathParent = path;
            track.possibleObstacles = obstacles;
            track.obstaclePositions = positions;
            track.mirrorable = false;
            Transform visual = Group(root.transform, "City street");
            visual.localPosition = nodes[0];
            BuildStreet(visual, Vector3.Distance(nodes[0], nodes[^1]), district, variant);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, City + "/" + name + ".prefab");
            return new AssetReference(Register(settings, prefab).guid);
        }
        finally { Object.DestroyImmediate(root); }
    }

    static void UpdateCamp(Scene main)
    {
        bool openedHere = !main.IsValid();
        if (openedHere)
            main = EditorSceneManager.OpenScene(Main, OpenSceneMode.Additive);
        try
        {
            GameObject[] roots = main.GetRootGameObjects();
            LoadoutState menu = roots.SelectMany(root => root.GetComponentsInChildren<LoadoutState>(true)).First();
            TrackManager track = roots.SelectMany(root => root.GetComponentsInChildren<TrackManager>(true)).First();
            Camera camera = roots.First(root => root.CompareTag("MainCamera")).GetComponent<Camera>();
            var snowfall = camera.transform.Find("Frostline Snowfall").GetComponent<ParticleSystem>();

            if (menu.cityPreview != null)
                Object.DestroyImmediate(menu.cityPreview);
            GameObject preview = new GameObject("Sunny City Preview");
            SceneManager.MoveGameObjectToScene(preview, main);
            Transform street = Group(preview.transform, "Preview street");
            street.localPosition = new Vector3(.72f, 0f, -7f);
            BuildStreet(street, 65f, 1, 2);
            PlaceModel(preview.transform, "Car_13", new Vector3(4.9f, .03f, 2.1f), 6f, height: 1.17f);
            preview.SetActive(false);
            menu.cityPreview = preview;
            menu.snowfall = snowfall;
            track.snowfall = snowfall;

            FrostlineInterface.SnowLoadout(menu);
            EditorSceneManager.MarkSceneDirty(main);
            if (!EditorSceneManager.SaveScene(main))
                throw new InvalidOperationException("Unable to save Sunny City changes to Main.");
        }
        finally
        {
            if (openedHere) EditorSceneManager.CloseScene(main, true);
        }
    }

    internal static GameObject BuildStartingRoad()
    {
        var root = new GameObject("City start apron");
        try
        {
            var street = Group(root.transform,"Approach below camera");
            street.localPosition = new Vector3(0,-.006f,-18f);
            BuildStreet(street,18f,0,0);
            return PrefabUtility.SaveAsPrefabAsset(root, City + "/City start apron.prefab");
        }
        finally { Object.DestroyImmediate(root); }
    }

    internal static void BuildStreet(Transform parent, float length, int district, int variant)
    {
        float z = length * .5f;
        Material soil = FrostlineArt.Lit(district == 1 ? "City park lawn" : "City lawn green", district == 1 ? "8CC681" : "A4BF84");
        Material asphalt = FrostlineArt.Lit("City asphalt gray", "526070");
        Material kerb = FrostlineArt.Lit("City kerb ivory", "DADCCB");
        Material lane = FrostlineArt.Lit("City warm road paint", "FFEDBD");
        FrostlineArt.Box(parent, "City terrain", new Vector3(0, -.33f, z), new Vector3(58f, .35f, length), soil);
        PlaceModel(parent, "road_001", new Vector3(0, -.22f, z), 0f, new Vector3(8.65f, .18f, length));
        FrostlineArt.Box(parent, "Three-lane asphalt", new Vector3(0, -.063f, z), new Vector3(RoadWidth, .12f, length), asphalt);

        for (float line = 1.3f; line < length - .55f; line += 3.15f)
            foreach (float x in new[] { -.75f, .75f })
                Paint(parent, x, line, .065f, 1.06f, lane);
        foreach (int side in new[] { -1, 1 })
        {
            FrostlineArt.Box(parent, "Continuous kerb", new Vector3(side * 3.78f, .026f, z), new Vector3(.194f, .16f, length), kerb);
            for (float tile = 0; tile < length - .01f; tile += 7f)
            {
                float amount = Mathf.Min(7f, length - tile);
                string tiles = district == 1 ? "Set_B_Tiles_04" : "Set_B_Tiles_09";
                float tileY = tiles == "Set_B_Tiles_09" ? .065f : -.03f;
                PlaceModel(parent, tiles, new Vector3(side * 6.73f, tileY, tile + amount * .5f),
                    side * 90f, new Vector3(amount, .102f, 5.7f));
            }
        }

        if (variant != 0 && length >= 16f)
        {
            float crossZ = Mathf.Min(15f, length - 5f);
            for (float x = -3.12f; x < 3.3f; x += .62f)
                Paint(parent, x, crossZ, .32f, 1.37f, lane);
            PlaceModel(parent, "traffic_light_002", new Vector3(-4.8f,.1f,crossZ+.9f), 180f, height: 3.6f);
            PlaceModel(parent, "traffic_light_003", new Vector3(4.6f,.1f,crossZ-.95f), 0f, height: 2.5f);
        }

        var seed = new System.Random(737 + district * 217 + variant * 731 + Mathf.RoundToInt(length * 13f));
        string[] buildings = { "Eco_Building_Grid", "Eco_Building_Slope", "Eco_Building_Terrace",
            "Regular_Building_TwistedTower_Large" };
        foreach (int side in new[] { -1, 1 })
        {
            for (float spot = 3.6f + (side > 0 ? 1.1f : 0); spot < length - 1.2f; spot += 9.3f)
            {
                float bias = (float)seed.NextDouble();
                PlaceModel(parent, "Palm_03", new Vector3(side * (5.1f + bias * .7f), .11f, spot),
                    bias * 360f, height: 4.25f + bias * 1.58f);
                PlaceModel(parent, "Bush_10", new Vector3(side * 5.05f, .1f, spot + 1.3f),
                    side * 90f, height: .66f);
                if (spot + 3.9f < length - .8f)
                    PlaceModel(parent, "Spotlight_01", new Vector3(side * 4.52f, .1f, spot + 3.9f),
                        side > 0 ? 180f : 0f, height: 3.3f);
            }

            for (float center = 7f; center < length - 3.1f; center += 13.2f)
            {
                float bias = (float)seed.NextDouble();
                int index = (district + variant + seed.Next(3) + (side > 0 ? 1 : 0)) % buildings.Length;
                float x = side * (district == 1 ? 13.5f : 10.8f);
                var scale = new Vector3(7.7f + bias * 2f, 8.4f + bias * 7.3f, Mathf.Min(11.8f, (length - center) * 1.8f));
                PlaceModel(parent, buildings[index], new Vector3(x, -.1f, center),
                    side > 0 ? -90f : 90f, RotateFit(scale));
            }
        }

        if (district == 1)
        {
            PlaceModel(parent, "Fountain_03", new Vector3(-7.8f, .09f, Mathf.Max(3f, z + 1.0f)),
                0f, height: 1.65f);
            PlaceModel(parent, "Car_16", new Vector3(4.3f, .045f, z + 3f), 0f,
                new Vector3(1.12f, .8f, 2f));
        }
        else
        {
            PlaceModel(parent, "Bus_Stop_02", new Vector3(5.7f, .10f, Mathf.Max(4f, z - 1.9f)),
                -90f, height: 1.52f);
            PlaceModel(parent, "Bush_06", new Vector3(-7.25f, .11f, z), 23f, height: 1.1f);
        }
    }

    static Vector3 RotateFit(Vector3 dimensions) => new(dimensions.z, dimensions.y, dimensions.x);

    static void Paint(Transform parent, float x, float z, float width, float length, Material paint)
    {
        var marking = FrostlineArt.Box(parent, "Road marking", new Vector3(x, .003f, z), new Vector3(width, .011f, length), paint);
        marking.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    static Transform Group(Transform parent, string name)
    {
        var result = new GameObject(name).transform;
        result.SetParent(parent, false);
        return result;
    }

    internal static void PlaceModel(Transform parent, string name, Vector3 position, float facing,
        Vector3? fit = null, float height = 1f)
    {
        if (!Models.TryGetValue(name, out GameObject asset))
        {
            asset = AssetDatabase.LoadAssetAtPath<GameObject>(Art + "/Models/" + name + ".fbx");
            if (asset == null) throw new InvalidOperationException("Missing Cartoon City model: " + name);
            Models.Add(name, asset);
        }

        Transform slot = Group(parent, name);
        var model = (GameObject)PrefabUtility.InstantiatePrefab(asset, slot);
        Bounds bounds = default;
        bool first = true;
        foreach (var render in model.GetComponentsInChildren<Renderer>())
        {
            render.sharedMaterials = render.sharedMaterials.Select(MaterialFor).ToArray();
            Bounds local = render.localBounds;
            foreach (float x in new[] { local.min.x, local.max.x })
            foreach (float y in new[] { local.min.y, local.max.y })
            foreach (float z in new[] { local.min.z, local.max.z })
            {
                Vector3 point = slot.InverseTransformPoint(render.transform.TransformPoint(new Vector3(x, y, z)));
                if (first) { bounds = new Bounds(point, Vector3.zero); first = false; }
                else bounds.Encapsulate(point);
            }
        }

        model.transform.localPosition -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        Vector3 size = bounds.size;
        slot.localPosition = position;
        slot.localRotation = Quaternion.Euler(0, facing, 0);
        slot.localScale = fit is Vector3 target
            ? new Vector3(target.x / Mathf.Max(.001f, size.x), size.y < .001f ? 1f : target.y / size.y, target.z / Mathf.Max(.001f, size.z))
            : Vector3.one * (height / Mathf.Max(.001f, size.y));
    }

    static Material MaterialFor(Material imported)
    {
        string name = imported == null ? "Color" : imported.name;
        if (CityMaterials.TryGetValue(name, out Material cached))
            return cached;

        string atlas = name switch
        {
            "Roads" => "Roads",
            "Road_Signs" => "Road_Signs",
            "Tile_1" => "Tiles_2",
            "Asphalt_Dark_Gray" or "Grass" => null,
            _ => "Textures1"
        };
        Material material = FrostlineArt.GetMaterial("Cartoon City " + name, "Universal Render Pipeline/Lit");
        var texture = atlas == null ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "/Textures/" + atlas + ".png");
        material.SetTexture("_BaseMap", texture);
        material.SetColor("_BaseColor", name == "Grass" ? FrostlineArt.C("83BA72") :
            name == "Asphalt_Dark_Gray" ? FrostlineArt.C("78848B") : Color.white);
        material.SetFloat("_Smoothness", name == "Glass" ? .56f : name == "Color_Glossy" ? .32f : .11f);
        EditorUtility.SetDirty(material);
        CityMaterials.Add(name, material);
        return material;
    }
}
