using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

internal static class FrostlinePickupModels
{
    const string Folder = FrostlineArt.Root + "/GameAssets/";
    static Material Finish(string name, string color, string glow = null) => FrostlineArt.Lit("Token " + name, color, glow);

    internal static void Restyle(GameObject root)
    {
        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            renderer.enabled = false;
        foreach (Collider collider in root.GetComponentsInChildren<Collider>(true))
            if (!collider.isTrigger) collider.enabled = false;

        var visual = new GameObject("Frostline Visuals").transform;
        visual.SetParent(root.transform, false);
        float scale = Mathf.Max(.1f, Mathf.Abs(root.transform.localScale.x));
        visual.localScale = Vector3.one / scale;
        bool power = root.TryGetComponent(out Consumable consumable);
        bool crystal = !power && root.GetComponent<Coin>().isPremium;
        visual.localPosition = Vector3.up * ((power ? .72f : crystal ? .65f : .51f) / scale);
        visual.gameObject.AddComponent<FrostlinePickup>().Configure(crystal, 1f / scale);

        if (power)
        {
            string icon;
            switch (consumable.GetConsumableType())
            {
                case Consumable.ConsumableType.COIN_MAG:
                    icon = "Magnet"; Magnet(visual); break;
                case Consumable.ConsumableType.INVINCIBILITY:
                    icon = "Shield"; Shield(visual); break;
                case Consumable.ConsumableType.SCORE_MULTIPLAYER:
                    icon = "Double"; Double(visual); break;
                default:
                    icon = "Life"; Heart(visual); break;
            }
            consumable.icon = FrostlineInterface.StorySprite(icon);
            consumable.canBeSpawned = true;
            return;
        }

        if (crystal) Crystal(visual);
        else GoldCoin(visual);
        var box = root.GetComponent<BoxCollider>();
        box.center = Vector3.up * ((crystal ? .65f : .51f) / scale);
        box.size = (crystal ? new Vector3(.66f, .8f, .65f) : new Vector3(.52f, .63f, .53f)) / scale;
    }

    static void GoldCoin(Transform t)
    {
        Disc(t, "Gold rim", 0f, .60f, .11f, Finish("baked gold", "FFAE2F", "AB5917"));
        var face = Finish("light gold", "FFD451", "B77B1A");
        var emblem = Finish("bright gold", "FFF09C", "FFBD42");
        Disc(t, "Gold face", 0f, .49f, .15f, face);
        var rays = Radial(16, .21f, .135f);
        Extruded(t, "Sun engraving", rays, .17f, emblem);

    }

    static void Crystal(Transform t)
    {
        const int sides = 6;
        var points = new List<Vector3>();
        var triangles = new List<int>();
        for (int ring = 0; ring < 4; ring++)
        {
            float y = new[] { -.46f, -.23f, .15f, .49f }[ring];
            float radius = new[] { .025f, .24f, .29f, .016f }[ring];
            for (int i = 0; i < sides; i++)
            {
                float a = Mathf.PI * 2 * i / sides;
                points.Add(new Vector3(Mathf.Cos(a)*radius, y, Mathf.Sin(a)*radius));
                if (ring == 0) continue;
                int upper = ring*sides;
                int lower = (ring-1)*sides;
                int next = (i+1)%sides;
                triangles.AddRange(new[] { lower+i, upper+i, lower+next, lower+next, upper+i, upper+next });
            }
        }
        var flatPoints = new List<Vector3>();
        var flatTriangles = new List<int>();
        foreach (int vertex in triangles)
        {
            flatTriangles.Add(flatPoints.Count);
            flatPoints.Add(points[vertex]);
        }
        AddMesh(t, "Faceted crystal", flatPoints.ToArray(), flatTriangles.ToArray(), Finish("amethyst", "CC7AFF", "AD39FF"));
    }

    static void Magnet(Transform t)
    {
        var red = Finish("magnet red", "F34945", "9F2228");
        var steel = Finish("magnet silver", "E8F4FF", "718BB5");
        var shape = new List<Vector2> { new(-.52f,.39f), new(-.52f,-.06f) };
        for (int i = 1; i <= 12; i++)
        {
            float angle = Mathf.PI + i * Mathf.PI / 12;
            shape.Add(new Vector2(Mathf.Cos(angle)*.52f, Mathf.Sin(angle)*.49f-.06f));
        }
        shape.AddRange(new[] {new Vector2(.52f,.39f),new Vector2(.23f,.39f),new Vector2(.23f,-.06f)});
        for (int i = 1; i <= 12; i++)
        {
            float angle = 2*Mathf.PI - i * Mathf.PI / 12;
            shape.Add(new Vector2(Mathf.Cos(angle)*.23f, Mathf.Sin(angle)*.18f-.06f));
        }
        shape.Add(new Vector2(-.23f,.39f));
        Extruded(t, "Red horseshoe magnet", shape.ToArray(), .26f, red);
        foreach (int side in new[] {-1,1})
            FrostlineArt.Box(t, "Silver pole", new Vector3(side*.375f,.405f,0), new Vector3(.305f,.25f,.30f), steel);
    }

