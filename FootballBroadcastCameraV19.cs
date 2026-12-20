using UnityEngine;

namespace FootballPro2027
{
    public class FootballBroadcastCameraV19 : MonoBehaviour
    {
        public Transform target;
        public BallControllerV19 ball;
        public Vector3 offset = new Vector3(0f, 19f, -24f);
        public float followSmooth = 5f;
        public float lookHeight = 0.8f;
        [Range(20f, 70f)] public float fieldOfView = 48f;

        private Camera cam;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam) cam.fieldOfView = fieldOfView;
        }

        private void LateUpdate()
        {
            if (!target) return;
            Vector3 focus = target.position;
            if (ball) focus = Vector3.Lerp(focus, ball.transform.position, 0.35f);

            Vector3 desired = focus + offset;
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSmooth * Time.deltaTime));
            Vector3 lookPoint = focus + Vector3.up * lookHeight;
            Quaternion rotation = Quaternion.LookRotation(lookPoint - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 1f - Mathf.Exp(-followSmooth * Time.deltaTime));
        }
    }
}
