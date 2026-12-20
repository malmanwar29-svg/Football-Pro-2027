using UnityEngine;

public class MobileGameButtons : MonoBehaviour
{
    public FootballPlayerController player;

    public void ShootButton()
    {
        if (player != null) player.Shoot();
    }

    public void PassButton()
    {
        if (player != null) player.Pass();
    }

    public void SprintDown()
    {
        if (player != null) player.SetSprint(true);
    }

    public void SprintUp()
    {
        if (player != null) player.SetSprint(false);
    }

    public void TackleButton()
    {
        if (player != null) player.Tackle();
    }
}
