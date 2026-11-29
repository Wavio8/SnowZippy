using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

internal static class SnowZippySceneArt
{
    static Material Ice => FrostlineArt.Lit("Ice fault face","47BCE5");
    static Material IceLight => FrostlineArt.Lit("Ice fault pale","6FE1FF");
    static Material Violet => FrostlineArt.Lit("Space fault violet","7C43EC","5321B3");
    static Material Pink => FrostlineArt.Lit("Space fault pink","FF55BD","C32595");
    static Material Mint => FrostlineArt.Lit("Space fault aqua","64F9F5","47ABA7");
    static Material Snow => FrostlineArt.Lit("Ice fault snow","E8F7FF");
    static Material Deep => FrostlineArt.Lit("Space fault shadow","282256");

    internal static Camera MenuCamera(Scene scene, Camera original)
    {
        var root = MakeRoot(scene,"SnowZippy Menu Camera");
        var camera = root.AddComponent<Camera>();
        camera.CopyFrom(original);
        camera.depth = original.depth + 3f;
        camera.fieldOfView = 39f;
        camera.clearFlags = CameraClearFlags.Skybox;
        var at = new Vector3(0f,2.43f,-6.52f);
        camera.transform.SetPositionAndRotation(at,Quaternion.LookRotation(new Vector3(0f,1.45f,1.5f)-at));
        camera.enabled = false;
        return camera;
    }

