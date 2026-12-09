
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmConfig : MonoBehaviour
    {
        public bool StartDisabled = true;
        public bool DefensiveOnly = true;
        public bool AllowItemHolding = true;
        public bool AllowIdleGestures = true;

        public float FollowSpeed = 8f;
        public float GestureInterval = 8f;

        public bool IsValid()
        {
            return FollowSpeed > 0f &&
                   GestureInterval > 0f;
        }
    }
}
