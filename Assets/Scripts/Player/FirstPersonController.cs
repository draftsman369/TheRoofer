using UnityEngine;
namespace TheRoofer
{
    // Coordinates player control and preserves the API used by inspection.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(InputReader), typeof(PlayerMovement), typeof(PlayerLook))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        private InputReader input;
        private PlayerMovement movement;
        private PlayerLook look;
        public bool InputBlocked { get; private set; }
        private int inputResumeFrame;
        public bool CanAcceptInput => !InputBlocked && Time.frameCount >= inputResumeFrame;
        public void SetInputBlocked(bool blocked)
        {
            if (InputBlocked == blocked) return;
            InputBlocked = blocked;
            if (!blocked) inputResumeFrame = Time.frameCount + 1;
        }
        private void Awake()
        {
            input = GetComponent<InputReader>();
            movement = GetComponent<PlayerMovement>();
            look = GetComponent<PlayerLook>();
        }
        private void OnEnable() { SetCursor(true); }
        private void OnDisable() { SetCursor(false); }
        private void OnApplicationFocus(bool focused) { if (!focused) SetCursor(false); }
        private static void SetCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
        private void Update()
        {
            if (InputBlocked || Time.frameCount < inputResumeFrame) return;
            if (input.ReleaseCursorPressed) SetCursor(false);
            else if (input.CaptureCursorPressed && Application.isFocused) SetCursor(true);
            bool active = Application.isFocused && Cursor.lockState == CursorLockMode.Locked;
            if (active) look.Tick(input.Look);
            movement.Tick(active ? input.Move : Vector2.zero, Time.deltaTime);
        }
    }
}
