using UnityEngine;

namespace FootballPro2027
{
    public class GoalkeeperBasicAIv19 : MonoBehaviour
    {
        public Transform ball;
        public float goalLineZ = -50f;
        public float lateralLimit = 3.2f;
        public float followSpeed = 5f;
        public float forwardLimit = 1.8f;

        private void Update()
        {
            if (!ball) return;
            Vector3 target = transform.position;
            target.x = Mathf.Clamp(ball.position.x, -lateralLimit, lateralLimit);
            target.z = goalLineZ + Mathf.Clamp((ball.position.z - goalLineZ) * 0.08f, 0f, forwardLimit);
            transform.position = Vector3.MoveTowards(transform.position, target, followSpeed * Time.deltaTime);

            Vector3 look = ball.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 8f * Time.deltaTime);
        }
    }
}
