using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

internal static class SnowZippyPortalScene
{
    const string Assets = FrostlineArt.Root + "/Art/SnowZippy/";
    static Material Amethyst => FrostlineArt.Lit("Portal polished amethyst","9369EA","4D35A4");
    static Material Coral => FrostlineArt.Lit("Portal glint coral","FF89E2","D344AA");
    static Material Aqua => FrostlineArt.Lit("Portal glint ice","72EFFC","46A8B9");
    static Material Indigo => FrostlineArt.Lit("Portal cobalt rim","435DBD","26347B");

    internal static SnowZippyAttract Install(Scene scene,Camera menu)
    {
        GameObject old = scene.GetRootGameObjects().FirstOrDefault(root => root.name == "SnowZippy portal stage");
        if (old!=null) Object.DestroyImmediate(old);
        var host=new GameObject("SnowZippy portal stage");
        SceneManager.MoveGameObjectToScene(host,scene);
        var attract=host.AddComponent<SnowZippyAttract>();
        attract.menuCamera=menu;
        attract.cameraHome=new Vector3(.11f,2.11f,-6.42f);
        attract.focus=new Vector3(.18f,1.68f,2.2f);
        menu.fieldOfView=41f;

        var portal=Child(host.transform,"Animated gateway",new Vector3(2.7f,2.16f,4.15f));
        attract.portal=portal;
        var moving=Child(portal,"Rotating rune orbit",Vector3.zero);
        var particles=Child(portal,"Floating shards",Vector3.zero);
        attract.orbit=moving;
        attract.portalSparkles=particles;

        var surface=GameObject.CreatePrimitive(PrimitiveType.Quad);
        surface.name="Live window aperture";
        surface.transform.SetParent(portal,false);
        surface.transform.localPosition=Vector3.back*.025f;
        surface.transform.localScale=new Vector3(3.53f,4.25f,1f);
        Object.DestroyImmediate(surface.GetComponent<Collider>());

        RenderTexture output=AssetDatabase.LoadAssetAtPath<RenderTexture>(Assets+"WorldWindow.renderTexture");
        if(output==null)
        {
            output=new RenderTexture(512,512,24,RenderTextureFormat.ARGB32);
            output.name="WorldWindow";
            output.wrapMode=TextureWrapMode.Clamp;
            AssetDatabase.CreateAsset(output,Assets+"WorldWindow.renderTexture");
        }
        var window=FrostlineArt.GetMaterial("SnowZippy live portal","SnowZippy/World Portal");
        window.SetTexture("_PortalView",output);
        EditorUtility.SetDirty(window);
        surface.GetComponent<Renderer>().sharedMaterial=window;

        Circle(portal,1.47f,1.76f,.15f,25,Indigo);
        Circle(portal,1.56f,1.84f,.062f,25,Aqua);
        Circle(portal,1.68f,1.95f,.053f,19,Amethyst);
        for(int i=0;i<13;i++)
        {
            float angle=Mathf.PI*(2f*i/13f);
            var shard=FrostlineArt.Box(moving,"Rim fragment",new Vector3(1.78f*Mathf.Cos(angle),1.94f*Mathf.Sin(angle),.08f),
                new Vector3(.12f,.21f,.17f),i%2==0?Coral:Aqua).transform;
            shard.localRotation=Quaternion.Euler(27f,38f,i*49f);
        }
        for(int i=0;i<18;i++)
        {
            float angle=i*2.399f;
            var shard=FrostlineArt.Box(particles,"World spark",new Vector3((1.88f+i%4*.1f)*Mathf.Cos(angle),
                (1.9f+i%4*.13f)*Mathf.Sin(angle),-.28f+(i%4)*.2f),Vector3.one*(.047f+(i%5)*.017f),
                i%3==0?Coral:i%3==1?Aqua:Amethyst).transform;
            shard.localRotation=Quaternion.Euler(27f*i,38f,42f*i);
        }

        var podium=Child(host.transform,"Aurora podium",new Vector3(-.79f,-.06f,-.29f));
        var baseMat=FrostlineArt.Lit("Zippy plinth lower","5989D8");
        Cylinder(podium,"Base",new Vector3(0,.05f,0),new Vector3(2.88f,.105f,2.52f),baseMat);
        Cylinder(podium,"Ice lip",new Vector3(0,.15f,0),new Vector3(2.71f,.055f,2.37f),Aqua);
        Cylinder(podium,"Standing surface",new Vector3(0,.213f,0),new Vector3(2.47f,.028f,2.19f),
            FrostlineArt.Lit("Zippy plinth face","B4EDFC"));
        attract.menuDecoration=podium.gameObject;
        var light=Child(podium,"Soft menu fill",new Vector3(-.72f,2.7f,-2.3f)).gameObject.AddComponent<Light>();
        light.type=LightType.Point;
        light.range=9f;
        light.intensity=1.15f;
        light.color=FrostlineArt.C("FFE1C4");

        var console=Child(podium,"World remote station",new Vector3(-1.23f,.065f,-.58f));
        Cylinder(console,"Console footing",new Vector3(0,.11f,0),new Vector3(.61f,.11f,.57f),Indigo);
        Cylinder(console,"Console stand",new Vector3(0,.55f,0),new Vector3(.28f,.48f,.27f),Amethyst);
        Cylinder(console,"Console crown",new Vector3(0,.91f,0),new Vector3(.45f,.065f,.40f),Aqua);
        var remote=SnowZippySceneArt.Device(console,out Transform rewind);
        remote.localPosition=new Vector3(-.015f,1.22f,-.055f);
        remote.localRotation=Quaternion.Euler(-11f,171f,-12f);
        remote.localScale=Vector3.one*1.27f;
        attract.remoteButton=rewind;
        var remoteLight=Child(remote,"Portal remote glow",new Vector3(0,0,.28f)).gameObject.AddComponent<Light>();
        remoteLight.type=LightType.Point;
        remoteLight.range=2.2f;
        remoteLight.color=FrostlineArt.C("FF87D8");
        remoteLight.intensity=.18f;
        attract.remoteLight=remoteLight;
        attract.remoteSound=SnowZippyAudioAssets.Effect("Remote Switch");
        attract.rippleSound=SnowZippyAudioAssets.Effect("Portal Ripple");

        var city=Child(host.transform,"Summer portal set",new Vector3(310,0,0));
        FrostlineCityBuilder.BuildStreet(city,49f,1,1);
        var snow=Child(host.transform,"Winter portal set",new Vector3(420,0,0));
        FrostlineArt.BuildTrail(snow,46,1,false,2,false);
        FrostlineArt.Cabin(snow,new Vector3(4.77f,-.11f,9f),-25f);
        attract.cityView=Destination(city,"Summer window camera",output,FrostlineArt.C("8DDBF9"),menu.depth-6f);
        attract.snowView=Destination(snow,"Snow window camera",output,FrostlineArt.C("A9DDF9"),menu.depth-6f);
        podium.gameObject.SetActive(false);
        portal.gameObject.SetActive(false);
        return attract;
    }

