
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmFollow : MonoBehaviour
    {
        public Transform player;
        public Vector3 shoulderOffset =
            new Vector3(-0.25f, 0.1f, 0f);

        public float followSpeed = 8f;

        private void LateUpdate()
        {
            if (player == null)
                return;

            Vector3 targetPosition =
                player.TransformPoint(shoulderOffset);

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                followSpeed * Time.deltaTime
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                player.rotation,
                followSpeed * Time.deltaTime
            );
        }
    }
}
