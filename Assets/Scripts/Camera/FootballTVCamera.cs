
using UnityEngine;

public class FootballTVCamera : MonoBehaviour
{
    public Transform player;
    public Transform ball;

    public Vector3 offset = new Vector3(0, 20, -24);

    public float followSpeed = 3.5f;
    public float rotationSpeed = 4f;

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 focus = player.position;

        if (ball != null)
        {
            focus = Vector3.Lerp(
                player.position,
                ball.position,
                0.4f);
        }

        Vector3 targetPosition = focus + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime);

        Quaternion targetRotation =
            Quaternion.LookRotation(
                focus + Vector3.up * 2f - transform.position);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }
}
