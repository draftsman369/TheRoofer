using TMPro;
using UnityEngine;
namespace TheRoofer {
 public static class RooferTypography {
 private static TMP_FontAsset font; private static Material material;
 public static TMP_FontAsset Font => font != null ? font : (font=Resources.Load<TMP_FontAsset>("Typography/Roofer Sans SDF"));
 public static Material Material => material != null ? material : (material=Resources.Load<Material>("Typography/Roofer Text"));
 }
}