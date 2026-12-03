using UnityEngine;
namespace TheRoofer
{
    [DisallowMultipleComponent]
    public sealed class PlayerLook : MonoBehaviour
    {
        [SerializeField] private Transform playerCamera;
        [SerializeField, Min(0.01f)] private float mouseSensitivity = 0.12f;
        [SerializeField, Range(1f, 89f)] private float pitchLimit = 85f;
        private float pitch;
        private void Awake()
        {
            if (playerCamera == null)
            {
                var camera = GetComponentInChildren<Camera>();
                if (camera != null) playerCamera = camera.transform;
            }
            if (playerCamera == null) { Debug.LogError("PlayerLook needs a player camera.", this); enabled = false; return; }
            pitch = Mathf.DeltaAngle(0f, playerCamera.localEulerAngles.x);
        }
        public void ResetPitch(){pitch=0;if(playerCamera!=null)playerCamera.localRotation=Quaternion.identity;}
        public void Tick(Vector2 delta)
        {
            if (!isActiveAndEnabled || playerCamera == null) return;
            delta *= mouseSensitivity;
            transform.Rotate(0f, delta.x, 0f);
            pitch = Mathf.Clamp(pitch - delta.y, -pitchLimit, pitchLimit);
            playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
