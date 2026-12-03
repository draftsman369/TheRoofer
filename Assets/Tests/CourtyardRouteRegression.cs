using UnityEngine;
namespace TheRoofer.Tests{
public static class CourtyardRouteRegression{
 public static string Run(StormTutorialCoach coach){
 var initial=coach.transform.position;var rotation=coach.transform.rotation;int checks=0;
 try{
 Vector3[] destinations={new Vector3(2,0,.7f),new Vector3(-3.9f,0,.4f),new Vector3(2,0,.7f)};
 foreach(var goal in destinations){
  for(int i=0;i<12000&&Vector3.Distance(coach.transform.position,goal)>.09f;i++){
   coach.TickEscort(goal,coach.transform.position+Vector3.forward*2,false,1f/60f);
   var pos=coach.transform.position;
   foreach(var c in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None)){
    if(c.isTrigger||c.transform.IsChildOf(coach.transform)||c.GetComponentInParent<FirstPersonController>()!=null)continue;
    var b=c.bounds;if(b.max.y<=pos.y+.12f||b.min.y>=pos.y+1.8f)continue;
    b=new Bounds(new Vector3(b.center.x,pos.y,b.center.z),new Vector3(b.size.x+1.1f,2,b.size.z+1.1f));
    if(b.Contains(pos))return "FAIL intersects "+c.name+" at "+pos;
   }
  }
  if(Vector3.Distance(coach.transform.position,goal)>.1f)return "FAIL route did not reach "+goal+" stopped "+coach.transform.position;
  checks++;
 }
 var stopped=coach.transform.position;coach.TickEscort(new Vector3(-3.9f,0,.4f),stopped+Vector3.right*5,false,.5f);
 if(coach.transform.position!=stopped||!coach.IsWaitingForPlayer)return "FAIL waiting";checks++;
 coach.TickEscort(new Vector3(-3.9f,0,.4f),stopped+Vector3.right*2,true,.5f);
 if(coach.transform.position!=stopped)return "FAIL interaction pause";checks++;
 return "PASS "+checks+" checks: initial route, equipment route, return route, player waiting, interaction pause. No furniture intersections throughout.";
 }finally{coach.transform.position=initial;coach.transform.rotation=rotation;}
 }
}}
