
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmFingers : MonoBehaviour
    {
        public Transform[] fingers;

        public float curlAmount = 45f;

        public void OpenFingers()
        {
            SetFingerCurl(0f);
        }

        public void CloseFingers()
        {
            SetFingerCurl(curlAmount);
        }

        public void SetFingerCurl(float amount)
        {
            if (fingers == null)
                return;

            foreach (Transform finger in fingers)
            {
                if (finger == null)
                    continue;

                finger.localRotation =
                    Quaternion.Euler(amount, 0f, 0f);
            }
        }
    }
}
