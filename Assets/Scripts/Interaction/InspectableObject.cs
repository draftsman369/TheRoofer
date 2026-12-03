using UnityEngine;
namespace TheRoofer
{
    [DisallowMultipleComponent]
    public sealed class InspectableObject : Interactable
    {
        public string displayName = "Tuile en terre cuite";
        [TextArea(3,8)] public string description = "Une tuile en terre cuite. Examinez sa surface pour repérer les fissures avant la pose.";
        [Min(0.4f)] public float inspectDistance = 1.2f;
        public Vector3 viewingAngles = new Vector3(15,25,0);
        public bool inspectAsCopy;
        public override string ActionLabel => "Inspecter";
        public override void Interact(PlayerInteractor player) { if(inspectAsCopy) player.Inspection.BeginInspectionCopy(gameObject,displayName,description,null); else player.Inspection.BeginInspection(this); }
        public Bounds VisualBounds
        {
            get
            {
                var renderers = GetComponentsInChildren<Renderer>();
                var bounds = new Bounds(transform.position,Vector3.zero);
                if(renderers.Length > 0) { bounds = renderers[0].bounds; foreach(var r in renderers) bounds.Encapsulate(r.bounds); }
                return bounds;
            }
        }
    }
}
