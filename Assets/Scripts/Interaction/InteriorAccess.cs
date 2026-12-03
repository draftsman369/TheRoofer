using UnityEngine;using System.Collections;
namespace TheRoofer {
 public sealed class InteriorAccess:Interactable {
  public Transform destination;public string label="Entrer";public bool requiresCustomer;bool busy;PlayerInteractor traveller;
  public override string ActionLabel=>label;
  public override bool CanInteract(PlayerInteractor player,out string reason){
   var m=ObjectiveManager.Instance;var leak=m==null?null:m.GetComponent<LeakInvestigation>();
   reason="";if(busy||destination==null){reason="Accès indisponible";return false;}if(requiresCustomer&&leak!=null&&!leak.CustomerHeard){reason="Parlez d’abord à la propriétaire";return false;}return true;
  }
  public override void Interact(PlayerInteractor player){if(player!=null&&CanInteract(player,out _))StartCoroutine(Travel(player));}
  IEnumerator Travel(PlayerInteractor player){busy=true;traveller=player;player.Controller.SetInputBlocked(true);MissionHUD.Instance.SetFade(1);yield return new WaitForSecondsRealtime(.2f);var c=player.GetComponent<CharacterController>();bool enabled=c.enabled;c.enabled=false;player.transform.SetPositionAndRotation(destination.position,destination.rotation);player.GetComponent<PlayerLook>()?.ResetPitch();c.enabled=enabled;yield return new WaitForSecondsRealtime(.15f);Finish();}
  void Finish(){if(traveller!=null)traveller.Controller.SetInputBlocked(false);traveller=null;busy=false;MissionHUD.Instance?.SetFade(0);}
  void OnDisable(){StopAllCoroutines();if(busy)Finish();}
 }
}
