
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FootballBall : MonoBehaviour
{
    public float shotPower = 18f;
    public float passPower = 9f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 0.43f;
        rb.linearDamping = 0.05f;
        rb.angularDamping = 0.08f;
    }

    public void Shoot(Vector3 direction)
    {
        rb.AddForce(
            direction.normalized * shotPower,
            ForceMode.Impulse
        );
    }

    public void Pass(Vector3 direction)
    {
        rb.AddForce(
            direction.normalized * passPower,
            ForceMode.Impulse
        );
    }
}
