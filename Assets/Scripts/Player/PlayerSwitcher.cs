
using UnityEngine;

public class PlayerSwitcher : MonoBehaviour
{
    public Transform[] teamPlayers;
    public FootballPlayerController currentPlayer;
    public FootballBall ball;

    public void SwitchToClosestPlayer()
    {
        if (ball == null || teamPlayers == null) return;

        Transform closest = null;
        float bestDistance = Mathf.Infinity;

        foreach (Transform player in teamPlayers)
        {
            if (player == null) continue;

            float distance =
                Vector3.Distance(player.position, ball.transform.position);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                closest = player;
            }
        }

        if (closest == null) return;

        if (currentPlayer != null)
            currentPlayer.enabled = false;

        currentPlayer =
            closest.GetComponent<FootballPlayerController>();

        if (currentPlayer != null)
            currentPlayer.enabled = true;
    }
}
