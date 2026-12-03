using UnityEngine;using UnityEngine.UI;using TMPro;using System.Linq;
namespace TheRoofer{
public sealed class StormTutorialCoach:MonoBehaviour{
 public string Lesson{get;private set;} public string Message{get;private set;} public GameObject CurrentTarget{get;private set;}
 public bool IsPointing{get;private set;} public bool IsTeaching=>m!=null&&m.Level!=null&&m.Level.guidedStorm&&m.Stage!=MissionStage.Briefing&&m.Stage!=MissionStage.Complete;
 ObjectiveManager m;PlayerInteractor p;TileToolWork work;RooferToolBelt belt;SupervisorNPC npc;GameObject ui,card,cue;TMP_Text text;LineRenderer line;Material material;int room=-1;float lessonTime;string lastLesson;
 void Start(){m=ObjectiveManager.Instance;p=Object.FindFirstObjectByType<PlayerInteractor>();npc=GetComponent<SupervisorNPC>();if(m==null||m.Level==null||!m.Level.guidedStorm||p==null){enabled=false;return;}work=p.GetComponent<TileToolWork>();belt=p.GetComponent<RooferToolBelt>();Build();}
 void Set(string lesson,string message,GameObject target=null){Lesson=lesson;Message=message;CurrentTarget=target;}
 GameObject Evidence(LeakClue clue)=>Object.FindObjectsByType<ScenarioEvidence>(FindObjectsSortMode.None).First(x=>x.clue==clue).gameObject;
 GameObject Access(string name)=>GameObject.Find(name);
 void Resolve(){
 int area=p.transform.position.x>106?2:p.transform.position.x>90?1:0;var leak=m.Investigation;
 if(!leak.CustomerHeard){Set("Écouter","Commençons par Mme Martin. Demandez-lui ce qui s’est passé.",Evidence(LeakClue.Homeowner));return;}
 if(!leak.CeilingSeen){Set("Observer la chambre",area==1?"Regardez cette auréole. Examinez-la, puis notez l’observation avec E.":"Entrons voir la trace dans la chambre.",area==1?Evidence(LeakClue.Ceiling):Access("Entrée maison"));return;}
 if(!leak.AtticSeen){Set("Chercher l’origine",area==2?"Cette trace humide nous indique où chercher sur le toit. Notez-la avec E.":"Allons dans les combles pour suivre le chemin de l’eau.",area==2?Evidence(LeakClue.Attic):area==1?Access("Accès combles"):Access("Entrée maison"));return;}
 if(area!=0){Set("Retourner dans la cour","On a un indice. Retournons nous équiper avant de monter.",Access(area==2?"Retour chambre":"Sortie chambre"));return;}
 if(!m.Equipment.IsReady){var gear=Object.FindObjectsByType<EquipmentPickup>(FindObjectsSortMode.None).FirstOrDefault(x=>!m.Equipment.Has(x.EquipmentId));Set("S’équiper","Prenez le casque, les gants et les chaussures. On prépare l’intervention ensemble.",gear==null?null:gear.gameObject);return;}
 if(!m.ToolsCollected){var station=Object.FindObjectsByType<WorksiteStation>(FindObjectsSortMode.None).First(x=>x.Role==StationRole.Tools);Set("Prendre les outils","Prenez aussi la caisse. Les outils apparaîtront dans votre ceinture.",station.gameObject);return;}
 if(m.Stage==MissionStage.RoofAccess){Set("Monter","Je vous accompagne. Utilisez l’échelle ; on examinera les tuiles avant de toucher à quoi que ce soit.",Access("Ladder Access"));return;}
 if(m.Stage==MissionStage.RoofInspection){var t=m.Repairs.First(x=>x.State==RepairState.Damaged);Set("Diagnostiquer",t.IsDisplaced?"Celle-ci a glissé, mais elle est intacte. On pourra la réutiliser. Confirmez avec E.":"La fissure traverse cette tuile. Inspectez-la, puis confirmez le remplacement avec E.",t.gameObject);return;}
 if(m.Stage==MissionStage.Repair){
 var t=work.IsActive?work.ActiveTarget:p.GetComponent<TileActionMenu>().SelectedTile;
 if(t==null||t.State>=RepairState.Installed)t=m.Repairs.First(x=>x.State<RepairState.Installed);
 if(work.IsActive){bool clean=t.NeedsSupportInspection;int index=clean?2:1;
 Set(clean?"Brosser":"Dégager",belt.Selected!=index?(clean?"Choisissez la brosse : touche 3, ou les flèches gauche / droite.":"Choisissez le lève-tuile : touche 2, ou les flèches gauche / droite."):(clean?"Maintenez le clic et passez la brosse sur les zones brunes. Le support se découvre.":"Placez la lame au bord indiqué. Maintenez le clic et faites un petit mouvement de souris."),t.gameObject);return;}
 if(t.State==RepairState.Inspected){Set("Retirer",t.IsDisplaced?"Soulevons cette tuile sans l’abîmer : on va la conserver. E pour commencer.":"Dégageons la tuile fissurée. Depuis l’inspection, E ouvre le travail avec l’outil.",t.gameObject);return;}
 if(t.NeedsSupportInspection){Set("Examiner le support","Avant la repose, dégageons la poussière pour voir le support. E pour commencer.",t.gameObject);return;}
 if(!t.IsDisplaced&&m.CarriedTile!=t.RequiredType){var supply=Object.FindObjectsByType<MaterialSupply>(FindObjectsSortMode.None).First(x=>x.Tile==t.RequiredType);Set("Choisir la tuile",m.CarriedTile==null?"Comparez le profil. Prenez une tuile galbée dans cette caisse.":"Ce profil ne convient pas. Rapportez la tuile au dépôt, puis prenez le modèle galbé.",m.CarriedTile==null?supply.gameObject:Access("Retour des matériaux"));return;}
 Set("Reposer",p.GetComponent<PlayerTilePlacement>().IsPlacing?"Glissez avec le clic maintenu, tournez avec la molette. E quand la tuile est alignée.":t.IsDisplaced?"Le support est dégagé. Reposons la même tuile avec E.":"Le support est dégagé. E pour présenter la tuile neuve.",t.gameObject);return;
 }
 if(m.Stage==MissionStage.Validation){Set("Contrôler","Vérifions l’alignement et le recouvrement des deux tuiles. Inspectez, puis confirmez avec E.",m.Repairs.First(x=>x.State!=RepairState.Validated).gameObject);return;}
 if(m.Stage==MissionStage.Cleanup){Set("Ranger",p.transform.position.y>2?"Le toit est terminé. Redescendons ranger le chantier.":m.CarriedTile!=null?"Rapportez la tuile restante au dépôt.":"Rangez la caisse à outils. On ira ensuite voir Mme Martin.",Access(p.transform.position.y>2?"Return Access":m.CarriedTile!=null?"Retour des matériaux":"Caisse à outils"));return;}
 Set("Rendre compte","Expliquez à Mme Martin : une tuile remplacée, une tuile remise en place. Puis présentez le bilan.",Evidence(LeakClue.Homeowner));
 }
 void LateUpdate(){if(ui==null)return;bool active=IsTeaching&&!npc.IsTalking;card.SetActive(active);cue.SetActive(false);IsPointing=false;if(!active)return;Resolve();if(lastLesson!=Lesson){lastLesson=Lesson;lessonTime=Time.unscaledTime;}text.text=Message;
 int nextRoom=p.transform.position.x>106?2:p.transform.position.x>90?1:p.transform.position.y>2.5f?3:0;
 Vector3 goal=nextRoom==1?new Vector3(101.7f,0,1):nextRoom==2?new Vector3(113.7f,0,1):nextRoom==3?new Vector3(-2.55f,3.02f,8):!m.InvestigationComplete?new Vector3(2,0,.7f):m.Stage==MissionStage.Handover?new Vector3(2,0,.7f):new Vector3(-3.9f,0,.4f);
 if(nextRoom!=room){courtyardRoute.Reset();if(room>=0)transform.position=goal;room=nextRoom;walkSpeed=0;IsWaitingForPlayer=false;}
 TickEscort(goal,p.transform.position,p.Controller.InputBlocked,Time.deltaTime);
 if(IsWaitingForPlayer)text.text="Je vous attends ici. Rejoignez-moi quand vous êtes prêt.";
 IsPointing=false;
 bool sameArea=CurrentTarget!=null&&Vector3.Distance(CurrentTarget.transform.position,p.transform.position)<12;
 if(sameArea&&!p.Inspection.IsInspecting){cue.SetActive(true);Bounds b;var c=CurrentTarget.GetComponent<Collider>();b=c!=null?c.bounds:new Bounds(CurrentTarget.transform.position,Vector3.one*.3f);
 if(work.IsActive){var t=work.ActiveTarget.transform;b=new Bounds(t.TransformPoint(new Vector3(0,.1f,work.ActiveTarget.NeedsSupportInspection?0:-.34f)),new Vector3(.48f,.035f,work.ActiveTarget.NeedsSupportInspection?.6f:.12f));}
 var a=b.min;var z=b.max;line.SetPositions(new[]{new Vector3(a.x,z.y,a.z),new Vector3(z.x,z.y,a.z),new Vector3(z.x,z.y,z.z),new Vector3(a.x,z.y,z.z),new Vector3(a.x,z.y,a.z)});}
 }
 public bool IsWaitingForPlayer{get;private set;}
 float walkSpeed;
 readonly CourtyardEscortRoute courtyardRoute=new CourtyardEscortRoute();
 internal void TickEscort(Vector3 goal,Vector3 playerPosition,bool interacting,float deltaTime){
  Vector3 toPlayer=playerPosition-transform.position;toPlayer.y=0;
  float distance=toPlayer.magnitude;
  if(distance>3.5f)IsWaitingForPlayer=true;
  else if(distance<2.4f)IsWaitingForPlayer=false;
  if(transform.position.y<1f&&transform.position.x<90f)goal=courtyardRoute.Next(transform,goal);else courtyardRoute.Reset();
  Vector3 toGoal=goal-transform.position;toGoal.y=0;
  bool canWalk=!interacting&&!IsWaitingForPlayer&&distance>.95f&&toGoal.magnitude>.005f;
  Vector3 facing=canWalk?toGoal:toPlayer;
  if(facing.sqrMagnitude>.02f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(-facing),180f*deltaTime);
  // The character model faces local -Z. Turn before taking a step.
  bool aligned=canWalk&&Vector3.Angle(-transform.forward,toGoal)<30;
  if(!canWalk)walkSpeed=0;
  else walkSpeed=Mathf.MoveTowards(walkSpeed,aligned?1.2f:0,3f*deltaTime);
  if(aligned)transform.position=Vector3.MoveTowards(transform.position,goal,walkSpeed*deltaTime);
 }
 void Build(){ui=new GameObject("Conseils du chef",typeof(Canvas),typeof(CanvasScaler));ui.transform.SetParent(transform,false);ui.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;ui.GetComponent<Canvas>().sortingOrder=13;var scale=ui.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1920,1080);scale.matchWidthOrHeight=.5f;
 card=new GameObject("Conseil",typeof(RectTransform),typeof(Image));card.transform.SetParent(ui.transform,false);var rt=card.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=new Vector2(1,1);rt.pivot=Vector2.one;rt.anchoredPosition=new Vector2(-25,-25);rt.sizeDelta=new Vector2(700,120);card.GetComponent<Image>().color=new Color(.04f,.04f,.025f,.9f);
 var label=new GameObject("Paroles",typeof(RectTransform),typeof(TextMeshProUGUI));label.transform.SetParent(card.transform,false);label.GetComponent<RectTransform>().sizeDelta=new Vector2(650,100);text=label.GetComponent<TextMeshProUGUI>();text.font=RooferTypography.Font;text.fontSharedMaterial=RooferTypography.Material;text.fontSize=25;text.enableAutoSizing=true;text.fontSizeMin=20;text.fontSizeMax=25;text.overflowMode=TextOverflowModes.Ellipsis;text.alignment=TextAlignmentOptions.MidlineLeft;text.raycastTarget=false;
 cue=new GameObject("Repère du chef");line=cue.AddComponent<LineRenderer>();line.positionCount=5;line.widthMultiplier=.016f;material=new Material(Shader.Find("Universal Render Pipeline/Unlit"));material.color=new Color(1,.75f,.18f);line.sharedMaterial=material;card.SetActive(false);cue.SetActive(false);}
 void OnDisable(){if(ui!=null)ui.SetActive(false);if(cue!=null)cue.SetActive(false);}void OnDestroy(){if(cue!=null)Destroy(cue);if(material!=null)Destroy(material);}
}}
