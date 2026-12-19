
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FootballPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5.5f;
    public float sprintSpeed = 8.5f;
    public float acceleration = 18f;
    public float rotationSpeed = 14f;
    public float gravity = -20f;

    [Header("References")]
    public Transform cameraTransform;
    public Animator animator;
    public FootballBall ball;

    [Header("Football")]
    public float kickRange = 2f;
    public float kickCooldown = 0.35f;

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector3 currentVelocity;
    private float verticalVelocity;
    private bool sprinting;
    private float nextKickTime;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        MovePlayer();
        UpdateAnimation();
    }

    void MovePlayer()
    {
        Vector3 forward = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
            : Vector3.forward;

        Vector3 right = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
            : Vector3.right;

        Vector3 direction =
            forward * moveInput.y + right * moveInput.x;

        direction = Vector3.ClampMagnitude(direction, 1f);

        float speed = sprinting ? sprintSpeed : walkSpeed;

        Vector3 targetVelocity = direction * speed;

        currentVelocity = Vector3.MoveTowards(
            currentVelocity,
            targetVelocity,
            acceleration * Time.deltaTime
        );

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalMovement =
            currentVelocity + Vector3.up * verticalVelocity;

        controller.Move(finalMovement * Time.deltaTime);

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    void UpdateAnimation()
    {
        if (animator == null) return;

        animator.SetFloat(
            "Speed",
            currentVelocity.magnitude
        );

        animator.SetBool("Sprint", sprinting);
    }

    // Mobile joystick
    public void SetMoveInput(Vector2 input)
    {
        moveInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void SetSprint(bool enabled)
    {
        sprinting = enabled;
    }

    public void Shoot()
    {
        KickBall(true);
    }

    public void Pass()
    {
        KickBall(false);
    }

    void KickBall(bool powerfulShot)
    {
        if (ball == null) return;
        if (Time.time < nextKickTime) return;

        if (Vector3.Distance(transform.position, ball.transform.position)
            > kickRange)
            return;

        nextKickTime = Time.time + kickCooldown;

        Vector3 direction = transform.forward;

        ball.Kick(direction, powerfulShot);

        if (animator != null)
        {
            animator.SetTrigger(
                powerfulShot ? "Shoot" : "Pass"
            );
        }
    }
}
