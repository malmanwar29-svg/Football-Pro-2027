using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class FootballBall : MonoBehaviour
{
    public float maxSpeed = 32f;
    public float groundRollDamping = 0.35f;
    private Rigidbody body;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 0.43f;
        body.linearDamping = groundRollDamping;
        body.angularDamping = 0.08f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void FixedUpdate()
    {
        if (body.linearVelocity.magnitude > maxSpeed)
            body.linearVelocity = body.linearVelocity.normalized * maxSpeed;
    }

    public void Kick(Vector3 velocity)
    {
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.AddForce(velocity, ForceMode.VelocityChange);
    }

    public void KickTowards(Vector3 target, float power, float lift)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) direction = Vector3.forward;
        direction.Normalize();
        Kick(direction * power + Vector3.up * lift);
    }

    public void StopBall()
    {
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }
}
