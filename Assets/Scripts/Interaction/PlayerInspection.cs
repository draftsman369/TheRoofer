using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
namespace TheRoofer
{
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(FirstPersonController))]
    public sealed class PlayerInspection : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float transitionDuration = 0.45f;
        [SerializeField] private float rotationSensitivity = 0.25f;
        private Camera view;
        private FirstPersonController movement;
        private InputReader input;
        private bool ownsInputLock, returning, isCopy, confirmed;
        private bool contextActions;
        public void SetContextActions(bool active){contextActions=active;if(details!=null)details.SetActive(IsInspecting&&!active);}
        private InspectableObject current;
        private Vector3 originalPosition, centerOffset, returnPosition;
        private Quaternion originalRotation, desiredRotation, returnRotation;
        private Collider[] colliders;
        private bool[] colliderStates;
        private Rigidbody[] bodies;
        private bool[] kinematicStates;
        private Vector3[] velocities, angularVelocities;
        private float progress, objectRadius;
        private Canvas canvas;
        private TMP_Text titleText, descriptionText, hints;
        private GameObject details;
        private System.Action<bool> onClosed;
        public bool IsInspecting => current != null;
        public bool CanConfirm => current != null && !returning && progress >= 1f;
        private void Awake()
        {
            movement = GetComponent<FirstPersonController>(); input = GetComponent<InputReader>();
            view = GetComponentInChildren<Camera>(); BuildUI();
        }
        private void Update()
        {
            if(view == null) return;
            if(current != null)
            {
                if(!contextActions && !returning && input != null && Application.isFocused)
                {
                    if(input.ReleaseCursorPressed) EndInspection(false);
                    else if(input.InteractPressed) EndInspection(true);
                }
                AnimateObject(); return;
            }
            if(ownsInputLock) Restore(false);
        }
        public void BeginInspection(InspectableObject item)
        {
            if(current != null || item == null || movement.InputBlocked) return;
            current = item; returning = false; progress = 0f; confirmed = false;
            originalPosition = item.transform.position; originalRotation = item.transform.rotation;
            centerOffset = item.transform.InverseTransformPoint(item.VisualBounds.center);
            objectRadius = item.VisualBounds.extents.magnitude;
            desiredRotation = view.transform.rotation * Quaternion.Euler(item.viewingAngles);
            colliders = item.GetComponentsInChildren<Collider>(); colliderStates = new bool[colliders.Length];
            for(int i=0;i<colliders.Length;i++) { colliderStates[i]=colliders[i].enabled; colliders[i].enabled=false; }
            bodies = item.GetComponentsInChildren<Rigidbody>(); kinematicStates = new bool[bodies.Length];
            velocities = new Vector3[bodies.Length]; angularVelocities = new Vector3[bodies.Length];
            for(int i=0;i<bodies.Length;i++)
            {
                kinematicStates[i]=bodies[i].isKinematic;
                velocities[i]=bodies[i].linearVelocity; angularVelocities[i]=bodies[i].angularVelocity;
                bodies[i].isKinematic=true;
            }
            ownsInputLock=true; movement.SetInputBlocked(true);
            Cursor.lockState=CursorLockMode.Locked; Cursor.visible=false;
            details.SetActive(true); titleText.text=item.displayName; descriptionText.text=item.description;
            hints.text="Souris : tourner · E / Échap : retour";
        }
        public bool BeginInspectionCopy(GameObject source, string title, string description, System.Action<bool> callback)
        {
            if(source == null || current != null || movement.InputBlocked) return false;
            // Copy renderable geometry only. The installed object and its behaviours stay in place.
            var copy = new GameObject("Inspection Preview");
            copy.transform.SetPositionAndRotation(source.transform.position,source.transform.rotation);
            foreach(var filter in source.GetComponentsInChildren<MeshFilter>())
            {
                var renderer = filter.GetComponent<MeshRenderer>();
                if(renderer == null || !renderer.enabled) continue;
                var part = new GameObject(filter.name);
                part.transform.SetPositionAndRotation(filter.transform.position,filter.transform.rotation);
                part.transform.localScale=filter.transform.lossyScale;
                part.transform.SetParent(copy.transform,true);
                part.AddComponent<MeshFilter>().sharedMesh=filter.sharedMesh;
                part.AddComponent<MeshRenderer>().sharedMaterials=renderer.sharedMaterials;
            }
            var item=copy.AddComponent<InspectableObject>(); item.displayName=title; item.description=description; item.viewingAngles=new Vector3(-65,10,0);
            BeginInspection(item);
            if(current != item) { Destroy(copy); return false; }
            isCopy=true; onClosed=callback;
            hints.text="Souris : tourner · E : confirmer · Échap : retour";
            return true;
        }
        public void EndInspection(bool confirm = true)
        {
            if(current == null || returning || (confirm && !CanConfirm)) return;
            confirmed=confirm; returning=true; progress=0;
            returnPosition=current.transform.position; returnRotation=current.transform.rotation;
        }
        private void AnimateObject()
        {
            progress=Mathf.Clamp01(progress+Time.unscaledDeltaTime/transitionDuration);
            float t=Mathf.SmoothStep(0,1,progress);
            if(returning)
            {
                current.transform.SetPositionAndRotation(Vector3.Lerp(returnPosition,originalPosition,t),Quaternion.Slerp(returnRotation,originalRotation,t));
                if(progress>=1) Restore(confirmed);
                return;
            }
            if(input!=null && input.isActiveAndEnabled && Application.isFocused && progress>=1)
            {
                Vector2 delta=input.Look*rotationSensitivity;
                desiredRotation=Quaternion.AngleAxis(-delta.x,view.transform.up)*Quaternion.AngleAxis(delta.y,view.transform.right)*desiredRotation;
            }
            Quaternion rotation=Quaternion.Slerp(originalRotation,desiredRotation,t);
            float fitDistance=objectRadius/Mathf.Sin(Mathf.Deg2Rad*Mathf.Min(view.fieldOfView,Camera.VerticalToHorizontalFieldOfView(view.fieldOfView,view.aspect))*0.5f);
            float distance=Mathf.Max(current.inspectDistance,fitDistance*1.15f);
            Vector3 targetCenter=view.transform.position+view.transform.forward*distance+view.transform.up*(0.025f*Mathf.Sin(Time.unscaledTime*2f));
            Vector3 offset=rotation*Vector3.Scale(centerOffset,current.transform.lossyScale);
            current.transform.SetPositionAndRotation(Vector3.Lerp(originalPosition,targetCenter-offset,t)+view.transform.up*(Mathf.Sin(t*Mathf.PI)*0.15f),rotation);
        }
        private void Restore(bool accepted)
        {
            var callback=onClosed; onClosed=null;
            if(current!=null)
            {
                if(isCopy) Destroy(current.gameObject);
                else current.transform.SetPositionAndRotation(originalPosition,originalRotation);
            }
            if(!isCopy)
            {
                if(colliders!=null) for(int i=0;i<colliders.Length;i++) if(colliders[i]!=null) colliders[i].enabled=colliderStates[i];
                if(bodies!=null) for(int i=0;i<bodies.Length;i++) if(bodies[i]!=null)
                {
                    bodies[i].isKinematic=kinematicStates[i];
                    if(!kinematicStates[i]) { bodies[i].linearVelocity=velocities[i]; bodies[i].angularVelocity=angularVelocities[i]; }
                }
            }
            current=null; returning=false; isCopy=false; colliders=null; bodies=null;
            if(ownsInputLock && movement!=null) movement.SetInputBlocked(false);
            ownsInputLock=false; if(details!=null) details.SetActive(false);
            callback?.Invoke(accepted);
        }
        private void OnDisable() { Restore(false); if(canvas!=null) canvas.gameObject.SetActive(false); }
        private void OnEnable() { if(canvas!=null) canvas.gameObject.SetActive(true); }
        private void OnDestroy() { if(canvas!=null) Destroy(canvas.gameObject); }
        private TMP_Text Label(string name, Transform parent, Vector2 position, Vector2 size, int fontSize)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)); go.transform.SetParent(parent,false);
            var rt=go.GetComponent<RectTransform>(); rt.anchorMin=rt.anchorMax=new Vector2(0.5f,0.5f); rt.anchoredPosition=position; rt.sizeDelta=size;
            var text=go.GetComponent<TextMeshProUGUI>(); text.font=RooferTypography.Font; text.fontSize=fontSize;
            text.color=Color.white; text.alignment=TextAlignmentOptions.Center; text.raycastTarget=false; text.fontSharedMaterial=RooferTypography.Material; text.enableAutoSizing=true; text.fontSizeMin=fontSize*0.85f; text.fontSizeMax=fontSize; return text;
        }
        private void BuildUI()
        {
            var root=new GameObject("Inspection UI",typeof(Canvas),typeof(CanvasScaler));
            canvas=root.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=20;
            var scaler=root.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080); scaler.matchWidthOrHeight=0.5f;
            details=new GameObject("Object Information",typeof(RectTransform),typeof(Image)); details.transform.SetParent(root.transform,false);
            var rect=details.GetComponent<RectTransform>(); rect.anchorMin=new Vector2(0,0); rect.anchorMax=new Vector2(1,0); rect.pivot=new Vector2(0.5f,0); rect.sizeDelta=new Vector2(0,250);
            details.GetComponent<Image>().color=new Color(0.025f,0.035f,0.05f,0.96f); details.GetComponent<Image>().raycastTarget=false;
            titleText=Label("Title",details.transform,new Vector2(0,85),new Vector2(1350,45),30);
            descriptionText=Label("Description",details.transform,new Vector2(0,10),new Vector2(1350,95),23);
            hints=Label("Controls",details.transform,new Vector2(0,-85),new Vector2(1350,45),20);
            hints.color=new Color(0.7f,0.8f,0.9f); details.SetActive(false);
        }
    }
}
