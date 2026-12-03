using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.UI;using TMPro;using System.Collections.Generic;
namespace TheRoofer {
 public sealed class TileToolWork:MonoBehaviour {
  FirstPersonController controller;InputReader input;Camera view;RepairTask target;bool brush;
  public bool IsActive=>target!=null;
  public RepairTask ActiveTarget=>target;
  public bool Cancelled{get;private set;}
  public int SelectedTool{get;private set;}=1;
  public Vector2 Pointer{get;private set;}
  public float Progress=>target==null?0:brush?(Data[0]+Data[1]+Data[2])/3:Data[0];
  readonly Dictionary<RepairTask,float[]> lifting=new Dictionary<RepairTask,float[]>(),cleaning=new Dictionary<RepairTask,float[]>();
  float[] Data=>brush?cleaning[target]:lifting[target];
  GameObject root,tool;TMP_Text text;Material steel,grip,dust;GameObject[] dirt;Vector3 original;float opened;
  void Awake(){controller=GetComponent<FirstPersonController>();input=GetComponent<InputReader>();view=GetComponentInChildren<Camera>();Build();}
  public bool Begin(RepairTask task,bool clean){
   if(IsActive||task==null||controller.InputBlocked||!task.RequiresManualTools||!task.CanInteract(GetComponent<PlayerInteractor>(),out _))return false;
   if(clean?!task.NeedsSupportInspection:task.State!=RepairState.Inspected)return false;
   target=task;brush=clean;Cancelled=false;Pointer=new Vector2(0,-.4f);opened=Time.unscaledTime;
   if(!lifting.ContainsKey(task))lifting[task]=new float[3];if(!cleaning.ContainsKey(task))cleaning[task]=new float[3];
   original=task.InspectionVisual.transform.localPosition;controller.SetInputBlocked(true);root.SetActive(true);var belt=GetComponent<RooferToolBelt>();if(belt!=null)SelectedTool=belt.Selected;MakeTool();
   if(brush){dirt=new GameObject[3];for(int i=0;i<3;i++){dirt[i]=GameObject.CreatePrimitive(PrimitiveType.Cube);Destroy(dirt[i].GetComponent<Collider>());dirt[i].name="Poussière à brosser";dirt[i].transform.SetParent(task.transform,false);dirt[i].GetComponent<Renderer>().sharedMaterial=dust;dirt[i].transform.localPosition=new Vector3((i-1)*.22f,.09f,0);}}
   Refresh();return true;
  }
  public void Select(int toolIndex){if(toolIndex<0||toolIndex>4)return;SelectedTool=toolIndex;var belt=GetComponent<RooferToolBelt>();if(belt!=null&&belt.Selected!=toolIndex)belt.Select(toolIndex);if(IsActive)MakeTool();}
  public bool Stroke(Vector2 delta,bool pressed){
   if(!IsActive)return false;Vector2 from=Pointer;Pointer=new Vector2(Mathf.Clamp(Pointer.x+delta.x,-.45f,.45f),Mathf.Clamp(Pointer.y+delta.y,-.52f,.48f));
   float distance=Vector2.Distance(from,Pointer);bool changed=false;
   if(pressed&&SelectedTool==(brush?2:1)&&distance>.001f&&distance<=.25f){
    int count=Mathf.Max(1,Mathf.CeilToInt(distance/.025f));
    for(int k=1;k<=count;k++){var p=Vector2.Lerp(from,Pointer,k/(float)count);
     if(!brush){if(Mathf.Abs(p.x)<.25f&&p.y<-.18f&&p.y>-.5f){Data[0]=Mathf.Min(1,Data[0]+distance/count*1.8f);changed=true;}}
     else for(int i=0;i<3;i++)if(Mathf.Abs(p.x-(i-1)*.22f)<.105f&&Mathf.Abs(p.y)<.36f){Data[i]=Mathf.Min(1,Data[i]+distance/count*1.8f);changed=true;}
    }
   }
   Refresh();
   if(Progress>=.999f){var t=target;bool clean=brush;Close(false);t.FinishManualTool(clean);}
   return changed;
  }
  Vector2 Project(Vector2 d){if(target==null)return Vector2.zero;var right=target.transform.right;var forward=target.transform.forward;float a=Vector3.Dot(right,view.transform.right),b=Vector3.Dot(forward,view.transform.right),c=Vector3.Dot(right,view.transform.up),e=Vector3.Dot(forward,view.transform.up),det=a*e-b*c;return Mathf.Abs(det)<.08f?Vector2.zero:Vector2.ClampMagnitude(new Vector2((e*d.x-b*d.y)/det,(-c*d.x+a*d.y)/det),.18f);}
  void Update(){if(!IsActive)return;Refresh();if(!Application.isFocused||!input.isActiveAndEnabled)return;if(Time.unscaledTime-opened<.2f)return;if(input.ReleaseCursorPressed){Close(true);return;}Stroke(Project(input.Look*.002f),Mouse.current!=null&&Mouse.current.leftButton.isPressed);}
  void Refresh(){
   if(target==null)return;
   text.text=(brush?"Brossez le support dégagé":"Engagez le lève-tuile au bord inférieur")+" · "+Mathf.RoundToInt(Progress*100)+" %\n"+(SelectedTool==(brush?2:1)?"Clic maintenu + souris : travailler":"Outil inadapté")+"   [Échap] Revenir";
   if(tool!=null)tool.transform.SetPositionAndRotation(target.transform.TransformPoint(new Vector3(Pointer.x,.15f,Pointer.y-.07f)),target.transform.rotation);
   if(!brush)target.InspectionVisual.transform.localPosition=original+Vector3.up*(Progress*.22f);
   if(brush)RefreshDebris(dirt,Data);
  }
  // Debris is transient: scene reloads and canceled work can leave no visual entries.
  internal static void RefreshDebris(GameObject[] debris,float[] progress){
   if(debris==null||progress==null)return;
   int count=Mathf.Min(debris.Length,progress.Length);
   for(int i=0;i<count;i++){var visual=debris[i];if(visual==null)continue;visual.SetActive(progress[i]<1);visual.transform.localScale=new Vector3(.2f*Mathf.Max(.02f,1-progress[i]),.01f,.65f);}
  }
  public void Close(bool cancel=true){if(target==null)return;if(!brush&&target.InspectionVisual!=null)target.InspectionVisual.transform.localPosition=original;target=null;Cancelled=cancel;root.SetActive(false);if(tool!=null)Destroy(tool);tool=null;if(dirt!=null)foreach(var d in dirt)if(d!=null)Destroy(d);dirt=null;controller.SetInputBlocked(false);}
  GameObject Part(string n,Vector3 p,Vector3 s,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;Destroy(g.GetComponent<Collider>());g.transform.SetParent(tool.transform,false);g.transform.localPosition=p;g.transform.localScale=s;g.GetComponent<Renderer>().sharedMaterial=m;return g;}
  void MakeTool(){if(tool!=null)Destroy(tool);var belt=GetComponent<RooferToolBelt>();if(belt!=null){tool=belt.CreateWorkModel(SelectedTool,null);return;}tool=new GameObject(SelectedTool==1?"Lève-tuile actif":"Brosse active");Part("Manche",new Vector3(0,.09f,-.1f),new Vector3(.05f,.05f,.25f),grip);Part("Tige",new Vector3(0,.045f,.015f),new Vector3(.035f,.09f,.06f),steel);Part(SelectedTool==1?"Lame":"Brosse",new Vector3(0,0,.07f),SelectedTool==1?new Vector3(.12f,.014f,.2f):new Vector3(.2f,.06f,.14f),SelectedTool==1?steel:dust);}
  void Build(){steel=new Material(Shader.Find("Universal Render Pipeline/Lit"));steel.color=new Color(.55f,.61f,.65f);grip=new Material(steel);grip.color=new Color(.82f,.4f,.11f);dust=new Material(steel);dust.color=new Color(.27f,.19f,.1f);
   root=new GameObject("Tile tool controls",typeof(Canvas),typeof(CanvasScaler));root.transform.SetParent(transform,false);root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;root.GetComponent<Canvas>().sortingOrder=26;var scale=root.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1920,1080);scale.matchWidthOrHeight=.5f;
   var bg=new GameObject("Panel",typeof(RectTransform),typeof(Image));bg.transform.SetParent(root.transform,false);var rect=bg.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(.5f,0);rect.pivot=new Vector2(.5f,0);rect.anchoredPosition=new Vector2(0,150);rect.sizeDelta=new Vector2(1350,100);bg.GetComponent<Image>().color=new Color(.02f,.04f,.05f,.95f);
   var label=new GameObject("Controls",typeof(RectTransform),typeof(TextMeshProUGUI));label.transform.SetParent(bg.transform,false);label.GetComponent<RectTransform>().sizeDelta=new Vector2(1300,90);text=label.GetComponent<TextMeshProUGUI>();text.font=RooferTypography.Font;text.fontSharedMaterial=RooferTypography.Material;text.fontSize=25;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;root.SetActive(false);
  }
  void OnDisable(){Close();}
  void OnDestroy(){if(steel!=null)Destroy(steel);if(grip!=null)Destroy(grip);if(dust!=null)Destroy(dust);}
 }
}