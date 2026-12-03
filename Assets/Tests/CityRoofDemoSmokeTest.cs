using UnityEngine;using UnityEngine.SceneManagement;using System.Collections;using System.Collections.Generic;using System.Linq;using System.IO;
namespace TheRoofer.Tests {
public sealed class CityRoofDemoSmokeTest:MonoBehaviour {
public static bool Finished;public static string Report="";List<string> log=new List<string>();int fails;CityRoofPlayer p;CityRoofJob j;
void Check(bool ok,string text){log.Add((ok?"PASS ":"FAIL ")+text);if(!ok)fails++;}
void Aim(CityWorkTarget t,Vector3 feet){var cc=p.GetComponent<CharacterController>();cc.enabled=false;p.transform.position=feet;cc.enabled=true;var cam=p.GetComponentInChildren<Camera>();cam.transform.LookAt(t.transform.position);var a=cam.transform.eulerAngles;p.transform.rotation=Quaternion.Euler(0,a.y,0);float pitch=Mathf.DeltaAngle(0,a.x);cam.transform.localRotation=Quaternion.Euler(pitch,0,0);typeof(PlayerLook).GetField("pitch",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(p.GetComponent<PlayerLook>(),pitch);Physics.SyncTransforms();}
CityWorkTarget Get(CityAction type)=>Object.FindObjectsByType<CityWorkTarget>(FindObjectsSortMode.None).First(t=>t.action==type);
void SceneReady(Scene scene,LoadSceneMode mode){foreach(var reader in Object.FindObjectsByType<InputReader>(FindObjectsSortMode.None))reader.enabled=false;}
void OnDestroy(){SceneManager.sceneLoaded-=SceneReady;}
IEnumerator Start(){SceneManager.sceneLoaded+=SceneReady;DontDestroyOnLoad(gameObject);Application.runInBackground=true;Finished=false;var run=Run();while(true){bool more=false;object current=null;try{more=run.MoveNext();if(more)current=run.Current;}catch(System.Exception e){log.Add("EXCEPTION "+e);fails++;}if(!more)break;yield return current;}Report=string.Join("\n",log)+"\nFailures: "+fails;Finished=true;File.WriteAllText("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/city-demo-tests.txt",Report);Debug.Log(Report);Destroy(gameObject);}
IEnumerator Run(){
SceneManager.LoadScene("Assets/Scenes/CityRooferDemo.unity");yield return new WaitForSecondsRealtime(1);
p=Object.FindFirstObjectByType<CityRoofPlayer>();j=p.job;p.GetComponent<InputReader>().enabled=false;var control=p.GetComponent<FirstPersonController>();var up=Get(CityAction.AccessUp);
Check(Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length==1,"Only gameplay camera is active");
Check(Object.FindObjectsByType<MeshCollider>(FindObjectsSortMode.None).Length>800,"Imported city has physical collision");
Check(!p.Use(up)&&control.InputBlocked,"Briefing blocks work and movement (started="+j.Started+", blocked="+control.InputBlocked+")");
p.Begin();yield return null;yield return null;Check(!p.Use(up),"Access requires preparation");
var gear=Get(CityAction.Protection);Aim(gear,new Vector3(182.25f,.4f,193));Check(p.FindTarget()==gear&&p.Use(gear)&&j.Protected,"Protection kit reachable and collected");
Check(!p.Use(up),"Tools are required for access");var box=Get(CityAction.Toolbox);Aim(box,new Vector3(183.8f,.4f,193));Check(p.FindTarget()==box&&p.Use(box)&&j.ToolsTaken,"Tool case reachable and collected");
Check(!p.Use(box),"Cannot return tools before work");
Aim(up,new Vector3(182,.4f,185.5f));Check(p.FindTarget()==up&&p.Use(up),"Service ladder reachable");
yield return new WaitForSecondsRealtime(.6f);Check(j.OnRoof&&p.transform.position.y>9&&!control.InputBlocked,"Roof access restores movement");
var drain=j.drain;Aim(drain,new Vector3(189,9.25f,184.1f));Check(p.FindTarget()==drain&&p.Use(drain)&&control.InputBlocked,"Drain inspection enters tool work");
p.SelectTool(RoofTool.Roller);var phase=drain.Phase;for(int k=0;k<8;k++){p.MoveTool(new Vector2(0,.1f),true);p.MoveTool(new Vector2(0,-.1f),true);}Check(drain.Phase==phase&&drain.Progress==0,"Wrong tool cannot progress");
p.SelectTool(RoofTool.Scraper);p.MoveTool(-p.Pointer,false);for(int k=0;k<10;k++)p.MoveTool(Vector2.zero,true);Check(drain.Progress==0,"Holding without mouse movement cannot progress");
p.MoveTool(new Vector2(.54f,.45f),false);for(int k=0;k<5;k++){p.MoveTool(new Vector2(-.03f,0),true);p.MoveTool(new Vector2(.03f,0),true);}Check(drain.Progress==0,"Strokes outside work zones do not progress");
p.MoveTool(-p.Pointer,false);p.MoveTool(new Vector2(0,.1f),true);float partial=drain.Progress;Check(partial>0,"Aimed scraper stroke removes debris");
p.CloseWork();Check(!p.IsWorking&&!control.InputBlocked&&drain.Progress==partial,"Cancel preserves partial work and restores movement");
p.Use(drain);Check(drain.Progress==partial,"Reopening preserves work");
yield return new WaitForSecondsRealtime(.3f);ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/city-drain-tools.png");yield return null;
yield return FinishPhase(drain,RoofTool.Scraper);Check(drain.Phase==1&&!drain.Done,"Scraper exposes dirty drain");
Check(!p.MoveTool(new Vector2(0,.1f),true),"Scraper cannot perform brush step");
yield return FinishPhase(drain,RoofTool.Brush);Check(drain.Done&&!p.IsWorking&&!control.InputBlocked,"Brushing clears drain and returns controls");
var membrane=j.membrane;Aim(membrane,new Vector3(192,9.25f,184.1f));Check(p.FindTarget()==membrane&&p.Use(membrane),"Membrane inspection reachable");
yield return FinishPhase(membrane,RoofTool.Scraper);yield return FinishPhase(membrane,RoofTool.Brush);Check(membrane.Phase==2&&membrane.patch.activeSelf&&!membrane.Done,"Patch appears after surface preparation");
p.SelectTool(RoofTool.Roller);yield return new WaitForSecondsRealtime(.3f);ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/city-membrane-roller.png");yield return null;
yield return FinishPhase(membrane,RoofTool.Roller);Check(membrane.Done&&membrane.PatchUsed==1&&j.RepairsDone,"Roller completes patch once");
Check(!p.Use(membrane)&&membrane.PatchUsed==1,"Completed repair cannot consume another patch");
Check(!j.Finish()&&!j.ReturnTools(),"Cannot submit or return tools from roof");
var down=Get(CityAction.AccessDown);Aim(down,new Vector3(187,9.25f,185.5f));Check(p.FindTarget()==down&&p.Use(down),"Roof descent reachable");yield return new WaitForSecondsRealtime(.6f);
Check(!j.OnRoof&&p.transform.position.y<1,"Return to ground");
Aim(box,new Vector3(183.8f,.4f,193));Check(p.Use(box)&&j.ToolsReturned,"Tools returned after repairs");
var client=Get(CityAction.Client);Aim(client,new Vector3(188,.4f,193));Check(p.FindTarget()==client&&p.Use(client)&&p.IsReporting,"Client handover reachable");p.CloseReport(false);Check(!j.Complete&&!control.InputBlocked,"Cancel handover does not complete mission");p.Use(client);p.CloseReport(true);Check(j.Complete&&control.InputBlocked,"Confirmed handover completes job");
SceneManager.LoadScene("Assets/Scenes/CityRooferDemo.unity");yield return new WaitForSecondsRealtime(.8f);j=Object.FindFirstObjectByType<CityRoofJob>();Check(!j.Started&&!j.ToolsTaken&&!j.drain.Done&&!j.membrane.Done,"Replay resets job and tools");
}
IEnumerator FinishPhase(CityWorkTarget t,RoofTool tool){p.SelectTool(tool);int start=t.Phase;for(int i=0;i<3;i++){if(t.Done||t.Phase!=start)break;p.MoveTool(t.Zone(i)-p.Pointer,false);for(int k=0;k<20&&t.Phase==start&&!t.Done;k++){p.MoveTool(new Vector2(0,.1f),true);p.MoveTool(new Vector2(0,-.1f),true);yield return null;}}}
}
}