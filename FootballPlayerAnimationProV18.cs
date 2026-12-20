using UnityEngine;

/// <summary>
/// V18 animation bridge for a football player.
/// Attach to the same GameObject as the Animator.
/// Animator parameters (create them with these exact names):
/// Speed (Float), Sprint (Bool), DirectionX (Float), DirectionY (Float),
/// Shoot (Trigger), Pass (Trigger), Tackle (Trigger), Skill (Trigger), Celebrate (Trigger).
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public class FootballPlayerAnimationProV18 : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Rigidbody playerRigidbody;

    [Header("Animation tuning")]
    [SerializeField, Min(0.01f)] private float smoothing = 10f;
    [SerializeField, Min(0.1f)] private float runSpeedForFullBlend = 6f;
    [SerializeField] private bool useLocalDirection = true;

    private Vector3 lastPosition;
    private float smoothedSpeed;
    private float smoothedX;
    private float smoothedY;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int SprintHash = Animator.StringToHash("Sprint");
    private static readonly int DirectionXHash = Animator.StringToHash("DirectionX");
    private static readonly int DirectionYHash = Animator.StringToHash("DirectionY");
    private static readonly int ShootHash = Animator.StringToHash("Shoot");
    private static readonly int PassHash = Animator.StringToHash("Pass");
    private static readonly int TackleHash = Animator.StringToHash("Tackle");
    private static readonly int SkillHash = Animator.StringToHash("Skill");
    private static readonly int CelebrateHash = Animator.StringToHash("Celebrate");

    private void Awake()
    {
        if (!animator) animator = GetComponent<Animator>();
        if (!characterController) characterController = GetComponent<CharacterController>();
        if (!playerRigidbody) playerRigidbody = GetComponent<Rigidbody>();
        lastPosition = transform.position;

        if (animator) animator.applyRootMotion = false;
    }

    private void Update()
    {
        if (!animator) return;

        Vector3 velocity = ReadVelocity();
        Vector3 planarVelocity = new Vector3(velocity.x, 0f, velocity.z);
        float targetSpeed = Mathf.Clamp01(planarVelocity.magnitude / runSpeedForFullBlend);

        Vector3 localVelocity = useLocalDirection
            ? transform.InverseTransformDirection(planarVelocity)
            : planarVelocity;

        float targetX = Mathf.Clamp(localVelocity.x / runSpeedForFullBlend, -1f, 1f);
        float targetY = Mathf.Clamp(localVelocity.z / runSpeedForFullBlend, -1f, 1f);
        float blend = 1f - Mathf.Exp(-smoothing * Time.deltaTime);

        smoothedSpeed = Mathf.Lerp(smoothedSpeed, targetSpeed, blend);
        smoothedX = Mathf.Lerp(smoothedX, targetX, blend);
        smoothedY = Mathf.Lerp(smoothedY, targetY, blend);

        animator.SetFloat(SpeedHash, smoothedSpeed);
        animator.SetFloat(DirectionXHash, smoothedX);
        animator.SetFloat(DirectionYHash, smoothedY);
    }

    private Vector3 ReadVelocity()
    {
        if (characterController && characterController.enabled)
            return characterController.velocity;

        if (playerRigidbody)
#if UNITY_6000_0_OR_NEWER
            return playerRigidbody.linearVelocity;
#else
            return playerRigidbody.velocity;
#endif

        Vector3 velocity = (transform.position - lastPosition) / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPosition = transform.position;
        return velocity;
    }

    public void SetSprinting(bool value)
    {
        if (animator) animator.SetBool(SprintHash, value);
    }

    public void PlayShoot()     { if (animator) animator.SetTrigger(ShootHash); }
    public void PlayPass()      { if (animator) animator.SetTrigger(PassHash); }
    public void PlayTackle()    { if (animator) animator.SetTrigger(TackleHash); }
    public void PlaySkill()     { if (animator) animator.SetTrigger(SkillHash); }
    public void PlayCelebrate() { if (animator) animator.SetTrigger(CelebrateHash); }
}
