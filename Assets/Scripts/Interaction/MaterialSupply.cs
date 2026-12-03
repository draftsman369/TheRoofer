using UnityEngine;
namespace TheRoofer {
 public sealed class MaterialSupply:Interactable {
  [SerializeField] private TileDefinition tile;
  [SerializeField] private GameObject sampleVisual;
  public TileDefinition Tile=>tile;
  public GameObject SampleVisual=>sampleVisual;
  public override string ActionLabel=>ObjectiveManager.Instance!=null && ObjectiveManager.Instance.CarriedTile==tile ? "Rapporter la tuile" : "Prendre : "+tile.displayName;
  public override bool CanInteract(PlayerInteractor p,out string reason){
   var m=ObjectiveManager.Instance;
   if(m==null || tile==null){reason="";return false;}
   if(m.CarriedTile==tile){reason="";return true;}
   if(m.CarriedTile!=null){reason="Rapportez d'abord la tuile que vous transportez";return false;}
   if(m.Stage!=MissionStage.Repair && m.Stage!=MissionStage.Validation){reason="Terminez le diagnostic de la toiture";return false;}
   reason="";return true;
  }
  public override void Interact(PlayerInteractor p){
   if(!CanInteract(p,out _))return;
   var m=ObjectiveManager.Instance;
   if(m.CarriedTile==tile){m.ReturnMaterial();MissionHUD.Instance?.ShowFeedback("Tuile rapportée au dépôt.");return;}
   if(m.TakeMaterial(tile))MissionHUD.Instance?.ShowFeedback("Tuile prise · "+tile.displayName);
  }
 }
}
