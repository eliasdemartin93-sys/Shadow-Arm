
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmCombat : MonoBehaviour
    {
        private Transform attacker;

        public bool PlayerIsUnderAttack { get; private set; }

        public void EnemyAttackedPlayer(Transform enemy)
        {
            if (enemy == null)
                return;

            attacker = enemy;
            PlayerIsUnderAttack = true;
        }

        public bool CanFightBack()
        {
            return PlayerIsUnderAttack &&
                   attacker != null;
        }

        public Transform GetAttacker()
        {
            if (!CanFightBack())
                return null;

            return attacker;
        }

        public void EndCombat()
        {
            attacker = null;
            PlayerIsUnderAttack = false;
        }
    }
}
