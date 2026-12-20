using UnityEngine;

namespace FootballPro2027
{
    public class TeamSupportAIv19 : MonoBehaviour
    {
        public Transform ball;
        public Transform controlledPlayer;
        public Transform homeAnchor;
        public float moveSpeed = 3.5f;
        public float rotateSpeed = 7f;
        public float supportDistance = 7f;
        public float stopDistance = 1.2f;

        private void Update()
        {
            if (!ball || !homeAnchor) return;

            Vector3 target = homeAnchor.position;
            if (controlledPlayer && Vector3.Distance(ball.position, controlledPlayer.position) < supportDistance)
            {
                Vector3 side = transform.position - controlledPlayer.position;
                side.y = 0f;
                if (side.sqrMagnitude > 0.01f)
                    target = controlledPlayer.position + side.normalized * 4f;
            }

            MoveTowards(target);
        }

        private void MoveTowards(Vector3 target)
        {
            Vector3 delta = target - transform.position;
            delta.y = 0f;
            if (delta.magnitude > stopDistance)
                transform.position += delta.normalized * moveSpeed * Time.deltaTime;

            if (delta.sqrMagnitude > 0.05f)
            {
                Quaternion look = Quaternion.LookRotation(delta.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, rotateSpeed * Time.deltaTime);
            }
        }
    }
}
