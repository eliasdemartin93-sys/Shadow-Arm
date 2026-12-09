
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmBrain : MonoBehaviour
    {
        public enum ArmState
        {
            Idle,
            Watching,
            Defending,
            FightingBack,
            HoldingItem
        }

        public ArmState CurrentState = ArmState.Idle;

        public bool AttackFirst = false;

        public void WatchForEnemies()
        {
            if (CurrentState == ArmState.Idle)
                CurrentState = ArmState.Watching;
        }

        public void PlayerAttacked()
        {
            CurrentState = ArmState.Defending;
        }

        public void FightBack()
        {
            if (!AttackFirst &&
                CurrentState == ArmState.Defending)
            {
                CurrentState = ArmState.FightingBack;
            }
        }

        public void ThreatEnded()
        {
            CurrentState = ArmState.Idle;
        }
    }
}
