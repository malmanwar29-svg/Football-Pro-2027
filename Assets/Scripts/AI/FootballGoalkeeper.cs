
using UnityEngine;

public class FootballGoalkeeper : MonoBehaviour
{
    public Transform ball;

    public float moveSpeed = 6f;
    public float reactionDistance = 22f;
    public float goalWidth = 7f;
    public float diveDistance = 1.8f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (ball == null) return;

        Vector3 target = startPosition;

        if (Vector3.Distance(transform.position, ball.position)
            < reactionDistance)
        {
            target.x = Mathf.Clamp(
                ball.position.x,
                startPosition.x - goalWidth / 2f,
                startPosition.x + goalWidth / 2f);
        }

        target.y = startPosition.y;
        target.z = startPosition.z;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime);

        Vector3 lookDirection = ball.position - transform.position;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(lookDirection),
                8f * Time.deltaTime);
        }
    }

    public void ReactToShot(Vector3 shotDirection)
    {
        Vector3 diveTarget = transform.position +
            shotDirection.normalized * diveDistance;

        diveTarget.x = Mathf.Clamp(
            diveTarget.x,
            startPosition.x - goalWidth / 2f,
            startPosition.x + goalWidth / 2f);

        transform.position = Vector3.MoveTowards(
            transform.position,
            diveTarget,
            moveSpeed * 1.5f * Time.deltaTime);
    }
}
