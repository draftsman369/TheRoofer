using UnityEngine;using UnityEngine.UI;using UnityEngine.InputSystem;using TMPro;
namespace TheRoofer{
public sealed class RooferToolBelt:MonoBehaviour{
 public GameObject[] models=new GameObject[5];public Sprite[] icons=new Sprite[5];
 public int Selected{get;private set;}public bool Available=>ObjectiveManager.Instance!=null&&ObjectiveManager.Instance.ToolsCollected&&!ObjectiveManager.Instance.ToolsReturned;
 public string[] names={"Mains","Lève-tuile","Brosse","Pince","Marteau"};
 GameObject canvas,held;Transform mount;Image[] slots=new Image[5];TMP_Text[] labels=new TMP_Text[5];FirstPersonController controller;InputReader input;TileToolWork work;PlayerInspection inspection;PlayerTilePlacement placement;float switched;
 void Awake(){controller=GetComponent<FirstPersonController>();input=GetComponent<InputReader>();work=GetComponent<TileToolWork>();inspection=GetComponent<PlayerInspection>();placement=GetComponent<PlayerTilePlacement>();mount=new GameObject("Outil équipé").transform;mount.SetParent(GetComponentInChildren<Camera>().transform,false);mount.localPosition=new Vector3(.32f,-.27f,.55f);mount.localRotation=Quaternion.Euler(-15,-25,-15);Build();}
 public bool Select(int index){if(!Available||index<0||index>=5)return false;if(Selected==index)return true;Selected=index;switched=Time.unscaledTime;if(held!=null)Destroy(held);if(models[index]!=null){held=Instantiate(models[index],mount);held.transform.localPosition=Vector3.zero;held.transform.localRotation=Quaternion.identity;}if(work!=null&&work.SelectedTool!=index)work.Select(index);return true;}
 public bool Cycle(int direction)=>Select((Selected+(direction<0?4:1))%5);
 public GameObject CreateWorkModel(int index,Transform parent){if(index<0||index>=models.Length||models[index]==null)return null;return Instantiate(models[index],parent);}
 bool AcceptInput=>Available&&(!controller.InputBlocked||(work!=null&&work.IsActive))&&!(placement!=null&&placement.IsPlacing);
 void Update(){bool available=Available;bool show=available&&(!controller.InputBlocked||(work!=null&&work.IsActive));canvas.SetActive(show);mount.gameObject.SetActive(show&&(work==null||!work.IsActive)&&Selected!=0&&ObjectiveManager.Instance.CarriedTile==null);
 if(show){for(int i=0;i<5;i++){slots[i].color=i==Selected?new Color(.72f,.45f,.12f,.98f):new Color(.035f,.055f,.07f,.94f);labels[i].color=i==Selected?new Color(1,.9f,.62f):Color.white;}
 float t=Mathf.Clamp01((Time.unscaledTime-switched)/.22f);mount.localPosition=new Vector3(.32f,-.27f-(1-t)*.25f,.55f);}
 if(!Application.isFocused||!input.isActiveAndEnabled||!AcceptInput)return;var k=Keyboard.current;if(k==null)return;
 var keys=new[]{k.digit1Key,k.digit2Key,k.digit3Key,k.digit4Key,k.digit5Key};var pads=new[]{k.numpad1Key,k.numpad2Key,k.numpad3Key,k.numpad4Key,k.numpad5Key};
 for(int i=0;i<5;i++)if(keys[i].wasPressedThisFrame||pads[i].wasPressedThisFrame)Select(i);
 if(k.leftArrowKey.wasPressedThisFrame)Cycle(-1);if(k.rightArrowKey.wasPressedThisFrame)Cycle(1);
 }
 TMP_Text Label(Transform parent,string value,Vector2 p,Vector2 size,int font){var g=new GameObject("Texte",typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(parent,false);var rt=g.GetComponent<RectTransform>();rt.anchoredPosition=p;rt.sizeDelta=size;var t=g.GetComponent<TextMeshProUGUI>();t.font=RooferTypography.Font;t.fontSharedMaterial=RooferTypography.Material;t.text=value;t.fontSize=font;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;return t;}
 void Build(){canvas=new GameObject("Ceinture à outils",typeof(Canvas),typeof(CanvasScaler));canvas.transform.SetParent(transform,false);canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;canvas.GetComponent<Canvas>().sortingOrder=24;var s=canvas.GetComponent<CanvasScaler>();s.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;s.referenceResolution=new Vector2(1920,1080);s.matchWidthOrHeight=.5f;
 for(int i=0;i<5;i++){var g=new GameObject(names[i],typeof(RectTransform),typeof(Image));g.transform.SetParent(canvas.transform,false);var rt=g.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=new Vector2(.5f,0);rt.pivot=new Vector2(.5f,0);rt.anchoredPosition=new Vector2((i-2)*130,20);rt.sizeDelta=new Vector2(120,115);slots[i]=g.GetComponent<Image>();slots[i].raycastTarget=false;
 var icon=new GameObject("Icône",typeof(RectTransform),typeof(Image));icon.transform.SetParent(g.transform,false);var ir=icon.GetComponent<RectTransform>();ir.anchoredPosition=new Vector2(0,8);ir.sizeDelta=new Vector2(65,65);var im=icon.GetComponent<Image>();im.sprite=icons[i];im.preserveAspect=true;im.raycastTarget=false;if(icons[i]==null)im.enabled=false;
 Label(g.transform,(i+1).ToString(),new Vector2(-44,42),new Vector2(25,25),20);labels[i]=Label(g.transform,names[i],new Vector2(0,-40),new Vector2(116,27),19);}
 var hint=Label(canvas.transform,"1–5 / pavé numérique · Flèches gauche / droite",Vector2.zero,new Vector2(800,18),16);var hr=hint.GetComponent<RectTransform>();hr.anchorMin=hr.anchorMax=new Vector2(.5f,0);hr.anchoredPosition=new Vector2(0,10);canvas.SetActive(false);}
 void OnDisable(){if(canvas!=null)canvas.SetActive(false);if(mount!=null)mount.gameObject.SetActive(false);}
}}
