using UnityEngine;
namespace TheRoofer
{
    [RequireComponent(typeof(InputReader), typeof(FirstPersonController))]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField, Min(0.5f)] private float interactionRange = 3f;
        private Camera view;
        private InputReader input;
        private FirstPersonController controller;
        private PlayerInspection inspection;
        private TileActionMenu actions;
        public PlayerInspection Inspection => inspection;
        public FirstPersonController Controller => controller;
        public Interactable Target { get; private set; }
        private void Awake()
        {
            view = GetComponentInChildren<Camera>(); input = GetComponent<InputReader>();
            controller = GetComponent<FirstPersonController>(); inspection = GetComponent<PlayerInspection>();
            if(GetComponent<PlayerCarriedTile>()==null)gameObject.AddComponent<PlayerCarriedTile>();
            actions=GetComponent<TileActionMenu>();if(actions==null)actions=gameObject.AddComponent<TileActionMenu>();
        }
        public Interactable FindTarget()
        {
            if(view == null) return null;
            var hits = Physics.RaycastAll(view.transform.position, view.transform.forward, interactionRange, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a,b) => a.distance.CompareTo(b.distance));
            foreach(var hit in hits)
            {
                if(hit.transform.IsChildOf(transform)) continue;
                var target = hit.collider.GetComponentInParent<Interactable>();
                return target != null && target.isActiveAndEnabled ? target : null;
            }
            return null;
        }
        private void Update()
        {
            if(MissionHUD.Instance == null || ObjectiveManager.Instance == null) return;
            if((ObjectiveManager.Instance.Stage == MissionStage.Briefing || ObjectiveManager.Instance.Stage == MissionStage.Complete) || !controller.CanAcceptInput ||
                (inspection != null && inspection.IsInspecting) || Cursor.lockState != CursorLockMode.Locked)
            { Target = null; MissionHUD.Instance.SetPrompt(""); return; }
            Target = FindTarget();
            if(Target == null) { MissionHUD.Instance.SetPrompt(""); return; }
            if(Target is RepairTask repair && ObjectiveManager.Instance.Prepared){
                MissionHUD.Instance.SetPrompt(repair.State==RepairState.Validated?"Réparation terminée":"Clic / E · Inspecter");
                if(repair.State!=RepairState.Validated&&(input.InteractPressed || input.CaptureCursorPressed)&&Application.isFocused)actions.Open(repair);
                return;
            }
            bool available = Target.CanInteract(this, out string reason);
            MissionHUD.Instance.SetPrompt(available ? "E - " + Target.ActionLabel : reason);
            if((input.InteractPressed || input.CaptureCursorPressed) && Application.isFocused) TryInteract(Target);
        }
        public bool TryInteract(Interactable target)
        {
            if(target == null || !target.isActiveAndEnabled || !controller.CanAcceptInput ||
               ObjectiveManager.Instance == null || (ObjectiveManager.Instance.Stage == MissionStage.Briefing || ObjectiveManager.Instance.Stage == MissionStage.Complete)) return false;
            if(!target.CanInteract(this,out string reason)) { MissionHUD.Instance?.ShowFeedback(reason); return false; }
            target.Interact(this); return true;
        }
    }
}
