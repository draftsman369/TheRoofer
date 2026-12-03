using UnityEngine;
namespace TheRoofer
{
    public sealed class ReplacementTilePickup : Interactable
    {
        [SerializeField] private RepairTask repair;
        public override string ActionLabel => "Récupérer la tuile neuve";
        public override bool CanInteract(PlayerInteractor player, out string reason)
        {
            if(repair == null) { reason = "Tuile neuve indisponible"; return false; }
            return repair.CanCollectReplacement(out reason);
        }
        public override void Interact(PlayerInteractor player)
        {
            if(repair != null && repair.CollectReplacement()) gameObject.SetActive(false);
        }
    }
}
