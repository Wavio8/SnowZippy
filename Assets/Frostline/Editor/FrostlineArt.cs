using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

internal static class FrostlineArt
{
    internal const string Root = "Assets/Frostline";
    internal const string Pack = "Assets/UnityTechnologies/Endless Runner";
    const string Generated = Root + "/GameAssets";
    const string Hero = Root + "/Art/Astronaut/Astronaut.fbx";
    static readonly Dictionary<string, Material> Materials = new();
    static readonly Dictionary<string, GameObject> Props = new();
    static AnimatorController astronautController;

    internal static Color C(string hex)
    {
        if (!ColorUtility.TryParseHtmlString("#" + hex, out Color value))
            throw new ArgumentException(hex);
        return value;
    }

    internal static void Prepare()
    {
        Materials.Clear();
        Props.Clear();
        Directory.CreateDirectory(Generated);
        AssetDatabase.Refresh();
    }

    internal static void BuildPrefabs()
    {
        Prepare();
        BuildAstronautController();

        string[] paths = AssetDatabase.FindAssets("t:Prefab", new[] { Pack + "/Prefabs" })
            .Select(AssetDatabase.GUIDToAssetPath).ToArray();
        var chunks = new Dictionary<string, GameObject>();
        foreach (string path in paths)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            bool segment = asset.TryGetComponent(out TrackSegment _) && asset.name != "StraightLine";
            bool obstacle = asset.TryGetComponent(out Obstacle _);
            bool character = asset.TryGetComponent(out Character _);
            bool coin = asset.TryGetComponent(out Coin _);
            bool power = asset.TryGetComponent(out Consumable _);
            if (!segment && !obstacle && !character && !coin && !power)
                continue;

            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                RemovePresentation(root.transform);
                if (segment)
                    RestyleTrack(path, root.GetComponent<TrackSegment>(), chunks);
                else if (obstacle)
                    RestyleObstacle(root.GetComponent<Obstacle>());
                else if (character)
                    RestyleCharacter(root.GetComponent<Character>(), path.Contains("/Raccoon/"));
                else
                    FrostlinePickupModels.Restyle(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
        foreach (string guid in AssetDatabase.FindAssets("t:ThemeData", new[] { Pack + "/Prefabs" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var theme = AssetDatabase.LoadAssetAtPath<ThemeData>(path);
            bool night = path.Contains("/NightTime/");
            theme.displayName = night ? "Ледяные сумерки" : "Снежный мир";
            if (theme.themeName == FrostlineStory.WinterMap || night)
            {
                theme.distanceDistricts = true;
                string[] districts = {"Еловый яр", "Деревня фонарей", "Ледяная станция"};
                int[] lengths = {84, 101, 105};
                for (int i = 0; i < theme.zones.Length; i++)
                {
                    theme.zones[i].displayName = districts[i % districts.Length];
                    theme.zones[i].length = lengths[i % lengths.Length];
                }
            }
            theme.cloudPrefabs = Array.Empty<GameObject>();
            theme.fogColor = night ? C("9CB9DB") : C("B8DBEB");
            theme.winterSky = Sky(night);
            theme.themeIcon = FrostlineInterface.StorySprite(night ? "Night" : "Winter");
            EditorUtility.SetDirty(theme);
        }
        AssetDatabase.SaveAssets();
    }

    static void RemovePresentation(Transform parent)
    {
        Transform previous = parent.Find("Frostline Visuals");
        if (previous != null)
            Object.DestroyImmediate(previous.gameObject);
    }

    static Transform Group(string name, Transform parent = null)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        return t;
    }

    static Transform Visuals(Component component) => Group("Frostline Visuals", component.transform);

    static void RestyleTrack(string path, TrackSegment track, Dictionary<string, GameObject> chunks)
    {
        Transform root = track.transform;
        foreach (Renderer renderer in root.GetComponents<Renderer>())
            renderer.enabled = false;
        for (int i = 0; i < root.childCount; i++)
        {
            Transform child = root.GetChild(i);
            if (child != track.pathParent && !track.pathParent.IsChildOf(child))
                child.gameObject.SetActive(false);
        }

        track.GetPointAt(0f, out Vector3 start, out _);
        track.GetPointAt(1f, out Vector3 end, out _);
        start = root.InverseTransformPoint(start);
        end = root.InverseTransformPoint(end);
        int length = Mathf.RoundToInt(Vector3.Distance(start, end));
        int district = path.Contains("/Suburbs/") ? 1 : path.Contains("/Urban/") ? 2 : 0;
        bool night = path.Contains("/NightTime/");
        int variation = Math.Abs(path.Aggregate(17, (value, ch) => unchecked(value * 31 + ch)) % 2);
        string key = (night ? "Blue Hour" : "Snowlight") + "-" + district + "-" + length + "-" + variation;
        if (!chunks.TryGetValue(key, out GameObject chunk))
        {
            Transform set = Group(key);
            BuildTrail(set, length, district, night, variation, false);
            chunk = PrefabUtility.SaveAsPrefabAsset(set.gameObject, Generated + "/" + key + ".prefab");
            Object.DestroyImmediate(set.gameObject);
            chunks.Add(key, chunk);
        }
        Transform wrapper = Visuals(track);
        var view = (GameObject)PrefabUtility.InstantiatePrefab(chunk, wrapper);
        view.transform.localPosition = start;
    }

    internal static void BuildTrail(Transform root, int length, int district, bool night, int variation, bool groundCollider)
    {
        Material ice = Ice(night);
        Material snow = Lit(night ? "Dusk Snow" : "Powder Snow", night ? "C2DBF5" : "E1F3F7");
        Box(root, "Ice track", new Vector3(0, -0.085f, length * 0.5f), new Vector3(6.25f, .16f, length), ice, groundCollider);
        Box(root, "Snow field", new Vector3(0, -.34f, length * .5f), new Vector3(63, .4f, length), snow);
        var random = new System.Random(length * 472 + district * 81 + variation * 913);
        for (float z = 1.5f; z < length - .35f; z += 4.45f)
        {
            foreach (int side in new[] { -1, 1 })
            {
                float v = (float)random.NextDouble();
                float yRotation = (float)random.NextDouble() * 360f;
                float x = side * Mathf.Lerp(4.15f, 5.9f, v);
                string tree = district == 1 && v > .72f ? "tree-decorated-snow" : "tree-snow-" + "abc"[(int)(v * 3f)];
                if (district == 0 || (district == 1 ? v > .36f : v > .74f))
                    Prop(root, tree, new Vector3(x, -.13f, z), Mathf.Lerp(2.35f, 4.55f, v), yRotation);
                Prop(root, "snow-pile", new Vector3(side * (3.67f + v * .32f), -.15f, z + .85f), .36f + v * .13f, yRotation);
                if (v < (district == 0 ? .57f : .32f))
                    Prop(root, "tree-snow-c", new Vector3(side * (10 + v * 6), -.14f, z + v), 5.7f, yRotation);
                if (v > .66f)
                    Prop(root, "rocks-medium", new Vector3(side * 7.7f, -.13f, z), 1f, yRotation);
            }
        }

        float midpoint = length * .5f;
        if (district == 1)
        {
            Cabin(root, new Vector3(variation == 0 ? 8.2f : -8.2f, -.13f, midpoint), variation == 0 ? -18f : 18f);
            Prop(root, "bench", new Vector3(variation == 0 ? 5.6f : -5.6f, -.12f, midpoint + 2.8f), .9f, -15f);
            if (length > 10)
            {
                Cabin(root, new Vector3(variation == 0 ? -8f : 8f, -.13f, midpoint+2f), 12f);
                Prop(root, "sled-long", new Vector3(4.3f,-.13f,midpoint-1.5f),.65f,-30f);
            }
            foreach (int side in new[] {-1,1})
            {
                Beacon(root,new Vector3(side*4.35f,-.13f,midpoint - 1.5f));
                Prop(root,"present-b-rectangle",new Vector3(side*5f,-.14f,midpoint+1f),.42f,side*24f);
            }
        }
        if (district == 2)
        {
            Prop(root, "snow-bunker", new Vector3(8f, -.12f, midpoint), 1.9f, -17f);
            Prop(root, "snowman", new Vector3(4.4f, -.12f, midpoint), 1.55f, 166f);
            int railSide = variation == 0 ? -1 : 1;
            float x = railSide * 6.55f;
            Box(root,"Snowy rail bed",new Vector3(x,-.12f,midpoint),new Vector3(2.45f,.13f,length),Lit("Rail snow", "ACC6DB"));
            foreach (float offset in new[] {-.43f,.43f})
                Box(root,"Depot rails",new Vector3(x+offset,-.04f,midpoint),new Vector3(.071f,.07f,length),Lit("Depot steel","536A86"));
            Prop(root, "train-locomotive", new Vector3(x, -.01f, Mathf.Max(2f, midpoint-1.75f)), 1.95f, 0f);
            if (length > 10)
                Prop(root, "train-wagon-logs", new Vector3(x, -.01f, midpoint+3.6f), 1.25f, 0f);
            Prop(root, "lantern", new Vector3(-railSide * 4.9f, -.10f, midpoint), .54f, 33f);
            if (length >= 15)
                Cabin(root, new Vector3(-railSide*9.1f,-.13f,midpoint+1.9f),railSide*22);
        }
        foreach (int side in new[] { -1, 1 })
        {
            Beacon(root, new Vector3(side * 3.58f, -.13f, Mathf.Min(length - 1, 3.3f + (side > 0 ? 2 : 0))));
            if (length >= 18 || side == 1)
                Prop(root, "rocks-large", new Vector3(side * (17 + 3 * variation), -.6f, midpoint + side),
                    (length >= 18 ? 7.5f : 4.2f), side * 37f, new Vector3(1.55f, 1, 1.6f),
                    Lit(night ? "Dusk Glacier" : "Packed Glacier", night ? "8BA4CE" : "AECFE3"));
        }
    }

    internal static void Cabin(Transform parent, Vector3 position, float heading)
    {
        Transform cabin = Group("Snowbound cabin", parent);
        cabin.localPosition = position;
        cabin.localRotation = Quaternion.Euler(0f, heading, 0f);
        Material timber = Lit("Cabin Pine", "7A5153");
        Box(cabin, "Cabin walls", new Vector3(0, .93f, 0), new Vector3(2.9f, 1.86f, 2.55f), timber);
        for (int row = 0; row < 6; row++)
        {
            float y = .17f + row * .285f;
            Material wood = row % 2 == 0 ? Lit("Cedar", "895D59") : timber;
            Box(cabin, "Cedar log", new Vector3(0, y, -1.27f), new Vector3(3.04f, .25f, .24f), wood);
            Box(cabin, "Cedar log", new Vector3(1.44f, y, 0), new Vector3(.22f, .25f, 2.66f), wood);
        }
        Prop(cabin, "cabin-overhang-doorway", new Vector3(.07f, .01f, -1.4f), 1.62f, 180f);
        Box(cabin, "Lit window", new Vector3(-.91f, 1.10f, -1.408f), new Vector3(.55f, .50f, .049f), Lit("Lantern Glass", "FFCE78", "FF943D"));
        Box(cabin, "Window frame", new Vector3(-.91f, 1.12f, -1.44f), new Vector3(.049f, .55f, .055f), timber);
        for (int side = -1; side <= 1; side += 2)
        {
            Transform roof = Box(cabin, "Seamed roof", new Vector3(side * .76f, 2.1f, 0), new Vector3(1.91f, .19f, 3.05f), Lit("Cabin Roof", "445471")).transform;
            roof.localRotation = Quaternion.Euler(0f, 0f, -side * 31f);
            Transform cap = Box(cabin, "Roof snow", new Vector3(side * .76f, 2.28f, 0), new Vector3(1.95f, .19f, 3.12f), Lit("Powder Snow", "E1F3F7")).transform;
            cap.localRotation = roof.localRotation;
        }
    }

    internal static void Beacon(Transform parent, Vector3 position)
    {
        Transform post = Group("Trail beacon", parent);
        post.localPosition = position;
        Box(post, "Post", Vector3.up * .39f, new Vector3(.11f, .78f, .12f), Lit("Warm Wood", "5B5368"));
        Prop(post, "lantern", new Vector3(0, .71f, 0), .32f, 0f);
        Box(post, "Amber glow", new Vector3(0, .86f, 0), new Vector3(.145f, .123f, .145f), Lit("Lantern Glass", "FFCE78", "FF943D"));
    }

    static void RestyleObstacle(Obstacle obstacle)
    {
        SnowZippyAudioAssets.ConfigureObstacleSound(obstacle, obstacle.name=="ObstacleBin");
        foreach (Renderer renderer in obstacle.GetComponentsInChildren<Renderer>(true))
            renderer.enabled = false;
        foreach (AudioSource sound in obstacle.GetComponentsInChildren<AudioSource>(true))
            sound.playOnAwake = false;
        Transform root = Visuals(obstacle);
        BoxCollider hit = obstacle.GetComponent<BoxCollider>();
        if (obstacle is AllLaneObstacle && hit != null)
        {
            float height = hit.center.y;
            float width = hit.size.x;
            Material rail = Lit(height > .8f ? "High Gate" : "Low Gate", height > .8f ? "FFC968" : "FB897C");
            Box(root, "Crossbar", new Vector3(0, height, 0), new Vector3(width, hit.size.y * .93f, .22f), rail);
            for (int i = -3; i <= 3; i++)
            {
                Transform band = Box(root, "Warning stripe", new Vector3(i * width / 7f, height, -.12f),
                    new Vector3(.15f, hit.size.y * .86f, .035f), Lit("Warning paint", "AD4B64")).transform;
                band.localRotation = Quaternion.Euler(0, 0, -27f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * width * .48f;
                Box(root, "Support", new Vector3(x, height * .5f, 0), new Vector3(.17f, height, .18f), Lit("Warm Wood", "5B5368"));
                Prop(root, "snow-pile", new Vector3(x, 0f, 0), .19f, 25f);
            }
            return;
        }
        string prop;
        if (obstacle is Missile missile)
        {
            missile.animator = null;
            prop = "train-locomotive";
        }
        else if (obstacle is PatrollingObstacle patrol)
        {
            patrol.animator = null;
            prop = "sled";
        }
        else if (obstacle.name.Contains("Cone"))
            prop = "candy-cane-red";
        else if (obstacle.name.Contains("Barrier"))
            prop = "present-b-rectangle";
        else if (obstacle.name.Contains("Wheely"))
            prop = "tree-decorated-snow";
        else
            prop = "snowman";

        float size = hit == null ? .9f : hit.size.y;
        Vector3 center = hit == null ? Vector3.zero : new Vector3(hit.center.x, Mathf.Max(0, hit.center.y - size / 2), hit.center.z);
        var model = Prop(root, prop, center, size * .97f, obstacle is Missile ? 180f : 155f);
        if (obstacle is PatrollingObstacle)
        {
            Prop(model.parent, "present-a-cube", center + Vector3.up * .2f, .46f, 35f);
        }
        if (obstacle is Missile && obstacle.GetComponent<SphereCollider>() == null && hit == null)
        {
            var collider = obstacle.gameObject.AddComponent<BoxCollider>();
            collider.center = new Vector3(0, .45f, 0);
            collider.size = new Vector3(.76f, .9f, 1.10f);
            collider.isTrigger = true;
        }
    }

    internal static Transform MakeHero(Transform parent, bool alternate, float height)
    {
        Transform model = PutModel(AssetDatabase.LoadAssetAtPath<GameObject>(Hero), parent, "Astronaut rig",
            Vector3.zero, height, 0f, Vector3.one, AstronautMaterial(alternate));
        GameObject rig = model.GetChild(0).gameObject;
        rig.transform.localPosition = Vector3.zero;
        model.localScale = Vector3.one;
        Animator animator = rig.GetComponent<Animator>();
        if (animator == null) animator = rig.AddComponent<Animator>();
        animator.runtimeAnimatorController = astronautController != null ? astronautController :
            AssetDatabase.LoadAssetAtPath<AnimatorController>(Generated + "/Astronaut.controller");
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        var idle = animator.runtimeAnimatorController.animationClips.First(clip => clip.name == "Idle");
        idle.SampleAnimation(rig, 0f);
        var renderer = rig.GetComponentInChildren<SkinnedMeshRenderer>();
        var baked = new Mesh();
        renderer.BakeMesh(baked);
        Bounds standing = default;
        bool first = true;
        foreach (Vector3 vertex in baked.vertices)
        {
            Vector3 point = model.InverseTransformPoint(renderer.transform.position + renderer.transform.rotation * vertex);
            if (first) { standing = new Bounds(point, Vector3.zero); first = false; }
            else standing.Encapsulate(point);
        }
        Object.DestroyImmediate(baked);
        rig.transform.localPosition = new Vector3(0, -standing.min.y, -standing.center.z);
        model.localScale = Vector3.one * (height / standing.size.y);
        return model;
    }

    static void RestyleCharacter(Character character, bool alternate)
    {
        foreach (Renderer renderer in character.GetComponentsInChildren<Renderer>(true))
            renderer.enabled = false;
        Animator previous = character.GetComponent<Animator>();
        if (previous != null)
            previous.enabled = false;
        Transform model = MakeHero(Visuals(character), alternate, 1.48f);
        character.animator = model.GetComponentInChildren<Animator>(true);
        character.displayName = alternate ? "Зиппи · Сияние" : "Зиппи";
        character.icon = FrostlineInterface.StorySprite(alternate ? "PilotAurora" : "PilotWhite");
        var suit = model.gameObject.AddComponent<FrostlineSuit>();
        suit.SetRenderer(model.GetComponentInChildren<SkinnedMeshRenderer>());
        var accessoryModels = new[] { "wreath", "snowman-hat", "candy-cane-red", "present-b-rectangle", "lantern" };
        for (int i = 0; i < character.accessories.Length; i++)
        {
            var part = character.accessories[i];
            part.accessoryIcon = FrostlineInterface.StorySprite(part.accessoryName switch
            {
                "Safety" => "HardHat",
                "Party Hat" => "PartyHat",
                _ => "Wreath"
            });
            RemovePresentation(part.transform);
            Transform slot = Visuals(part);
            slot.position = character.transform.position + new Vector3(0, 1.31f + .03f * i, -.14f);
            Vector3 s = slot.lossyScale;
            slot.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
            Prop(slot, accessoryModels[i % accessoryModels.Length], Vector3.zero, .23f, 0f);
        }
    }

    static void BuildAstronautController()
    {
        var clips = AssetDatabase.LoadAllAssetsAtPath(Hero).OfType<AnimationClip>()
            .Where(clip => !clip.name.StartsWith("__preview__")).ToArray();
        string path = Generated + "/Astronaut.controller";
        astronautController = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (astronautController != null)
        {
            FinishCharacterController(clips);
            return;
        }
        AnimationClip Clip(string name)
        {
            var clip = clips.FirstOrDefault(c => c.name == name || c.name.EndsWith("|" + name));
            if (clip == null)
                throw new InvalidOperationException("Missing " + name + ": " + string.Join(", ", clips.Select(c => c.name)));
            return clip;
        }
        foreach (string name in new[] { "Idle", "Run", "Jump", "Duck", "HitReact", "Death" })
            Clip(name);
        astronautController = AnimatorController.CreateAnimatorControllerAtPath(path);
        foreach (string name in new[] { "Moving", "Jumping", "Sliding", "Dead" })
            astronautController.AddParameter(name, AnimatorControllerParameterType.Bool);
        astronautController.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        astronautController.AddParameter("JumpSpeed", AnimatorControllerParameterType.Float);
        var machine = astronautController.layers[0].stateMachine;

        AnimationClip Copy(string name, bool loop, float start = 0f, float end = 1f)
        {
            AnimationClip source = Clip(name);
            var copy = new AnimationClip { name = name, frameRate = source.frameRate };
            foreach (var binding in AnimationUtility.GetCurveBindings(source))
            {
                AnimationCurve input = AnimationUtility.GetEditorCurve(source, binding);
                float from = source.length * start;
                float to = source.length * end;
                var curve = new AnimationCurve(input.keys.Where(k => k.time > from && k.time < to)
                    .Select(k => new Keyframe(k.time - from, k.value, k.inTangent, k.outTangent)).ToArray());
                curve.AddKey(0, input.Evaluate(from));
                curve.AddKey(to - from, input.Evaluate(to));
                copy.SetCurve(binding.path, binding.type, binding.propertyName, curve);
            }
            copy.EnsureQuaternionContinuity();
            var settings = AnimationUtility.GetAnimationClipSettings(copy);
            settings.loopTime = loop;
            settings.loopBlend = loop;
            AnimationUtility.SetAnimationClipSettings(copy, settings);
            AssetDatabase.AddObjectToAsset(copy, astronautController);
            return copy;
        }

        AnimatorState State(string label, AnimationClip motion, int column, int row)
        {
            var state = machine.AddState(label, new Vector3(column * 220, row * 75));
            state.motion = motion;
            return state;
        }

        var idle = State("Idle", Copy("Idle", true), 1, 0);
        var run = State("runStart", Copy("Run", true), 2, 0);
        var jump = State("Jump", Copy("Jump", false), 2, 1);
        var slide = State("Slide", Copy("Duck", false, .16f, .47f), 2, 2);
        var hit = State("Hit", Copy("HitReact", false), 1, 3);
        var death = State("Death", Copy("Death", false), 2, 3);
        machine.defaultState = idle;

        void Condition(AnimatorStateTransition transition, string parameter, bool value, float duration = .06f)
        {
            transition.hasExitTime = false;
            transition.hasFixedDuration = true;
            transition.duration = duration;
            transition.canTransitionToSelf = false;
            transition.AddCondition(value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, parameter);
        }
        Condition(machine.AddAnyStateTransition(death), "Dead", true);
        var injury = machine.AddAnyStateTransition(hit);
        Condition(injury, "Hit", true);
        injury.AddCondition(AnimatorConditionMode.IfNot, 0, "Dead");
        Condition(idle.AddTransition(run), "Moving", true);
        Condition(run.AddTransition(jump), "Jumping", true, .035f);
        Condition(run.AddTransition(slide), "Sliding", true, .035f);
        Condition(run.AddTransition(idle), "Moving", false);
        Condition(jump.AddTransition(slide), "Sliding", true);
        Condition(jump.AddTransition(run), "Jumping", false);
        Condition(slide.AddTransition(jump), "Jumping", true);
        Condition(slide.AddTransition(run), "Sliding", false);
        Condition(death.AddTransition(idle), "Dead", false);
        var hitExit = hit.AddTransition(idle);
        hitExit.hasExitTime = true;
        hitExit.exitTime = .9f;
        hitExit.duration = .07f;
        FinishCharacterController(clips);
    }

    static void FinishCharacterController(AnimationClip[] clips)
    {
        AnimatorState hit = astronautController.layers[0].stateMachine.states.First(child => child.state.name == "Hit").state;
        if (!hit.behaviours.Any(behaviour => behaviour is RestartRunning))
            hit.AddStateMachineBehaviour<RestartRunning>();

        AnimationClip source = clips.First(clip => clip.name == "Idle" || clip.name.EndsWith("|Idle"));
        AnimationClip idle = astronautController.animationClips.First(clip => clip.name == "Idle");
        GameObject rig = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Hero));
        try
        {
            source.SampleAnimation(rig, 0f);
            foreach (string side in new[] { "L", "R" })
            {
                var upper = rig.GetComponentsInChildren<Transform>().First(t => t.name == "UpperArm." + side);
                var lower = rig.GetComponentsInChildren<Transform>().First(t => t.name == "LowerArm." + side);
                Vector3 direction = (lower.position - upper.position).normalized;
                Vector3 relaxed = Vector3.Slerp(direction, Vector3.down, .73f);
                Quaternion parent = upper.parent.rotation;
                Quaternion correction = Quaternion.Inverse(parent) * Quaternion.FromToRotation(direction, relaxed) * parent;
                string path = AnimationUtility.CalculateTransformPath(upper, rig.transform);
                var bindings = new EditorCurveBinding[4];
                var original = new AnimationCurve[4];
                var updated = new AnimationCurve[4];
                for (int axis = 0; axis < bindings.Length; axis++)
                {
                    bindings[axis] = EditorCurveBinding.FloatCurve(path, typeof(Transform), "m_LocalRotation." + "xyzw"[axis]);
                    original[axis] = AnimationUtility.GetEditorCurve(source, bindings[axis]);
                    updated[axis] = new AnimationCurve();
                }
                if (original.Any(curve => curve == null)) continue;

                int frames = Mathf.Max(2, Mathf.CeilToInt(source.length * 30f));
                for (int frame = 0; frame <= frames; frame++)
                {
                    float time = source.length * frame / frames;
                    Quaternion rotation = correction * new Quaternion(original[0].Evaluate(time),
                        original[1].Evaluate(time), original[2].Evaluate(time), original[3].Evaluate(time));
                    for (int axis = 0; axis < updated.Length; axis++)
                        updated[axis].AddKey(time, rotation[axis]);
                }
                AnimationUtility.SetEditorCurves(idle, bindings, updated);
            }
            idle.EnsureQuaternionContinuity();
            EditorUtility.SetDirty(idle);
        }
        finally
        {
            Object.DestroyImmediate(rig);
        }
        AssetDatabase.SaveAssets();
    }

    static Material AstronautMaterial(bool alternate)
    {
        var material = Lit(alternate ? "Aurora Pilot" : "Snow Pilot", alternate ? "C6C0FF" : "FFFFFF");
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/Astronaut/Atlas.png"));
        material.SetFloat("_Smoothness", .28f);
        EditorUtility.SetDirty(material);
        return material;
    }

    internal static Material Lit(string name, string color, string emission = null)
    {
        Material material = GetMaterial(name, "Universal Render Pipeline/Lit");
        material.SetColor("_BaseColor", C(color));
        material.SetFloat("_Smoothness", .14f);
        if (emission != null)
        {
            material.SetColor("_EmissionColor", C(emission) * .62f);
            material.EnableKeyword("_EMISSION");
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    static Material Ice(bool night)
    {
        var material = GetMaterial(night ? "Blue Hour Ice" : "Snowlight Ice", "Frostline/Frozen Trail");
        material.SetColor("_Ice", C(night ? "629DD8" : "4FB7DC"));
        material.SetColor("_Edge", C(night ? "3A588F" : "2581AE"));
        material.SetColor("_Glint", C("C3F3FF"));
        EditorUtility.SetDirty(material);
        return material;
    }

    internal static Material Sky(bool night)
    {
        var sky = GetMaterial(night ? "Dusk Sky" : "Dawn Sky", "Frostline/Alpine Sky");
        sky.SetColor("_Zenith", C(night ? "4A639D" : "5187C8"));
        sky.SetColor("_Horizon", C(night ? "ABCEE8" : "C5E5F4"));
        sky.SetColor("_Sun", C(night ? "F6C5CE" : "FFE3B2"));
        EditorUtility.SetDirty(sky);
        return sky;
    }

    internal static Material GetMaterial(string name, string shader)
    {
        if (Materials.TryGetValue(name, out var cached)) return cached;
        string path = Generated + "/" + name + ".mat";
        var asset = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (asset == null)
        {
            asset = new Material(Shader.Find(shader)) { name = name };
            AssetDatabase.CreateAsset(asset, path);
        }
        Materials.Add(name, asset);
        return asset;
    }

    internal static GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, Material material, bool collider = false)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = center;
        box.transform.localScale = size;
        box.GetComponent<Renderer>().sharedMaterial = material;
        if (!collider) Object.DestroyImmediate(box.GetComponent<Collider>());
        return box;
    }

    internal static Transform Prop(Transform parent, string name, Vector3 position, float height, float rotation)
        => Prop(parent, name, position, height, rotation, Vector3.one);

    internal static Transform Prop(Transform parent, string name, Vector3 position, float height, float rotation,
        Vector3 stretch, Material material = null)
    {
        if (!Props.TryGetValue(name, out GameObject asset))
        {
            asset = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Art/Holiday/" + name + ".fbx");
            if (asset == null) throw new InvalidOperationException("Missing holiday model " + name);
            Props.Add(name, asset);
        }
        if (material == null)
        {
            material = Lit("Kenney Winter", "FFFFFF");
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/Holiday/Palette.png"));
            EditorUtility.SetDirty(material);
        }
        return PutModel(asset, parent, name, position, height, rotation, stretch, material);
    }

    static Transform PutModel(GameObject asset, Transform parent, string name, Vector3 position,
        float height, float rotation, Vector3 stretch, Material material)
    {
        Transform anchor = Group(name, parent);
        var model = (GameObject)PrefabUtility.InstantiatePrefab(asset, anchor);
        var renderers = model.GetComponentsInChildren<Renderer>(true);
        Bounds fit = default;
        bool first = true;
        foreach (Renderer renderer in renderers)
        {
            renderer.sharedMaterials = renderer.sharedMaterials.Select(_ => material).ToArray();
            Bounds b = renderer.localBounds;
            foreach (float x in new[] { b.min.x, b.max.x })
            foreach (float y in new[] { b.min.y, b.max.y })
            foreach (float z in new[] { b.min.z, b.max.z })
            {
                Vector3 local = anchor.InverseTransformPoint(renderer.transform.TransformPoint(new Vector3(x, y, z)));
                if (first) { fit = new Bounds(local, Vector3.zero); first = false; }
                else fit.Encapsulate(local);
            }
        }
        model.transform.localPosition -= new Vector3(fit.center.x, fit.min.y, fit.center.z);
        anchor.localPosition = position;
        anchor.localRotation = Quaternion.Euler(0f, rotation, 0f);
        anchor.localScale = stretch * (height / Mathf.Max(fit.size.y, .01f));
        return anchor;
    }
}
