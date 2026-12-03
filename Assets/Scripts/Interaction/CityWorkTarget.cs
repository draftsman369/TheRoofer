using UnityEngine;
namespace TheRoofer {
 public enum CityAction { Protection,Toolbox,AccessUp,AccessDown,Client,Drain,Membrane }
 public enum RoofTool { Scraper=1,Brush=2,Roller=3 }
 public sealed class CityWorkTarget:MonoBehaviour {
  public CityAction action;
  public GameObject[] loose,dirt,pressStrips;
  public GameObject patch;
  public int Phase{get;private set;}
  public bool Done{get;private set;}
  public int PatchUsed{get;private set;}
  public float[] Coverage {get;private set;}=new float[3];
  public bool IsWork=>action==CityAction.Drain||action==CityAction.Membrane;
  public RoofTool RequiredTool=>Phase==0?RoofTool.Scraper:Phase==1?RoofTool.Brush:RoofTool.Roller;
  public string Label=>action==CityAction.Protection?"Prendre les protections":action==CityAction.Toolbox?"Mallette d’outils":action==CityAction.AccessUp?"Monter sur la toiture":action==CityAction.AccessDown?"Redescendre":action==CityAction.Client?"Parler au client":Done?"Travail terminé":action==CityAction.Drain?"Examiner l’avaloir":"Examiner la membrane";
  public string Task=>Done?"Contrôle terminé":Phase==0?(action==CityAction.Drain?"Retirez les amas de feuilles":"Retirez les résidus décollés"):Phase==1?"Brossez les trois zones sales":"Marouflez le patch sur toute sa largeur";
  public Vector2 Zone(int index)=>new Vector2((index-1)*.32f,0);
  public float Progress=>(Coverage[0]+Coverage[1]+Coverage[2])/3f;
  public bool Stroke(RoofTool tool,Vector2 from,Vector2 to){
   if(Done||!IsWork||tool!=RequiredTool)return false;
   float travel=Vector2.Distance(from,to);if(travel<.001f||travel>.3f)return false;
   bool changed=false;int samples=Mathf.Max(1,Mathf.CeilToInt(travel/.025f));
   for(int k=1;k<=samples;k++){Vector2 p=Vector2.Lerp(from,to,k/(float)samples);
    for(int i=0;i<3;i++)if(Coverage[i]<1 && Mathf.Abs(p.x-Zone(i).x)<.145f&&Mathf.Abs(p.y)<.34f){Coverage[i]=Mathf.Min(1,Coverage[i]+travel/samples*1.35f);changed=true;}
   }
   if(!changed)return false;
   if(Coverage[0]>=1&&Coverage[1]>=1&&Coverage[2]>=1){Phase++;Coverage=new float[3];if(Phase>=(action==CityAction.Drain?2:3)){Done=true;if(action==CityAction.Membrane)PatchUsed=1;}}
   Refresh();return true;
  }
  void Start(){Refresh();}
  void Refresh(){for(int i=0;i<3;i++){
   if(loose!=null&&i<loose.Length&&loose[i]!=null){loose[i].SetActive(Phase==0&&!Done);loose[i].transform.localScale=new Vector3(.24f,.07f*Mathf.Max(.04f,1-Coverage[i]),.55f);}
   if(dirt!=null&&i<dirt.Length&&dirt[i]!=null){dirt[i].SetActive(Phase<=1&&!Done);dirt[i].transform.localScale=new Vector3(.26f*(Phase==1?Mathf.Max(.02f,1-Coverage[i]):1),.012f,.58f);}
   if(pressStrips!=null&&i<pressStrips.Length&&pressStrips[i]!=null)pressStrips[i].SetActive(Phase==2&&Coverage[i]<1&&!Done);
  }if(patch!=null)patch.SetActive(Phase>=2);}
 }
}