
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FootballDribbling : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public FootballBall ball;

    [Header("Dribbling")]
    public float controlDistance = 1.35f;
    public float dribbleSpeed = 8f;
    public float sprintDribbleSpeed = 11f;
    public float sideControl = 0.65f;
    public float ballHeight = 0.22f;

    [Header("Skill Moves")]
    public float skillCooldown = 1.2f;
    public float skillForce = 4f;

    private Rigidbody ballBody;
    private float nextSkillTime;
    private bool sprinting;

    void Awake()
    {
        if (ball != null)
            ballBody = ball.GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (player == null || ball == null || ballBody == null)
            return;

        float distance = Vector3.Distance(
            player.position, ball.transform.position);

        if (distance > controlDistance)
            return;

        Vector3 forward = player.forward;
        Vector3 target = player.position
            + forward * controlDistance
            + player.right * sideControl * 0.15f;

        target.y = ballHeight;

        Vector3 difference = target - ballBody.position;
        Vector3 desiredVelocity = difference * dribbleSpeed;

        float speed = sprinting
            ? sprintDribbleSpeed : dribbleSpeed;

        desiredVelocity = Vector3.ClampMagnitude(
            desiredVelocity, speed);

        ballBody.AddForce(
            desiredVelocity - ballBody.linearVelocity,
            ForceMode.Acceleration);
    }

    public void SetSprinting(bool value)
    {
        sprinting = value;
    }

    public void SkillMove(float direction)
    {
        if (Time.time < nextSkillTime ||
            player == null || ball == null || ballBody == null)
            return;

        if (Vector3.Distance(
            player.position, ball.transform.position) > 2f)
            return;

        nextSkillTime = Time.time + skillCooldown;

        Vector3 moveDirection =
            (player.forward + player.right * direction).normalized;

        ballBody.AddForce(
            moveDirection * skillForce,
            ForceMode.Impulse);
    }

    public void SkillLeft()
    {
        SkillMove(-1f);
    }

    public void SkillRight()
    {
        SkillMove(1f);
    }
}
