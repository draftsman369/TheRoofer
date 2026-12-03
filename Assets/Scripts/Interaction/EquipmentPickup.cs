using UnityEngine;
namespace TheRoofer
{
    public sealed class EquipmentPickup : Interactable
    {
        [SerializeField] private string equipmentId = "Helmet";
        public string EquipmentId => equipmentId;
        public override string ActionLabel => "Récupérer : " + SafetyEquipmentTracker.DisplayName(equipmentId);
        public override bool CanInteract(PlayerInteractor player, out string reason)
        {
            var mission = ObjectiveManager.Instance;
            reason = mission == null ? "Mission indisponible" : mission.Equipment.Has(equipmentId) ? "Déjà récupéré" : "";
            return mission != null && mission.Stage == MissionStage.Preparation && !mission.Equipment.Has(equipmentId);
        }
        public override void Interact(PlayerInteractor player)
        {
            if(!CanInteract(player,out _)) return;
            if(ObjectiveManager.Instance.Equipment.Collect(equipmentId))
            { MissionHUD.Instance?.ShowFeedback(SafetyEquipmentTracker.DisplayName(equipmentId) + " : équipement récupéré"); gameObject.SetActive(false); }
        }
    }
}
