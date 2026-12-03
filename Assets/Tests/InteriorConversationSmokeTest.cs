using UnityEngine;using UnityEngine.SceneManagement;using System.Collections;using System.Collections.Generic;using System.Linq;using System.IO;
namespace TheRoofer.Tests{public sealed class InteriorConversationSmokeTest:MonoBehaviour{
public static bool Finished;public static string Report;List<string> checks=new List<string>();int errors;
void Check(bool x,string msg){checks.Add((x?"PASS ":"FAIL ")+msg);if(!x)errors++;}
void Loaded(Scene s,LoadSceneMode mode){foreach(var i in Object.FindObjectsByType<InputReader>(FindObjectsSortMode.None))i.enabled=false;}
void Place(PlayerInteractor p,Vector3 at){var c=p.GetComponent<CharacterController>();c.enabled=false;p.transform.position=at;c.enabled=true;}
IEnumerator Start(){DontDestroyOnLoad(gameObject);Finished=false;SceneManager.sceneLoaded+=Loaded;foreach(var scene in new[]{"CityRooferDemo","Level02","Tutorial"}){
SceneManager.LoadScene("Assets/Scenes/"+scene+".unity");yield return new WaitForSecondsRealtime(1);
var p=Object.FindFirstObjectByType<PlayerInteractor>();var m=ObjectiveManager.Instance;MissionHUD.Instance.DismissBriefing();yield return null;
var n=Object.FindFirstObjectByType<SupervisorNPC>();var a=n.GetComponent<RooferCharacter>();Place(p,n.transform.position+Vector3.right*2);n.Interact(p);yield return new WaitForSecondsRealtime(1);
var d=p.transform.position-n.transform.position;d.y=0;Check(n.IsTalking&&Vector3.Dot(a.animator.transform.forward,d.normalized)>.95f,scene+": supervisor faces listener");Check(!a.animator.GetBool("Walking"),scene+": talking stays idle");n.Close();Check(!a.IsConversing,scene+": supervisor clears listener on close");
var owner=Object.FindObjectsByType<ScenarioEvidence>(FindObjectsSortMode.None).First(x=>x.clue==LeakClue.Homeowner);a=owner.GetComponent<RooferCharacter>();Place(p,owner.transform.position+Vector3.left*2);owner.Interact(p);yield return new WaitForSecondsRealtime(1);d=p.transform.position-owner.transform.position;d.y=0;Check(a.IsConversing&&Vector3.Dot(a.animator.transform.forward,d.normalized)>.95f,scene+": homeowner faces listener");
p.GetComponent<ObservationPanel>().Close(false);yield return null;yield return null;Check(!a.IsConversing&&!p.Controller.InputBlocked,scene+": canceled conversation releases listener and input");
m.Investigation.Record(LeakClue.Homeowner);
var entry=GameObject.Find("Entrée maison").GetComponent<InteriorAccess>();entry.Interact(p);yield return new WaitForSecondsRealtime(.6f);Check(Vector3.Distance(p.transform.position,entry.destination.position)<.4f,scene+": bedroom arrival");
Check(Mathf.Abs(Mathf.DeltaAngle(0,p.GetComponentInChildren<Camera>().transform.localEulerAngles.x))<.1f,scene+": level arrival view");
foreach(var access in Object.FindObjectsByType<InteriorAccess>(FindObjectsSortMode.None)){Check(Physics.Raycast(access.destination.position+Vector3.up*.4f,Vector3.down,out var floor,1),scene+": "+access.name+" arrival floor");}
var loft=GameObject.Find("Accès combles").GetComponent<InteriorAccess>();var origin=loft.transform.position-loft.transform.forward*1.3f;Physics.SyncTransforms();Check(Physics.Raycast(origin,loft.transform.forward,out var hit,2)&&hit.collider.GetComponentInParent<InteriorAccess>()==loft,scene+": attic door accessible from room");
m.Investigation.Record(LeakClue.Ceiling);loft.Interact(p);yield return new WaitForSecondsRealtime(.6f);Check(Vector3.Distance(p.transform.position,loft.destination.position)<.4f,scene+": attic arrival");
var sign=GameObject.Find("COMBLES");Check(Vector3.Distance(sign.transform.position,loft.transform.position)<2,scene+": room label stays beside door");
}
Report=string.Join("\n",checks)+"\nFailures: "+errors;File.WriteAllText("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/interior-conversation-tests.txt",Report);Finished=true;Debug.Log(Report);Destroy(gameObject);}
void OnDestroy(){SceneManager.sceneLoaded-=Loaded;}
}}