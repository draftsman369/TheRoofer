using UnityEngine;
namespace TheRoofer
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float walkSpeed = 4.5f;
        [SerializeField] private float gravity = -22f;
        private CharacterController controller;
        private float verticalSpeed;
        private void Awake() { controller = GetComponent<CharacterController>(); }
        public void Tick(Vector2 input, float deltaTime)
        {
            if (!isActiveAndEnabled || !controller.enabled || deltaTime <= 0f) return;
            if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
            verticalSpeed = Mathf.Max(verticalSpeed + Mathf.Min(gravity, -0.01f) * deltaTime, -50f);
            input = Vector2.ClampMagnitude(input, 1f);
            Vector3 velocity = (transform.right * input.x + transform.forward * input.y) * walkSpeed;
            velocity.y = verticalSpeed;
            CollisionFlags collisions = controller.Move(velocity * deltaTime);
            if ((collisions & CollisionFlags.Below) != 0) verticalSpeed = -2f;
        }
    }
}
