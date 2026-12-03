using UnityEngine;
using UnityEngine.SceneManagement;
namespace TheRoofer {
 public enum MissionStage { Briefing, Preparation, RoofAccess, RoofInspection, Repair, Validation, Complete, Cleanup, Handover }
 public sealed class ObjectiveManager : MonoBehaviour {
  public static ObjectiveManager Instance { get; private set; }
  [SerializeField] private SafetyEquipmentTracker equipment;
  [SerializeField] private RepairTask repair;
  [SerializeField] private RepairTask[] repairs;
  [SerializeField] private LevelDefinition level;
  public MissionStage Stage { get; private set; }=MissionStage.Briefing;
  public SafetyEquipmentTracker Equipment=>equipment;
  public RepairTask Repair=>repair;
  public RepairTask[] Repairs=>repairs;
  public LevelDefinition Level=>level;
  public bool IsTutorial=>level==null || level.tutorial;
  public bool ToolsCollected {get;private set;}
  public bool ToolsReturned {get;private set;}
  public TileDefinition CarriedTile {get;private set;}
  public LeakInvestigation Investigation=>GetComponent<LeakInvestigation>();
  public bool InvestigationComplete=>Investigation==null || Investigation.ReadyForRoof;
  public bool Prepared=>equipment.IsReady && (level==null || ToolsCollected);
  private float startedAt,completedAt;
  public float ElapsedSeconds=>Stage==MissionStage.Briefing?0:(Stage==MissionStage.Complete?completedAt:Time.unscaledTime)-startedAt;
  public int DiagnosedCount {get {int n=0; foreach(var r in repairs) if(r!=null && r.State>=RepairState.Inspected)n++; return n;}}
  public int InstalledCount {get {int n=0; foreach(var r in repairs) if(r!=null && r.State>=RepairState.Installed)n++; return n;}}
  public int ValidatedCount {get {int n=0; foreach(var r in repairs) if(r!=null && r.State==RepairState.Validated)n++; return n;}}
  public string Objective {
   get {
    if(Stage==MissionStage.Preparation && !InvestigationComplete)return Investigation.Objective;
    switch(Stage) {
     case MissionStage.Briefing:return "Lisez les consignes de la mission";
     case MissionStage.Preparation:return !equipment.IsReady ? "Récupérez les équipements : "+equipment.CollectedCount+" / "+equipment.RequiredCount : "Récupérez la caisse à outils";
     case MissionStage.RoofAccess:return "Utilisez l'échelle pour accéder au toit";
     case MissionStage.RoofInspection:return IsTutorial ? "Repérez et inspectez la tuile fissurée près de la plateforme" : "Cherchez la cause au-dessus de la chambre · "+DiagnosedCount+" / "+repairs.Length;
     case MissionStage.Repair:
      if(!IsTutorial) return "Corrigez les défauts de couverture : "+InstalledCount+" / "+repairs.Length;
      return repair.State==RepairState.Inspected ? "Retirez la tuile fissurée" : repair.HasReplacement ? "Posez la tuile neuve dans l'emplacement vide" : "Récupérez la tuile neuve sur la plateforme";
     case MissionStage.Validation:return IsTutorial ? "Inspectez la tuile posée et confirmez le contrôle final" : "Visez chaque tuile réparée, E pour examiner puis confirmer : "+ValidatedCount+" / "+repairs.Length;
     case MissionStage.Cleanup:return CarriedTile!=null ? "Rapportez la tuile inutilisée au dépôt" : !ToolsReturned ? "Redescendez et rangez la caisse à outils" : "Validez le chantier sur le panneau de mission";
     case MissionStage.Handover:return "Présentez le bilan à Mme Martin";
     case MissionStage.Complete:return "Mission terminée";
     default:return "";
    }
   }
  }
  public string InventoryText=>CarriedTile!=null ? "Vous transportez : "+CarriedTile.displayName : IsTutorial && repair!=null && repair.HasReplacement ? "Vous transportez une tuile neuve" : !equipment.IsReady ? "À récupérer : "+equipment.MissingEquipment : !IsTutorial ? (ToolsReturned?"Outils rangés":ToolsCollected?"Caisse à outils récupérée":"Caisse à outils à récupérer") : "Équipements récupérés";
  public string Hint {
   get {
    if(IsTutorial) {
     switch(Stage) {
      case MissionStage.Preparation:return "Récupérez le casque, les gants et les chaussures sur l'établi.";
      case MissionStage.Repair:return repair.State==RepairState.Inspected ? "Retirez la tuile fissurée avec E." : repair.HasReplacement ? "Visez l'emplacement vide et appuyez sur E pour poser la tuile." : "Récupérez la tuile neuve dans la caisse sur la plateforme.";
     }
    }
    switch(Stage) {
     case MissionStage.Preparation:return "Les protections sont sur l'établi bleu. La caisse à outils se trouve à droite.";
     case MissionStage.RoofAccess:return "Approchez de l'échelle et visez ses barreaux.";
     case MissionStage.RoofInspection:return "Parcourez la plateforme. Les fissures forment une ligne sombre. Confirmez chaque inspection avec E.";
     case MissionStage.Repair:return "Retirez une tuile diagnostiquée. Choisissez la tuile galbée. Glissez-la dans le cadre bleu (clic gauche + souris), tournez avec la molette, puis E quand ALIGNÉE apparaît.";
     case MissionStage.Validation:return "Visez chaque tuile réparée et confirmez son contrôle. Échap annule sans valider.";
     case MissionStage.Cleanup:return "Utilisez le panneau ÉCHELLE pour descendre. Rapportez les matériaux restants et rangez les outils.";
     default:return "Suivez l'objectif affiché en haut de l'écran.";
    }
   }
  }
  private void Awake() {
   Instance=this; if(equipment==null)equipment=GetComponent<SafetyEquipmentTracker>();
   if(repairs==null || repairs.Length==0)repairs=repair!=null?new[]{repair}:new RepairTask[0];
   if(repair==null && repairs.Length>0)repair=repairs[0];
  }
  private void OnDestroy(){if(Instance==this)Instance=null;}
  public void BeginMission(){if(Stage!=MissionStage.Briefing)return; startedAt=Time.unscaledTime; Stage=MissionStage.Preparation; RefreshPreparation();}
  public void RefreshPreparation(){if(Stage==MissionStage.Preparation && Prepared && InvestigationComplete)Stage=MissionStage.RoofAccess;}
  public bool CollectTools(){if(Stage!=MissionStage.Preparation || ToolsCollected)return false;ToolsCollected=true;RefreshPreparation();return true;}
  public bool ReturnTools(){if(Stage!=MissionStage.Cleanup || !ToolsCollected || ToolsReturned)return false;ToolsReturned=true;RefreshHandover();return true;}
  public void ReachedRoof(){if(Stage==MissionStage.RoofAccess)Stage=MissionStage.RoofInspection;}
  public bool TakeMaterial(TileDefinition type){
   if(IsTutorial || type==null || CarriedTile!=null || (Stage!=MissionStage.Repair && Stage!=MissionStage.Validation))return false;
   CarriedTile=type;return true;
  }
  public bool ReturnMaterial(){if(CarriedTile==null)return false;CarriedTile=null;RefreshHandover();return true;}
  public bool ConsumeMaterial(TileDefinition type){if(type==null || CarriedTile!=type || Stage!=MissionStage.Repair)return false;CarriedTile=null;return true;}
  public void RepairProgressChanged(RepairTask source){
   if(System.Array.IndexOf(repairs,source)<0)return;
   if(Stage==MissionStage.RoofInspection && DiagnosedCount==repairs.Length)Stage=MissionStage.Repair;
   else if(Stage==MissionStage.Repair && InstalledCount==repairs.Length)Stage=MissionStage.Validation;
   else if(Stage==MissionStage.Validation && ValidatedCount==repairs.Length){if(IsTutorial)Complete();else Stage=MissionStage.Cleanup;}
  }
  public bool ReadyForHandover=>Investigation!=null && ToolsReturned && CarriedTile==null && ValidatedCount==repairs.Length;
  public string HandoverSummary {
   get {int replaced=0,reused=0;foreach(var r in repairs){if(r.IsDisplaced)reused++;else replaced++;}
    return replaced+" tuile remplacée · "+reused+" tuile remise en place\nSupports examinés · Poses contrôlées · Chantier rangé";
   }
  }
  void RefreshHandover(){if(Stage==MissionStage.Cleanup && ReadyForHandover)Stage=MissionStage.Handover;}
  public bool CompleteHandover(){if(Stage!=MissionStage.Handover || !ReadyForHandover)return false;Complete();return true;}
  public bool SubmitJob(){if(Stage!=MissionStage.Cleanup || !ToolsReturned || CarriedTile!=null || ValidatedCount!=repairs.Length)return false;if(Investigation!=null){RefreshHandover();return true;}Complete();return true;}
  private void Complete(){Stage=MissionStage.Complete;completedAt=Time.unscaledTime;var p=Object.FindFirstObjectByType<FirstPersonController>();if(p!=null)p.SetInputBlocked(true);}
  public void RestartMission(){if(Stage==MissionStage.Complete)SceneManager.LoadScene(SceneManager.GetActiveScene().path);}
  public void ContinueMission(){if(Stage!=MissionStage.Complete)return;if(level!=null && !string.IsNullOrEmpty(level.nextScene))SceneManager.LoadScene(level.nextScene);else RestartMission();}
  public void ReplayTutorial(){if(Stage==MissionStage.Complete && level!=null)SceneManager.LoadScene(level.tutorialScene);}
 }
}