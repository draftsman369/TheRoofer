using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.UI;using TMPro;using System.Collections;
namespace TheRoofer {
 public sealed class CityRoofPlayer:MonoBehaviour {
  public CityRoofJob job;
  FirstPersonController controller;InputReader input;Camera view;
  TMP_Text objective,prompt,toolsLabel,details;GameObject panel,toolRoot;Image fade;
  Material metal,wood,bristle;CityWorkTarget active;bool travelling,report;float opened;
  public RoofTool SelectedTool{get;private set;}=RoofTool.Scraper;
  public Vector2 Pointer{get;private set;}
  public bool IsWorking=>active!=null;
  public bool IsReporting=>report;
  public CityWorkTarget ActiveTarget=>active;
  void Awake(){controller=GetComponent<FirstPersonController>();input=GetComponent<InputReader>();view=GetComponentInChildren<Camera>();Build();}
  void Start(){controller.SetInputBlocked(true);panel.SetActive(true);details.text="TOITURE EN VILLE\n\nAprès l’averse, l’eau stagne près de l’avaloir.\nDégagez l’évacuation et réparez la membrane abîmée.\n\n[E] Commencer";}
  public void Begin(){if(job.Started)return;job.Begin();panel.SetActive(false);controller.SetInputBlocked(false);}
  public CityWorkTarget FindTarget(){var hits=Physics.RaycastAll(view.transform.position,view.transform.forward,3.2f,~0,QueryTriggerInteraction.Ignore);System.Array.Sort(hits,(a,b)=>a.distance.CompareTo(b.distance));foreach(var h in hits){if(h.transform.IsChildOf(transform))continue;return h.collider.GetComponentInParent<CityWorkTarget>();}return null;}
  public bool Use(CityWorkTarget target){
   if(target==null||!job.Started||job.Complete||IsWorking||travelling||report)return false;
   switch(target.action){
    case CityAction.Protection:if(!job.TakeProtection())return false;target.gameObject.SetActive(false);return true;
    case CityAction.Toolbox:return job.ToolsTaken?job.ReturnTools():job.TakeTools();
    case CityAction.AccessUp:if(!job.Protected||!job.ToolsTaken||job.ToolsReturned)return false;StartCoroutine(Travel(true));return true;
    case CityAction.AccessDown:StartCoroutine(Travel(false));return true;
    case CityAction.Client:
     report=true;opened=Time.unscaledTime;controller.SetInputBlocked(true);panel.SetActive(true);
     details.text=job.RepairsDone&&job.ToolsReturned?"BILAN AU CLIENT\n\nAvaloir dégagé · Membrane nettoyée · Patch marouflé\nOutils rangés\n\n[E] Présenter le bilan    [Échap] Fermer":"LE CLIENT\n\nL’eau s’accumule sur la toiture depuis l’averse.\nL’accès de service est à côté de la mallette.\n\n[E / Échap] Fermer";return true;
    default:
     if(!job.OnRoof||!job.Protected||!job.ToolsTaken||job.ToolsReturned||target.Done)return false;
     active=target;Pointer=new Vector2(0,-.42f);opened=Time.unscaledTime;controller.SetInputBlocked(true);BuildTool();return true;
   }
  }
  public void SelectTool(RoofTool tool){SelectedTool=tool;if(IsWorking)BuildTool();}
  public bool MoveTool(Vector2 delta,bool pressed){
   if(active==null)return false;var before=Pointer;Pointer=new Vector2(Mathf.Clamp(Pointer.x+delta.x,-.56f,.56f),Mathf.Clamp(Pointer.y+delta.y,-.5f,.5f));
   bool worked=pressed&&active.Stroke(SelectedTool,before,Pointer);PlaceTool(pressed);
   if(active.Done)CloseWork();return worked;
  }
  public void CloseWork(){if(active==null)return;active=null;if(toolRoot!=null)Destroy(toolRoot);toolRoot=null;controller.SetInputBlocked(false);}
  public void CloseReport(bool confirm){if(!report)return;report=false;panel.SetActive(false);controller.SetInputBlocked(false);if(confirm&&job.Finish())controller.SetInputBlocked(true);}
  Vector2 ToRoof(Vector2 delta){
   if(active==null)return Vector2.zero;Vector3 right=active.transform.right,forward=active.transform.forward;
   float a=Vector3.Dot(right,view.transform.right),b=Vector3.Dot(forward,view.transform.right),c=Vector3.Dot(right,view.transform.up),d=Vector3.Dot(forward,view.transform.up),det=a*d-b*c;
   return Mathf.Abs(det)<.08f?Vector2.zero:Vector2.ClampMagnitude(new Vector2((d*delta.x-b*delta.y)/det,(-c*delta.x+a*delta.y)/det),.18f);
  }
  void Update(){
   objective.text=job.Objective;toolsLabel.gameObject.SetActive(job.ToolsTaken&&!job.ToolsReturned&&!job.Complete&&job.Started);
   toolsLabel.text=(SelectedTool==RoofTool.Scraper?"<color=#ffd56c>":"")+"[1] Grattoir</color>    "+(SelectedTool==RoofTool.Brush?"<color=#ffd56c>":"")+"[2] Brosse</color>    "+(SelectedTool==RoofTool.Roller?"<color=#ffd56c>":"")+"[3] Rouleau</color>";
   bool inputOK=input.isActiveAndEnabled&&Application.isFocused;var k=Keyboard.current;
   if(job.Complete){prompt.text="";panel.SetActive(true);details.text="INTERVENTION TERMINÉE\n\nAvaloir dégagé · Patch posé · Bilan présenté\n\n[E] Rejouer";if(inputOK&&Time.unscaledTime-opened>.5f&&input.InteractPressed)UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.path);return;}
   if(!job.Started){if(inputOK&&input.InteractPressed)Begin();return;}
   if(report){if(inputOK&&Time.unscaledTime-opened>.25f){if(input.ReleaseCursorPressed)CloseReport(false);else if(input.InteractPressed){opened=Time.unscaledTime;CloseReport(true);}}return;}
   if(travelling){prompt.text="";return;}
   if(inputOK&&job.ToolsTaken&&!job.ToolsReturned&&k!=null){if(k.digit1Key.wasPressedThisFrame)SelectTool(RoofTool.Scraper);if(k.digit2Key.wasPressedThisFrame)SelectTool(RoofTool.Brush);if(k.digit3Key.wasPressedThisFrame)SelectTool(RoofTool.Roller);}
   if(active!=null){
    prompt.text=active.Task+" · "+Mathf.RoundToInt(active.Progress*100)+" %\n"+(SelectedTool!=active.RequiredTool?"Outil inadapté": "Clic maintenu + souris : travailler")+"    [Échap] Revenir";
    if(inputOK&&Time.unscaledTime-opened>.2f){if(input.ReleaseCursorPressed)CloseWork();else MoveTool(ToRoof(input.Look*.002f),Mouse.current!=null&&Mouse.current.leftButton.isPressed);}return;
   }
   var target=FindTarget();prompt.text=target==null?"+":target.action==CityAction.Toolbox&&job.ToolsReturned?"Outils rangés":target.action==CityAction.Toolbox&&job.ToolsTaken?"[E] Ranger la mallette":"[E] "+target.Label;
   if(inputOK&&controller.CanAcceptInput&&target!=null&&(input.InteractPressed||input.CaptureCursorPressed)){if(!Use(target))prompt.text=job.Objective;}
  }
  IEnumerator Travel(bool up){travelling=true;controller.SetInputBlocked(true);fade.color=Color.black;yield return new WaitForSecondsRealtime(.2f);var cc=GetComponent<CharacterController>();cc.enabled=false;var arrival=up?job.roofArrival:job.groundArrival;transform.SetPositionAndRotation(arrival.position,arrival.rotation);cc.enabled=true;job.OnRoof=up;yield return new WaitForSecondsRealtime(.2f);fade.color=Color.clear;controller.SetInputBlocked(false);travelling=false;}
  GameObject Part(string name,Vector3 position,Vector3 scale,Material mat,PrimitiveType type=PrimitiveType.Cube){var g=GameObject.CreatePrimitive(type);g.name=name;Destroy(g.GetComponent<Collider>());g.transform.SetParent(toolRoot.transform,false);g.transform.localPosition=position;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=mat;return g;}
  void BuildTool(){if(toolRoot!=null)Destroy(toolRoot);toolRoot=new GameObject("Active roofing tool");if(metal==null){metal=new Material(Shader.Find("Universal Render Pipeline/Lit"));metal.color=new Color(.65f,.69f,.72f);wood=new Material(metal);wood.color=new Color(.85f,.42f,.12f);bristle=new Material(metal);bristle.color=new Color(.14f,.13f,.1f);}
   Part("Handle",new Vector3(0,.16f,-.1f),new Vector3(.065f,.065f,.28f),wood);
   Part("Tool neck",new Vector3(0,.1f,.02f),new Vector3(.035f,.14f,.05f),metal);
   if(SelectedTool==RoofTool.Scraper)Part("Blade",new Vector3(0,.045f,.08f),new Vector3(.2f,.018f,.16f),metal);
   else if(SelectedTool==RoofTool.Brush){Part("Brush head",new Vector3(0,.055f,.06f),new Vector3(.22f,.055f,.16f),wood);Part("Bristles",new Vector3(0,.025f,.06f),new Vector3(.21f,.04f,.15f),bristle);}
   else {var roller=Part("Roller",new Vector3(0,.07f,.1f),new Vector3(.12f,.16f,.12f),metal,PrimitiveType.Cylinder);roller.transform.localRotation=Quaternion.Euler(0,0,90);}
   PlaceTool(false);
  }
  void PlaceTool(bool down){if(active==null||toolRoot==null)return;toolRoot.transform.SetPositionAndRotation(active.transform.TransformPoint(new Vector3(Pointer.x,down?.025f:.09f,Pointer.y-(SelectedTool==RoofTool.Roller?.1f:SelectedTool==RoofTool.Brush?.06f:.08f))),active.transform.rotation);}
  TMP_Text Text(Transform root,string name,Vector2 anchor,Vector2 pos,Vector2 size,int font){var g=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(root,false);var rect=g.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=anchor;rect.anchoredPosition=pos;rect.sizeDelta=size;var t=g.GetComponent<TextMeshProUGUI>();t.font=RooferTypography.Font;t.fontSharedMaterial=RooferTypography.Material;t.fontSize=font;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;var sh=g.AddComponent<Shadow>();sh.effectColor=Color.black;sh.effectDistance=new Vector2(1,-1);return t;}
  void Build(){var root=new GameObject("City Work HUD",typeof(Canvas),typeof(CanvasScaler));root.transform.SetParent(transform,false);root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;var sc=root.GetComponent<CanvasScaler>();sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;sc.referenceResolution=new Vector2(1920,1080);sc.matchWidthOrHeight=.5f;
   objective=Text(root.transform,"Objective",new Vector2(.5f,1),new Vector2(0,-50),new Vector2(1400,70),29);toolsLabel=Text(root.transform,"Tool belt",new Vector2(.5f,0),new Vector2(0,40),new Vector2(1300,55),24);prompt=Text(root.transform,"Action",new Vector2(.5f,0),new Vector2(0,135),new Vector2(1450,125),27);
   panel=new GameObject("Brief and handover",typeof(RectTransform),typeof(Image));panel.transform.SetParent(root.transform,false);panel.GetComponent<RectTransform>().sizeDelta=new Vector2(1100,460);panel.GetComponent<Image>().color=new Color(.025f,.04f,.055f,.97f);details=Text(panel.transform,"Details",new Vector2(.5f,.5f),Vector2.zero,new Vector2(1000,400),29);
   var f=new GameObject("Travel fade",typeof(RectTransform),typeof(Image));f.transform.SetParent(root.transform,false);var fr=f.GetComponent<RectTransform>();fr.anchorMin=Vector2.zero;fr.anchorMax=Vector2.one;fr.offsetMin=fr.offsetMax=Vector2.zero;fade=f.GetComponent<Image>();fade.color=Color.clear;fade.raycastTarget=false;
  }
  void OnDisable(){StopAllCoroutines();CloseWork();if(report)CloseReport(false);if(travelling){travelling=false;if(fade!=null)fade.color=Color.clear;controller.SetInputBlocked(false);}}
  void OnDestroy(){if(metal!=null)Destroy(metal);if(wood!=null)Destroy(wood);if(bristle!=null)Destroy(bristle);}
 }
}