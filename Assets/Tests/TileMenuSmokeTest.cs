using UnityEngine;using System.Collections;using System.Collections.Generic;using UnityEngine.SceneManagement;
namespace TheRoofer.Tests {
 public sealed class TileMenuSmokeTest:MonoBehaviour{
 public static bool Finished;public static string LastReport="";List<string> lines=new List<string>();int failed;
 void Check(bool ok,string text){lines.Add((ok?"PASS ":"FAIL ")+text);if(!ok)failed++;}
 IEnumerator Start(){
 DontDestroyOnLoad(gameObject);Application.runInBackground=true;Finished=false;
 if(SceneManager.GetActiveScene().name!="Tutorial"){SceneManager.LoadScene("Assets/Scenes/Tutorial.unity");yield return new WaitForSecondsRealtime(1);}
 yield return null;
 var m=ObjectiveManager.Instance;var p=Object.FindFirstObjectByType<PlayerInteractor>();var input=p.GetComponent<InputReader>();input.enabled=false;
 MissionHUD.Instance.DismissBriefing();yield return null;yield return null;if(m.Investigation!=null){m.Investigation.Record(LeakClue.Homeowner);m.Investigation.Record(LeakClue.Ceiling);m.Investigation.Record(LeakClue.Attic);}
 Check(Object.FindFirstObjectByType<MissionGuidance>()==null&&GameObject.Find("Visual Guidance")==null,"Blue waypoints absent");
 foreach(var e in Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None))e.Interact(p);m.CollectTools();m.ReachedRoof();
 var body=p.GetComponent<CharacterController>();body.enabled=false;p.transform.position=new Vector3(-1.65f,3.08f,6.06f);body.enabled=true;p.GetComponentInChildren<Camera>().transform.LookAt(m.Repair.transform.position);
 var menu=p.GetComponent<TileActionMenu>();var t=m.Repair;
 Check(menu.Open(t)&&p.Inspection.IsInspecting&&menu.IsOpen,"Selecting a tile immediately inspects with actions visible");
 Check(p.Controller.InputBlocked&&!Cursor.visible,"Inspection locks movement and keeps cursor locked for keyboard actions");
 Check(!menu.Choose(false),"Cannot confirm before inspection arrives");
 yield return new WaitForSecondsRealtime(.65f);
 ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/inspection-actions.png");yield return null;
 menu.Close();yield return new WaitForSecondsRealtime(.65f);
 Check(t.State==RepairState.Damaged&&!p.Inspection.IsInspecting&&p.Controller.CanAcceptInput,"Close cancels inspection without diagnosis");
 menu.Open(t);yield return new WaitForSecondsRealtime(.65f);
 Check(menu.Choose(false)&&t.State==RepairState.Inspected&&p.Inspection.IsInspecting,"Confirm diagnosis keeps the tile in inspection");
 Check(menu.Choose(false),"Remove from inspection action bar");yield return new WaitForSecondsRealtime(.8f);
 Check(t.State==RepairState.Removed&&menu.IsOpen&&!p.Inspection.IsInspecting,"Removal opens empty-slot actions");
 Check(!menu.Choose(false),"Empty slot requires replacement");
 menu.Close();yield return new WaitForSecondsRealtime(.15f);
 Object.FindFirstObjectByType<ReplacementTilePickup>().Interact(p);
 menu.Open(t);Check(menu.Choose(false),"Place from empty-slot actions");yield return new WaitForSecondsRealtime(.8f);
 Check(t.State==RepairState.Installed&&p.Inspection.IsInspecting&&menu.IsOpen,"Placed tile opens directly in inspection");
 yield return new WaitForSecondsRealtime(.5f);Check(menu.Choose(false),"Validate through inspection bar");yield return new WaitForSecondsRealtime(.8f);
 Check(m.Stage==MissionStage.Complete&&!p.Inspection.IsInspecting&&!menu.IsOpen&&p.Controller.InputBlocked,"Completion closes preview and preserves lock");
 input.enabled=true;m.ContinueMission();yield return new WaitForSecondsRealtime(1);
 m=ObjectiveManager.Instance;p=Object.FindFirstObjectByType<PlayerInteractor>();input=p.GetComponent<InputReader>();input.enabled=false;
 MissionHUD.Instance.DismissBriefing();yield return null;yield return null;if(m.Investigation!=null){m.Investigation.Record(LeakClue.Homeowner);m.Investigation.Record(LeakClue.Ceiling);m.Investigation.Record(LeakClue.Attic);}
 foreach(var e in Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None))e.Interact(p);m.CollectTools();m.ReachedRoof();menu=p.GetComponent<TileActionMenu>();
 foreach(var task in m.Repairs){menu.Open(task);yield return new WaitForSecondsRealtime(.65f);Check(menu.Choose(false)&&task.State==RepairState.Inspected,"Level 2 diagnosis in inspection");menu.Close();yield return new WaitForSecondsRealtime(.65f);}
 t=m.Repairs[0];menu.Open(t);yield return new WaitForSecondsRealtime(.65f);menu.Choose(false);yield return new WaitForSecondsRealtime(1.6f);menu.Choose(false);menu.Close();yield return new WaitForSecondsRealtime(.15f);m.TakeMaterial(t.RequiredType);
 menu.Open(t);Check(menu.Choose(false),"Start assisted placement");yield return new WaitForSecondsRealtime(.15f);
 var placement=p.GetComponent<PlayerTilePlacement>();Check(placement.IsPlacing&&!menu.IsOpen,"Placement retains existing controls");
 placement.CancelPlacement();yield return new WaitForSecondsRealtime(.15f);
 Check(menu.IsOpen&&m.CarriedTile==t.RequiredType,"Placement cancellation retains tile");
 menu.Choose(false);yield return new WaitForSecondsRealtime(.15f);placement.Adjust(-placement.Offset,-placement.Yaw);Check(placement.TryConfirm(),"Alignment still places tile");yield return new WaitForSecondsRealtime(.7f);
 Check(p.Inspection.IsInspecting&&menu.IsOpen,"Placement returns to inspection with actions");
 Check(!menu.Choose(false),"Other repairs gate final validation");
 menu.Close();yield return new WaitForSecondsRealtime(.65f);
 Check(p.Controller.CanAcceptInput&&!p.Inspection.IsInspecting,"Closing inspection restores controls");
 Check(GameObject.Find("Visual Guidance")==null,"Level 2 also has no navigation markers");
 input.enabled=true;LastReport=string.Join("\n",lines)+"\nFailures: "+failed;Finished=true;Debug.Log(LastReport);Destroy(gameObject);
 }
 }
}