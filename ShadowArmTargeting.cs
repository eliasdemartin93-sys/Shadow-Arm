
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmTargeting : MonoBehaviour
    {
        public Transform target;
        public float turnSpeed = 8f;

        private void Update()
        {
            if (target == null)
                return;

            Vector3 direction =
                target.position - transform.position;

            if (direction.sqrMagnitude < 0.001f)
                return;

            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }
    }
}
