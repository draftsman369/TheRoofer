using UnityEngine;using UnityEngine.SceneManagement;using System.Collections;using System.Collections.Generic;using System.Linq;using System.IO;
namespace TheRoofer.Tests{
public sealed class StormTutorialSmokeTest:MonoBehaviour{
public static bool Finished;public static string Report;List<string> checks=new List<string>();int failures;PlayerInteractor p;ObjectiveManager m;TileToolWork tool;Transform site;
void Check(bool ok,string s){checks.Add((ok?"PASS ":"FAIL ")+s);if(!ok)failures++;}
void Loaded(Scene s,LoadSceneMode mode){foreach(var x in Object.FindObjectsByType<InputReader>(FindObjectsSortMode.None))x.enabled=false;}
void Aim(RepairTask t){var cc=p.GetComponent<CharacterController>();cc.enabled=false;var q=site.InverseTransformPoint(t.transform.position);p.transform.position=site.TransformPoint(new Vector3(-1.8f,3.08f,q.z));cc.enabled=true;var cam=p.GetComponentInChildren<Camera>();cam.transform.LookAt(t.transform.position);var a=cam.transform.eulerAngles;p.transform.rotation=Quaternion.Euler(0,a.y,0);float pitch=Mathf.DeltaAngle(0,a.x);cam.transform.localRotation=Quaternion.Euler(pitch,0,0);typeof(PlayerLook).GetField("pitch",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(p.GetComponent<PlayerLook>(),pitch);Physics.SyncTransforms();}
void Move(Vector2 q){tool.Stroke(q-tool.Pointer,false);}
void Lift(){tool.Select(1);Move(new Vector2(0,-.35f));for(int i=0;i<20&&tool.IsActive;i++)tool.Stroke(new Vector2(i%2==0?.08f:-.08f,0),true);}
void Brush(){tool.Select(2);for(int j=0;j<3&&tool.IsActive;j++){Move(new Vector2((j-1)*.22f,0));for(int i=0;i<20&&tool.IsActive;i++)tool.Stroke(new Vector2(0,i%2==0?.08f:-.08f),true);}}
IEnumerator Start(){DontDestroyOnLoad(gameObject);Finished=false;SceneManager.sceneLoaded+=Loaded;var run=Run();while(true){bool more=false;object current=null;try{more=run.MoveNext();if(more)current=run.Current;}catch(System.Exception e){checks.Add("EXCEPTION "+e);failures++;}if(!more)break;yield return current;}Report=string.Join("\n",checks)+"\nFailures: "+failures;File.WriteAllText("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/storm-tutorial-tests.txt",Report);Debug.Log(Report);Finished=true;Destroy(gameObject);}
void OnDestroy(){SceneManager.sceneLoaded-=Loaded;}
IEnumerator Run(){
SceneManager.LoadScene("Assets/Scenes/Tutorial.unity");yield return new WaitForSecondsRealtime(1);
m=ObjectiveManager.Instance;p=Object.FindFirstObjectByType<PlayerInteractor>();tool=p.GetComponent<TileToolWork>();site=new GameObject("Test coordinate frame").transform;var coach=Object.FindFirstObjectByType<StormTutorialCoach>();Check(coach!=null&&m.Level.guidedStorm,"Guided storm tutorial enabled");
Check(m.Level.handsOnTools&&m.Repairs.Length==2,"City uses storm scenario with manual tools and two tile faults");
Check(Object.FindFirstObjectByType<CityRoofJob>()==null,"Flat roof job is inactive");
MissionHUD.Instance.DismissBriefing();yield return null;yield return null;
Check(!m.CompleteHandover(),"Cannot complete before intervention");
Check(coach.Lesson=="Écouter","Instructor begins with client report");
m.Investigation.Record(LeakClue.Homeowner);yield return null;yield return null;Check(coach.Lesson=="Observer la chambre","Instructor leads to bedroom");
GameObject.Find("Entrée maison").GetComponent<InteriorAccess>().Interact(p);yield return new WaitForSecondsRealtime(.6f);Check(coach.transform.position.x>90&&coach.transform.position.x<106,"Instructor accompanies player inside");
m.Investigation.Record(LeakClue.Ceiling);yield return null;yield return null;Check(coach.Lesson=="Chercher l’origine","Instructor follows attic clue");
GameObject.Find("Accès combles").GetComponent<InteriorAccess>().Interact(p);yield return new WaitForSecondsRealtime(.6f);Check(coach.transform.position.x>106,"Instructor joins attic");
m.Investigation.Record(LeakClue.Attic);yield return null;yield return null;Check(coach.Lesson=="Retourner dans la cour","Investigation leads back to preparation");
GameObject.Find("Retour chambre").GetComponent<InteriorAccess>().Interact(p);yield return new WaitForSecondsRealtime(.5f);GameObject.Find("Sortie chambre").GetComponent<InteriorAccess>().Interact(p);yield return new WaitForSecondsRealtime(.5f);Check(coach.Lesson=="S’équiper","Instructor teaches equipment");
foreach(var x in Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None))x.Interact(p);m.CollectTools();m.ReachedRoof();
var menu=p.GetComponent<TileActionMenu>();var placement=p.GetComponent<PlayerTilePlacement>();
foreach(var t in m.Repairs){Aim(t);Check(p.FindTarget()==t&&menu.Open(t),"Tile reachable on city roof");yield return new WaitForSecondsRealtime(.7f);Check(menu.Choose(false),"Diagnosis from inspection");menu.Close();yield return new WaitForSecondsRealtime(.7f);}
Check(m.Stage==MissionStage.Repair,"Survey unlocks repair");
foreach(var t in m.Repairs){
Aim(t);menu.Open(t);yield return new WaitForSecondsRealtime(.7f);menu.Choose(false);yield return new WaitForSecondsRealtime(.8f);
Check(tool.IsActive&&p.Controller.InputBlocked,"Tool mode locks movement");
tool.Select(2);yield return null;yield return null;Check(coach.Message.Contains("touche 2"),"Instructor teaches lifter selection");tool.Stroke(new Vector2(.08f,0),true);Check(tool.Progress==0,"Wrong tool cannot lift");
tool.Select(1);yield return null;yield return null;Check(coach.Message.Contains("Maintenez le clic"),"Instructor teaches lifter gesture");tool.Stroke(Vector2.zero,true);Check(tool.Progress==0,"Holding still makes no progress");
Move(new Vector2(.4f,.2f));tool.Stroke(new Vector2(0,.05f),true);Check(tool.Progress==0,"Missing tile edge makes no progress");
Move(new Vector2(0,-.35f));tool.Stroke(new Vector2(.08f,0),true);float partial=tool.Progress;tool.Close();yield return null;yield return null;
Check(!p.Controller.InputBlocked&&!menu.IsOpen&&t.State==RepairState.Inspected,"Cancel releases controls without removing tile");
Check(tool.Begin(t,false)&&Mathf.Abs(tool.Progress-partial)<.001f,"Resume preserves partial tool work");Lift();yield return null;
Check(t.State==RepairState.Removed&&t.NeedsSupportInspection,"Manual lifter removes tile and exposes support");
Check(menu.Open(t),"Reopen support");yield return null;menu.Choose(false);yield return new WaitForSecondsRealtime(.2f);
Check(tool.IsActive&&!t.SupportInspected,"Support requires brush work");yield return null;Check(coach.Message.Contains("touche 3"),"Instructor teaches brush selection");
tool.Select(2);Move(new Vector2(0,0));tool.Stroke(new Vector2(0,.08f),true);
ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/storm-tutorial-brush.png");yield return null;
Brush();yield return null;yield return null;
Check(t.SupportInspected&&menu.IsOpen,"Brushing returns to tile controls");
if(!t.IsDisplaced){Check(!menu.Choose(false),"Cracked tile needs replacement stock");m.TakeMaterial(t.RequiredType);yield return null;}
menu.Choose(false);yield return new WaitForSecondsRealtime(.25f);Check(placement.IsPlacing&&!placement.TryConfirm(),"Placement still requires alignment");placement.Adjust(-placement.Offset,-placement.Yaw);Check(placement.TryConfirm(),"Aligned tile installs");yield return new WaitForSecondsRealtime(.8f);menu.Close();yield return new WaitForSecondsRealtime(.7f);
}
Check(m.Stage==MissionStage.Validation&&m.CarriedTile==null,"Both repairs installed, replacement consumed");
foreach(var t in m.Repairs){Aim(t);menu.Open(t);yield return new WaitForSecondsRealtime(.7f);menu.Choose(false);yield return new WaitForSecondsRealtime(.7f);}
Check(m.Stage==MissionStage.Cleanup&&coach.Lesson=="Ranger","Instructor teaches cleanup");m.ReturnTools();m.ReturnMaterial();Check(m.Stage==MissionStage.Handover,"Cleanup unlocks client report");yield return null;yield return null;Check(coach.Lesson=="Rendre compte","Instructor teaches client handover");Check(m.CompleteHandover()&&m.Stage==MissionStage.Complete,"Client handover completes storm intervention");m.ContinueMission();yield return new WaitForSecondsRealtime(1);Check(SceneManager.GetActiveScene().name=="CityRooferDemo"&&Object.FindFirstObjectByType<StormTutorialCoach>()==null,"Tutorial continues to independent city job");
}
}}