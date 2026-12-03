using UnityEngine;
using System.Collections;
namespace TheRoofer {
 public enum RepairState { Damaged, Inspected, Removed, Installed, Validated }
 public sealed class RepairTask:Interactable {
  [SerializeField] private GameObject damagedVisual,installedVisual,emptySlot,placementGuide;
  [SerializeField] private string repairId="tile-01";
  [SerializeField] private TileDefinition requiredType;
  [SerializeField] private bool displaced;
  public bool IsDisplaced=>displaced;
  public bool RequiresManualTools=>ObjectiveManager.Instance!=null && ObjectiveManager.Instance.Level!=null && ObjectiveManager.Instance.Level.handsOnTools;
  public bool FinishManualTool(bool brushing){if(!RequiresManualTools||!CanInteract(null,out _))return false;if(brushing)return InspectSupport();if(State!=RepairState.Inspected)return false;Advance(RepairState.Removed,displaced?"Tuile conservée pour la repose.":"Tuile fissurée retirée.");return true;}
  public bool DetailedRepair=>ObjectiveManager.Instance!=null && ObjectiveManager.Instance.Investigation!=null;
  public bool SupportInspected {get;private set;}
  public bool NeedsSupportInspection=>DetailedRepair && State==RepairState.Removed && !SupportInspected;
  public bool IsWorking {get;private set;}
  PlayerInteractor worker;GameObject tool;Material toolMaterial;Vector3 originalVisualPosition;
  public string RepairId=>repairId;
  public TileDefinition RequiredType=>requiredType;
  public GameObject InstalledVisual=>installedVisual;
  public GameObject InspectionVisual=>State>=RepairState.Installed?installedVisual:damagedVisual;
  public string Diagnosis=>displaced?"Tuile décalée, sans fissure visible":"Fissure traversante";
  public string NextAction=>State==RepairState.Damaged?(displaced?"Confirmer : remettre en place":"Confirmer : remplacer"):State==RepairState.Inspected?(DetailedRepair?(displaced?"Soulever la tuile":"Dégager et retirer"):"Retirer"):State==RepairState.Removed?(NeedsSupportInspection?(RequiresManualTools?"Brosser et examiner le support":"Examiner le support"):displaced?"Reposer la tuile conservée":"Poser la tuile neuve"):"Valider le contrôle";
  public bool ConfirmDiagnosis(){if(State!=RepairState.Damaged||!CanInteract(null,out _))return false;Advance(RepairState.Inspected,displaced?"Tuile intacte à remettre en place.":"Tuile fissurée à remplacer.");return true;}
  public bool ConfirmVisualCheck(){if(State!=RepairState.Installed||!CanInteract(null,out _))return false;Advance(RepairState.Validated,"Réparation contrôlée.");return true;}
  public bool InspectSupport(){if(!NeedsSupportInspection||IsWorking||ObjectiveManager.Instance.Stage!=MissionStage.Repair)return false;SupportInspected=true;MissionHUD.Instance?.ShowFeedback("Liteaux intacts · Aucun dommage visible sous la tuile.");return true;}
  public RepairState State{get;private set;}=RepairState.Damaged;
  public bool HasReplacement{get;private set;}
  public override string ActionLabel=>NextAction;
  public void ExamineAgain(PlayerInteractor player){player.Inspection.BeginInspectionCopy(InspectionVisual,"Tuile",Diagnosis,ok=>{});}
  private void Awake(){RefreshVisuals();}
  public override bool CanInteract(PlayerInteractor player,out string reason) {
   var m=ObjectiveManager.Instance;
   if(IsWorking){reason="Dégagement en cours";return false;}
   if(m==null || !m.Prepared || (m.Stage!=MissionStage.RoofInspection && m.Stage!=MissionStage.Repair && m.Stage!=MissionStage.Validation)){reason="Terminez la préparation, puis utilisez l’échelle";return false;}
   if(State==RepairState.Validated){reason="Réparation contrôlée";return false;}
   if(!m.IsTutorial && State==RepairState.Inspected && m.Stage==MissionStage.RoofInspection){reason="Diagnostic incomplet";return false;}
   if(State==RepairState.Installed && m.Stage!=MissionStage.Validation){reason="Autres réparations à terminer";return false;}
   if(State==RepairState.Removed && !NeedsSupportInspection && !displaced) {
    if(m.IsTutorial && !HasReplacement){reason="Tuile neuve requise";return false;}
    if(!m.IsTutorial && m.CarriedTile==null){reason="Tuile neuve requise";return false;}
    if(!m.IsTutorial && m.CarriedTile!=requiredType){reason="Profil incompatible";return false;}
   }
   reason="";return true;
  }
  public bool CanPlace=>State==RepairState.Removed && !IsWorking && !NeedsSupportInspection && CanInteract(null,out _);
  public override void Interact(PlayerInteractor player){
   if(!CanInteract(player,out string reason)){MissionHUD.Instance?.ShowFeedback(reason);return;}
   var m=ObjectiveManager.Instance;
   switch(State){
    case RepairState.Damaged:
     if(player!=null)player.Inspection.BeginInspectionCopy(damagedVisual,"Tuile",Diagnosis,ok=>{if(ok)ConfirmDiagnosis();});break;
    case RepairState.Inspected:
     if(RequiresManualTools && player!=null)player.GetComponent<TileToolWork>().Begin(this,false);
     else if(DetailedRepair && player!=null)StartCoroutine(LiftAndRemove(player));
     else Advance(RepairState.Removed,"Tuile retirée.");
     break;
    case RepairState.Removed:
     if(NeedsSupportInspection){if(RequiresManualTools&&player!=null)player.GetComponent<TileToolWork>().Begin(this,true);else InspectSupport();break;}
     if(m.IsTutorial){HasReplacement=false;Advance(RepairState.Installed,"Tuile posée. Effectuez le contrôle final.");}
     else if(player!=null)player.GetComponent<PlayerTilePlacement>().BeginPlacement(this);
     break;
    case RepairState.Installed:
     if(player!=null)player.Inspection.BeginInspectionCopy(installedVisual,"Contrôle final","Tuile intacte, alignée et recouvrement rétabli.",ok=>{if(ok)ConfirmVisualCheck();});break;
   }
  }
  IEnumerator LiftAndRemove(PlayerInteractor player){
   IsWorking=true;worker=player;player.Controller.SetInputBlocked(true);
   originalVisualPosition=damagedVisual.transform.localPosition;
   tool=GameObject.CreatePrimitive(PrimitiveType.Cube);tool.name="Outil de dégagement";Destroy(tool.GetComponent<Collider>());
   tool.transform.SetParent(transform,false);tool.transform.localScale=new Vector3(.07f,.035f,.55f);
   toolMaterial=new Material(Shader.Find("Universal Render Pipeline/Lit"));toolMaterial.color=new Color(.4f,.46f,.5f);tool.GetComponent<Renderer>().sharedMaterial=toolMaterial;
   float t=0;while(t<1){t=Mathf.Min(1,t+Time.unscaledDeltaTime/0.85f);tool.transform.localPosition=new Vector3(.22f,.05f+t*.09f,-.38f+t*.13f);tool.transform.localRotation=Quaternion.Euler(-t*18,0,0);damagedVisual.transform.localPosition=originalVisualPosition+new Vector3(0,Mathf.SmoothStep(0,.25f,t),-.12f*t);yield return null;}
   Advance(RepairState.Removed,displaced?"Tuile conservée pour la repose.":"Tuile fissurée retirée.");
   ReleaseWork();
  }
  void ReleaseWork(){
   if(damagedVisual!=null&&IsWorking)damagedVisual.transform.localPosition=originalVisualPosition;
   if(tool!=null)Destroy(tool);if(toolMaterial!=null)Destroy(toolMaterial);tool=null;toolMaterial=null;
   if(worker!=null)worker.Controller.SetInputBlocked(false);worker=null;IsWorking=false;
  }
  void OnDisable(){StopAllCoroutines();ReleaseWork();}
  public bool InstallAlignedTile(){
   var m=ObjectiveManager.Instance;
   if(!CanPlace || m==null || m.IsTutorial || m.Stage!=MissionStage.Repair)return false;
   if(!displaced&&!m.ConsumeMaterial(requiredType))return false;
   Advance(RepairState.Installed,displaced?"Tuile conservée remise en place.":"Tuile neuve alignée et posée.");return true;
  }
  public bool CanCollectReplacement(out string reason){
   if(ObjectiveManager.Instance==null || !ObjectiveManager.Instance.IsTutorial || ObjectiveManager.Instance.Stage!=MissionStage.Repair){reason="Inspectez et retirez d’abord la tuile fissurée";return false;}
   if(State!=RepairState.Removed){reason="Retirez d’abord la tuile fissurée";return false;}
   if(HasReplacement){reason="Vous transportez déjà une tuile";return false;}reason="";return true;
  }
  public bool CollectReplacement(){if(!CanCollectReplacement(out _))return false;HasReplacement=true;RefreshVisuals();MissionHUD.Instance?.ShowFeedback("Tuile récupérée.");return true;}
  private void Advance(RepairState state,string message){State=state;RefreshVisuals();ObjectiveManager.Instance?.RepairProgressChanged(this);MissionHUD.Instance?.ShowFeedback(message);}
  private void RefreshVisuals(){
   if(damagedVisual!=null)damagedVisual.SetActive(State==RepairState.Damaged || State==RepairState.Inspected);
   if(installedVisual!=null)installedVisual.SetActive(State>=RepairState.Installed);
   if(emptySlot!=null)emptySlot.SetActive(State==RepairState.Removed || (displaced&&State<RepairState.Removed));
   if(placementGuide!=null)placementGuide.SetActive(State==RepairState.Removed && !DetailedRepair);
  }
 }
}