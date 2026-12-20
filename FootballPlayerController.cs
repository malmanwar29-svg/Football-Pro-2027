using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FootballPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4.2f;
    public float runSpeed = 6.2f;
    public float sprintSpeed = 8.0f;
    public float acceleration = 18f;
    public float rotationSpeed = 12f;
    public float gravity = -22f;

    [Header("References")]
    public Transform cameraTransform;
    public FootballBall ball;
    public Transform opponentGoal;

    private CharacterController controller;
    private Vector2 moveInput;
    private bool sprinting;
    private Vector3 verticalVelocity;
    private Vector3 planarVelocity;

    public Vector3 FacingDirection => transform.forward;
    public bool HasMoveInput => moveInput.sqrMagnitude > 0.01f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    public void SetMoveInput(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);
    public void SetSprint(bool value) => sprinting = value;

    private void Update()
    {
        Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 desired = (forward * moveInput.y + right * moveInput.x);
        if (desired.sqrMagnitude > 1f) desired.Normalize();

        float targetSpeed = sprinting ? sprintSpeed : (HasMoveInput ? runSpeed : 0f);
        Vector3 targetVelocity = desired * targetSpeed;
        planarVelocity = Vector3.MoveTowards(planarVelocity, targetVelocity, acceleration * Time.deltaTime);

        if (desired.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(desired, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;
        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 motion = planarVelocity + Vector3.up * verticalVelocity.y;
        controller.Move(motion * Time.deltaTime);
    }

    public void Shoot()
    {
        if (ball == null) return;
        Vector3 target = opponentGoal ? opponentGoal.position : transform.position + transform.forward * 30f;
        ball.KickTowards(target, 19f, 2.2f);
    }

    public void Pass()
    {
        if (ball == null) return;
        ball.Kick(transform.forward * 10f + Vector3.up * 0.7f);
    }

    public void Tackle()
    {
        // نقطة ربط للحركة الدفاعية؛ أضف نظام الالتحام بعد تجهيز أنيميشن اللاعب.
    }
}
