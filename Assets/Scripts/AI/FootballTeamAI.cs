
using UnityEngine;

public class FootballTeamAI : MonoBehaviour
{
    [Header("Team")]
    public Transform[] teammates;
    public Transform ball;
    public Transform controlledPlayer;

    [Header("Movement")]
    public float moveSpeed = 4.8f;
    public float sprintSpeed = 7f;
    public float rotationSpeed = 8f;
    public float supportDistance = 9f;

    [Header("Field")]
    public float fieldLimitX = 32f;
    public float fieldLimitZ = 50f;

    private void Update()
    {
        if (ball == null || teammates == null) return;

        foreach (Transform player in teammates)
        {
            if (player == null || player == controlledPlayer)
                continue;

            MoveAIPlayer(player);
        }
    }

    void MoveAIPlayer(Transform player)
    {
        float distanceToBall =
            Vector3.Distance(player.position, ball.position);

        Vector3 target;

        if (distanceToBall < 13f)
        {
            // الضغط على حامل الكرة
            target = ball.position;
        }
        else
        {
            // التحرك لمساندة الفريق
            Vector3 supportOffset =
                (player.position - controlledPlayer.position).normalized
                * supportDistance;

            target = controlledPlayer.position + supportOffset;
        }

        target.y = player.position.y;

        target.x = Mathf.Clamp(
            target.x, -fieldLimitX, fieldLimitX);

        target.z = Mathf.Clamp(
            target.z, -fieldLimitZ, fieldLimitZ);

        float speed = distanceToBall < 13f
            ? sprintSpeed : moveSpeed;

        player.position = Vector3.MoveTowards(
            player.position,
            target,
            speed * Time.deltaTime);

        Vector3 direction = target - player.position;

        if (direction.sqrMagnitude > 0.05f)
        {
            Quaternion rotation =
                Quaternion.LookRotation(direction);

            player.rotation = Quaternion.Slerp(
                player.rotation,
                rotation,
                rotationSpeed * Time.deltaTime);
        }
    }

    public Transform FindClosestTeammate()
    {
        Transform closest = null;
        float shortestDistance = Mathf.Infinity;

        foreach (Transform player in teammates)
        {
            if (player == null) continue;

            float distance =
                Vector3.Distance(player.position, ball.position);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                closest = player;
            }
        }

        return closest;
    }
}