    static Camera Destination(Transform parent,string name,RenderTexture target,Color sky,float depth)
    {
        var camera=Child(parent,name,new Vector3(-.19f,2.19f,.10f)).gameObject.AddComponent<Camera>();
        camera.fieldOfView=59;
        camera.nearClipPlane=.12f;
        camera.farClipPlane=43f;
        camera.depth=depth;
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=sky;
        camera.targetTexture=target;
        camera.allowHDR=false;
        camera.allowMSAA=false;
        camera.enabled=false;
        return camera;
    }

    static void Circle(Transform parent,float width,float height,float stroke,int sides,Material material)
    {
        for(int i=0;i<sides;i++)
        {
            float start=i*Mathf.PI*2f/sides;
            float end=(i+.96f)*Mathf.PI*2f/sides;
            var a=new Vector3(width*Mathf.Cos(start),height*Mathf.Sin(start),0f);
            var b=new Vector3(width*Mathf.Cos(end),height*Mathf.Sin(end),0f);
            var beam=FrostlineArt.Box(parent,"Refracting arc",(a+b)*.5f,new Vector3(stroke,stroke,Vector3.Distance(a,b)),material);
            beam.transform.localRotation=Quaternion.LookRotation(b-a);
        }
    }

    static void Cylinder(Transform parent,string name,Vector3 at,Vector3 size,Material material)
    {
        var disc=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disc.name=name;
        disc.transform.SetParent(parent,false);
        disc.transform.localPosition=at;
        disc.transform.localScale=size;
        disc.GetComponent<Renderer>().sharedMaterial=material;
        Object.DestroyImmediate(disc.GetComponent<Collider>());
    }

    static Transform Child(Transform parent,string name,Vector3 position)
    {
        var node=new GameObject(name).transform;
        node.SetParent(parent,false);
        node.localPosition=position;
        return node;
    }
}