    static void Shield(Transform t)
    {
        var outline = new Vector2[] { new(0,.55f),new(.48f,.35f),new(.43f,-.10f),new(.24f,-.35f),new(0,-.54f),new(-.24f,-.35f),new(-.43f,-.10f),new(-.48f,.35f) };
        Extruded(t, "Shield gold border", outline, .24f, Finish("shield edge", "FFC953", "D17821"));
        for (int i=0; i<outline.Length; i++) outline[i] *= .79f;
        Extruded(t, "Invincibility shield", outline, .30f, Finish("shield cyan", "30D7FA", "16ABDF"));
    }

    static void Double(Transform t)
    {
        var gold = Finish("score amber", "FFC249", "D37A17");
        foreach (int dir in new[] {-1,1})
        {
            var cross = FrostlineArt.Box(t,"Times",new Vector3(-.35f,0,0),new Vector3(.43f,.12f,.19f),gold);
            cross.transform.localRotation=Quaternion.Euler(0,0,dir*45f);
        }
        var two = new Vector2[] { new(-.14f,.22f),new(-.05f,.42f),new(.28f,.48f),new(.51f,.37f),
            new(.53f,.16f),new(.40f,-.02f),new(.05f,-.27f),new(.54f,-.27f),new(.54f,-.44f),
            new(-.2f,-.44f),new(-.2f,-.25f),new(.26f,.10f),new(.36f,.22f),new(.30f,.30f),
            new(.12f,.30f),new(.04f,.19f) };
        Extruded(t,"Number two",two,.22f,gold);
    }

    static void Heart(Transform t)
    {
        Vector2[] shape = {new(0,-.55f),new(.42f,-.08f),new(.52f,.15f),new(.45f,.36f),new(.32f,.46f),
            new(.15f,.44f),new(0,.30f),new(-.15f,.44f),new(-.32f,.46f),new(-.45f,.36f),
            new(-.52f,.15f),new(-.42f,-.08f)};
        Extruded(t, "Extra heart", shape, .25f, Finish("life pink", "FF5C78", "BD2849"));
        var white = Finish("life plus", "FFF9EE", "D8E3ED");
        FrostlineArt.Box(t,"Plus horizontal",new Vector3(0,.045f,0),new Vector3(.46f,.135f,.32f),white);
        FrostlineArt.Box(t,"Plus vertical",new Vector3(0,.045f,0),new Vector3(.135f,.46f,.32f),white);
    }

    static Vector2[] Radial(int size, float outer, float inner)
    {
        var points=new Vector2[size];
        for (int i=0;i<size;i++)
        {
            float angle=i*2*Mathf.PI/size;
            points[i]=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*(i%2==0?outer:inner);
        }
        return points;
    }

    static void Disc(Transform t,string name,float depth,float width,float thickness,Material material)
    {
        var cylinder=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.name=name;
        cylinder.transform.SetParent(t,false);
        cylinder.transform.localPosition=Vector3.forward*depth;
        cylinder.transform.localRotation=Quaternion.Euler(90,0,0);
        cylinder.transform.localScale=new Vector3(width,thickness/2f,width);
        Object.DestroyImmediate(cylinder.GetComponent<Collider>());
        var r=cylinder.GetComponent<Renderer>();
        r.sharedMaterial=material;
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    static void Extruded(Transform t,string name,Vector2[] points,float depth,Material material)
    {
        int count=points.Length;
        float signedArea=0f;
        for(int i=0;i<count;i++) signedArea+=Cross(points[i],points[(i+1)%count]);
        if(signedArea<0f) System.Array.Reverse(points);
        var face=new List<int>();
        var ring=new List<int>();
        var vertices=new List<Vector3>();
        for(int i=0;i<count;i++) ring.Add(i);
        for(int z=-1;z<=1;z+=2)
            foreach(var p in points) vertices.Add(new Vector3(p.x,p.y,z*depth/2));
        while(ring.Count>=3)
        {
            bool found=false;
            for(int i=0;i<ring.Count;i++)
            {
                int a=ring[(i+ring.Count-1)%ring.Count], b=ring[i], c=ring[(i+1)%ring.Count];
                if(Cross(points[b]-points[a],points[c]-points[a])<=.00001f) continue;
                bool encloses=ring.Exists(v=>v!=a && v!=b && v!=c &&
                    Cross(points[b]-points[a],points[v]-points[a])>=0 &&
                    Cross(points[c]-points[b],points[v]-points[b])>=0 &&
                    Cross(points[a]-points[c],points[v]-points[c])>=0);
                if(encloses) continue;
                face.AddRange(new[] {c,b,a,a+count,b+count,c+count});
                ring.RemoveAt(i);
                found=true;
                break;
            }
            if(!found) break;
        }
        for(int i=0;i<count;i++)
        {
            int j=(i+1)%count, start=vertices.Count;
            vertices.AddRange(new[]{vertices[i],vertices[j],vertices[j+count],vertices[i+count]});
            face.AddRange(new[]{start,start+1,start+2,start,start+2,start+3});
        }
        AddMesh(t,name,vertices.ToArray(),face.ToArray(),material);
    }
    static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;

    static void AddMesh(Transform parent,string name,Vector3[] vertices,int[] triangles,Material material)
    {
        string path=Folder+name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(mesh==null)
        {
            mesh=new Mesh {name=name};
            AssetDatabase.CreateAsset(mesh,path);
        }
        mesh.Clear();
        mesh.vertices=vertices;
        mesh.triangles=triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        EditorUtility.SetDirty(mesh);
        var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
        obj.transform.SetParent(parent,false);
        obj.GetComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=obj.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
}
