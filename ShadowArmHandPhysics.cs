
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmHandPhysics : MonoBehaviour
    {
        public Rigidbody palm;
        public Transform gripPoint;

        public float gripStrength = 10f;

        private FixedJoint currentGrip;

        public bool IsHolding =>
            currentGrip != null;

        public bool TryGrab(Rigidbody item)
        {
            if (item == null ||
                gripPoint == null ||
                currentGrip != null)
                return false;

            currentGrip = gripPoint.gameObject
                .AddComponent<FixedJoint>();

            currentGrip.connectedBody = item;
            currentGrip.enableCollision = false;

            return true;
        }

        public void Release()
        {
            if (currentGrip != null)
                Destroy(currentGrip);

            currentGrip = null;
        }

        private void OnDisable()
        {
            Release();
        }
    }
}
