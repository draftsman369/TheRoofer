using UnityEngine;
using UnityEngine.InputSystem;
namespace TheRoofer
{
    [DisallowMultipleComponent]
    public sealed class InputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset playerControls;
        private InputActionAsset instance;
        private InputActionMap player;
        private InputAction move, look, interact, cancel, click, hint, replay, tutorial;
        public Vector2 Move => move != null && isActiveAndEnabled ? Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f) : Vector2.zero;
        public Vector2 Look => look != null && isActiveAndEnabled ? look.ReadValue<Vector2>() : Vector2.zero;
        public bool InteractPressed => isActiveAndEnabled && interact != null && interact.WasPressedThisFrame();
        public bool ReleaseCursorPressed => isActiveAndEnabled && cancel != null && cancel.WasPressedThisFrame();
        public bool CaptureCursorPressed => isActiveAndEnabled && click != null && click.WasPressedThisFrame();
        public bool HintPressed => isActiveAndEnabled && hint != null && hint.WasPressedThisFrame();
        public bool ReplayPressed => isActiveAndEnabled && replay != null && replay.WasPressedThisFrame();
        public bool TutorialPressed => isActiveAndEnabled && tutorial != null && tutorial.WasPressedThisFrame();
        private void Awake()
        {
            if (playerControls == null) { Debug.LogError("Assign PlayerControls to InputReader.", this); enabled = false; return; }
            instance = Instantiate(playerControls);
            player = instance.FindActionMap("Player", true);
            move = player.FindAction("Move", true); look = player.FindAction("Look", true);
            interact = player.FindAction("Interact", true);
            cancel = player.FindAction("Cancel", true); click = player.FindAction("Click", true); hint=player.FindAction("Hint"); replay=player.FindAction("Replay"); tutorial=player.FindAction("Tutorial");
        }
        private void OnEnable() { player?.Enable(); }
        private void OnDisable() { player?.Disable(); }
        private void OnDestroy() { if (instance != null) Destroy(instance); }
    }
}
