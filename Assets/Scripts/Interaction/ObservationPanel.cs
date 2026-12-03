using UnityEngine;using UnityEngine.UI;using TMPro;
namespace TheRoofer {
 // Environmental evidence stays in place while the player reads the observation.
 public sealed class ObservationPanel:MonoBehaviour {
  GameObject root; TMP_Text title,body,controls; System.Action accepted; FirstPersonController controller; InputReader input; float opened;
  public bool IsOpen=>root!=null&&root.activeSelf;
  void Awake(){controller=GetComponent<FirstPersonController>();input=GetComponent<InputReader>();Build();}
  public void Open(string heading,string text,System.Action onAccepted,string confirmLabel="Noter l’observation"){
   if(IsOpen||controller.InputBlocked)return;
   title.text=heading;body.text=text;controls.text="[E] "+confirmLabel+"     [Échap] Fermer";accepted=onAccepted;opened=Time.unscaledTime;
   controller.SetInputBlocked(true);root.SetActive(true);
  }
  public void Close(bool confirm){if(!IsOpen)return;root.SetActive(false);controller.SetInputBlocked(false);var callback=accepted;accepted=null;if(confirm)callback?.Invoke();}
  void Update(){if(!IsOpen||!Application.isFocused||!input.isActiveAndEnabled||Time.unscaledTime-opened<.25f)return;if(input.ReleaseCursorPressed)Close(false);else if(input.InteractPressed)Close(true);}
  TMP_Text Label(string name,Vector2 pos,Vector2 size,int font){var g=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(root.transform,false);var r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,0);r.anchoredPosition=pos;r.sizeDelta=size;var t=g.GetComponent<TextMeshProUGUI>();t.font=RooferTypography.Font;t.fontSharedMaterial=RooferTypography.Material;t.fontSize=font;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;return t;}
  void Build(){root=new GameObject("Observation",typeof(Canvas),typeof(CanvasScaler));root.transform.SetParent(transform,false);root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;root.GetComponent<Canvas>().sortingOrder=26;var s=root.GetComponent<CanvasScaler>();s.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;s.referenceResolution=new Vector2(1920,1080);s.matchWidthOrHeight=.5f;
   var bg=new GameObject("Background",typeof(RectTransform),typeof(Image));bg.transform.SetParent(root.transform,false);var r=bg.GetComponent<RectTransform>();r.anchorMin=new Vector2(0,0);r.anchorMax=new Vector2(1,0);r.pivot=new Vector2(.5f,0);r.sizeDelta=new Vector2(0,250);bg.GetComponent<Image>().color=new Color(.025f,.04f,.055f,.97f);
   title=Label("Title",new Vector2(0,205),new Vector2(1400,45),30);body=Label("Observation",new Vector2(0,125),new Vector2(1400,100),26);controls=Label("Controls",new Vector2(0,35),new Vector2(1400,40),22);root.SetActive(false);
  }
  void OnDisable(){Close(false);}
 }
}
