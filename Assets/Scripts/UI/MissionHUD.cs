using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace TheRoofer
{
    public sealed class MissionHUD : MonoBehaviour
    {
        public static MissionHUD Instance { get; private set; }
        private TMP_Text objective, checklist, prompt, feedback, crosshair;
        private GameObject briefing, completion;
        private TMP_Text completionSummary, briefingTitle, briefingBody, completionControls, placementText;
        private PlayerTilePlacement placement;
        private TutorialSupervisor tutor;
        private bool placementHelp;
        private float completionOpenedAt = -1f;
        private Image fade;
        private float feedbackUntil;
        private InputReader input;
        private PlayerInspection inspection;
        private FirstPersonController player;
        private GameObject root;
                private int briefingPage;
        private StormTutorialCoach briefingCoach;
        private bool GuidedBriefing => ObjectiveManager.Instance!=null && ObjectiveManager.Instance.Level!=null && ObjectiveManager.Instance.Level.guidedStorm;
        private readonly string[] tutorialBriefing = {
            "Bonjour ! Mme Martin a une fuite depuis l’orage. On va chercher ensemble d’où vient l’eau.",
            "Je vous montrerai comment examiner le toit, utiliser les outils et remplacer les tuiles abîmées.",
            "Commençons par écouter Mme Martin, puis regarder la trace à l’intérieur. Les protections et les outils viendront avant de monter."
        };
        private void SetupInstructorBriefing()
        {
            briefingCoach=Object.FindFirstObjectByType<StormTutorialCoach>();
            var panel=briefing.GetComponent<RectTransform>();
            panel.anchorMin=panel.anchorMax=new Vector2(.5f,0);panel.pivot=new Vector2(.5f,0);
            panel.anchoredPosition=new Vector2(0,35);panel.sizeDelta=new Vector2(1120,270);
            briefingTitle.rectTransform.anchoredPosition=new Vector2(0,95);
            briefingTitle.rectTransform.sizeDelta=new Vector2(1040,45);
            briefingTitle.fontSizeMax=29;briefingTitle.fontSizeMin=26;
            briefingTitle.text="CHEF DE CHANTIER";
            briefingBody.rectTransform.anchoredPosition=new Vector2(0,5);
            briefingBody.rectTransform.sizeDelta=new Vector2(1020,120);
            var controls=briefing.transform.Find("Start").GetComponent<TMP_Text>();
            controls.rectTransform.anchoredPosition=new Vector2(0,-100);
            controls.rectTransform.sizeDelta=new Vector2(1020,40);
            controls.fontSizeMax=24;controls.fontSizeMin=22;
            ShowBriefingPage();
            if(briefingCoach!=null&&player!=null)briefingCoach.GetComponent<RooferCharacter>()?.TalkTo(player.transform);
        }
        private void ShowBriefingPage()
        {
            briefingBody.text=tutorialBriefing[briefingPage];
            briefing.transform.Find("Start").GetComponent<TMP_Text>().text=briefingPage<tutorialBriefing.Length-1?"E · Continuer":"E · Allons-y";
        }
        public void AdvanceBriefing()
        {
            if(ObjectiveManager.Instance.Stage!=MissionStage.Briefing)return;
            if(GuidedBriefing&&briefingPage<tutorialBriefing.Length-1){briefingPage++;ShowBriefingPage();return;}
            DismissBriefing();
        }

        private void Awake() { Instance = this; Build(); }
        private void Start()
        {
            input = Object.FindFirstObjectByType<InputReader>();
            player = Object.FindFirstObjectByType<FirstPersonController>();
            inspection = Object.FindFirstObjectByType<PlayerInspection>();
            placement = Object.FindFirstObjectByType<PlayerTilePlacement>();
            tutor=Object.FindFirstObjectByType<TutorialSupervisor>();
            var guidance=GetComponent<MissionGuidance>();if(guidance!=null)Destroy(guidance);
            var mission=ObjectiveManager.Instance;
            if(mission.Level!=null) { briefingTitle.text=mission.Level.title; briefingBody.text=mission.Level.briefing+"\n\nZQSD / WASD : marcher • Souris : regarder\nClic / E : interagir"; }
            if(player != null) player.SetInputBlocked(true);
            if(GuidedBriefing)SetupInstructorBriefing();
        }
        private void Update()
        {
            var mission = ObjectiveManager.Instance; if(mission == null) return;
            bool briefingOpen = mission.Stage == MissionStage.Briefing;
            bool complete = mission.Stage == MissionStage.Complete;
            root.GetComponent<Canvas>().sortingOrder=(briefingOpen||complete)?100:10;
            completion.SetActive(complete);
            if(complete)
            {
                if(completionOpenedAt < 0) completionOpenedAt = Time.unscaledTime;
                int seconds = Mathf.FloorToInt(mission.ElapsedSeconds);
                completionSummary.text = mission.IsTutorial ? "Chef de chantier : bien joué !\nVotre première tuile est remplacée et contrôlée." : mission.Investigation!=null ? mission.HandoverSummary+"\nBilan présenté à Mme Martin" : mission.ValidatedCount+" réparations contrôlées\nMatériaux rapportés • Outils rangés";
                completionSummary.text += "\n\nDurée : "+(seconds/60)+" min "+(seconds%60)+" s";
                completionControls.text=mission.Level!=null && !string.IsNullOrEmpty(mission.Level.nextScene) ? "E : chantier suivant    R : rejouer le tutoriel" : "E / R : rejouer    T : revenir au tutoriel";
                prompt.text = "";
                if(Time.unscaledTime - completionOpenedAt > 0.75f && input != null && Application.isFocused) {
                    if(input.ReplayPressed) mission.RestartMission();
                    else if(input.TutorialPressed && !mission.IsTutorial) mission.ReplayTutorial();
                    else if(input.InteractPressed) mission.ContinueMission();
                }
            }
            briefing.SetActive(briefingOpen);
            crosshair.gameObject.SetActive(!briefingOpen && player != null && !player.InputBlocked);
            objective.text = !mission.InvestigationComplete && mission.Stage==MissionStage.Preparation ? mission.Objective : mission.Stage==MissionStage.Preparation?(mission.Equipment.IsReady&&!mission.Prepared?"Prendre les outils":"Récupérer les protections · "+mission.Equipment.CollectedCount+" / 3"):mission.Stage==MissionStage.RoofAccess?"Rejoindre le toit":mission.Stage==MissionStage.RoofInspection?mission.Objective:mission.Stage==MissionStage.Repair?"Corriger les défauts · "+mission.InstalledCount+" / "+mission.Repairs.Length:mission.Stage==MissionStage.Validation?"Contrôler les réparations · "+mission.ValidatedCount+" / "+mission.Repairs.Length:mission.Objective;
            checklist.text = (mission.Investigation!=null ? "Traces d’eau repérées : "+mission.Investigation.TracesFound+" / "+mission.Investigation.TotalTraces+"\n" : "") + "Défauts de toiture : "+mission.DiagnosedCount+" / "+mission.Repairs.Length;
            bool modal=player!=null&&player.InputBlocked&&!briefingOpen&&!complete;
            prompt.gameObject.SetActive(!briefingOpen&&!complete&&!modal);
            objective.gameObject.SetActive(!briefingOpen&&!complete&&!modal && (tutor==null || !tutor.IsTeaching));checklist.gameObject.SetActive(!briefingOpen&&!complete&&!modal&&mission.Repairs.Length>0);
            if(!briefingOpen && !complete && input != null && input.HintPressed && Application.isFocused) { if(placement!=null&&placement.IsPlacing)placementHelp=!placementHelp; }
            bool placing=placement != null && placement.IsPlacing;
            placementText.gameObject.SetActive(placing);
            if(placing) { placementText.text=placement.Instruction+"\nGlisser : clic maintenu · Molette : tourner · E : poser · H : aide"+(placementHelp?"\nFlèches / ZQSD : déplacer · R : réinitialiser · Échap : annuler":""); placementText.color=placement.IsAligned?new Color(0.4f,1f,0.5f):Color.white; } else placementHelp=false;
            feedback.gameObject.SetActive((tutor==null || !tutor.IsTeaching) && !modal && !briefingOpen && !complete && !placing && (inspection == null || !inspection.IsInspecting));
            if(Time.unscaledTime > feedbackUntil) feedback.text = "";
            if(briefingOpen && input != null && input.InteractPressed && Application.isFocused) AdvanceBriefing();
        }
        public void DismissBriefing()
        {
            if(ObjectiveManager.Instance.Stage != MissionStage.Briefing) return;
            if(briefingCoach!=null)briefingCoach.GetComponent<RooferCharacter>()?.EndConversation();
            ObjectiveManager.Instance.BeginMission();
            if(player != null) player.SetInputBlocked(false);
            briefing.SetActive(false);
        }
        public void SetPrompt(string text) { prompt.text = text; }
        public void ShowFeedback(string text) { feedback.text = text; feedbackUntil = Time.unscaledTime + 7f; }
        public void SetFade(float alpha) { fade.color = new Color(0,0,0,alpha); }
        private TMP_Text Label(string name,Transform parent,Vector2 anchor,Vector2 offset,Vector2 size,int fontSize,TextAlignmentOptions alignment)
        {
            var go = new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)); go.transform.SetParent(parent,false);
            var rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = anchor; rect.pivot = anchor; rect.anchoredPosition = offset; rect.sizeDelta = size;
            var text = go.GetComponent<TextMeshProUGUI>(); text.font = RooferTypography.Font; text.fontSize=fontSize; text.alignment=alignment; text.color=Color.white; text.raycastTarget=false; text.fontSharedMaterial=RooferTypography.Material; text.enableAutoSizing=true; text.fontSizeMin=fontSize*0.85f; text.fontSizeMax=fontSize; text.overflowMode=TextOverflowModes.Ellipsis;
             return text;
        }
        private void Build()
        {
            root = new GameObject("Mission HUD",typeof(Canvas),typeof(CanvasScaler));
            root.transform.SetParent(transform,false);
            var canvas = root.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=10;
            var scaler=root.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080); scaler.matchWidthOrHeight=0.5f;
            objective=Label("Objective",root.transform,new Vector2(0,1),new Vector2(40,-35),new Vector2(760,110),28,TextAlignmentOptions.TopLeft);
            checklist=Label("Equipment",root.transform,new Vector2(0,1),new Vector2(40,-150),new Vector2(950,65),22,TextAlignmentOptions.TopLeft);
            prompt=Label("Interaction",root.transform,new Vector2(0.5f,0.5f),new Vector2(0,-130),new Vector2(1100,70),28,TextAlignmentOptions.Center);
            crosshair=Label("Crosshair",root.transform,new Vector2(0.5f,0.5f),Vector2.zero,new Vector2(30,30),24,TextAlignmentOptions.Center); crosshair.text="+";
            feedback=Label("Feedback",root.transform,new Vector2(0.5f,0),new Vector2(0,175),new Vector2(1250,75),25,TextAlignmentOptions.Center);
            briefing=new GameObject("Briefing",typeof(RectTransform),typeof(Image)); briefing.transform.SetParent(root.transform,false);
            var panel=briefing.GetComponent<RectTransform>(); panel.anchorMin=panel.anchorMax=new Vector2(0.5f,0.5f); panel.sizeDelta=new Vector2(1120,780);
            briefing.GetComponent<Image>().color=new Color(0.025f,0.04f,0.065f,1f);
            var title=Label("Briefing Title",briefing.transform,new Vector2(0.5f,0.5f),new Vector2(0,305),new Vector2(1020,80),38,TextAlignmentOptions.Center); briefingTitle=title; title.text="COUVREUR — PREMIÈRE MISSION";
            var body=Label("Briefing Body",briefing.transform,new Vector2(0.5f,0.5f),new Vector2(0,5),new Vector2(1000,440),27,TextAlignmentOptions.Center);
            briefingBody=body; body.text="Votre mission : remplacer une tuile fissurée.\nRécupérez les équipements sur l'établi bleu,\npuis suivez le chemin balisé jusqu'à l'échelle.\n\nZQSD / WASD : marcher   •   Souris : regarder\nE : interagir";
            var start=Label("Start",briefing.transform,new Vector2(0.5f,0.5f),new Vector2(0,-320),new Vector2(1000,60),30,TextAlignmentOptions.Center); start.text="E - Commencer";
            completion=new GameObject("Mission Complete",typeof(RectTransform),typeof(Image)); completion.transform.SetParent(root.transform,false);
            var completeRect=completion.GetComponent<RectTransform>(); completeRect.anchorMin=completeRect.anchorMax=new Vector2(0.5f,0.5f); completeRect.sizeDelta=new Vector2(1080,600);
            completion.GetComponent<Image>().color=new Color(0.025f,0.04f,0.065f,1f);
            var completeTitle=Label("Completion Title",completion.transform,new Vector2(0.5f,0.5f),new Vector2(0,210),new Vector2(1000,70),40,TextAlignmentOptions.Center); completeTitle.text="MISSION TERMINÉE";
            completionSummary=Label("Completion Summary",completion.transform,new Vector2(0.5f,0.5f),new Vector2(0,10),new Vector2(960,270),28,TextAlignmentOptions.Center);
            var restart=Label("Restart",completion.transform,new Vector2(0.5f,0.5f),new Vector2(0,-225),new Vector2(940,60),30,TextAlignmentOptions.Center); completionControls=restart; restart.text="E - Recommencer la mission";
            completion.SetActive(false);
            placementText=Label("Placement Controls",root.transform,new Vector2(0.5f,0),new Vector2(0,50),new Vector2(1550,170),27,TextAlignmentOptions.Center); placementText.gameObject.SetActive(false);
            var backdrop=placementText.gameObject.AddComponent<UnityEngine.UI.Shadow>(); backdrop.effectColor=Color.black; backdrop.effectDistance=new Vector2(2,-2);
            var fadeObject=new GameObject("Access Fade",typeof(RectTransform),typeof(Image)); fadeObject.transform.SetParent(root.transform,false);
            var fr=fadeObject.GetComponent<RectTransform>(); fr.anchorMin=Vector2.zero; fr.anchorMax=Vector2.one; fr.offsetMin=fr.offsetMax=Vector2.zero;
            fade=fadeObject.GetComponent<Image>(); fade.raycastTarget=false; SetFade(0);
        }
        private void OnDestroy() { if(Instance==this) Instance=null; }
    }
}
