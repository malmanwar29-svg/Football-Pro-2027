
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    public Animator animator;
    public CharacterController characterController;

    [Header("Animation Settings")]
    public float animationSmooth = 0.12f;
    public float sprintThreshold = 6f;

    private Vector3 lastPosition;
    private float currentSpeed;

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (characterController == null)
            characterController =
                GetComponentInParent<CharacterController>();

        lastPosition = transform.position;
    }

    void Update()
    {
        float speed = 0f;

        if (characterController != null)
        {
            speed = characterController.velocity.magnitude;
        }
        else
        {
            Vector3 movement =
                transform.position - lastPosition;

            speed = movement.magnitude /
                    Mathf.Max(Time.deltaTime, 0.001f);
        }

        lastPosition = transform.position;

        currentSpeed = Mathf.Lerp(
            currentSpeed,
            speed,
            animationSmooth
        );

        animator.SetFloat("Speed", currentSpeed);
        animator.SetBool(
            "Sprint",
            currentSpeed >= sprintThreshold
        );
    }

    public void PlayShoot()
    {
        animator.SetTrigger("Shoot");
    }

    public void PlayPass()
    {
        animator.SetTrigger("Pass");
    }

    public void PlayTackle()
    {
        animator.SetTrigger("Tackle");
    }

    public void PlayCelebrate()
    {
        animator.SetTrigger("Celebrate");
    }
}
