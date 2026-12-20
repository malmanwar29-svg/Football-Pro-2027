using UnityEngine;

namespace FootballPro2027
{
    public class MobileInputBridgeV19 : MonoBehaviour
    {
        public PlayerMotorV19 playerMotor;
        public PlayerBallActionsV19 playerActions;

        public void Move(float horizontal, float vertical)
        {
            if (playerMotor) playerMotor.SetMoveInput(new Vector2(horizontal, vertical));
        }

        public void SprintDown() { if (playerMotor) playerMotor.SetSprint(true); }
        public void SprintUp() { if (playerMotor) playerMotor.SetSprint(false); }
        public void ShootButton() { if (playerActions) playerActions.Shoot(); }
        public void ClearButton() { if (playerActions) playerActions.ClearForward(); }
    }
}
