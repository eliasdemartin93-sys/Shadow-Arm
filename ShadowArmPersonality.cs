
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmPersonality : MonoBehaviour
    {
        public string PersonalityName = "Protective";

        public bool IsWatching;
        public bool IsProtecting;

        public void WatchPlayer()
        {
            IsWatching = true;
        }

        public void ProtectPlayer()
        {
            IsProtecting = true;
            IsWatching = true;
        }

        public void Relax()
        {
            IsWatching = false;
            IsProtecting = false;
        }

        public string GetRandomGesture()
        {
            string[] gestures =
            {
                "Wave",
                "ThumbsUp",
                "Point",
                "Relax"
            };

            return gestures[
                Random.Range(0, gestures.Length)
            ];
        }
    }
}
