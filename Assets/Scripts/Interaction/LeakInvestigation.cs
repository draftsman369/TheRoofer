using UnityEngine;
namespace TheRoofer {
 public enum LeakClue { Homeowner, Ceiling, Attic, SurfaceWear }
 public sealed class LeakInvestigation : MonoBehaviour {
  public bool CustomerHeard {get;private set;}
  public bool CeilingSeen {get;private set;}
  public bool AtticSeen {get;private set;}
  public int TracesFound => (CeilingSeen ? 1 : 0) + (AtticSeen ? 1 : 0);
  public int TotalTraces => 2;
  public bool ReadyForRoof => CustomerHeard && CeilingSeen && AtticSeen;
  public string Objective => !CustomerHeard ? "Parlez à la propriétaire" : !CeilingSeen ? "Examinez la trace au plafond de la chambre" : !AtticSeen ? "Cherchez des traces d’eau dans les combles" : "Préparez l’intervention sur le toit";
  public bool CanRecord(LeakClue clue) {
   var m=ObjectiveManager.Instance;
   if(m==null || m.Stage==MissionStage.Briefing || m.Stage==MissionStage.Complete)return false;
   return clue==LeakClue.Homeowner || (clue==LeakClue.Ceiling && CustomerHeard) || (clue==LeakClue.Attic && CeilingSeen) || (clue==LeakClue.SurfaceWear && ReadyForRoof);
  }
  public bool Record(LeakClue clue) {
   if(!CanRecord(clue))return false;
   if(clue==LeakClue.Homeowner)CustomerHeard=true;
   if(clue==LeakClue.Ceiling)CeilingSeen=true;
   if(clue==LeakClue.Attic)AtticSeen=true;
   ObjectiveManager.Instance.RefreshPreparation();return true;
  }
 }
}
