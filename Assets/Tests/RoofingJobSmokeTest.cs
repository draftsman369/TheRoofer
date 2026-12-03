using UnityEngine;using UnityEngine.SceneManagement;using System.Collections;using System.Collections.Generic;using System.Linq;using System.IO;
namespace TheRoofer.Tests {
public sealed class RoofingJobSmokeTest:MonoBehaviour{
public static bool Finished;public static string Report="";List<string> checks=new List<string>();int failures;PlayerInteractor p;ObjectiveManager m;
void Check(bool ok,string label){checks.Add((ok?"PASS ":"FAIL ")+label);if(!ok)failures++;}
void AimAt(Vector3 target){var cam=p.GetComponentInChildren<Camera>();cam.transform.LookAt(target);var angles=cam.transform.eulerAngles;p.transform.rotation=Quaternion.Euler(0,angles.y,0);float pitch=Mathf.DeltaAngle(0,angles.x);cam.transform.localRotation=Quaternion.Euler(pitch,0,0);typeof(PlayerLook).GetField("pitch",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(p.GetComponent<PlayerLook>(),pitch);}
void Aim(RepairTask t){var c=p.GetComponent<CharacterController>();c.enabled=false;p.transform.position=new Vector3(-1.8f,3.08f,t.transform.position.z);c.enabled=true;AimAt(t.transform.position);Physics.SyncTransforms();}
IEnumerator Start(){DontDestroyOnLoad(gameObject);Application.runInBackground=true;Finished=false;var run=Run();while(true){bool more=false;object current=null;try{more=run.MoveNext();if(more)current=run.Current;}catch(System.Exception e){checks.Add("EXCEPTION "+e);failures++;}if(!more)break;yield return current;}Report=string.Join("\n",checks)+"\nFailures: "+failures;Finished=true;File.WriteAllText("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/roofing-job-tests.txt",Report);Debug.Log(Report);Destroy(gameObject);}
IEnumerator Run(){
SceneManager.LoadScene("Assets/Scenes/Level02.unity");yield return new WaitForSecondsRealtime(1);m=ObjectiveManager.Instance;p=Object.FindFirstObjectByType<PlayerInteractor>();p.GetComponent<InputReader>().enabled=false;
MissionHUD.Instance.DismissBriefing();yield return null;yield return null;
Check(m.Repairs.Length==2&&m.Repairs.Count(t=>t.IsDisplaced)==1,"Scenario contains cracked and displaced faults");
Check(!m.CompleteHandover()&&!m.SubmitJob(),"Cannot finish before repairs");
m.Investigation.Record(LeakClue.Homeowner);m.Investigation.Record(LeakClue.Ceiling);m.Investigation.Record(LeakClue.Attic);
foreach(var gear in Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None))gear.Interact(p);m.CollectTools();m.ReachedRoof();
var cracked=m.Repairs.First(t=>!t.IsDisplaced);var shifted=m.Repairs.First(t=>t.IsDisplaced);var menu=p.GetComponent<TileActionMenu>();var placement=p.GetComponent<PlayerTilePlacement>();
Check(!cracked.InspectSupport()&&!shifted.InstallAlignedTile(),"Support and placement cannot skip removal");
Aim(cracked);Check(p.FindTarget()==cracked&&menu.Open(cracked),"Cracked tile is reachable and opens inspection");yield return new WaitForSecondsRealtime(.65f);
Check(menu.Choose(false)&&cracked.State==RepairState.Inspected,"Crack diagnosis confirmed in inspection");Check(!menu.Choose(false),"Cannot remove before complete roof survey");menu.Close();yield return new WaitForSecondsRealtime(.65f);
Aim(shifted);Check(p.FindTarget()==shifted&&menu.Open(shifted),"Displaced tile is reachable and opens inspection");yield return new WaitForSecondsRealtime(.65f);menu.Choose(false);
Check(m.Stage==MissionStage.Repair&&shifted.IsDisplaced,"Both diagnoses unlock distinct treatments");
var wrong=Object.FindObjectsByType<MaterialSupply>(FindObjectsSortMode.None).First(x=>x.Tile!=cracked.RequiredType).Tile;m.TakeMaterial(wrong);
Check(menu.Choose(false),"Same inspection bar starts lifting original tile");yield return new WaitForSecondsRealtime(.7f);
Check(shifted.IsWorking&&p.Controller.InputBlocked&&GameObject.Find("Outil de dégagement")!=null,"Tool action is visible and owns movement lock");
ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/roofing-tool-action.png");yield return null;yield return new WaitForSecondsRealtime(.85f);
Check(shifted.State==RepairState.Removed&&menu.IsOpen&&!shifted.IsWorking,"Tool action returns to same tile action bar");
Check(!shifted.InstallAlignedTile()&&!placement.BeginPlacement(shifted),"Support examination is required before fitting");
ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/roofing-exposed-support.png");yield return null;
Check(menu.Choose(false)&&shifted.SupportInspected,"Examine exposed support without selecting tile again");
Check(menu.Choose(false),"Repose can start while carrying unrelated spare");yield return new WaitForSecondsRealtime(.2f);
Check(placement.IsPlacing&&!placement.TryConfirm(),"Reused tile must be aligned");
placement.CancelPlacement();yield return new WaitForSecondsRealtime(.2f);Check(menu.IsOpen&&shifted.SupportInspected&&shifted.State==RepairState.Removed&&m.CarriedTile==wrong,"Cancel preserves original tile, support check and spare inventory");
menu.Choose(false);yield return new WaitForSecondsRealtime(.2f);placement.Adjust(-placement.Offset,-placement.Yaw);Check(placement.TryConfirm(),"Original tile accepts correct alignment");yield return new WaitForSecondsRealtime(.8f);
Check(shifted.State==RepairState.Installed&&m.CarriedTile==wrong,"Repositioning consumes no stock tile");Check(!menu.Choose(false),"Final control waits for other repair");
menu.Close();yield return new WaitForSecondsRealtime(.65f);m.ReturnMaterial();
Aim(cracked);menu.Open(cracked);yield return new WaitForSecondsRealtime(.65f);menu.Choose(false);yield return new WaitForSecondsRealtime(1.6f);
Check(cracked.State==RepairState.Removed&&cracked.NeedsSupportInspection,"Cracked tile removal exposes support");menu.Choose(false);
Check(cracked.SupportInspected&&!menu.Choose(false),"Replacement requires a new tile after support check");
m.TakeMaterial(wrong);Check(!menu.Choose(false),"Wrong tile profile rejected");m.ReturnMaterial();m.TakeMaterial(cracked.RequiredType);yield return null;
menu.Choose(false);yield return new WaitForSecondsRealtime(.2f);Check(placement.IsPlacing,"Replacement uses existing drag and wheel fitting");placement.Adjust(-placement.Offset,-placement.Yaw);Check(placement.TryConfirm(),"Matching new tile fits");yield return new WaitForSecondsRealtime(.8f);
Check(m.Stage==MissionStage.Validation&&m.CarriedTile==null,"Replacement consumes exactly one new tile and unlocks final checks");
Check(!m.ReturnTools(),"Tools cannot be returned before final checks");
menu.Choose(false);yield return new WaitForSecondsRealtime(.7f);Check(cracked.State==RepairState.Validated&&m.Stage==MissionStage.Validation,"One final check does not finish job");
Aim(shifted);menu.Open(shifted);yield return new WaitForSecondsRealtime(.65f);
m.TakeMaterial(cracked.RequiredType);menu.Choose(false);yield return new WaitForSecondsRealtime(.7f);
Check(m.Stage==MissionStage.Cleanup&&m.ValidatedCount==2,"Both repairs checked before cleanup");
m.ReturnTools();Check(m.Stage==MissionStage.Cleanup&&!m.CompleteHandover(),"Unused material still blocks handover");m.ReturnMaterial();
Check(m.Stage==MissionStage.Handover&&!m.SubmitJob(),"Cleanup leads to customer instead of automatic completion");
Check(m.HandoverSummary.Contains("1 tuile remplacée")&&m.HandoverSummary.Contains("1 tuile remise en place"),"Report reflects replacement versus reuse");
var down=GameObject.Find("Return Access").GetComponent<RoofAccessPoint>();down.Interact(p);yield return new WaitForSecondsRealtime(1);
Check(p.transform.position.y<1&&m.Stage==MissionStage.Handover,"Can descend for customer handover after returning tools");
var owner=Object.FindObjectsByType<ScenarioEvidence>(FindObjectsSortMode.None).First(x=>x.clue==LeakClue.Homeowner);
var cc=p.GetComponent<CharacterController>();cc.enabled=false;p.transform.position=new Vector3(4.25f,.1f,.65f);cc.enabled=true;AimAt(owner.transform.position+Vector3.up*1.4f);Physics.SyncTransforms();yield return null;
Check(p.FindTarget()==owner&&p.TryInteract(owner),"Homeowner offers handover through normal interaction");
var panel=p.GetComponent<ObservationPanel>();yield return new WaitForSecondsRealtime(.3f);ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/roofing-customer-handover.png");yield return null;
panel.Close(false);Check(m.Stage==MissionStage.Handover&&!p.Controller.InputBlocked,"Cancel handover preserves job and releases movement");yield return null;yield return null;owner.Interact(p);panel.Close(true);
Check(m.Stage==MissionStage.Complete&&p.Controller.InputBlocked,"Confirmed customer report completes job and preserves completion lock");
Check(!m.CompleteHandover(),"Handover cannot complete twice");
SceneManager.LoadScene("Assets/Scenes/Level02.unity");yield return new WaitForSecondsRealtime(1);Check(ObjectiveManager.Instance.Repairs.All(t=>t.State==RepairState.Damaged&&!t.SupportInspected&&!t.IsWorking),"Replay resets both repair paths");
}
}
}