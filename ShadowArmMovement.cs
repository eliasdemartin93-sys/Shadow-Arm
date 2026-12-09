
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmMovement : MonoBehaviour
    {
        public enum MovementMode
        {
            Resting,
            Reaching,
            Defending,
            Returning
        }

        public MovementMode CurrentMode =
            MovementMode.Resting;

        public Vector3 TargetPosition;

        public void Reach(Vector3 position)
        {
            TargetPosition = position;
            CurrentMode = MovementMode.Reaching;
        }

        public void Defend(Vector3 position)
        {
            TargetPosition = position;
            CurrentMode = MovementMode.Defending;
        }

        public void ReturnToShoulder(Vector3 position)
        {
            TargetPosition = position;
            CurrentMode = MovementMode.Returning;
        }

        public void FinishMovement()
        {
            CurrentMode = MovementMode.Resting;
        }
    }
}
