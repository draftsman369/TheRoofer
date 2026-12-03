using UnityEngine;using UnityEngine.SceneManagement;using System.Collections;using System.Collections.Generic;using System.Linq;using System.IO;
namespace TheRoofer.Tests {
public sealed class LeakScenarioSmokeTest:MonoBehaviour {
public static bool Finished;public static string Report="";List<string> checks=new List<string>();int failed;PlayerInteractor p;
void Check(bool ok,string label){checks.Add((ok?"PASS ":"FAIL ")+label);if(!ok)failed++;}
void Aim(Vector3 feet,Vector3 target){var cc=p.GetComponent<CharacterController>();cc.enabled=false;p.transform.position=feet;cc.enabled=true;p.GetComponentInChildren<Camera>().transform.LookAt(target);Physics.SyncTransforms();}
ScenarioEvidence Clue(LeakClue type)=>Object.FindObjectsByType<ScenarioEvidence>(FindObjectsSortMode.None).First(e=>e.clue==type);
IEnumerator Start(){DontDestroyOnLoad(gameObject);Finished=false;Application.runInBackground=true;SceneManager.LoadScene("Assets/Scenes/Level02.unity");yield return new WaitForSecondsRealtime(1);
p=Object.FindFirstObjectByType<PlayerInteractor>();p.GetComponent<InputReader>().enabled=false;var m=ObjectiveManager.Instance;var leak=m.Investigation;
Check(leak!=null&&m.Repairs.Length==2,"Main scene has investigation and two authored roof faults");
Check(!leak.Record(LeakClue.Homeowner),"Briefing blocks evidence progression");
MissionHUD.Instance.DismissBriefing();yield return null;yield return null;
var door=GameObject.Find("Entrée maison").GetComponent<InteriorAccess>();var ladder=GameObject.Find("Ladder Access").GetComponent<RoofAccessPoint>();
Check(!door.CanInteract(p,out _),"Homeowner introduces access");
Check(!leak.Record(LeakClue.Attic),"Attic cannot skip earlier evidence");
foreach(var g in Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None))g.Interact(p);
m.CollectTools();Check(m.Prepared&&m.Stage==MissionStage.Preparation&&!ladder.CanInteract(p,out _),"Early equipment pickup cannot bypass investigation");
var owner=Clue(LeakClue.Homeowner);Aim(new Vector3(4.25f,.1f,.65f),owner.transform.position+Vector3.up*1.4f);
Check(p.FindTarget()==owner,"Homeowner reachable by interaction ray");p.TryInteract(owner);
var panel=p.GetComponent<ObservationPanel>();Check(panel!=null&&panel.IsOpen&&p.Controller.InputBlocked,"Conversation opens and locks movement");
yield return new WaitForSecondsRealtime(.3f);ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/leak-homeowner.png");yield return null;
panel.Close(false);Check(!leak.CustomerHeard&&!p.Controller.InputBlocked,"Cancel does not record conversation and restores movement");yield return null;yield return null;
owner.Interact(p);panel.Close(true);Check(leak.CustomerHeard&&door.CanInteract(p,out _),"Confirmed complaint unlocks entry");yield return null;yield return null;
Aim(new Vector3(3,.1f,2.1f),door.transform.position);Check(p.FindTarget()==door,"House door is reachable");door.Interact(p);yield return new WaitForSecondsRealtime(.5f);
Check(p.transform.position.x>95&&!p.Controller.InputBlocked,"Door transitions into bedroom and restores control");
var ceiling=Clue(LeakClue.Ceiling);Aim(new Vector3(100.2f,.1f,.2f),ceiling.transform.position);Check(p.FindTarget()==ceiling,"Ceiling stain can be inspected from floor beside bed");ceiling.Interact(p);yield return new WaitForSecondsRealtime(.3f);
ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/leak-bedroom.png");yield return null;
panel.Close(false);Check(!leak.CeilingSeen,"Canceled stain inspection does not advance");ceiling.Interact(p);panel.Close(true);Check(leak.CeilingSeen&&!leak.ReadyForRoof,"Ceiling points investigation to attic");
var toAttic=GameObject.Find("Accès combles").GetComponent<InteriorAccess>();Aim(new Vector3(101.2f,.1f,0),toAttic.transform.position);Check(p.FindTarget()==toAttic,"Attic access is reachable");toAttic.Interact(p);yield return new WaitForSecondsRealtime(.5f);
Check(p.transform.position.x>108,"Attic transfer succeeds");var damp=Clue(LeakClue.Attic);Aim(new Vector3(110.7f,.1f,.8f),damp.transform.position);Check(p.FindTarget()==damp,"Damp trace is reachable");damp.Interact(p);yield return new WaitForSecondsRealtime(.3f);
ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/leak-attic.png");yield return null;
panel.Close(true);Check(leak.ReadyForRoof&&m.Stage==MissionStage.RoofAccess,"Interior evidence plus preparation unlock roof stage");
GameObject.Find("Retour chambre").GetComponent<InteriorAccess>().Interact(p);yield return new WaitForSecondsRealtime(.5f);
GameObject.Find("Sortie chambre").GetComponent<InteriorAccess>().Interact(p);yield return new WaitForSecondsRealtime(.5f);
Check(p.transform.position.x<10&&p.transform.position.y<1,"Return route leads back to courtyard");
ladder.Interact(p);yield return new WaitForSecondsRealtime(1);Check(m.Stage==MissionStage.RoofInspection,"Existing ladder enters roof investigation");
var wear=Clue(LeakClue.SurfaceWear);Aim(new Vector3(-2,3.1f,wear.transform.position.z),wear.transform.position);Check(p.FindTarget()==wear,"Cosmetic tile is reachable");wear.Interact(p);panel.Close(true);
Check(m.DiagnosedCount==0&&m.Stage==MissionStage.RoofInspection,"Cosmetic wear does not count as a fault or offer removal");
var menu=p.GetComponent<TileActionMenu>();Check(menu.Open(m.Repair),"Source tile opens default inspection");yield return new WaitForSecondsRealtime(.65f);menu.Close();yield return new WaitForSecondsRealtime(.65f);Check(m.DiagnosedCount==0,"Canceled roof inspection does not diagnose");
menu.Open(m.Repair);yield return new WaitForSecondsRealtime(.65f);menu.Choose(false);foreach(var task in m.Repairs)if(task!=m.Repair)task.ConfirmDiagnosis();Check(m.Stage==MissionStage.Repair,"Roof survey unlocks repair");
menu.Close();yield return new WaitForSecondsRealtime(.65f);foreach(var task in m.Repairs){task.Interact(p);yield return new WaitForSecondsRealtime(1);task.InspectSupport();if(!task.IsDisplaced)m.TakeMaterial(task.RequiredType);Check(task.InstallAlignedTile(),"Repair fitted");}Check(m.Stage==MissionStage.Validation,"Repair flow reaches final check");
foreach(var task in m.Repairs)task.ConfirmVisualCheck();Check(m.Stage==MissionStage.Cleanup,"Final check reaches cleanup");Check(!m.SubmitJob(),"Tools must be returned before completion");m.ReturnTools();Check(m.CompleteHandover()&&m.Stage==MissionStage.Complete,"Scenario remains completable");
SceneManager.LoadScene("Assets/Scenes/Level02.unity");yield return new WaitForSecondsRealtime(1);Check(!ObjectiveManager.Instance.Investigation.CustomerHeard,"Reload resets investigation");
SceneManager.LoadScene("Assets/Scenes/Tutorial.unity");yield return new WaitForSecondsRealtime(1);Check(ObjectiveManager.Instance.Investigation==null&&ObjectiveManager.Instance.InvestigationComplete,"Tutorial has no investigation gate");
Report=string.Join("\n",checks)+"\nFailures: "+failed;Finished=true;File.WriteAllText("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/leak-scenario-tests.txt",Report);Debug.Log(Report);Destroy(gameObject);
}
}
}