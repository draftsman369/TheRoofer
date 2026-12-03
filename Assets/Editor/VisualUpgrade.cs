using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

namespace TheRoofer.Editor
{
    public static class VisualUpgrade
    {
        private static Transform art;
        private static Material plaster, terracotta, clayLight, metal, rubber, wood, woodLight, navy, glass, yellow, leather, green, concrete;
        private static Mesh tileMesh, domeMesh;
        private const string Dir="Assets/Art/Roofer";
        public static string Build()
        {
            if(EditorApplication.isPlaying) return "Exit Play mode first.";
            if(GameObject.Find("Visual Art Pass")!=null) return "Visual Art Pass already exists.";
            System.IO.Directory.CreateDirectory(Dir);
            art=New("Visual Art Pass",null).transform;
            plaster=Mat("Warm plaster",new Color(0.88f,0.81f,0.66f));
            terracotta=Mat("Fired clay",new Color(0.64f,0.23f,0.12f));
            clayLight=Mat("Clay highlights",new Color(0.76f,0.33f,0.18f));
            metal=Mat("Brushed steel",new Color(0.48f,0.56f,0.58f),0.65f);
            rubber=Mat("Rubber and iron",new Color(0.055f,0.075f,0.075f));
            wood=Mat("Timber",new Color(0.38f,0.23f,0.12f));
            woodLight=Mat("Fresh timber",new Color(0.68f,0.47f,0.25f));
            navy=Mat("Worksite teal",new Color(0.045f,0.25f,0.28f));
            glass=Mat("Window glass",new Color(0.13f,0.36f,0.43f),0.2f);
            yellow=Mat("Safety yellow",new Color(1f,0.65f,0.035f));
            leather=Mat("Work leather",new Color(0.63f,0.40f,0.19f));
            green=Mat("Garden green",new Color(0.23f,0.39f,0.19f));
            concrete=Mat("Stone paving",new Color(0.53f,0.55f,0.49f));
            tileMesh=TileMesh(); domeMesh=DomeMesh();
            BuildEquipment(); BuildFurniture(); BuildHouse(); BuildScaffold(); UpgradeTiles(); BuildSurroundings();
            var light=Object.FindFirstObjectByType<Light>();
            if(light!=null) { Undo.RecordObject(light,"Warm daylight"); light.transform.rotation=Quaternion.Euler(48,-35,0); light.color=new Color(1f,0.93f,0.82f); light.intensity=2f; }
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(0.59f,0.72f,0.85f);
            RenderSettings.ambientEquatorColor=new Color(0.55f,0.54f,0.45f);
            RenderSettings.ambientGroundColor=new Color(0.25f,0.23f,0.19f);
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            return "Visual pass saved: recognizable safety equipment, tiled house, timber benches, metal scaffolding and ladder, imported neighbourhood assets.";
        }
        private static GameObject New(string name,Transform parent)
        {
            var go=new GameObject(name); Undo.RegisterCreatedObjectUndo(go,"Create visual"); if(parent!=null) go.transform.SetParent(parent,false); return go;
        }
        private static Material Mat(string name,Color color,float metallic=0f)
        {
            var path=Dir+"/"+name+".mat"; var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(m==null) { m=new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m,path); }
            m.color=color; m.SetFloat("_Metallic",metallic); m.SetFloat("_Smoothness",metallic>0?0.45f:0.2f); return m;
        }
        private static GameObject Shape(string name,Transform parent,Vector3 pos,Vector3 scale,Material material,PrimitiveType kind=PrimitiveType.Cube)
        {
            var go=GameObject.CreatePrimitive(kind); Undo.RegisterCreatedObjectUndo(go,"Create visual"); go.name=name;
            go.transform.SetParent(parent,false); go.transform.localPosition=pos; go.transform.localScale=scale;
            Object.DestroyImmediate(go.GetComponent<Collider>()); go.GetComponent<Renderer>().sharedMaterial=material; return go;
        }
        private static GameObject MeshObject(string name,Transform parent,Vector3 pos,Vector3 scale,Mesh mesh,Material mat)
        {
            var go=New(name,parent); go.transform.localPosition=pos; go.transform.localScale=scale;
            go.AddComponent<MeshFilter>().sharedMesh=mesh; go.AddComponent<MeshRenderer>().sharedMaterial=mat; return go;
        }
        private static GameObject Pole(string name,Transform parent,Vector3 a,Vector3 b,float radius,Material mat)
        {
            var go=Shape(name,parent,(a+b)*0.5f,new Vector3(radius*2,(b-a).magnitude*0.5f,radius*2),mat,PrimitiveType.Cylinder);
            go.transform.localRotation=Quaternion.FromToRotation(Vector3.up,(b-a).normalized); return go;
        }
        private static Transform ModelRoot(GameObject target)
        {
            var rr=target.GetComponent<Renderer>(); if(rr!=null) { Undo.RecordObject(rr,"Replace placeholder"); rr.enabled=false; }
            var root=New("Detailed Visual",target.transform).transform;
            var s=target.transform.lossyScale; root.localScale=new Vector3(1f/s.x,1f/s.y,1f/s.z); return root;
        }
        private static void BuildEquipment()
        {
            var helmet=ModelRoot(GameObject.Find("Helmet Pickup"));
            MeshObject("Hard hat shell",helmet,new Vector3(0,-0.07f,0),new Vector3(0.245f,0.235f,0.215f),domeMesh,yellow);
            Shape("Protective brim",helmet,new Vector3(0,-0.07f,0.025f),new Vector3(0.55f,0.025f,0.47f),yellow,PrimitiveType.Sphere);
            Shape("Inner suspension",helmet,new Vector3(0,-0.087f,0),new Vector3(0.38f,0.035f,0.32f),rubber,PrimitiveType.Sphere);
            Shape("Reinforced crown",helmet,new Vector3(0,0.11f,0),new Vector3(0.045f,0.07f,0.28f),yellow,PrimitiveType.Capsule);
            var gloves=ModelRoot(GameObject.Find("Gloves Pickup"));
            for(int hand=0;hand<2;hand++)
            {
                float x=hand==0?-0.105f:0.105f;
                var glove=New("Leather glove",gloves).transform; glove.localPosition=new Vector3(x,0,0); glove.localRotation=Quaternion.Euler(0,hand==0?-10:10,0);
                Shape("Palm",glove,new Vector3(0,0,0),new Vector3(0.145f,0.055f,0.18f),leather,PrimitiveType.Sphere);
                Shape("Cuff",glove,new Vector3(0,0,-0.105f),new Vector3(0.145f,0.045f,0.07f),navy);
                for(int finger=0;finger<4;finger++)
                {
                    float length=finger==0 || finger==3?0.095f:0.125f;
                    Pole("Finger",glove,new Vector3(-0.055f+finger*0.037f,0,0.045f),new Vector3(-0.055f+finger*0.037f,0,0.045f+length),0.018f,leather);
                }
                Pole("Thumb",glove,new Vector3(hand==0?0.06f:-0.06f,0,-0.015f),new Vector3(hand==0?0.105f:-0.105f,0,0.055f),0.024f,leather);
            }
            var boots=ModelRoot(GameObject.Find("Safety boots Pickup"));
            for(int boot=0;boot<2;boot++)
            {
                var foot=New("Safety boot",boots).transform; foot.localPosition=new Vector3(boot==0?-0.115f:0.115f,-0.11f,0);
                Shape("Gripped sole",foot,new Vector3(0,0,0.03f),new Vector3(0.19f,0.045f,0.37f),rubber);
                Shape("Leather toe",foot,new Vector3(0,0.065f,0.095f),new Vector3(0.19f,0.14f,0.28f),leather,PrimitiveType.Sphere);
                Shape("Ankle",foot,new Vector3(0,0.16f,-0.07f),new Vector3(0.16f,0.23f,0.16f),leather);
                Shape("Padded collar",foot,new Vector3(0,0.275f,-0.07f),new Vector3(0.17f,0.045f,0.17f),rubber);
                Shape("Steel toe cap",foot,new Vector3(0,0.044f,0.17f),new Vector3(0.185f,0.085f,0.1f),rubber,PrimitiveType.Sphere);
                for(int l=0;l<4;l++) Pole("Laces",foot,new Vector3(-0.055f,0.095f+l*0.035f,0.015f),new Vector3(0.055f,0.105f+l*0.035f,0.015f),0.005f,rubber);
                for(int t=0;t<5;t++) Shape("Sole tread",foot,new Vector3(0,-0.018f,-0.11f+t*0.07f),new Vector3(0.2f,0.025f,0.025f),rubber);
            }
        }
        private static void BuildFurniture()
        {
            var table=GameObject.Find("Equipment Workbench"); var root=ModelRoot(table);
            for(int plank=0;plank<5;plank++) Shape("Workbench plank",root,new Vector3(0,0.53f,-0.44f+plank*0.22f),new Vector3(3.1f,0.09f,0.21f),plank%2==0?woodLight:wood);
            for(int i=0;i<4;i++) Shape("Steel table leg",root,new Vector3(i%2==0?-1.35f:1.35f,-0.015f,i<2?-0.43f:0.43f),new Vector3(0.09f,1.0f,0.09f),navy);
            Shape("Front apron",root,new Vector3(0,0.37f,-0.47f),new Vector3(2.9f,0.18f,0.055f),navy);
            Shape("Lower shelf",root,new Vector3(0,-0.32f,0),new Vector3(2.85f,0.06f,0.85f),wood);
            foreach(var name in new[]{"Inspection Display","Replacement Tile Crate"})
            {
                var box=GameObject.Find(name); if(box==null) continue;
                var size=box.transform.lossyScale; var crate=ModelRoot(box);
                for(int side=0;side<2;side++) for(int slat=0;slat<4;slat++)
                    Shape("Crate plank",crate,new Vector3(0,-size.y*0.5f+(slat+0.5f)*size.y/4,side==0?-size.z*0.49f:size.z*0.49f),new Vector3(size.x,size.y/4-0.012f,0.045f),slat%2==0?wood:woodLight);
                for(int side=0;side<2;side++) Shape("Crate end",crate,new Vector3(side==0?-size.x*0.49f:size.x*0.49f,0,0),new Vector3(0.045f,size.y,size.z),wood);
                Shape("Crate lid",crate,new Vector3(0,size.y*0.5f-0.02f,0),new Vector3(size.x,0.04f,size.z),woodLight);
                for(int side=0;side<2;side++) Shape("Crate strap",crate,new Vector3(side==0?-size.x*0.35f:size.x*0.35f,0,-size.z*0.52f),new Vector3(0.04f,size.y,0.02f),metal);
            }
            var hammer=New("Roofing hammer",art).transform; hammer.position=new Vector3(-3,1.18f,-1.61f); hammer.rotation=Quaternion.Euler(0,75,90);
            Pole("Handle",hammer,new Vector3(0,-0.15f,0),new Vector3(0,0.15f,0),0.025f,wood);
            Shape("Hammer head",hammer,new Vector3(0,0.16f,0),new Vector3(0.16f,0.06f,0.065f),metal);
        }
        private static void BuildHouse()
        {
            var house=GameObject.Find("House"); Undo.RecordObject(house.GetComponent<Renderer>(),"House material"); house.GetComponent<Renderer>().sharedMaterial=plaster;
            foreach(var name in new[]{"Roof West","Roof East"}) { var rr=GameObject.Find(name).GetComponent<Renderer>(); Undo.RecordObject(rr,"Roof material"); rr.sharedMaterial=terracotta; }
            // Gables fill the gap between walls and the ridge.
            var mesh=new Mesh(); mesh.name="Gable";
            mesh.vertices=new[]{new Vector3(-4,0,0),new Vector3(4,0,0),new Vector3(0,1.07f,0)};
            mesh.triangles=new[]{0,2,1,0,1,2}; mesh.RecalculateNormals(); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh,Dir+"/Gable.asset");
            MeshObject("Front gable",art,new Vector3(3,3,3.495f),Vector3.one,mesh,plaster);
            MeshObject("Rear gable",art,new Vector3(3,3,10.505f),Vector3.one,mesh,plaster);
            for(int side=0;side<2;side++)
            {
                float x=side==0?-1.17f:7.17f;
                Pole("Rain gutter",art,new Vector3(x,3.02f,3.22f),new Vector3(x,3.02f,10.78f),0.08f,metal);
                Pole("Downpipe",art,new Vector3(x,0.1f,10.5f),new Vector3(x,3.02f,10.5f),0.055f,metal);
            }
            for(int z=0;z<10;z++) {
                var cap=Shape("Ridge cap",art,new Vector3(3,4.145f,3.5f+z*0.75f),new Vector3(0.23f,0.4f,0.23f),clayLight,PrimitiveType.Cylinder);
                cap.transform.rotation=Quaternion.Euler(90,0,0);
            }
            for(int side=0;side<2;side++) for(int row=0;row<9;row++) for(int col=0;col<5;col++)
            {
                float x=side==0?-0.67f+col*0.81f:3.42f+col*0.81f; float z=3.65f+row*0.8f;
                // Leave the interactive repair cluster unobstructed.
                if(side==0 && x<1.85f && z>4.35f && z<7.65f) continue;
                float y=3.52f+(side==0?x-0.95f:5.05f-x)*Mathf.Tan(15*Mathf.Deg2Rad)+0.15f;
                var tile=MeshObject("Roof clay tile",art,new Vector3(x,y,z),new Vector3(0.80f,0.11f,0.85f),tileMesh,(row+col)%4==0?clayLight:terracotta);
                tile.transform.rotation=Quaternion.Euler(0,0,side==0?15:-15);
            }
            for(int i=0;i<3;i++) Window(new Vector3(0.15f+i*2.75f,1.75f,3.475f));
            Shape("Front door",art,new Vector3(3,1.05f,3.44f),new Vector3(0.94f,2.1f,0.07f),navy);
            Shape("Door inset",art,new Vector3(3,1.5f,3.385f),new Vector3(0.64f,0.68f,0.035f),glass);
            Shape("Door handle",art,new Vector3(3.33f,0.98f,3.37f),new Vector3(0.035f,0.15f,0.03f),metal);
            Shape("Door step",art,new Vector3(3,0.07f,3.12f),new Vector3(1.25f,0.14f,0.55f),concrete);
            Pole("Front roof trim",art,new Vector3(-1.2f,3.12f,3.19f),new Vector3(3,4.22f,3.19f),0.07f,wood);
            Pole("Front roof trim",art,new Vector3(3,4.22f,3.19f),new Vector3(7.2f,3.12f,3.19f),0.07f,wood);
        }
        private static void Window(Vector3 p)
        {
            // Do not cover the door.
            if(Mathf.Abs(p.x-3)<0.6f) return;
            Shape("Window surround",art,p,new Vector3(1.2f,1.25f,0.09f),woodLight);
            Shape("Window pane",art,p+new Vector3(0,0,-0.055f),new Vector3(1.04f,1.09f,0.025f),glass);
            Shape("Window mullion",art,p+new Vector3(0,0,-0.075f),new Vector3(0.04f,1.09f,0.025f),woodLight);
            Shape("Window mullion",art,p+new Vector3(0,0,-0.075f),new Vector3(1.04f,0.04f,0.025f),woodLight);
            for(int side=0;side<2;side++)
            {
                float x=side==0?-0.88f:0.88f;
                Shape("Shutter",art,p+new Vector3(x,0,-0.015f),new Vector3(0.43f,1.25f,0.065f),navy);
                for(int slat=0;slat<7;slat++) Shape("Shutter slat",art,p+new Vector3(x,-0.48f+slat*0.16f,-0.052f),new Vector3(0.37f,0.035f,0.035f),metal);
            }
        }
        private static void BuildScaffold()
        {
            var platform=GameObject.Find("Access Platform"); var deck=ModelRoot(platform);
            for(int i=0;i<8;i++) Shape("Scaffold deck plank",deck,new Vector3(-0.875f+i*0.25f,0.095f,0),new Vector3(0.242f,0.045f,6),woodLight);
            foreach(var name in new[]{"Platform Outer Guard","Platform Rear Guard","Platform Front Guard","Roof End Guard","Roof Front Guard","Roof Far Guard"})
            {
                var guard=GameObject.Find(name); var size=guard.transform.lossyScale; var root=ModelRoot(guard); bool alongX=size.x>size.z; float length=alongX?size.x:size.z;
                Vector3 axis=alongX?Vector3.right:Vector3.forward;
                for(int j=0;j<2;j++) Pole("Guardrail",root,-axis*length*0.5f+Vector3.up*(j==0?0:size.y*0.45f),axis*length*0.5f+Vector3.up*(j==0?0:size.y*0.45f),0.032f,metal);
                int posts=Mathf.CeilToInt(length/1.5f);
                for(int i=0;i<=posts;i++) { Vector3 p=axis*(-length*0.5f+length*i/posts); Pole("Guard post",root,p-Vector3.up*size.y*0.5f,p+Vector3.up*size.y*0.5f,0.035f,metal); }
                Shape("Toe board",root,new Vector3(0,-size.y*0.5f+0.08f,0),alongX?new Vector3(length,0.16f,0.06f):new Vector3(0.06f,0.16f,length),navy);
            }
            for(int side=0;side<2;side++) for(int i=0;i<4;i++)
            {
                float x=side==0?-3.04f:-1.02f,z=2.55f+i*1.96f;
                Pole("Scaffold upright",art,new Vector3(x,0.04f,z),new Vector3(x,3.1f,z),0.047f,metal);
                Shape("Scaffold foot",art,new Vector3(x,0.04f,z),new Vector3(0.28f,0.06f,0.28f),navy);
                if(i<3) Pole("Scaffold brace",art,new Vector3(x,0.25f,z),new Vector3(x,2.85f,z+1.96f),0.025f,metal);
            }
            var ladder=GameObject.Find("Ladder Access");
            foreach(var renderer in ladder.GetComponentsInChildren<Renderer>()) { Undo.RecordObject(renderer,"Replace ladder visual"); renderer.enabled=false; }
            var r=New("Aluminium ladder",ladder.transform).transform;
            for(int side=0;side<2;side++) {
                float x=side==0?-0.45f:0.45f;
                Pole("Ladder stile",r,new Vector3(x,0.03f,0),new Vector3(x,3.65f,0),0.038f,metal);
                Shape("Ladder foot grip",r,new Vector3(x,0.08f,0),new Vector3(0.12f,0.16f,0.15f),rubber);
            }
            for(int i=0;i<11;i++) Pole("Ridged rung",r,new Vector3(-0.45f,0.25f+i*0.3f,0),new Vector3(0.45f,0.25f+i*0.3f,0),0.027f,metal);
            var returnMarker=GameObject.Find("Return Access");
            var rr=returnMarker.GetComponent<Renderer>(); Undo.RecordObject(rr,"Access sign"); rr.sharedMaterial=navy;
            var sign=New("Return arrow",returnMarker.transform);
            var text=sign.AddComponent<TMPro.TextMeshPro>(); text.text="ÉCHELLE"; text.font=TheRoofer.RooferTypography.Font; text.fontSharedMaterial=TheRoofer.RooferTypography.Material; text.fontSize=1.8f; text.alignment=TMPro.TextAlignmentOptions.Center; text.rectTransform.sizeDelta=new Vector2(1.2f,0.35f); sign.transform.localPosition=new Vector3(0,0,0.52f); sign.transform.localRotation=Quaternion.Euler(0,180,0);
        }
        private static void UpgradeTiles()
        {
            foreach(var filter in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                if(filter.transform.IsChildOf(art)) continue;
                if(filter.name=="Tile" || filter.name=="New Tile" || filter.name=="Spare Tile" || filter.name=="Inspectable Roof Tile") {
                    Undo.RecordObject(filter,"Curved tile mesh"); filter.sharedMesh=tileMesh;
                    var rr=filter.GetComponent<Renderer>(); Undo.RecordObject(rr,"Tile material"); rr.sharedMaterial=terracotta;
                }
            }
            var damaged=GameObject.Find("Tile Repair").transform.Find("Cracked Tile Visual");
            foreach(var rr in damaged.GetComponentsInChildren<Renderer>()) if(rr.name=="Visible Crack") { Undo.RecordObject(rr,"Replace crack"); rr.enabled=false; }
            var vertices=new List<Vector3>(); var tris=new List<int>();
            float[] xs={-0.12f,0.08f,-0.07f,0.11f,0.03f}; float[] zs={-0.46f,-0.21f,0.02f,0.24f,0.46f};
            for(int i=0;i<xs.Length;i++) for(int edge=0;edge<2;edge++) {
                float x=xs[i]+(edge==0?-0.012f:0.012f); vertices.Add(new Vector3(x,0.05f*Mathf.Cos(x/0.74f*Mathf.PI)+0.003f,zs[i]));
                if(i>0 && edge==1) { int a=(i-1)*2; tris.AddRange(new[]{a,a+2,a+1,a+1,a+2,a+3}); }
            }
            var mesh=new Mesh(); mesh.name="Tile surface crack"; mesh.SetVertices(vertices); mesh.SetTriangles(tris,0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh,Dir+"/Crack.asset");
            MeshObject("Surface fissure",damaged,Vector3.zero,Vector3.one,mesh,rubber);
        }
        private static void BuildSurroundings()
        {
            var ground=GameObject.Find("Test Ground"); Undo.RecordObject(ground.transform,"Ground area"); ground.transform.localScale=new Vector3(100,0.5f,100);
            Undo.RecordObject(ground.GetComponent<Renderer>(),"Ground material"); ground.GetComponent<Renderer>().sharedMaterial=green;
            Shape("Work yard",art,new Vector3(0,0.009f,-0.5f),new Vector3(13,0.018f,12),concrete);
            for(int i=0;i<11;i++) Shape("Path paver",art,new Vector3(-1.8f,0.026f,-5.5f+i*0.62f),new Vector3(0.82f,0.025f,0.56f),i%2==0?woodLight:concrete);
            Shape("Street",art,new Vector3(0,0.016f,-13),new Vector3(80,0.025f,7),rubber);
            for(int i=-8;i<=8;i++) Shape("Road marking",art,new Vector3(i*4,0.035f,-13),new Vector3(1.8f,0.008f,0.08f),plaster);
            Import("Cars/Car_06",new Vector3(6,0.04f,-11),Quaternion.Euler(0,90,0),1);
            Import("Cars/Car_13",new Vector3(-9,0.04f,-15),Quaternion.Euler(0,-90,0),1);
            Import("Buildings/Eco_Building_Slope",new Vector3(21,0,15),Quaternion.Euler(0,-90,0),0.28f);
            Import("Buildings/Eco_Building_Grid",new Vector3(-22,0,19),Quaternion.Euler(0,90,0),0.22f);
            Import("Buildings/Eco_Building_Terrace",new Vector3(5,0,31),Quaternion.Euler(0,180,0),0.25f);
            for(int i=0;i<8;i++) Import("Vegetation/Bush_06",new Vector3(i%2==0?-6.9f:9.5f,0,-3+i*2.5f),Quaternion.Euler(0,i*33,0),0.75f+(i%3)*0.12f);
            Import("Props/Trash_Can_04",new Vector3(8.4f,0,-6),Quaternion.identity,1);
            for(int side=0;side<2;side++)
            {
                float x=side==0?-7.7f:10.5f;
                for(int i=0;i<12;i++) Shape("Boundary post",art,new Vector3(x,0.6f,-6+i*1.5f),new Vector3(0.1f,1.2f,0.1f),wood);
                for(int rail=0;rail<2;rail++) Shape("Boundary rail",art,new Vector3(x,rail==0?0.45f:0.9f,2.25f),new Vector3(0.055f,0.1f,16.5f),woodLight);
            }
        }
        private static void Import(string relative,Vector3 pos,Quaternion rotation,float scale)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/"+relative+".prefab"); if(prefab==null) return;
            var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab); Undo.RegisterCreatedObjectUndo(go,"Place imported asset");
            go.transform.SetParent(art); go.transform.SetPositionAndRotation(pos,rotation); go.transform.localScale=Vector3.one*scale;
            foreach(var collider in go.GetComponentsInChildren<Collider>()) collider.enabled=false;
        }
        private static Mesh TileMesh()
        {
            var v=new List<Vector3>(); var t=new List<int>(); const int n=12;
            for(int i=0;i<=n;i++) {
                float x=-0.5f+(float)i/n, y=0.5f*Mathf.Cos(x*Mathf.PI);
                v.Add(new Vector3(x,y,-0.5f)); v.Add(new Vector3(x,y,0.5f)); v.Add(new Vector3(x,y-0.28f,-0.5f)); v.Add(new Vector3(x,y-0.28f,0.5f));
                if(i<n) { int a=i*4; t.AddRange(new[]{a,a+1,a+4,a+1,a+5,a+4,a+2,a+6,a+3,a+3,a+6,a+7,a,a+4,a+2,a+2,a+4,a+6,a+1,a+3,a+5,a+3,a+7,a+5}); }
            }
            t.AddRange(new[]{0,2,1,1,2,3,n*4,n*4+1,n*4+2,n*4+1,n*4+3,n*4+2});
            var mesh=new Mesh(); mesh.name="Curved interlocking clay tile"; mesh.SetVertices(v); mesh.SetTriangles(t,0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh,Dir+"/CurvedTile.asset"); return mesh;
        }
        private static Mesh DomeMesh()
        {
            var v=new List<Vector3>(); var t=new List<int>(); const int rings=8,segments=24;
            for(int y=0;y<=rings;y++) for(int a=0;a<=segments;a++) {
                float phi=(float)y/rings*Mathf.PI*0.5f, theta=(float)a/segments*Mathf.PI*2;
                v.Add(new Vector3(Mathf.Cos(phi)*Mathf.Cos(theta),Mathf.Sin(phi),Mathf.Cos(phi)*Mathf.Sin(theta)));
                if(y<rings && a<segments) { int k=y*(segments+1)+a; t.AddRange(new[]{k,k+segments+1,k+1,k+1,k+segments+1,k+segments+2}); }
            }
            var mesh=new Mesh(); mesh.name="Hard hat dome"; mesh.SetVertices(v); mesh.SetTriangles(t,0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh,Dir+"/HelmetDome.asset"); return mesh;
        }
    }
}