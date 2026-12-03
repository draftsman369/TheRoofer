using UnityEngine;
namespace TheRoofer {
 public sealed class CityRoofJob:MonoBehaviour {
  public Transform groundArrival,roofArrival;
  public CityWorkTarget drain,membrane;
  public bool Started{get;private set;}
  public bool Protected{get;private set;}
  public bool ToolsTaken{get;private set;}
  public bool ToolsReturned{get;private set;}
  public bool Complete{get;private set;}
  public bool OnRoof{get;set;}
  public bool RepairsDone=>drain!=null&&membrane!=null&&drain.Done&&membrane.Done;
  public string Objective=>!Started?"TOITURE EN VILLE":Complete?"Intervention terminée":!Protected?"Prenez vos protections":!ToolsTaken?"Prenez la mallette d’outils":!RepairsDone?(OnRoof?"Dégagez l’avaloir et réparez la membrane":"Rejoignez la toiture par l’accès de service"):OnRoof?"Redescendez avec vos outils":!ToolsReturned?"Rangez la mallette":"Présentez le bilan au client";
  public void Begin(){Started=true;}
  public bool TakeProtection(){if(!Started||Protected||Complete)return false;Protected=true;return true;}
  public bool TakeTools(){if(!Started||ToolsTaken||Complete)return false;ToolsTaken=true;return true;}
  public bool ReturnTools(){if(!RepairsDone||OnRoof||ToolsReturned)return false;ToolsReturned=true;return true;}
  public bool Finish(){if(!RepairsDone||!ToolsReturned||OnRoof||Complete)return false;Complete=true;return true;}
 }
}