using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.InputSystem.LowLevel;using UnityEngine.SceneManagement;using System.Collections;using System.IO;
namespace TheRoofer.Tests{
public sealed class KeyboardControlSmokeTest:MonoBehaviour{
public static string Report="Running";public static bool Finished;
IEnumerator Start(){
DontDestroyOnLoad(gameObject);Application.runInBackground=true;Finished=false;
if(SceneManager.GetActiveScene().name!="Tutorial"){SceneManager.LoadScene("Assets/Scenes/Tutorial.unity");yield return new WaitForSecondsRealtime(1);}
yield return null;
var p=Object.FindFirstObjectByType<PlayerInteractor>();MissionHUD.Instance.DismissBriefing();yield return null;yield return null;
var item=GameObject.Find("Inspectable Roof Tile");
bool began=p.Inspection.BeginInspectionCopy(item,"Tuile","",ok=>{});
yield return new WaitForSecondsRealtime(.7f);
var preview=GameObject.Find("Inspection Preview");bool rotated=false;
if(preview!=null&&Mouse.current!=null){
var before=preview.transform.rotation;
InputSystem.QueueStateEvent(Mouse.current,new MouseState{delta=new Vector2(80,0)});
yield return null;yield return null;
rotated=Quaternion.Angle(before,preview.transform.rotation)>1&&!Mouse.current.leftButton.isPressed;
}
p.Inspection.EndInspection(false);yield return new WaitForSecondsRealtime(.7f);
var npc=Object.FindFirstObjectByType<SupervisorNPC>();npc.Interact(p);
if(Keyboard.current!=null)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.Digit2));
yield return null;yield return null;
bool keyboard=npc.CurrentResponse==SupervisorNPC.Answer(ObjectiveManager.Instance,SupervisorTopic.NextStep);
if(Keyboard.current!=null)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());
yield return null;npc.Close();yield return null;yield return null;
Report="Inspection started: "+began+"\nMouse rotates without click: "+rotated+"\nKey 2 selects supervisor response: "+keyboard+"\nPlayer controls restored: "+p.Controller.CanAcceptInput+"\nApplication focused: "+Application.isFocused;
File.WriteAllText("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/keyboard-input-checks.txt",Report);Debug.Log(Report);Finished=true;Destroy(gameObject);
}
}
}