using UnityEngine;using UnityEngine.SceneManagement;using System.Collections;using System.Collections.Generic;using System.Linq;
namespace TheRoofer.Tests {
public sealed class TwoLevelSmokeTest:MonoBehaviour {
public static bool Finished;public static string LastReport="Not run";List<string> log=new List<string>();int failures;InputReader input;
void Check(bool ok,string text){log.Add((ok?"PASS ":"FAIL ")+text);if(!ok)failures++;}
IEnumerator Start(){DontDestroyOnLoad(gameObject);Application.runInBackground=true;Finished=false;var r=Run();while(true){bool more=false;object current=null;try{more=r.MoveNext();if(more)current=r.Current;}catch(System.Exception e){failures++;log.Add("EXCEPTION "+e);}if(!more)break;yield return current;}if(input)input.enabled=true;LastReport=string.Join("\n",log)+"\nFailures: "+failures;Finished=true;Debug.Log(LastReport);Destroy(gameObject);}
bool Use(PlayerInteractor p,Interactable target,Vector3 pos,Vector3 aim){var body=p.GetComponent<CharacterController>();body.enabled=false;p.transform.SetPositionAndRotation(pos,Quaternion.identity);body.enabled=true;p.GetComponentInChildren<Camera>().transform.LookAt(aim);Physics.SyncTransforms();Check(p.FindTarget()==target,"Ray reaches "+target.name);return p.TryInteract(p.FindTarget());}
void Mute(PlayerInteractor p){input=p.GetComponent<InputReader>();input.enabled=false;}
IEnumerator Inspect(PlayerInteractor p,Interactable t,Vector3 pos, bool confirm=true){Check(Use(p,t,pos,t.transform.position),"Inspect "+t.name);yield return new WaitForSecondsRealtime(.65f);p.Inspection.EndInspection(confirm);yield return new WaitForSecondsRealtime(.65f);}
IEnumerator Run(){
yield return null;var m=ObjectiveManager.Instance;var p=Object.FindFirstObjectByType<PlayerInteractor>();Mute(p);MissionHUD.Instance.DismissBriefing();yield return null;yield return null;if(m.Investigation!=null){m.Investigation.Record(LeakClue.Homeowner);m.Investigation.Record(LeakClue.Ceiling);m.Investigation.Record(LeakClue.Attic);}
foreach(var e in Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None))e.Interact(p);
m.CollectTools();m.ReachedRoof();var t=m.Repair;yield return Inspect(p,t,new Vector3(-1.65f,3.08f,6.06f));
t.Interact(p);Object.FindFirstObjectByType<ReplacementTilePickup>().Interact(p);t.Interact(p);
yield return Inspect(p,t,new Vector3(-1.65f,3.08f,6.06f));Check(m.Stage==MissionStage.Complete,"Tutorial completed before transition");m.ContinueMission();
yield return new WaitForSecondsRealtime(1);
m=ObjectiveManager.Instance;p=Object.FindFirstObjectByType<PlayerInteractor>();Mute(p);
Check(SceneManager.GetActiveScene().name=="Level02"&&!m.IsTutorial&&m.Repairs.Length==2,"Tutorial E transition loads separate leak investigation");
Check(m.Stage==MissionStage.Briefing&&m.Equipment.CollectedCount==0&&!m.ToolsCollected&&m.CarriedTile==null,"Level 2 starts fresh");
MissionHUD.Instance.DismissBriefing();yield return null;yield return null;if(m.Investigation!=null){m.Investigation.Record(LeakClue.Homeowner);m.Investigation.Record(LeakClue.Ceiling);m.Investigation.Record(LeakClue.Attic);}
var ladder=GameObject.Find("Ladder Access").GetComponent<RoofAccessPoint>();
foreach(var e in Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None))Check(Use(p,e,new Vector3(e.transform.position.x,.1f,-4.1f),e.transform.position),"Collect protection");
Check(m.Stage==MissionStage.Preparation&&!ladder.CanInteract(p,out _),"Equipment alone does not unlock ladder");
var stations=Object.FindObjectsByType<WorksiteStation>(FindObjectsSortMode.None);
var tools=stations.First(x=>x.Role==StationRole.Tools);var returns=stations.First(x=>x.Role==StationRole.MaterialReturn);var submit=stations.First(x=>x.Role==StationRole.Submission);
Check(Use(p,tools,new Vector3(1.7f,.1f,-3.2f),tools.transform.position),"Collect tools");Check(m.Stage==MissionStage.RoofAccess&&m.Prepared,"Tools and equipment unlock access");yield return null;var guidance=Object.FindFirstObjectByType<MissionGuidance>();Check(guidance==null&&GameObject.Find("Visual Guidance")==null,"No automatic waypoint guidance");
Check(Use(p,ladder,new Vector3(-2,.1f,.5f),new Vector3(-2,1.5f,2.3f)),"Climb extended worksite");yield return new WaitForSecondsRealtime(1);
Check(m.Stage==MissionStage.RoofInspection&&p.GetComponent<CharacterController>().isGrounded,"Arrive grounded");
var tasks=m.Repairs.OrderBy(x=>x.transform.position.z).ToArray();
for(int i=0;i<tasks.Length;i++){t=tasks[i];var pos=new Vector3(-1.65f,3.08f,t.transform.position.z);yield return Inspect(p,t,pos);Check(m.DiagnosedCount==i+1,"Independent diagnosis "+i);if(i<tasks.Length-1)Check(!t.CanInteract(p,out _),"Removal blocked before complete survey");}
Check(m.Stage==MissionStage.Repair,"All diagnoses unlock repairs");
var stocks=Object.FindObjectsByType<MaterialSupply>(FindObjectsSortMode.None);var correct=stocks.First(x=>x.Tile==tasks[0].RequiredType);var wrong=stocks.First(x=>x.Tile!=tasks[0].RequiredType);
tasks[0].Interact(p);yield return new WaitForSecondsRealtime(1);tasks[0].InspectSupport();
yield return Inspect(p,wrong,new Vector3(-1.55f,3.08f,wrong.transform.position.z));
Check(m.CarriedTile==wrong.Tile&&!tasks[0].CanInteract(p,out _),"Wrong profile cannot be installed");
Check(Use(p,wrong,new Vector3(-1.55f,3.08f,wrong.transform.position.z),wrong.transform.position)&&m.CarriedTile==null,"Return wrong profile");
var placement=p.GetComponent<PlayerTilePlacement>();
for(int i=0;i<tasks.Length;i++){t=tasks[i];if(t.State==RepairState.Inspected){t.Interact(p);yield return new WaitForSecondsRealtime(1);t.InspectSupport();}
if(!t.IsDisplaced)yield return Inspect(p,correct,new Vector3(-1.55f,3.08f,correct.transform.position.z));
Check(Use(p,t,new Vector3(-1.65f,3.08f,t.transform.position.z),t.transform.position),"Begin placement "+i);
Check(placement.IsPlacing&&p.Controller.InputBlocked&&!placement.TryConfirm(),"Misalignment blocks confirmation and movement");
var delta=placement.ScreenToRoof(new Vector2(.01f,0));var world=t.transform.right*delta.x+t.transform.forward*delta.y;Check(Vector3.Dot(world,p.GetComponentInChildren<Camera>().transform.right)>0 && Mathf.Abs(Vector3.Dot(world,p.GetComponentInChildren<Camera>().transform.up))<.002f,"Horizontal drag follows camera right");
Check(GameObject.Find("Placement Target")!=null,"Visible target frame exists");
if(i==0){yield return null;ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/improved-placement.png");yield return null;}
placement.CancelPlacement();yield return null;yield return null;
Check(t.State==RepairState.Removed&&m.CarriedTile==(t.IsDisplaced?null:correct.Tile)&&p.Controller.CanAcceptInput,"Canceled placement preserves tile and controls");Check(GameObject.Find("Placement Target")==null,"Cancel removes visual guide");
Check(p.TryInteract(t),"Reopen placement");placement.Adjust(-placement.Offset,-placement.Yaw);Check(placement.IsAligned&&placement.TryConfirm(),"Aligned placement accepted");yield return null;yield return null;
Check(t.State==RepairState.Installed&&m.CarriedTile==null,"Placement consumes one tile");if(i<tasks.Length-1)Check(!t.CanInteract(p,out _),"Final check waits for remaining repairs");}
Check(m.Stage==MissionStage.Validation,"All placements unlock checks");
yield return Inspect(p,correct,new Vector3(-1.55f,3.08f,correct.transform.position.z));
foreach(var task in tasks)yield return Inspect(p,task,new Vector3(-1.65f,3.08f,task.transform.position.z));
Check(m.Stage==MissionStage.Cleanup&&m.ValidatedCount==tasks.Length&&!m.SubmitJob(),"All final checks require cleanup");
var down=GameObject.Find("Return Access").GetComponent<RoofAccessPoint>();Check(Use(p,down,new Vector3(-2,3.08f,4),down.transform.position),"Return to ground");yield return new WaitForSecondsRealtime(1);
Check(Use(p,tools,new Vector3(1.7f,.1f,-3.2f),tools.transform.position)&&m.ToolsReturned,"Tools returned");Check(!submit.CanInteract(p,out _),"Unused tile prevents submission");
Check(Use(p,returns,new Vector3(4.7f,.1f,-4),returns.transform.position)&&m.CarriedTile==null,"Return unused material");
Check(m.Stage==MissionStage.Handover&&m.CompleteHandover()&&m.Stage==MissionStage.Complete,"Customer handover completes worksite");
m.ReplayTutorial();yield return new WaitForSecondsRealtime(1);
m=ObjectiveManager.Instance;Check(m.IsTutorial&&m.Stage==MissionStage.Briefing&&m.Equipment.CollectedCount==0,"Replay tutorial resets mission");
}
void OnDestroy(){if(input)input.enabled=true;}
}
}