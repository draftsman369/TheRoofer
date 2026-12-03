using UnityEngine;
namespace TheRoofer {
 [CreateAssetMenu(menuName="Roofer/Level")]
 public sealed class LevelDefinition : ScriptableObject {
  public string title;
  [TextArea(4,10)] public string briefing;
  public bool tutorial=true;
  public bool handsOnTools;
  public bool guidedStorm;
  public string nextScene;
  public string tutorialScene="Assets/Scenes/Tutorial.unity";
 }
}