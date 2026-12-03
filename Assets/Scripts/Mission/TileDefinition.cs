using UnityEngine;
namespace TheRoofer {
 [CreateAssetMenu(menuName="Roofer/Tile type")]
 public sealed class TileDefinition : ScriptableObject {
  public string displayName;
  [TextArea(2,5)] public string description;
  public GameObject visualPrefab;
  public Material material;
 }
}