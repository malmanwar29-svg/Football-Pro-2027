using UnityEngine;

public class FootballTVCamera : MonoBehaviour
{
    public Transform player;
    public Transform ball;
    public Vector3 offset = new Vector3(0f, 19f, -25f);
    public float followSharpness = 5f;
    public float lookHeight = 1.2f;
    [Range(35f, 75f)] public float fieldOfView = 52f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam != null) cam.fieldOfView = fieldOfView;
    }

    private void LateUpdate()
    {
        if (player == null) return;

        Vector3 focus = player.position;
        if (ball != null)
            focus = Vector3.Lerp(player.position, ball.position, 0.28f);

        Vector3 desiredPosition = focus + offset;
        float t = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, t);
        Vector3 lookPoint = focus + Vector3.up * lookHeight;
        Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, t);
    }
}
