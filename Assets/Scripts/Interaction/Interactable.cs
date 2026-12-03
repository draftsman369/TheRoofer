using UnityEngine;
namespace TheRoofer
{
    public abstract class Interactable : MonoBehaviour
    {
        public abstract string ActionLabel { get; }
        public virtual bool CanInteract(PlayerInteractor player, out string reason) { reason = ""; return true; }
        public abstract void Interact(PlayerInteractor player);
    }
}
