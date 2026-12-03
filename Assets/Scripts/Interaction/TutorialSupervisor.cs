using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace TheRoofer {
 public enum CoachingStep { Helmet, Gloves, Boots, Tools, Ladder, Inspect, Remove, Spare, Place, Check, Finished }
 public sealed class TutorialSupervisor:MonoBehaviour {
  private ObjectiveManager mission;private SupervisorNPC supervisor;private PlayerInteractor player;
  private WorksiteStation tools;
  private EquipmentPickup[] equipment;private ReplacementTilePickup spare;private Transform ladder;
  private GameObject ui,card,cue;private TMP_Text heading,words;private LineRenderer outline;private Material cueMaterial;
  private Transform arm,hand,shoulder;private bool onRoof;private int walkPoint;
  private GameObject gestureTarget;private CoachingStep gestureStep;private float gestureStartedAt;
  public bool IsPointing{get;private set;}
  public CoachingStep Step{get;private set;}
  public GameObject CurrentTarget{get;private set;}
  public string CurrentMessage{get;private set;}
  public bool IsTeaching=>enabled&&mission!=null&&mission.IsTutorial&&mission.Stage!=MissionStage.Briefing&&mission.Stage!=MissionStage.Complete;
  public bool HasJoinedRoof=>onRoof;
  private void Start(){
   mission=ObjectiveManager.Instance;supervisor=GetComponent<SupervisorNPC>();player=Object.FindFirstObjectByType<PlayerInteractor>();
   if(mission==null||!mission.IsTutorial||supervisor==null||player==null){enabled=false;return;}
   equipment=Object.FindObjectsByType<EquipmentPickup>(FindObjectsInactive.Include,FindObjectsSortMode.None);
   spare=Object.FindFirstObjectByType<ReplacementTilePickup>(FindObjectsInactive.Include);
   foreach(var station in Object.FindObjectsByType<WorksiteStation>(FindObjectsSortMode.None))if(station.Role==StationRole.Tools)tools=station;
   var access=GameObject.Find("Ladder Access");ladder=access==null?null:access.transform;
   foreach(Transform child in transform){if(child.name=="Bras"&&child.localPosition.x>0)arm=child;if(child.name=="Main"&&child.localPosition.x>0)hand=child;}
   if(arm!=null&&hand!=null){
    shoulder=new GameObject("Right shoulder").transform;shoulder.SetParent(transform,false);
    shoulder.localPosition=arm.localPosition+Vector3.up*.31f;
    arm.SetParent(shoulder,true);arm.localPosition=Vector3.down*.31f;arm.localRotation=Quaternion.identity;
    hand.SetParent(shoulder,true);hand.localPosition=Vector3.down*.62f;hand.localRotation=Quaternion.identity;
   }
   Build();
  }
  private GameObject Gear(string id){foreach(var e in equipment)if(e!=null&&e.EquipmentId==id)return e.gameObject;return null;}
  private void Resolve(){
   if(!mission.Equipment.Has("Helmet")){Step=CoachingStep.Helmet;CurrentTarget=Gear("Helmet");CurrentMessage="Avant de monter, on s'équipe. Le casque est là, sur l'établi.";return;}
   if(!mission.Equipment.Has("Gloves")){Step=CoachingStep.Gloves;CurrentTarget=Gear("Gloves");CurrentMessage="Voilà. Prenez aussi les gants, juste à côté.";return;}
   if(!mission.Equipment.Has("Safety boots")){Step=CoachingStep.Boots;CurrentTarget=Gear("Safety boots");CurrentMessage="Et les chaussures de sécurité. Après ça, on pourra monter.";return;}
   if(!mission.ToolsCollected&&mission.Level!=null){Step=CoachingStep.Tools;CurrentTarget=tools==null?null:tools.gameObject;CurrentMessage="On a les protections. Prenez aussi la caisse à outils avant de monter.";return;}
   if(mission.Stage==MissionStage.RoofAccess){Step=CoachingStep.Ladder;CurrentTarget=ladder==null?null:ladder.gameObject;CurrentMessage="Parfait, vous êtes prêt. Venez, l'échelle est par ici.";return;}
   var r=mission.Repair;CurrentTarget=r==null?null:r.gameObject;
   if(r==null){CurrentMessage="On se retrouve sur la plateforme.";return;}
   switch(r.State){
    case RepairState.Damaged:Step=CoachingStep.Inspect;CurrentMessage=player.Inspection.IsInspecting?"Vous voyez la fissure ? Elle traverse la tuile. Celle-ci est à remplacer.":"Vous voyez cette fissure ? Regardons-la de plus près.";break;
    case RepairState.Inspected:Step=CoachingStep.Remove;CurrentMessage=player.Inspection.IsInspecting?"Oui, celle-ci est à remplacer. Vous pouvez la retirer.":"Reprenons cette tuile fissurée. On va l'enlever.";break;
    case RepairState.Removed:
     if(!r.HasReplacement){Step=CoachingStep.Spare;CurrentTarget=spare==null?null:spare.gameObject;CurrentMessage=player.Controller.InputBlocked?"Voilà, la place est libre. La tuile neuve est dans la caisse, à côté.":"La tuile neuve vous attend dans la caisse, juste à côté.";}
     else{Step=CoachingStep.Place;CurrentMessage="C'est la bonne. Vous pouvez la poser à la place de l'ancienne.";}break;
    case RepairState.Installed:Step=CoachingStep.Check;CurrentMessage="Ça a l'air bon. Regardons quand même la pose avant de finir.";break;
    default:Step=CoachingStep.Finished;CurrentTarget=null;CurrentMessage="Beau travail. Vous avez fait le tour ; à vous de jouer sur le prochain chantier.";break;
   }
  }
  private void LateUpdate(){
   if(mission==null||ui==null)return;
   Resolve();
   bool visible=IsTeaching&&!supervisor.IsTalking;
   card.SetActive(visible);
   bool showingObject=player.Inspection.IsInspecting;
   cue.SetActive(visible&&CurrentTarget!=null&&CurrentTarget.activeInHierarchy&&!showingObject);
   if(visible){heading.text="CHEF DE CHANTIER";words.text=CurrentMessage;}
   if(mission.Stage!=MissionStage.Briefing)GuideMovement();
   if(cue.activeSelf)DrawOutline();
  }
  private void GuideMovement(){
   if(gestureTarget!=CurrentTarget||gestureStep!=Step){gestureTarget=CurrentTarget;gestureStep=Step;gestureStartedAt=Time.unscaledTime;}
   bool talking=supervisor.IsTalking;
   if((int)Step>=(int)CoachingStep.Inspect&&!onRoof){
    transform.position=new Vector3(-2.55f,3.02f,7.65f);onRoof=true;
   }
   Vector3 movement=Vector3.zero;
   if(Step==CoachingStep.Ladder&&!onRoof&&!talking){
    Vector3 goal=walkPoint==0?new Vector3(-4.2f,0,1.3f):new Vector3(-3.65f,0,1.3f);
    if(Vector3.Distance(transform.position,goal)<.06f)walkPoint=1;
    if(Vector3.Distance(player.transform.position,transform.position)>.8f){
     Vector3 next=Vector3.MoveTowards(transform.position,goal,1.4f*Time.deltaTime);
     movement=next-transform.position;transform.position=next;
    }
   }
   bool walking=movement.sqrMagnitude>.000001f;
   IsPointing=!talking&&!walking&&!player.Inspection.IsInspecting&&CurrentTarget!=null&&(Time.unscaledTime-gestureStartedAt)%10f<2.6f;
   Vector3 aim=CurrentTarget!=null?CurrentTarget.transform.position:player.transform.position+Vector3.up;
   var c=CurrentTarget==null?null:CurrentTarget.GetComponent<Collider>();if(c!=null)aim=c.bounds.center;
   Vector3 facing=walking?movement:(IsPointing?aim:player.transform.position)-transform.position;facing.y=0;
   if(facing.sqrMagnitude>.01f||walking)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(-facing),1-Mathf.Exp(-4*Time.deltaTime));
   if(shoulder!=null){
    Quaternion pose=Quaternion.identity;
    if(IsPointing){
     Vector3 localDirection=transform.InverseTransformDirection(aim-shoulder.position).normalized;
     pose=Quaternion.FromToRotation(Vector3.down,localDirection);
    }
    shoulder.localRotation=Quaternion.Slerp(shoulder.localRotation,pose,1-Mathf.Exp(-6*Time.deltaTime));
   }
  }
  private void DrawOutline(){
   var c=CurrentTarget.GetComponent<Collider>();Bounds b=c!=null?c.bounds:new Bounds(CurrentTarget.transform.position,Vector3.one*.5f);b.Expand(.06f);
   Vector3 a=b.min,z=b.max;Vector3[] v={new Vector3(a.x,a.y,a.z),new Vector3(z.x,a.y,a.z),new Vector3(z.x,a.y,z.z),new Vector3(a.x,a.y,z.z),new Vector3(a.x,z.y,a.z),new Vector3(z.x,z.y,a.z),new Vector3(z.x,z.y,z.z),new Vector3(a.x,z.y,z.z)};
   int[] order={0,1,2,3,0,4,5,1,5,6,2,6,7,3,7,4};var positions=new Vector3[order.Length];for(int i=0;i<order.Length;i++)positions[i]=v[order[i]];
   outline.SetPositions(positions);outline.widthMultiplier=.012f+.003f*Mathf.Sin(Time.unscaledTime*3);
  }
  private TMP_Text Label(Transform parent,Vector2 position,Vector2 size,int font){
   var g=new GameObject("Text",typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(parent,false);
   var rt=g.GetComponent<RectTransform>();rt.anchoredPosition=position;rt.sizeDelta=size;
   var t=g.GetComponent<TextMeshProUGUI>();t.font=RooferTypography.Font;t.fontSharedMaterial=RooferTypography.Material;t.fontSize=font;t.alignment=TextAlignmentOptions.MidlineLeft;t.raycastTarget=false;return t;
  }
  private void Build(){
   ui=new GameObject("Tutorial coaching",typeof(Canvas),typeof(CanvasScaler));ui.transform.SetParent(transform,false);ui.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;ui.GetComponent<Canvas>().sortingOrder=12;
   var sc=ui.GetComponent<CanvasScaler>();sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;sc.referenceResolution=new Vector2(1920,1080);sc.matchWidthOrHeight=.5f;
   card=new GameObject("Current lesson",typeof(RectTransform),typeof(Image));card.transform.SetParent(ui.transform,false);var rt=card.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=new Vector2(0,1);rt.pivot=new Vector2(0,1);rt.anchoredPosition=new Vector2(30,-25);rt.sizeDelta=new Vector2(850,125);card.GetComponent<Image>().color=new Color(.045f,.04f,.025f,.93f);card.GetComponent<Image>().raycastTarget=false;
   heading=Label(card.transform,new Vector2(0,34),new Vector2(800,32),21);heading.color=new Color(1,.81f,.4f);
   words=Label(card.transform,new Vector2(0,-15),new Vector2(800,70),26);
   cue=new GameObject("Tutorial demonstration outline");outline=cue.AddComponent<LineRenderer>();outline.useWorldSpace=true;outline.positionCount=16;outline.numCornerVertices=2;outline.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   cueMaterial=new Material(Shader.Find("Universal Render Pipeline/Unlit"));cueMaterial.color=new Color(1,.75f,.22f);outline.sharedMaterial=cueMaterial;
   card.SetActive(false);cue.SetActive(false);
  }
  private void OnDisable(){if(ui!=null)ui.SetActive(false);if(cue!=null)cue.SetActive(false);if(shoulder!=null)shoulder.localRotation=Quaternion.identity;IsPointing=false;}
  private void OnDestroy(){if(cue!=null)Destroy(cue);if(cueMaterial!=null)Destroy(cueMaterial);}
 }
}