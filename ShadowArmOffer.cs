
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmOffer : MonoBehaviour
    {
        public ShadowArmHand hand;
        public ShadowArmHandPhysics handPhysics;

        public bool IsReady =>
            hand != null && handPhysics != null;

        public bool AcceptOffer(Rigidbody offeredItem)
        {
            if (!IsReady || offeredItem == null)
                return false;

            if (!handPhysics.TryGrab(offeredItem))
                return false;

            hand.ReceiveItem(offeredItem.name);

            return true;
        }

        public void CancelOffer()
        {
            if (handPhysics != null)
                handPhysics.Release();

            if (hand != null)
                hand.DropItem();
        }
    }
}
