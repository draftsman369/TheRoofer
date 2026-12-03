using UnityEngine;namespace TheRoofer{
[DefaultExecutionOrder(100)]public sealed class RooferCharacter:MonoBehaviour{
public Animator animator;Vector3 previous;bool initialized;Transform listener;ObservationPanel conversation;bool usesPanel;
public bool IsConversing=>listener!=null;
public void TalkTo(Transform person,ObservationPanel panel=null){listener=person;conversation=panel;usesPanel=panel!=null;}
public void EndConversation(){listener=null;conversation=null;usesPanel=false;}
void OnEnable(){previous=transform.position;initialized=false;}void OnDisable(){EndConversation();}
void LateUpdate(){if(animator==null)return;if(listener!=null&&usesPanel&&(conversation==null||!conversation.IsOpen))EndConversation();
if(listener!=null){Vector3 direction=listener.position-transform.position;direction.y=0;if(direction.sqrMagnitude>.01f){float offset=Vector3.SignedAngle(transform.forward,animator.transform.forward,Vector3.up);transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(direction)*Quaternion.Euler(0,-offset,0),240f*Time.deltaTime);}}
Vector3 delta=transform.position-previous;delta.y=0;previous=transform.position;float speed=initialized&&Time.deltaTime>0?delta.magnitude/Time.deltaTime:0;initialized=true;animator.SetBool("Walking",listener==null&&speed>.08f&&speed<3f);
}}}