    internal static SnowZippyIntro InstallIntro(Scene scene,Camera main)
    {
        GameObject host = MakeRoot(scene,"SnowZippy Intro");
        var intro = host.AddComponent<SnowZippyIntro>();
        var stage = Node(host.transform,"Cinematic stage",new Vector3(180f,0f,0f));
        intro.stage = stage.gameObject;
        var camera = Node(stage,"Cinematic Camera",Vector3.zero).gameObject.AddComponent<Camera>();
        camera.CopyFrom(main);
        camera.depth = main.depth + 8f;
        camera.enabled = false;
        intro.shot = camera;
        var fill = Node(stage,"Cinematic fill",new Vector3(-1.3f,3.12f,3.4f)).gameObject.AddComponent<Light>();
        fill.type = LightType.Point;
        fill.color = FrostlineArt.C("E8EEFF");
        fill.intensity = 1.2f;
        fill.range = 11f;

        var ground = Node(stage,"Open ice road",new Vector3(0,0,2.32f));
        FrostlineArt.BuildTrail(ground,46,0,false,4,false);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i=0; i<6; i++)
            {
                FrostlineArt.Prop(stage,"rocks-large",new Vector3(side*(7.2f+(i%3)*1.8f),-.19f,-12f+i*4.2f),
                    2.2f+(i%3)*.87f,31f*i);
                FrostlineArt.Prop(stage,"tree-snow-a",new Vector3(side*(6.5f+1.13f*(i%2)), -.13f, -10f+i*4.8f),
                    2.1f+(i%3)*.54f,37f*i);
            }
        }

        intro.roadStrips = new Transform[33];
        for (int i = 0; i < intro.roadStrips.Length; i++)
        {
            float z = 2f-i*.64f;
            var strip = Node(stage,"Ice ribbon " + i,new Vector3(0,0,z));
            intro.roadStrips[i] = strip;
            FrostlineArt.Box(strip,"Frozen road",new Vector3(0,-.16f,0),new Vector3(6.5f,.27f,.66f),i%3 == 0 ? IceLight : Ice);
            FrostlineArt.Box(strip,"Left snowbank",new Vector3(-4.1f,-.08f,0),new Vector3(1.8f,.32f,.65f),Snow);
            FrostlineArt.Box(strip,"Right snowbank",new Vector3(4.1f,-.08f,0),new Vector3(1.8f,.32f,.65f),Snow);
            if (i%3 == 1)
            {
                foreach(float x in new[] {-1.06f,1.06f})
                    FrostlineArt.Box(strip,"Lane stitch",new Vector3(x,-.018f,0),new Vector3(.075f,.03f,.42f),Mint);
            }
            if (i % 5 == 2)
                FrostlineArt.Prop(strip,"tree-snow-b",new Vector3(i%2==0?-4.12f:4.14f,.04f,0),1.7f+(i%4)*.25f,33f*i);
            if (i == 7 || i == 15 || i == 23)
                FrostlineArt.Cabin(strip,new Vector3(i==15?-4.45f:4.45f,.04f,0),i==15 ? -31f : 33f);
        }

        intro.fold = Node(stage,"Rolled up dimension",Vector3.zero);
        Cylinder(intro.fold,"Ice roll core",Vector3.zero,new Vector3(3.3f,4.92f,3.3f),Quaternion.Euler(0,0,90f),Deep);
        for (int side = -1; side <= 1; side += 2)
        {
            Cylinder(intro.fold,"Violet roll end",Vector3.right*(side*4.93f),new Vector3(3.28f,.052f,3.28f),
                Quaternion.Euler(0,0,90f),Violet);
            Vector3 a = Vector3.right*(side*5f);
            for (int k = 0; k < 27; k++)
            {
                float angle = k*.39f;
                float radius = .08f + .054f*k;
                Vector3 b = new Vector3(side*5.02f,Mathf.Cos(angle)*radius,Mathf.Sin(angle)*radius);
                Beam(intro.fold,"Rewind spiral",a,b,.079f,k%4==0 ? Snow : k%3==0 ? Pink : Mint);
                a=b;
            }
        }
        intro.fold.gameObject.SetActive(false);
        intro.breakawayFloor = FrostlineArt.Box(stage,"Missing dimension",new Vector3(0,-.47f,-38),
            new Vector3(18f,.12f,35f),Deep).transform;

        intro.splitAhead = Node(stage,"A split into summer",new Vector3(1.15f,2.72f,17.8f));
        Ring(intro.splitAhead,2.92f,2.76f,.17f,18,false);
        Ring(intro.splitAhead,2.68f,2.53f,.09f,19,true);
        FrostlineCityBuilder.PlaceModel(intro.splitAhead,"Palm_03",new Vector3(1.24f,-2.54f,2.2f),24f,height:3.25f);
        FrostlineCityBuilder.PlaceModel(intro.splitAhead,"Eco_Building_Grid",new Vector3(-.76f,-2.54f,3f),13f,height:4.2f);
        intro.splitAhead.gameObject.SetActive(false);

        intro.sparks = new Transform[32];
        for (int i = 0; i < intro.sparks.Length; i++)
        {
            intro.sparks[i] = FrostlineArt.Box(stage,"World fragment",Vector3.zero,Vector3.one,
                i%3 == 0 ? Pink : i%3 == 1 ? Mint : Violet).transform;
            intro.sparks[i].gameObject.SetActive(false);
        }

        intro.remote = Device(stage,out Transform red);
        intro.rewindButton = red;
        var pulse = Node(stage,"Activation shock wave",Vector3.zero);
        pulse.localRotation = Quaternion.Euler(14,25,0);
        Ring(pulse,.5f,.5f,.045f,18,true);
        pulse.gameObject.SetActive(false);
        intro.pulse = pulse;

        Transform pilot = FrostlineArt.MakeHero(stage,false,1.52f);
        intro.pilot = pilot;
        intro.pilotAnimator = pilot.GetComponentInChildren<Animator>(true);
        intro.effects = host.AddComponent<AudioSource>();
        intro.effects.playOnAwake = false;
        intro.effects.outputAudioMixerGroup=AssetDatabase.LoadAssetAtPath<UnityEngine.Audio.AudioMixer>(
            FrostlineArt.Pack+"/Audio/Mixers/MainMix.mixer").FindMatchingGroups("SFXUnducked").FirstOrDefault();
        intro.buttonSound = SnowZippyAudioAssets.Effect("Remote Switch");
        intro.ruptureSound = SnowZippyAudioAssets.Effect("Portal Fault");

        var maskCanvas = new GameObject("World transition",typeof(Canvas));
        maskCanvas.transform.SetParent(host.transform,false);
        var canvas=maskCanvas.GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=360;
        var veil = new GameObject("Cyan flash",typeof(RectTransform),typeof(Image));
        veil.transform.SetParent(maskCanvas.transform,false);
        var rect = veil.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        intro.flash = veil.GetComponent<Image>();
        intro.flash.color = Color.clear;
        intro.flash.raycastTarget = false;
        veil.SetActive(false);
        stage.gameObject.SetActive(false);
        return intro;
    }

    internal static Transform Device(Transform parent,out Transform rewind)
    {
        var root = Node(parent,"World remote",Vector3.zero);
        var shell = FrostlineArt.Lit("Remote pearl","E8F2FF");
        var red = FrostlineArt.Lit("Rewind switch red","ED2B5F","B61E59");
        FrostlineArt.Box(root,"Navy shock case",Vector3.zero,new Vector3(.41f,.51f,.19f),Deep);
        FrostlineArt.Box(root,"Silver device face",new Vector3(0,0,.025f),new Vector3(.36f,.46f,.2f),shell);
        FrostlineArt.Box(root,"Luminous left rim",new Vector3(-.186f,0,.113f),new Vector3(.025f,.367f,.035f),Mint);
        FrostlineArt.Box(root,"Luminous right rim",new Vector3(.186f,0,.113f),new Vector3(.025f,.367f,.035f),Mint);
        var face = Node(root,"Rewind switch",new Vector3(-.012f,.055f,.134f));
        FrostlineArt.Box(face,"Red switch",Vector3.zero,new Vector3(.285f,.223f,.067f),red);
        for (int i=0;i<2;i++)
        {
            float x=-.065f + i*.096f;
            Beam(face,"Rewind upper",new Vector3(x-.036f,.062f,.042f),new Vector3(x+.031f,0f,.042f),.031f,Snow);
            Beam(face,"Rewind lower",new Vector3(x+.031f,0f,.042f),new Vector3(x-.036f,-.062f,.042f),.031f,Snow);
        }
        FrostlineArt.Box(root,"Aqua indicator",new Vector3(-.076f,-.133f,.137f),new Vector3(.096f,.038f,.02f),Mint);
        FrostlineArt.Box(root,"Gold indicator",new Vector3(.064f,-.133f,.137f),new Vector3(.084f,.036f,.02f),
            FrostlineArt.Lit("Remote second switch","FFD877","D99122"));
        FrostlineArt.Box(root,"Antenna",new Vector3(.116f,.306f,0f),new Vector3(.039f,.13f,.047f),Deep);
        Transform tip=FrostlineArt.Box(root,"Antenna light",new Vector3(.116f,.383f,0f),Vector3.one*.092f,red).transform;
        tip.localRotation=Quaternion.Euler(35f,45f,0);
        rewind=face;
        return root;
    }

    static void Ring(Transform root,float width,float height,float stroke,int edges,bool offset)
    {
        for (int i=0;i<edges;i++)
        {
            if (!offset && i%8==4) continue;
            float a=(i+(offset?.36f:0f))*Mathf.PI*2/edges;
            float b=a+Mathf.PI*2/edges*(offset?.77f:.93f);
            var start=new Vector3(Mathf.Cos(a)*width,Mathf.Sin(a)*height,0);
            var end=new Vector3(Mathf.Cos(b)*width,Mathf.Sin(b)*height,0);
            Beam(root,"Fracture edge",start,end,stroke,offset ? Mint : i%3==0 ? Pink : Violet);
        }
    }

    static void Beam(Transform root,string name,Vector3 a,Vector3 b,float width,Material material)
    {
        var beam=FrostlineArt.Box(root,name,(a+b)*.5f,new Vector3(width,width,Vector3.Distance(a,b)),material);
        beam.transform.localRotation=Quaternion.LookRotation(b-a);
    }

    static void Cylinder(Transform parent,string name,Vector3 at,Vector3 size,Quaternion direction,Material material)
    {
        var obj=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name=name;
        obj.transform.SetParent(parent,false);
        obj.transform.SetLocalPositionAndRotation(at,direction);
        obj.transform.localScale=size;
        Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.GetComponent<Renderer>().sharedMaterial=material;
    }

    static Transform Node(Transform parent,string name,Vector3 at)
    {
        var node=new GameObject(name).transform;
        node.SetParent(parent,false);
        node.localPosition=at;
        return node;
    }

    static GameObject MakeRoot(Scene scene,string name)
    {
        GameObject old=scene.GetRootGameObjects().FirstOrDefault(root=>root.name==name);
        if(old!=null) Object.DestroyImmediate(old);
        GameObject root=new GameObject(name);
        SceneManager.MoveGameObjectToScene(root,scene);
        return root;
    }
}
