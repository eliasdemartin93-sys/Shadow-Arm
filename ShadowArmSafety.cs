
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmSafety : MonoBehaviour
    {
        public bool CanAttack = false;
        public bool PlayerHasBeenAttacked = false;

        public void PlayerAttacked()
        {
            PlayerHasBeenAttacked = true;
            CanAttack = true;
        }

        public bool IsAttackAllowed()
        {
            return CanAttack &&
                   PlayerHasBeenAttacked;
        }

        public void DangerEnded()
        {
            PlayerHasBeenAttacked = false;
            CanAttack = false;
        }
    }
}
