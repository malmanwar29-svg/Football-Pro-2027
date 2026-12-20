using UnityEngine;

namespace FootballPro2027
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotorV19 : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 3.2f;
        public float runSpeed = 5.5f;
        public float sprintSpeed = 7.2f;
        public float acceleration = 14f;
        public float rotationSpeed = 12f;
        public float gravity = -22f;
        public Transform cameraTransform;

        [Header("Animation")]
        public Animator animator;

        private CharacterController controller;
        private Vector2 input;
        private bool sprinting;
        private Vector3 verticalVelocity;
        private float currentSpeed;

        public Vector3 PlanarVelocity { get; private set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (!animator) animator = GetComponentInChildren<Animator>();
            if (!cameraTransform && Camera.main) cameraTransform = Camera.main.transform;
        }

        public void SetMoveInput(Vector2 value) => input = Vector2.ClampMagnitude(value, 1f);
        public void SetSprint(bool value) => sprinting = value;

        private void Update()
        {
            Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
            Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
            forward.y = 0f; right.y = 0f;
            forward.Normalize(); right.Normalize();

            Vector3 desired = (forward * input.y + right * input.x);
            if (desired.sqrMagnitude > 1f) desired.Normalize();

            float targetSpeed = input.sqrMagnitude < 0.01f ? 0f :
                (sprinting ? sprintSpeed : (input.magnitude > 0.7f ? runSpeed : walkSpeed));

            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
            PlanarVelocity = desired * currentSpeed;

            if (desired.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(desired, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move((PlanarVelocity + verticalVelocity) * Time.deltaTime);

            if (animator)
            {
                animator.SetFloat("Speed", PlanarVelocity.magnitude / Mathf.Max(0.1f, sprintSpeed), 0.12f, Time.deltaTime);
                animator.SetBool("Sprint", sprinting && input.sqrMagnitude > 0.01f);
            }
        }
    }
}
