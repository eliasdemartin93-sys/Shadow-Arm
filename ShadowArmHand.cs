
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmHand : MonoBehaviour
    {
        public enum HandGesture
        {
            Relaxed,
            Open,
            Fist,
            ThumbsUp,
            Pointing,
            Waving,
            Grabbing
        }

        public HandGesture CurrentGesture =
            HandGesture.Relaxed;

        public string HeldItem = "";

        public void OpenHand()
        {
            CurrentGesture = HandGesture.Open;
        }

        public void CloseHand()
        {
            CurrentGesture = HandGesture.Fist;
        }

        public void Wave()
        {
            CurrentGesture = HandGesture.Waving;
        }

        public void ThumbsUp()
        {
            CurrentGesture = HandGesture.ThumbsUp;
        }

        public void ReceiveItem(string itemName)
        {
            HeldItem = itemName;
            CurrentGesture = HandGesture.Grabbing;
        }

        public void DropItem()
        {
            HeldItem = "";
            CurrentGesture = HandGesture.Open;
        }
    }
}
