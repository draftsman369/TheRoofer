using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
namespace TheRoofer {
 public enum SupervisorTopic { Briefing, NextStep, Material, Review, Hint }
 public sealed class SupervisorNPC:Interactable {
  private GameObject canvasRoot,panel;private TMP_Text response;private PlayerInteractor visitor;private bool ownsLock;
  public bool IsTalking=>visitor!=null;
  public string CurrentResponse=>response==null?"":response.text;
  public override string ActionLabel=>"Parler au chef de chantier";
  public override bool CanInteract(PlayerInteractor player,out string reason){
   reason="";var m=ObjectiveManager.Instance;
   if(m==null||m.Stage==MissionStage.Briefing||m.Stage==MissionStage.Complete){reason="Terminez l'écran de mission";return false;}
   if(IsTalking||player==null||player.Controller.InputBlocked){reason="Interaction en cours";return false;}
   return true;
  }
  public override void Interact(PlayerInteractor player){
   if(!CanInteract(player,out _))return;
   if(canvasRoot==null)Build();
   visitor=player;GetComponent<RooferCharacter>()?.TalkTo(player.transform);ownsLock=true;player.Controller.SetInputBlocked(true);
   panel.SetActive(true);Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;
   response.text="Oui ? Je vous écoute.";
  }
  public void Ask(SupervisorTopic topic){if(IsTalking)response.text=Answer(ObjectiveManager.Instance,topic);}
  public static string Answer(ObjectiveManager m,SupervisorTopic topic){
   if(m==null)return "Le chantier n'est pas disponible.";
   if(m.Level!=null&&m.Level.guidedStorm){var coach=Object.FindFirstObjectByType<StormTutorialCoach>();if(coach!=null)return coach.Message??"On va chercher ensemble la cause de cette fuite.";}
   if(m.Investigation!=null){
 if(topic==SupervisorTopic.Briefing)return "La propriétaire signale une fuite depuis l’orage. À vous de chercher sa cause ; je reste ici pour observer.";
 if(!m.InvestigationComplete)return topic==SupervisorTopic.Hint ? (!m.Investigation.CustomerHeard ? "La propriétaire vous attend devant sa porte." : !m.Investigation.CeilingSeen ? "Entrez dans la chambre et regardez au-dessus du lit." : "Dans les combles, suivez la trace humide près du pignon avant.") : m.Investigation.Objective+".";
 if(m.Stage==MissionStage.Handover)return "Le chantier est rangé. Expliquez à Mme Martin ce que vous avez réparé.";
    if(m.Stage==MissionStage.Repair)return "Remplacez la tuile fissurée et conservez la tuile décalée. Examinez les supports dégagés avant de reposer.";
    if(m.Stage==MissionStage.RoofInspection)return "La trace dans les combles est près du pignon avant. Comparez les tuiles de cette zone ; une couleur différente ne suffit pas à conclure.";
}
if(topic==SupervisorTopic.Briefing)return m.IsTutorial?
    "On va remplacer une tuile fissurée, puis vérifier ensemble la pose.":
    "Vous êtes prêt. Cette fois, à vous de jouer : je reste ici pour observer. Il y a trois tuiles à réparer.";
   if(topic==SupervisorTopic.Material){
    if(m.IsTutorial)return "Regardez sa forme : c'est le même profil galbé que les tuiles du toit.";
    if(m.CarriedTile!=null){
     bool fits=false;foreach(var r in m.Repairs)if(r.RequiredType==m.CarriedTile)fits=true;
     return fits?"Oui, c'est le bon profil. Regardez aussi si la tuile est intacte.":
      "Ce profil est différent de celui du toit. On va la rapporter au stock.";
    }
    return "Ici, il nous faut le modèle galbé. Le plat ne s'adapterait pas à cette toiture.";
   }
   if(topic==SupervisorTopic.Review){
    if(!m.Equipment.IsReady)return "Il vous manque : "+m.Equipment.MissingEquipment+".";
    if(m.Level!=null&&!m.ToolsCollected)return "Vous avez vos protections. Prenez aussi la caisse à outils.";
    if(m.DiagnosedCount<m.Repairs.Length)return "Diagnostic : "+m.DiagnosedCount+" / "+m.Repairs.Length+". Il reste des tuiles à examiner.";
    if(m.InstalledCount<m.Repairs.Length)return "Tuiles posées : "+m.InstalledCount+" / "+m.Repairs.Length+". Les remplacements ne sont pas encore tous terminés.";
    if(m.ValidatedCount<m.Repairs.Length)return "Contrôles validés : "+m.ValidatedCount+" / "+m.Repairs.Length+". Examinez les réparations restantes.";
    if(!m.IsTutorial&&m.CarriedTile!=null)return "Toutes les réparations sont contrôlées. Il reste une tuile inutilisée à rapporter.";
    if(!m.IsTutorial&&!m.ToolsReturned)return "Toutes les réparations sont contrôlées. Rangez maintenant la caisse à outils.";
    return m.Stage==MissionStage.Complete?"Chantier terminé. Les étapes demandées ont été validées.":
     "Tout est en ordre. Vous pouvez valider sur le panneau.";
   }
   bool hint=topic==SupervisorTopic.Hint;
   switch(m.Stage){
    case MissionStage.Preparation:
     if(!m.Equipment.IsReady)return hint?"Les protections sont sur l'établi.":
      "Commencez par récupérer : "+m.Equipment.MissingEquipment+".";
     return hint?"La caisse à outils jaune se trouve sur son support dans la cour.":"Récupérez la caisse à outils avant de monter.";
    case MissionStage.RoofAccess:return hint?"L'échelle est contre la façade, à côté de l'établi.":"La préparation est terminée. Vous pouvez utiliser l'échelle.";
    case MissionStage.RoofInspection:return hint?"Cherchez les fissures sombres. Confirmez le diagnostic avec E.":
     "Examinez les tuiles fissurées et confirmez leur diagnostic : "+m.DiagnosedCount+" / "+m.Repairs.Length+".";
    case MissionStage.Repair:
     if(m.CarriedTile!=null){
      bool fits=false;foreach(var r in m.Repairs)if(r.State<RepairState.Installed&&r.RequiredType==m.CarriedTile)fits=true;
      if(!fits)return "Le modèle transporté ne correspond pas aux réparations restantes. Rapportez-le et comparez les tuiles.";
      return hint?"Pose : clic maintenu pour déplacer, molette pour tourner, E pour poser.":"Posez la tuile transportée dans un emplacement préparé.";
     }
     if(m.IsTutorial)return m.Repair.HasReplacement?"Posez la tuile neuve dans l'emplacement vide.":m.Repair.State==RepairState.Inspected?"Retirez la tuile fissurée depuis sa barre d'actions.":"Prenez la tuile neuve dans la caisse sur la plateforme.";
     return hint?"Après le retrait, choisissez une tuile au stock sur la plateforme. Comparez son profil avec celui du toit.":"Retirez les tuiles diagnostiquées, puis remplacez-les : "+m.InstalledCount+" / "+m.Repairs.Length+" posées.";
    case MissionStage.Validation:return hint?"Inspectez chaque réparation, puis validez avec E.":"Les tuiles sont posées. Regardons-les une dernière fois avant de finir.";
    case MissionStage.Cleanup:return m.CarriedTile!=null?"Rapportez la tuile inutilisée au poste de retour.":!m.ToolsReturned?"Rangez la caisse à outils dans la cour.":"Le chantier est prêt. Validez-le sur le panneau.";
    default:return "C'est terminé. Beau travail.";
   }
  }
  public void Close(){
   GetComponent<RooferCharacter>()?.EndConversation();
   if(panel!=null)panel.SetActive(false);
   if(ownsLock&&visitor!=null){visitor.Controller.SetInputBlocked(false);Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
   visitor=null;ownsLock=false;
  }
  private void Update(){
   if(!IsTalking||!Application.isFocused||Keyboard.current==null)return;
   var k=Keyboard.current;
   if(k.escapeKey.wasPressedThisFrame)Close();
   else if(k.digit1Key.wasPressedThisFrame||k.numpad1Key.wasPressedThisFrame)Ask(SupervisorTopic.Briefing);
   else if(k.digit2Key.wasPressedThisFrame||k.numpad2Key.wasPressedThisFrame)Ask(SupervisorTopic.NextStep);
   else if(k.digit3Key.wasPressedThisFrame||k.numpad3Key.wasPressedThisFrame)Ask(SupervisorTopic.Material);
   else if(k.digit4Key.wasPressedThisFrame||k.numpad4Key.wasPressedThisFrame)Ask(SupervisorTopic.Review);
   else if(k.digit5Key.wasPressedThisFrame||k.numpad5Key.wasPressedThisFrame)Ask(SupervisorTopic.Hint);
  }
  private TMP_Text Label(Transform parent,string text,Vector2 pos,Vector2 size,int font){
   var g=new GameObject("Text",typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(parent,false);
   var r=g.GetComponent<RectTransform>();r.anchoredPosition=pos;r.sizeDelta=size;
   var t=g.GetComponent<TextMeshProUGUI>();t.font=RooferTypography.Font;t.fontSharedMaterial=RooferTypography.Material;t.text=text;t.fontSize=font;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;return t;
  }
  private void Button(string text,float x,float y,UnityEngine.Events.UnityAction action){
   var g=new GameObject(text,typeof(RectTransform),typeof(Image),typeof(UnityEngine.UI.Button));g.transform.SetParent(panel.transform,false);
   var r=g.GetComponent<RectTransform>();r.sizeDelta=new Vector2(430,54);r.anchoredPosition=new Vector2(x,y);g.GetComponent<Image>().color=new Color(0,0,0,0);
   var b=g.GetComponent<UnityEngine.UI.Button>();b.targetGraphic=g.GetComponent<Image>();b.onClick.AddListener(action);
   Label(g.transform,text,Vector2.zero,new Vector2(410,50),24);
  }
  private void Build(){
   canvasRoot=new GameObject("Supervisor Dialogue",typeof(Canvas),typeof(CanvasScaler));canvasRoot.transform.SetParent(transform,false);
   canvasRoot.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;canvasRoot.GetComponent<Canvas>().sortingOrder=25;
   var scaler=canvasRoot.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
   panel=new GameObject("Dialogue",typeof(RectTransform),typeof(Image));panel.transform.SetParent(canvasRoot.transform,false);panel.GetComponent<RectTransform>().sizeDelta=new Vector2(980,400);panel.GetComponent<Image>().color=new Color(.02f,.04f,.055f,.98f);
   Label(panel.transform,"CHEF DE CHANTIER",new Vector2(0,150),new Vector2(900,55),31);
   response=Label(panel.transform,"",new Vector2(0,70),new Vector2(880,95),27);
   Button("[1] Mission",-230,-20,()=>Ask(SupervisorTopic.Briefing));Button("[2] Suite",230,-20,()=>Ask(SupervisorTopic.NextStep));
   Button("[3] Tuile",-230,-80,()=>Ask(SupervisorTopic.Material));Button("[4] Bilan",230,-80,()=>Ask(SupervisorTopic.Review));
   Button("[5] Indice",-230,-140,()=>Ask(SupervisorTopic.Hint));Button("[Échap] Fermer",230,-140,Close);
   panel.SetActive(false);
  }
  private void OnDisable(){Close();}
 }
}