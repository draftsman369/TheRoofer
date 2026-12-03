using UnityEngine;
using UnityEngine.InputSystem;
namespace TheRoofer {
 [DefaultExecutionOrder(-90)]
 public sealed class PlayerTilePlacement:MonoBehaviour {
  private RepairTask target; private GameObject preview,guide; private Material previewMaterial,guideMaterial;
  private FirstPersonController controller; private InputReader input; private Camera view;
  public bool IsPlacing=>target!=null;
  public Vector2 Offset{get;private set;}
  public float Yaw{get;private set;}
  public bool IsAligned=>IsPlacing && Offset.magnitude<=0.055f && Mathf.Abs(Yaw)<=7.5f;
  public int AlignmentPercent=>IsAligned?100:Mathf.RoundToInt(100*(1-Mathf.Clamp01(Mathf.Max(Offset.magnitude/0.3f,Mathf.Abs(Yaw)/45f))));
  public string Instruction=>IsAligned?"ALIGNÉE — Appuyez sur E pour poser":Offset.magnitude>0.055f?"1. Faites glisser la tuile dans le cadre bleu":"2. Tournez avec la molette pour suivre le cadre";
  private void Awake(){controller=GetComponent<FirstPersonController>();input=GetComponent<InputReader>();view=GetComponentInChildren<Camera>();}
  public bool BeginPlacement(RepairTask repair){
   if(IsPlacing || controller.InputBlocked || repair==null || !repair.CanPlace || (!repair.IsDisplaced && ObjectiveManager.Instance.CarriedTile!=repair.RequiredType))return false;
   target=repair;Offset=new Vector2(.16f,.1f);Yaw=24;
   preview=new GameObject("Placement Preview");preview.transform.SetPositionAndRotation(repair.transform.position,repair.transform.rotation);
   previewMaterial=new Material(repair.RequiredType.material);
   foreach(var filter in repair.InstalledVisual.GetComponentsInChildren<MeshFilter>(true)){
    var part=new GameObject("Tile");part.transform.SetPositionAndRotation(filter.transform.position,filter.transform.rotation);part.transform.localScale=filter.transform.lossyScale;part.transform.SetParent(preview.transform,true);
    part.AddComponent<MeshFilter>().sharedMesh=filter.sharedMesh;part.AddComponent<MeshRenderer>().sharedMaterial=previewMaterial;
   }
   guide=new GameObject("Placement Target");guide.transform.SetPositionAndRotation(repair.transform.position,repair.transform.rotation);
   guideMaterial=new Material(Shader.Find("Universal Render Pipeline/Unlit"));guideMaterial.color=new Color(.15f,.85f,1);
   var line=guide.AddComponent<LineRenderer>();line.useWorldSpace=false;line.sharedMaterial=guideMaterial;line.widthMultiplier=.018f;line.loop=true;line.positionCount=4;
   line.SetPositions(new[]{new Vector3(-.39f,.12f,-.48f),new Vector3(.39f,.12f,-.48f),new Vector3(.39f,.12f,.48f),new Vector3(-.39f,.12f,.48f)});
   controller.SetInputBlocked(true);Refresh();return true;
  }
  private void Update(){
   if(!IsPlacing || !Application.isFocused || !input.isActiveAndEnabled)return;
   if(input.ReleaseCursorPressed){CancelPlacement();return;}
   if(Keyboard.current!=null && Keyboard.current.rKey.wasPressedThisFrame){Offset=new Vector2(.16f,.1f);Yaw=24;Refresh();}
   Vector2 screen=input.Move*Time.unscaledDeltaTime*.17f;
   if(Mouse.current!=null && Mouse.current.leftButton.isPressed)screen+=input.Look*.0012f;
   Vector2 delta=ScreenToRoof(screen);
   float scroll=Mouse.current==null?0:Mouse.current.scroll.ReadValue().y;
   Adjust(delta,Mathf.Abs(scroll)>.01f?Mathf.Sign(scroll)*5:0);
   if(input.InteractPressed)TryConfirm();
  }
  // Solve the camera projection on the roof plane, so horizontal/vertical input follows the visible tile.
  public Vector2 ScreenToRoof(Vector2 screen){
   if(target==null||view==null)return Vector2.zero;
   Vector3 right=target.transform.right,forward=target.transform.forward;
   float a=Vector3.Dot(right,view.transform.right),b=Vector3.Dot(forward,view.transform.right);
   float c=Vector3.Dot(right,view.transform.up),d=Vector3.Dot(forward,view.transform.up),det=a*d-b*c;
   if(Mathf.Abs(det)<.1f)return Vector2.zero;
   return Vector2.ClampMagnitude(new Vector2((d*screen.x-b*screen.y)/det,(-c*screen.x+a*screen.y)/det),screen.magnitude*3);
  }
  public void Adjust(Vector2 delta,float angle){
   if(!IsPlacing)return;
   Offset=Vector2.ClampMagnitude(Offset+delta,.3f);Yaw=Mathf.Clamp(Yaw+angle,-65,65);Refresh();
  }
  private void Refresh(){
   // Snap the preview only inside the acceptance area, retaining raw offsets for smooth dragging out again.
   Vector2 visualOffset=Offset.magnitude<=.055f?Vector2.zero:Offset;
   float visualYaw=Mathf.Abs(Yaw)<=7.5f?0:Yaw;
   preview.transform.position=target.transform.position+target.transform.rotation*new Vector3(visualOffset.x,.1f,visualOffset.y);
   preview.transform.rotation=target.transform.rotation*Quaternion.Euler(0,visualYaw,0);
   previewMaterial.color=IsAligned?new Color(.2f,.85f,.4f):new Color(1,.65f,.12f);
   guideMaterial.color=IsAligned?new Color(.2f,1,.45f):new Color(.15f,.85f,1);
  }
  public bool TryConfirm(){
   if(!IsAligned){MissionHUD.Instance?.ShowFeedback(Instruction);return false;}
   if(!target.InstallAlignedTile())return false;Finish();return true;
  }
  public void CancelPlacement(){Finish();}
  private void Finish(){
   bool owned=target!=null;target=null;
   if(preview!=null)Destroy(preview);if(guide!=null)Destroy(guide);
   if(previewMaterial!=null)Destroy(previewMaterial);if(guideMaterial!=null)Destroy(guideMaterial);
   preview=null;guide=null;previewMaterial=null;guideMaterial=null;if(owned&&controller!=null)controller.SetInputBlocked(false);
  }
  private void OnDisable(){Finish();}
 }
}