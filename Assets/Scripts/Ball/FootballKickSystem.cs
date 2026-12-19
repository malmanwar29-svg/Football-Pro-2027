
using UnityEngine;

public class FootballKickSystem : MonoBehaviour
{
    [Header("References")]
    public FootballBall ball;
    public Transform player;
    public Transform opponentGoal;
    public Transform[] teammates;

    [Header("Kick Settings")]
    public float kickRange = 2.2f;
    public float shotAccuracy = 0.12f;
    public float passAccuracy = 0.04f;
    public float kickCooldown = 0.4f;

    private float nextKickTime;

    // تسديد باتجاه المرمى
    public void ShootAtGoal()
    {
        if (!CanKick() || opponentGoal == null) return;

        Vector3 target = opponentGoal.position;
        target.y = ball.transform.position.y;

        // انحراف بسيط حتى لا تكون كل التسديدات متطابقة
        target.x += Random.Range(-shotAccuracy, shotAccuracy) * 10f;

        Vector3 direction = target - ball.transform.position;

        if (direction.sqrMagnitude < 0.01f) return;

        ball.Kick(direction.normalized, true);
        nextKickTime = Time.time + kickCooldown;
    }

    // اختيار زميل مناسب للتمرير
    public void SmartPass()
    {
        if (!CanKick()) return;

        Transform target = FindBestTeammate();

        if (target == null) return;

        Vector3 aimPoint = target.position;
        aimPoint.y = ball.transform.position.y;

        aimPoint.x += Random.Range(-passAccuracy, passAccuracy) * 5f;

        Vector3 direction = aimPoint - ball.transform.position;

        if (direction.sqrMagnitude < 0.01f) return;

        ball.Kick(direction.normalized, false);
        nextKickTime = Time.time + kickCooldown;
    }

    Transform FindBestTeammate()
    {
        if (teammates == null || player == null) return null;

        Transform best = null;
        float bestScore = float.NegativeInfinity;

        foreach (Transform teammate in teammates)
        {
            if (teammate == null || teammate == player)
                continue;

            Vector3 offset = teammate.position - player.position;
            float distance = offset.magnitude;

            if (distance < 2f || distance > 25f)
                continue;

            // تفضيل الزميل الموجود أمام اللاعب
            float forwardScore =
                Vector3.Dot(player.forward, offset.normalized);

            float distanceScore = 1f - distance / 25f;

            float score = forwardScore * 2f + distanceScore;

            if (score > bestScore)
            {
                bestScore = score;
                best = teammate;
            }
        }

        return best;
    }

    bool CanKick()
    {
        if (ball == null || player == null)
            return false;

        if (Time.time < nextKickTime)
            return false;

        return Vector3.Distance(
            player.position,
            ball.transform.position
        ) <= kickRange;
    }
}
