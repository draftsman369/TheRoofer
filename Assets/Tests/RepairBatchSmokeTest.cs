using UnityEngine;
using System.Collections;
using System.Collections.Generic;
namespace TheRoofer.Tests
{
    // Explicitly attached in Play mode for integration verification; never part of the player prefab.
    public sealed class RepairBatchSmokeTest : MonoBehaviour
    {
        public static string LastReport = "Not run";
        public static bool Finished;
        private readonly List<string> results = new List<string>();
        private InputReader mutedInput;
        private int failed;
        private IEnumerator Start()
        {
            DontDestroyOnLoad(gameObject); Application.runInBackground=true; Finished=false;
            var routine=Run();
            while(true)
            {
                bool more=false; object current=null;
                try { more=routine.MoveNext(); if(more) current=routine.Current; }
                catch(System.Exception exception) { failed++; results.Add("FAIL exception: "+exception); }
                if(!more) break;
                yield return current;
            }
            if(mutedInput!=null) mutedInput.enabled=true;
            LastReport=string.Join("\n",results)+"\nFailures: "+failed;
            Finished=true; Debug.Log(LastReport); Destroy(gameObject);
        }
        private void Check(bool condition,string description)
        {
            results.Add((condition ? "PASS " : "FAIL ")+description);
            if(!condition) failed++;
        }
        private bool AimAndUse(PlayerInteractor player,Interactable target,Vector3 position,Vector3 aim)
        {
            var body=player.GetComponent<CharacterController>(); body.enabled=false;
            player.transform.SetPositionAndRotation(position,Quaternion.identity); body.enabled=true;
            player.GetComponentInChildren<Camera>().transform.LookAt(aim); Physics.SyncTransforms();
            Check(player.FindTarget()==target,"Centered raycast finds "+target.name);
            return player.TryInteract(player.FindTarget());
        }
        private IEnumerator Run()
        {
            yield return null;
            var mission=ObjectiveManager.Instance;
            var player=Object.FindFirstObjectByType<PlayerInteractor>();
            var repair=mission.Repair;
            mutedInput=player.GetComponent<InputReader>(); mutedInput.enabled=false;
            Check(mission.Stage==MissionStage.Briefing && mission.Equipment.CollectedCount==0,"Fresh mission begins at briefing");
            var replacement=Object.FindFirstObjectByType<ReplacementTilePickup>();
            Check(!repair.CanCollectReplacement(out _),"Replacement denied before roof preparation");
            Check(!repair.CanInteract(player,out _),"Repair denied before roof access");
            MissionHUD.Instance.DismissBriefing();
            yield return null; yield return null;
            var ladder=GameObject.Find("Ladder Access").GetComponent<RoofAccessPoint>();
            Check(!ladder.CanInteract(player,out _),"Ladder denied without equipment");
            foreach(var pickup in Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None))
                Check(AimAndUse(player,pickup,new Vector3(pickup.transform.position.x,0.1f,-4.1f),pickup.transform.position),"Collect "+pickup.EquipmentId);
            Check(!ladder.CanInteract(player,out _),"Tools are still required after equipment");
            foreach(var station in Object.FindObjectsByType<WorksiteStation>(FindObjectsSortMode.None))if(station.Role==StationRole.Tools)station.Interact(player);
            Check(mission.Stage==MissionStage.RoofAccess && mission.Prepared,"Equipment and tools unlock roof objective");
            Check(AimAndUse(player,ladder,new Vector3(-2,0.1f,0.5f),new Vector3(-2,1.5f,2.3f)),"Use ladder");
            yield return new WaitForSecondsRealtime(1f);
            Check(mission.Stage==MissionStage.RoofInspection && player.GetComponent<CharacterController>().isGrounded,"Arrive on roof grounded");
            var position=new Vector3(-1.65f,3.08f,6.06f);
            Vector3 original=repair.transform.position;
            Check(AimAndUse(player,repair,position,repair.transform.position),"Begin damaged-tile inspection");
            Check(player.Controller.InputBlocked && !player.TryInteract(repair),"Inspection blocks movement and repeated actions");
            player.Inspection.EndInspection(true);
            Check(player.Inspection.IsInspecting && repair.State==RepairState.Damaged,"Immediate confirmation cannot skip inspection arrival");
            yield return new WaitForSecondsRealtime(0.7f);
            Check(repair.transform.position==original && repair.transform.Find("Cracked Tile Visual").gameObject.activeSelf,"Installed tile remains in place during preview");
            ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/work/repair-inspection.png");
            player.Inspection.EndInspection(false);
            yield return new WaitForSecondsRealtime(0.7f);
            Check(repair.State==RepairState.Damaged && mission.Stage==MissionStage.RoofInspection && player.Controller.CanAcceptInput,"Cancel preserves objective and restores controls");
            Check(GameObject.Find("Inspection Preview")==null,"Canceled preview is cleaned up");
            Check(AimAndUse(player,repair,position,repair.transform.position),"Reopen damaged-tile inspection");
            yield return new WaitForSecondsRealtime(0.7f);
            player.Inspection.EndInspection(true);
            yield return new WaitForSecondsRealtime(0.7f);
            Check(repair.State==RepairState.Inspected && mission.Stage==MissionStage.Repair,"Confirmation unlocks removal");
            Check(!repair.CanCollectReplacement(out _),"Replacement denied until removal");
            Check(AimAndUse(player,repair,position,repair.transform.position),"Remove damaged tile");
            Check(repair.State==RepairState.Removed && !repair.CanInteract(player,out _),"Empty slot rejects placement without replacement");
            Check(!repair.transform.Find("Cracked Tile Visual").gameObject.activeSelf && repair.transform.Find("Empty Repair Slot").gameObject.activeSelf,"Removal exposes empty slot");
            Check(AimAndUse(player,replacement,new Vector3(-1.6f,3.08f,5.3f),replacement.transform.position),"Collect replacement");
            Check(repair.HasReplacement && !replacement.gameObject.activeSelf && !repair.CollectReplacement(),"Replacement collected exactly once");
            Check(AimAndUse(player,repair,position,repair.transform.position),"Place replacement");
            Check(repair.State==RepairState.Installed && !repair.HasReplacement && mission.Stage==MissionStage.Validation,"Placement consumes tile and requires final check");
            Check(AimAndUse(player,repair,position,repair.transform.position),"Begin final check");
            yield return new WaitForSecondsRealtime(0.7f);
            player.Inspection.EndInspection(false);
            yield return new WaitForSecondsRealtime(0.7f);
            Check(mission.Stage==MissionStage.Validation && repair.State==RepairState.Installed,"Canceled final check does not complete mission");
            Check(AimAndUse(player,repair,position,repair.transform.position),"Reopen final check");
            yield return new WaitForSecondsRealtime(0.7f);
            player.Inspection.EndInspection(true);
            yield return new WaitForSecondsRealtime(0.7f);
            Check(mission.Stage==MissionStage.Complete && repair.State==RepairState.Validated,"Final confirmation completes mission");
            Check(player.Controller.InputBlocked && !player.TryInteract(repair),"Completion blocks repeated repair actions");
            ScreenCapture.CaptureScreenshot("C:/Users/zcsou/Documents/Codex/2026-09-18/are/work/repair-completion.png");
            yield return new WaitForSecondsRealtime(0.3f);
            mission.RestartMission();
            yield return new WaitForSecondsRealtime(1f);
            var restarted=ObjectiveManager.Instance;
            Check(restarted.Stage==MissionStage.Briefing && restarted.Equipment.CollectedCount==0,"Restart resets briefing and equipment");
            Check(restarted.Repair.State==RepairState.Damaged && !restarted.Repair.HasReplacement,"Restart resets repair and carried tile");
            Check(Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None).Length==3 && Object.FindFirstObjectByType<ReplacementTilePickup>()!=null,"Restart restores all pickups");
            Check(GameObject.Find("Inspection Preview")==null,"Restart leaves no preview objects");
        }
        private void OnDestroy() { if(mutedInput!=null) mutedInput.enabled=true; }
    }
}
