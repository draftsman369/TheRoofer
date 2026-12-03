using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace TheRoofer {
 // One waypoint for the next useful action; an independent focus frame confirms the actual raycast target.
 public sealed class MissionGuidance:MonoBehaviour {
  private PlayerInteractor player;private Camera view;private RectTransform canvasRect,marker,focus;
  private TMP_Text caption;private Image focusImage;private Interactable[] objects;
  public Interactable CurrentDestination {get;private set;}
  public string CurrentLabel {get;private set;}
  private void Start(){
   player=Object.FindFirstObjectByType<PlayerInteractor>();view=player.GetComponentInChildren<Camera>();
   objects=Object.FindObjectsByType<Interactable>(FindObjectsInactive.Include,FindObjectsSortMode.None);
   var root=new GameObject("Visual Guidance",typeof(Canvas),typeof(CanvasScaler));root.transform.SetParent(transform,false);
   var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=5;
   var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;canvasRect=root.GetComponent<RectTransform>();
   var badge=new GameObject("Next action",typeof(RectTransform),typeof(Image));badge.transform.SetParent(root.transform,false);marker=badge.GetComponent<RectTransform>();marker.sizeDelta=new Vector2(340,82);badge.GetComponent<Image>().color=new Color(.015f,.06f,.09f,.92f);badge.GetComponent<Image>().raycastTarget=false;
   var text=new GameObject("Destination",typeof(RectTransform),typeof(TextMeshProUGUI));text.transform.SetParent(marker,false);var rt=text.GetComponent<RectTransform>();rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=new Vector2(8,4);rt.offsetMax=new Vector2(-8,-4);
   caption=text.GetComponent<TextMeshProUGUI>();caption.font=RooferTypography.Font;caption.fontSharedMaterial=RooferTypography.Material;caption.fontSize=23;caption.alignment=TextAlignmentOptions.Center;caption.color=new Color(.4f,.92f,1);caption.raycastTarget=false;
   var f=new GameObject("Target frame",typeof(RectTransform),typeof(Image));f.transform.SetParent(root.transform,false);focus=f.GetComponent<RectTransform>();focus.sizeDelta=new Vector2(50,50);focusImage=f.GetComponent<Image>();focusImage.color=new Color(.2f,.9f,1,.15f);focusImage.raycastTarget=false;
   var outline=f.AddComponent<Outline>();outline.effectColor=new Color(.25f,.9f,1);outline.effectDistance=new Vector2(2,-2);
  }
  public string LabelFor(Interactable target){
   var m=ObjectiveManager.Instance;if(target==null||m==null)return null;
   if(target is EquipmentPickup e)return m.Stage==MissionStage.Preparation?SafetyEquipmentTracker.DisplayName(e.EquipmentId):null;
   if(target is RoofAccessPoint)return m.Stage==MissionStage.RoofAccess?(target.name=="Ladder Access"?"Monter sur le toit":null):
    m.Stage==MissionStage.Cleanup&&player.transform.position.y>2?(target.name=="Return Access"?"Redescendre":null):null;
   if(target is WorksiteStation w){
    if(w.Role==StationRole.Tools)return m.Stage==MissionStage.Preparation&&!m.ToolsCollected?"Prendre les outils":m.Stage==MissionStage.Cleanup&&player.transform.position.y<2&&!m.ToolsReturned&&m.CarriedTile==null?"Ranger les outils":null;
    if(w.Role==StationRole.MaterialReturn)return m.Stage==MissionStage.Cleanup&&player.transform.position.y<2&&m.CarriedTile!=null?"Rapporter la tuile":null;
    return m.Stage==MissionStage.Cleanup&&m.ToolsReturned&&m.CarriedTile==null?"Valider le chantier":null;
   }
   if(target is RepairTask r){
    if(m.Stage==MissionStage.RoofInspection&&r.State==RepairState.Damaged)return "Inspecter la fissure";
    if(m.Stage==MissionStage.Validation&&r.State==RepairState.Installed)return "Contrôler la réparation";
    if(m.Stage==MissionStage.Repair){
     if(r.State==RepairState.Inspected && (m.CarriedTile==null || m.CarriedTile==r.RequiredType))return "Retirer la tuile";
     if(r.State==RepairState.Removed&&(m.IsTutorial?r.HasReplacement:m.CarriedTile==r.RequiredType))return "Poser la tuile";
    }
    return null;
   }
   if(target is ReplacementTilePickup)return m.IsTutorial&&m.Stage==MissionStage.Repair&&m.Repair.CanCollectReplacement(out _)?"Prendre la tuile neuve":null;
   if(target is MaterialSupply s && m.Stage==MissionStage.Repair){
    bool removed=false,match=false;foreach(var task in m.Repairs){if(task.State==RepairState.Removed)removed=true;if(task.State<RepairState.Installed&&task.RequiredType==m.CarriedTile)match=true;}
    if(m.CarriedTile!=null)return !match&&s.Tile==m.CarriedTile?"Rapporter le mauvais modèle":null;
    return removed?"Choisir : "+s.Tile.displayName:null;
   }
   return null;
  }
  private void LateUpdate(){
   var m=ObjectiveManager.Instance;if(m==null||player==null)return;
   bool visible=m.Stage!=MissionStage.Briefing&&m.Stage!=MissionStage.Complete&&!player.Controller.InputBlocked;
   marker.gameObject.SetActive(visible);focus.gameObject.SetActive(false);CurrentDestination=null;CurrentLabel=null;if(!visible)return;
   float best=float.MaxValue;
   foreach(var o in objects){if(o==null||!o.isActiveAndEnabled)continue;string label=LabelFor(o);if(label==null)continue;float d=(o.transform.position-player.transform.position).sqrMagnitude;if(d<best){best=d;CurrentDestination=o;CurrentLabel=label;}}
   if(CurrentDestination==null){marker.gameObject.SetActive(false);return;}
   if(player.transform.position.y<2 && (m.Stage==MissionStage.RoofInspection || m.Stage==MissionStage.Repair || m.Stage==MissionStage.Validation)) { foreach(var o in objects)if(o!=null && o.name=="Ladder Access"){CurrentDestination=o;CurrentLabel="Remonter sur le toit";best=(o.transform.position-player.transform.position).sqrMagnitude;break;} }
   var point=CurrentDestination.transform.position+Vector3.up*.5f;
   var vp=view.WorldToViewportPoint(point);bool behind=vp.z<0;
   Vector2 half=canvasRect.rect.size*.5f;Vector2 local=new Vector2((vp.x-.5f)*half.x*2,(vp.y-.5f)*half.y*2);
   if(behind)local=-local;
   bool edge=behind||Mathf.Abs(local.x)>half.x-185||Mathf.Abs(local.y)>half.y-260;
   local.x=Mathf.Clamp(local.x,-half.x+185,half.x-185);local.y=Mathf.Clamp(local.y,-half.y+200,half.y-260);
   marker.anchoredPosition=local;
   string direction=behind?"Derrière vous":edge?(Mathf.Abs(local.y/half.y)>Mathf.Abs(local.x/half.x)?(local.y>0?"Plus haut":"Plus bas"):(local.x<0?"À gauche":"À droite")):"•";
   caption.text=direction+"  "+CurrentLabel+"\n"+Mathf.Sqrt(best).ToString("0.0")+" m";
   if(player.Target!=null){
    var collider=player.Target.GetComponent<Collider>();Vector3 center=collider?collider.bounds.center:player.Target.transform.position;
    var p=view.WorldToViewportPoint(center);if(p.z>0){
     focus.gameObject.SetActive(true);focus.anchoredPosition=new Vector2((p.x-.5f)*half.x*2,(p.y-.5f)*half.y*2);
     focusImage.color=player.Target.CanInteract(player,out _)?new Color(.2f,1,.45f,.3f):new Color(1,.65f,.15f,.3f);
    }
   }
  }
 }
}