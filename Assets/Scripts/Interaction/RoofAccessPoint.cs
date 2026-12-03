using UnityEngine;
using System.Collections;
namespace TheRoofer
{
    public sealed class RoofAccessPoint : Interactable
    {
        [SerializeField] private Transform arrivalPoint;
        [SerializeField] private bool leadsToRoof = true;
        [SerializeField, Min(0.1f)] private float transitionDuration = 0.65f;
        private bool busy;
        private PlayerInteractor traveller;
        public bool IsBusy => busy;
        public override string ActionLabel => leadsToRoof ? "Monter à l'échelle" : "Redescendre dans la zone de travail";
        public override bool CanInteract(PlayerInteractor player, out string reason)
        {
            var mission = ObjectiveManager.Instance;
            if(leadsToRoof && mission!=null && !mission.InvestigationComplete){reason=mission.Investigation.Objective;return false;}
            if(busy) { reason = "Déplacement en cours"; return false; }
            if(arrivalPoint == null) { reason = "Accès indisponible"; return false; }
            if(mission != null && mission.Equipment.IsReady && !mission.Prepared) { reason="Récupérez aussi la caisse à outils"; return false; }
            if(mission == null || !mission.Equipment.IsReady) { reason = "Équipements manquants : " + (mission == null ? "équipements de protection" : mission.Equipment.MissingEquipment); return false; }
            reason = ""; return true;
        }
        public override void Interact(PlayerInteractor player) { if(CanInteract(player,out _)) StartCoroutine(Travel(player)); }
        private IEnumerator Travel(PlayerInteractor player)
        {
            busy = true; traveller = player; player.Controller.SetInputBlocked(true);
            MissionHUD.Instance?.ShowFeedback(leadsToRoof ? "Montée sur le toit…" : "Retour dans la zone de travail…");
            // Fade covers the controlled transfer; no free-climbing physics in this prototype.
            float elapsed = 0;
            while(elapsed < transitionDuration * 0.5f)
            { elapsed += Time.unscaledDeltaTime; MissionHUD.Instance?.SetFade(Mathf.Clamp01(elapsed / (transitionDuration * 0.5f))); yield return null; }
            var body = player.GetComponent<CharacterController>();
            bool bodyEnabled = body.enabled; body.enabled = false;
            player.transform.SetPositionAndRotation(arrivalPoint.position, arrivalPoint.rotation);
            body.enabled = bodyEnabled;
            if(leadsToRoof) ObjectiveManager.Instance.ReachedRoof();
            elapsed = 0;
            while(elapsed < transitionDuration * 0.5f)
            { elapsed += Time.unscaledDeltaTime; MissionHUD.Instance?.SetFade(1f - Mathf.Clamp01(elapsed / (transitionDuration * 0.5f))); yield return null; }
            Finish();
        }
        private void Finish()
        {
            if(traveller != null) traveller.Controller.SetInputBlocked(false);
            MissionHUD.Instance?.SetFade(0); traveller = null; busy = false;
        }
        private void OnDisable() { StopAllCoroutines(); Finish(); }
    }
}
