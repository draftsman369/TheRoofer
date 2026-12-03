using UnityEngine;
namespace TheRoofer {
 public enum StationRole { Tools, MaterialReturn, Submission }
 public sealed class WorksiteStation:Interactable {
  [SerializeField] private StationRole role;
  [SerializeField] private GameObject toolVisual;
  public StationRole Role=>role;
  public override string ActionLabel=>role==StationRole.Submission?"Valider le chantier":role==StationRole.MaterialReturn?"Rapporter la tuile inutilisée":ObjectiveManager.Instance.ToolsCollected?"Ranger les outils":"Récupérer la caisse à outils";
  public override bool CanInteract(PlayerInteractor p,out string reason){
   var m=ObjectiveManager.Instance;reason="";
   if(role==StationRole.Tools){
    if(m.Stage==MissionStage.Preparation && !m.ToolsCollected)return true;
    if(m.Stage==MissionStage.Cleanup && !m.ToolsReturned)return true;
    reason=m.ToolsReturned?"Les outils sont rangés":"Terminez les réparations avant de ranger les outils";return false;
   }
   if(role==StationRole.MaterialReturn){if(m.CarriedTile!=null)return true;reason="Aucune tuile à rapporter";return false;}
   if(m.Stage==MissionStage.Handover){reason="Présentez le bilan à Mme Martin";return false;}
   if(m.Stage!=MissionStage.Cleanup){reason="Terminez les réparations et les contrôles";return false;}
   if(m.CarriedTile!=null){reason="Rapportez la tuile inutilisée";return false;}
   if(!m.ToolsReturned){reason="Rangez la caisse à outils";return false;}
   return true;
  }
  public override void Interact(PlayerInteractor p){
   if(!CanInteract(p,out string reason)){MissionHUD.Instance?.ShowFeedback(reason);return;}
   var m=ObjectiveManager.Instance;
   if(role==StationRole.Tools){
    if(!m.ToolsCollected){if(!m.CollectTools())return;if(toolVisual!=null)toolVisual.SetActive(false);MissionHUD.Instance?.ShowFeedback("Caisse à outils récupérée.");}
    else {m.ReturnTools();if(toolVisual!=null)toolVisual.SetActive(true);MissionHUD.Instance?.ShowFeedback("Outils rangés.");}
   }else if(role==StationRole.MaterialReturn){m.ReturnMaterial();MissionHUD.Instance?.ShowFeedback("Tuile rapportée.");}
   else m.SubmitJob();
  }
 }
}