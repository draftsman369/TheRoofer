using UnityEngine;using UnityEngine.SceneManagement;using System.Collections;using System.Collections.Generic;using System.Linq;
namespace TheRoofer.Tests {
 public sealed class SupervisorSmokeTest:MonoBehaviour{
 public static bool Finished;public static string LastReport="";List<string> lines=new List<string>();int failed;
 void Check(bool ok,string text){lines.Add((ok?"PASS ":"FAIL ")+text);if(!ok)failed++;}
 IEnumerator Start(){
 DontDestroyOnLoad(gameObject);Application.runInBackground=true;Finished=false;
 {SceneManager.LoadScene("Assets/Scenes/Tutorial.unity");yield return new WaitForSecondsRealtime(1);}
 yield return null;var m=ObjectiveManager.Instance;var p=Object.FindFirstObjectByType<PlayerInteractor>();var input=p.GetComponent<InputReader>();input.enabled=false;var npc=Object.FindFirstObjectByType<SupervisorNPC>();
 Check(npc!=null&&!npc.IsTalking&&GameObject.Find("Supervisor Dialogue")==null,"Supervisor is present and silent by default");
 MissionHUD.Instance.DismissBriefing();yield return null;yield return null;if(m.Investigation!=null){m.Investigation.Record(LeakClue.Homeowner);m.Investigation.Record(LeakClue.Ceiling);m.Investigation.Record(LeakClue.Attic);}
 var body=p.GetComponent<CharacterController>();body.enabled=false;p.transform.position=npc.transform.position+new Vector3(-1.9f,.1f,0);body.enabled=true;p.GetComponentInChildren<Camera>().transform.LookAt(npc.transform.position+Vector3.up*1.2f);Physics.SyncTransforms();
 Check(p.FindTarget()==npc,"Supervisor reachable by interaction ray");
 Check(p.TryInteract(npc)&&npc.IsTalking&&p.Controller.InputBlocked&&!Cursor.visible,"Dialogue opens and freezes player");
 npc.Ask(SupervisorTopic.Review);Check(npc.CurrentResponse.Contains("Il vous manque")&&npc.CurrentResponse.Contains("Casque"),"Review names actual missing equipment");
 var stage=m.Stage;var count=m.Equipment.CollectedCount;npc.Ask(SupervisorTopic.Briefing);npc.Ask(SupervisorTopic.NextStep);
 Check(m.Stage==stage&&m.Equipment.CollectedCount==count,"Questions never advance mission");
 Check(!p.TryInteract(Object.FindFirstObjectByType<EquipmentPickup>()),"Dialogue blocks other interactions");
 yield return null;ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/supervisor-dialogue.png");yield return null;
 npc.Close();yield return null;yield return null;Check(!npc.IsTalking&&p.Controller.CanAcceptInput&&Cursor.lockState==CursorLockMode.Locked,"Close restores player controls");
 foreach(var gear in Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None))gear.Interact(p);
 Check(SupervisorNPC.Answer(m,SupervisorTopic.NextStep).Contains("outils"),"Tutorial advice requests missing toolbox");m.CollectTools();
 Check(SupervisorNPC.Answer(m,SupervisorTopic.NextStep).Contains("échelle"),"Advice changes after preparation");
 input.enabled=true;SceneManager.LoadScene("Assets/Scenes/Level02.unity");yield return new WaitForSecondsRealtime(1);
 m=ObjectiveManager.Instance;p=Object.FindFirstObjectByType<PlayerInteractor>();input=p.GetComponent<InputReader>();input.enabled=false;npc=Object.FindFirstObjectByType<SupervisorNPC>();
 Check(npc!=null&&!npc.IsTalking,"Second level has a fresh supervisor");
 MissionHUD.Instance.DismissBriefing();yield return null;yield return null;if(m.Investigation!=null){m.Investigation.Record(LeakClue.Homeowner);m.Investigation.Record(LeakClue.Ceiling);m.Investigation.Record(LeakClue.Attic);}
 foreach(var gear in Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None))gear.Interact(p);
 Check(SupervisorNPC.Answer(m,SupervisorTopic.Review).Contains("outils"),"Review detects missing tools");
 m.CollectTools();m.ReachedRoof();
 foreach(var r in m.Repairs)r.ConfirmDiagnosis();
 var wrong=Object.FindObjectsByType<MaterialSupply>(FindObjectsSortMode.None).First(s=>s.Tile!=m.Repairs[0].RequiredType).Tile;m.TakeMaterial(wrong);
 npc.Interact(p);npc.Ask(SupervisorTopic.Material);
 Check(npc.CurrentResponse.ToLowerInvariant().Contains("profil est différent")&&m.CarriedTile==wrong,"Supervisor detects wrong material without changing inventory");
 npc.Close();yield return null;yield return null;m.ReturnMaterial();
 foreach(var r in m.Repairs){r.Interact(p);yield return new WaitForSecondsRealtime(1);r.InspectSupport();if(!r.IsDisplaced)m.TakeMaterial(r.RequiredType);r.InstallAlignedTile();}
 Check(SupervisorNPC.Answer(m,SupervisorTopic.Review).Contains("Contrôles validés : 0"),"Installed tiles still require actual checks");
 foreach(var r in m.Repairs)r.ConfirmVisualCheck();
 Check(m.Stage==MissionStage.Cleanup&&SupervisorNPC.Answer(m,SupervisorTopic.Review).Contains("outils"),"Review detects cleanup still pending");
 m.ReturnTools();npc.Interact(p);npc.Ask(SupervisorTopic.Review);
 Check(npc.CurrentResponse.Contains("Mme Martin")&&m.Stage==MissionStage.Handover,"Successful review does not submit automatically");
 npc.Close();yield return null;yield return null;m.CompleteHandover();
 Check(SupervisorNPC.Answer(m,SupervisorTopic.Review).Contains("Chantier terminé"),"Completion review reflects final mission state");
 Check(GameObject.Find("Visual Guidance")==null,"Supervisor does not restore automatic waypoints");
 input.enabled=true;LastReport=string.Join("\n",lines)+"\nFailures: "+failed;Finished=true;Debug.Log(LastReport);Destroy(gameObject);
 }
 }
}