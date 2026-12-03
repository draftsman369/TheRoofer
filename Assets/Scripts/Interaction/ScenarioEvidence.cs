using UnityEngine;
namespace TheRoofer {
 public sealed class ScenarioEvidence : Interactable {
  public LeakClue clue;
  public string heading;
  [TextArea] public string observation;
  public override string ActionLabel => clue==LeakClue.Homeowner ? "Parler à la propriétaire" : "Examiner";
  public override bool CanInteract(PlayerInteractor player,out string reason) {
   var investigation=ObjectiveManager.Instance==null?null:ObjectiveManager.Instance.GetComponent<LeakInvestigation>();
   bool ok=investigation!=null && investigation.CanRecord(clue);
   reason=ok?"":investigation==null?"Enquête indisponible":investigation.Objective;return ok;
  }
  public override void Interact(PlayerInteractor player) {
   if(player==null || !CanInteract(player,out _))return;
   var panel=player.GetComponent<ObservationPanel>();if(panel==null)panel=player.gameObject.AddComponent<ObservationPanel>();
   var mission=ObjectiveManager.Instance;
   if(clue==LeakClue.Homeowner && mission.Stage==MissionStage.Handover){
    panel.Open("BILAN — MME MARTIN",mission.HandoverSummary,()=>mission.CompleteHandover(),"Présenter le bilan");if(panel.IsOpen)GetComponent<RooferCharacter>()?.TalkTo(player.transform,panel);return;
   }
   panel.Open(heading,observation,()=>mission.GetComponent<LeakInvestigation>().Record(clue),clue==LeakClue.Homeowner?"Continuer":"Noter l’observation");
   if(clue==LeakClue.Homeowner&&panel.IsOpen)GetComponent<RooferCharacter>()?.TalkTo(player.transform,panel);
  }
 }
}
