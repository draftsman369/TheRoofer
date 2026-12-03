using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
namespace TheRoofer {
 public sealed class TileActionMenu:MonoBehaviour {
  private PlayerInteractor player;private RepairTask tile;private GameObject panel;private TMP_Text title,actionText;
  private Button primary;private bool busy,ownsLock;
  public bool IsOpen=>panel!=null&&panel.activeSelf;
  public RepairTask SelectedTile=>tile;
  private void Awake(){player=GetComponent<PlayerInteractor>();Build();}
  public bool Open(RepairTask target){
   var m=ObjectiveManager.Instance;
   if(target==null||busy||m==null||!m.Prepared||player.Inspection.IsInspecting||(m.Stage!=MissionStage.RoofInspection&&m.Stage!=MissionStage.Repair&&m.Stage!=MissionStage.Validation))return false;
   tile=target;Show();return true;
  }
  private void Show(){
   if(tile==null||ObjectiveManager.Instance.Stage==MissionStage.Complete){Close();return;}
   if(tile.State!=RepairState.Removed){
    player.Inspection.BeginInspectionCopy(tile.InspectionVisual,"Tuile","",ok=>{});
    player.Inspection.SetContextActions(true);
   }else{player.Controller.SetInputBlocked(true);ownsLock=true;}
   panel.SetActive(true);Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;Refresh();
  }
  private void Refresh(){
   title.text=tile.State==RepairState.Removed?(tile.NeedsSupportInspection?"Support dégagé":tile.DetailedRepair?"Liteaux intacts · Aucun dommage visible":"EMPLACEMENT VIDE"):tile.State==RepairState.Installed?"Alignement et recouvrement · Souris : tourner":tile.Diagnosis+" · Souris : tourner";
   bool ready=tile.State==RepairState.Removed||player.Inspection.CanConfirm;
   bool allowed=tile.CanInteract(player,out string reason);
   string text=tile.NextAction;
   if(tile.State==RepairState.Validated){text="Réparation terminée";allowed=false;}
   primary.interactable=ready&&allowed;
   if(!allowed&&tile.State!=RepairState.Validated)text+=" · "+reason;
   actionText.text=(primary.interactable?"[E] ":"")+text;
  }
  public bool Choose(bool examine){
   if(!IsOpen||busy||tile==null)return false;
   if(examine)return player.Inspection.IsInspecting;
   if(!primary.interactable)return false;
   if(tile.NeedsSupportInspection){if(tile.RequiresManualTools){StartCoroutine(Act());return true;}bool ok=tile.InspectSupport();Refresh();return ok;}
   if(tile.State==RepairState.Damaged){bool ok=tile.ConfirmDiagnosis();Refresh();return ok;}
   if(tile.State==RepairState.Installed){StartCoroutine(Validate());return true;}
   StartCoroutine(Act());return true;
  }
  private IEnumerator EndPreview(){
   if(player.Inspection.IsInspecting){player.Inspection.EndInspection(false);while(player.Inspection.IsInspecting)yield return null;}
   player.Inspection.SetContextActions(false);
   if(ownsLock){ownsLock=false;player.Controller.SetInputBlocked(false);}
   Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;
   yield return null;
  }
  private IEnumerator Act(){
   busy=true;panel.SetActive(false);yield return EndPreview();
   if(tile==null){busy=false;yield break;}
   tile.Interact(player);yield return null;
   while(tile!=null && tile.IsWorking)yield return null;
   var toolWork=GetComponent<TileToolWork>();
   bool usedTools=toolWork!=null&&toolWork.IsActive;
   while(toolWork!=null&&toolWork.IsActive)yield return null;
   if(usedTools&&toolWork.Cancelled){busy=false;tile=null;yield break;}
   var placement=GetComponent<PlayerTilePlacement>();
   while(placement!=null&&placement.IsPlacing)yield return null;
   busy=false;Show();
  }
  private IEnumerator Validate(){
   busy=true;panel.SetActive(false);yield return EndPreview();
   if(tile!=null)tile.ConfirmVisualCheck();
   tile=null;busy=false;
  }
  public void Close(){if(busy)return;if(!IsOpen)return;StartCoroutine(Exit());}
  private IEnumerator Exit(){busy=true;panel.SetActive(false);yield return EndPreview();tile=null;busy=false;}
  private void Update(){
   if(!IsOpen||tile==null)return;Refresh();
   if(!Application.isFocused||!GetComponent<InputReader>().isActiveAndEnabled)return;
   if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame)Close();
   else if(GetComponent<InputReader>().InteractPressed)Choose(false);
  }
  private TMP_Text Label(Transform parent,string text,Vector2 pos,Vector2 size,int font){
   var g=new GameObject("Label",typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(parent,false);
   var r=g.GetComponent<RectTransform>();r.sizeDelta=size;r.anchoredPosition=pos;
   var t=g.GetComponent<TextMeshProUGUI>();t.font=RooferTypography.Font;t.fontSharedMaterial=RooferTypography.Material;t.text=text;t.fontSize=font;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;return t;
  }
  private Button MakeButton(string name,float x,float width,UnityEngine.Events.UnityAction action){
   var g=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button));g.transform.SetParent(panel.transform,false);
   var r=g.GetComponent<RectTransform>();r.sizeDelta=new Vector2(width,58);r.anchoredPosition=new Vector2(x,-20);
   g.GetComponent<Image>().color=new Color(0,0,0,0);var b=g.GetComponent<Button>();b.targetGraphic=g.GetComponent<Image>();
   var c=b.colors;c.disabledColor=new Color(.4f,.4f,.4f);b.colors=c;
   Label(g.transform,name,Vector2.zero,new Vector2(width-20,55),24);b.onClick.AddListener(action);return b;
  }
  private void Build(){
   var root=new GameObject("Tile Actions",typeof(Canvas),typeof(CanvasScaler));root.transform.SetParent(transform,false);
   root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;root.GetComponent<Canvas>().sortingOrder=25;
   var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
   panel=new GameObject("Actions",typeof(RectTransform),typeof(Image));panel.transform.SetParent(root.transform,false);
   var rect=panel.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(.5f,0);rect.pivot=new Vector2(.5f,0);rect.anchoredPosition=new Vector2(0,30);rect.sizeDelta=new Vector2(1100,120);
   panel.GetComponent<Image>().color=new Color(.02f,.045f,.065f,.97f);
   title=Label(panel.transform,"",new Vector2(0,30),new Vector2(1050,45),23);
   primary=MakeButton("Action",-165,700,()=>Choose(false));actionText=primary.GetComponentInChildren<TMP_Text>();
   MakeButton("[Échap] Fermer",365,290,Close);panel.SetActive(false);
  }
  private void OnDisable(){StopAllCoroutines();busy=false;if(panel!=null)panel.SetActive(false);if(player!=null){player.Inspection.SetContextActions(false);if(ownsLock)player.Controller.SetInputBlocked(false);}ownsLock=false;tile=null;}
 }
}