
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmDefence : MonoBehaviour
    {
        public Transform player;
        public Transform attacker;

        public float defenceDistance = 1.5f;

        public bool IsDefending { get; private set; }

        public void StartDefending(Transform enemy)
        {
            if (enemy == null || player == null)
                return;

            attacker = enemy;

            float distance = Vector3.Distance(
                player.position,
                attacker.position
            );

            IsDefending = distance <= defenceDistance;
        }

        public void StopDefending()
        {
            IsDefending = false;
            attacker = null;
        }
    }
}
