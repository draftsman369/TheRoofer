using UnityEngine;using UnityEngine.SceneManagement;using System.Collections;using System.Collections.Generic;using System.IO;
namespace TheRoofer.Tests{
 public sealed class InstructorEscortSmokeTest:MonoBehaviour{
 public static bool Finished;public static string Report;List<string> checks=new List<string>();int failed;
 void Check(bool value,string label){checks.Add((value?"PASS ":"FAIL ")+label);if(!value)failed++;}
 void Loaded(Scene s,LoadSceneMode mode){foreach(var i in Object.FindObjectsByType<InputReader>(FindObjectsSortMode.None))i.enabled=false;}
 IEnumerator Start(){Application.runInBackground=true;DontDestroyOnLoad(gameObject);Finished=false;SceneManager.sceneLoaded+=Loaded;SceneManager.LoadScene("Assets/Scenes/Tutorial.unity");yield return new WaitForSecondsRealtime(1);
 var coach=Object.FindFirstObjectByType<StormTutorialCoach>();var actor=coach.GetComponent<RooferCharacter>();coach.enabled=false;var p=Object.FindFirstObjectByType<PlayerInteractor>();p.GetComponent<CharacterController>().enabled=false;
 coach.transform.position=Vector3.zero;coach.transform.rotation=Quaternion.identity;Vector3 goal=Vector3.forward*10;
 coach.TickEscort(goal,Vector3.back*8,false,.02f);Check(coach.IsWaitingForPlayer&&coach.transform.position==Vector3.zero,"Stops when player falls behind");
 coach.TickEscort(goal,Vector3.back*3,false,.02f);Check(coach.IsWaitingForPlayer,"Wait threshold prevents start-stop jitter");
 coach.TickEscort(goal,Vector3.back*2,false,.02f);Check(!coach.IsWaitingForPlayer&&coach.transform.position==Vector3.zero,"Approach resumes but turns before moving");
 for(int i=0;i<90;i++)coach.TickEscort(goal,Vector3.back*2,false,.02f);
 Check(coach.transform.position.z>.2f&&Vector3.Dot(-coach.transform.forward,Vector3.forward)>.8f,"Walk faces travel direction");
 var position=coach.transform.position;coach.TickEscort(goal,position+Vector3.back*2,true,.5f);Check(coach.transform.position==position,"Interaction stops movement immediately");
 for(int i=0;i<400;i++)coach.TickEscort(goal,Vector3.back*2,false,.02f);
 Check(coach.IsWaitingForPlayer&&coach.transform.position.z<1.6f,"Does not walk out of following range");
 position=coach.transform.position;for(int i=0;i<120;i++)coach.TickEscort(goal,position+Vector3.back*2,false,.02f);
 Check(Vector3.Distance(position,coach.transform.position)>.1f,"Resumes after player catches up");
 coach.TickEscort(goal,coach.transform.position+Vector3.right*.5f,false,.02f);position=coach.transform.position;yield return null;yield return null;Check(!actor.animator.GetBool("Walking"),"Stationary instructor returns to idle");
 float deadline=Time.realtimeSinceStartup+3;while(!actor.animator.GetBool("Walking")&&Time.realtimeSinceStartup<deadline){coach.TickEscort(goal,coach.transform.position+Vector3.back*2,false,Time.deltaTime);yield return null;}
 Check(actor.animator.GetBool("Walking"),"Movement drives walking animation");
 var upper=actor.animator.GetBoneTransform(HumanBodyBones.RightUpperArm);Check(upper!=null&&actor.animator.isHuman,"Humanoid animation retains arm chain");
 Report=string.Join("\n",checks)+"\nFailures: "+failed;File.WriteAllText("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/instructor-escort-tests.txt",Report);Debug.Log(Report);Finished=true;Destroy(gameObject);
 }
 void OnDestroy(){SceneManager.sceneLoaded-=Loaded;}
 }
}