using UnityEngine;using System.Collections;using System.Collections.Generic;using UnityEngine.SceneManagement;using System.Linq;using System.IO;
namespace TheRoofer.Tests{
public sealed class SupervisorGestureSmokeTest:MonoBehaviour{
public static bool Finished;public static string Report="";List<string> lines=new List<string>();int failures;
void Check(bool ok,string text){lines.Add((ok?"PASS ":"FAIL ")+text);if(!ok)failures++;}
IEnumerator Start(){
DontDestroyOnLoad(gameObject);Application.runInBackground=true;Finished=false;
SceneManager.LoadScene("Assets/Scenes/Tutorial.unity");yield return new WaitForSecondsRealtime(1);
var p=Object.FindFirstObjectByType<PlayerInteractor>();p.GetComponent<InputReader>().enabled=false;
MissionHUD.Instance.DismissBriefing();yield return null;yield return null;
var coach=Object.FindFirstObjectByType<TutorialSupervisor>();var npc=coach.GetComponent<SupervisorNPC>();var joint=coach.transform.Find("Right shoulder");
Check(joint!=null&&joint.parent==coach.transform,"Arm rotates from shoulder pivot");
var arm=joint.Find("Bras");var hand=joint.Find("Main");
Check(arm!=null&&hand!=null&&hand.parent==arm.parent,"Hand and arm share the same pivot");
float error=0,shoulderError=0;bool pointed=false,relaxed=false;
float until=Time.unscaledTime+3.4f;
while(Time.unscaledTime<until){
 error=Mathf.Max(error,Vector3.Distance(hand.position,arm.TransformPoint(Vector3.down)));
 shoulderError=Mathf.Max(shoulderError,Vector3.Distance(joint.position,arm.TransformPoint(Vector3.up)));
 pointed|=coach.IsPointing;relaxed|=!coach.IsPointing;yield return null;
}
Check(error<.001f&&shoulderError<.001f,"Wrist and shoulder remain attached throughout gesture");
Check(pointed&&relaxed,"Supervisor points briefly then relaxes");
Check(coach.CurrentMessage.Contains("on s'équipe"),"Opening line is conversational");
var glove=Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None).First(e=>e.EquipmentId=="Helmet");glove.Interact(p);yield return null;yield return null;
Check(coach.IsPointing&&coach.CurrentMessage.Contains("juste à côté"),"New lesson triggers gesture and natural acknowledgement");
npc.Interact(p);yield return new WaitForSecondsRealtime(.7f);
Check(!coach.IsPointing&&Quaternion.Angle(joint.localRotation,Quaternion.identity)<6,"Speaking to player relaxes pointing arm");
Check(Vector3.Distance(hand.position,arm.TransformPoint(Vector3.down))<.001f,"Hand remains attached while relaxing");
npc.Close();yield return null;yield return null;
coach.enabled=false;
Check(Quaternion.Angle(joint.localRotation,Quaternion.identity)<.01f&&Vector3.Distance(hand.position,arm.TransformPoint(Vector3.down))<.001f,"Disabling coaching restores a connected rest pose");
p.GetComponent<InputReader>().enabled=true;
Report=string.Join("\n",lines)+"\nFailures: "+failures;Finished=true;File.WriteAllText("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/supervisor-gesture-tests.txt",Report);Debug.Log(Report);Destroy(gameObject);
}
}
}