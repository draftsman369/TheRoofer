using UnityEngine;
using System.Collections.Generic;
namespace TheRoofer
{
    public sealed class SafetyEquipmentTracker : MonoBehaviour
    {
        [Tooltip("Prototype equipment list; confirm final requirements with a qualified trainer.")]
        [SerializeField] private string[] requiredEquipment = { "Helmet", "Gloves", "Safety boots" };
        private readonly HashSet<string> collected = new HashSet<string>();
        public int RequiredCount => new HashSet<string>(requiredEquipment).Count;
        public int CollectedCount { get { int count=0; foreach(var id in new HashSet<string>(requiredEquipment)) if(collected.Contains(id)) count++; return count; } }
        public bool IsReady => RequiredCount > 0 && CollectedCount == RequiredCount;
        public string MissingEquipment
        {
            get { var missing = new List<string>(); foreach(var id in requiredEquipment) if(!collected.Contains(id)) missing.Add(DisplayName(id)); return string.Join(", ",missing); }
        }
        public static string DisplayName(string id)
        {
            switch(id) { case "Helmet": return "Casque"; case "Gloves": return "Gants"; case "Safety boots": return "Chaussures de sécurité"; default: return id; }
        }
        public bool Has(string id) => collected.Contains(id);
        public bool Collect(string id)
        {
            if(System.Array.IndexOf(requiredEquipment,id) < 0 || !collected.Add(id)) return false;
            ObjectiveManager.Instance?.RefreshPreparation(); return true;
        }
    }
}
