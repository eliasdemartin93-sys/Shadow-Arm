
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmIdle : MonoBehaviour
    {
        public ShadowArmHand hand;

        public float gestureInterval = 8f;

        private float timer;

        private void Update()
        {
            if (hand == null)
                return;

            timer += Time.deltaTime;

            if (timer >= gestureInterval)
            {
                timer = 0f;
                DoIdleGesture();
            }
        }

        private void DoIdleGesture()
        {
            int choice = Random.Range(0, 3);

            switch (choice)
            {
                case 0:
                    hand.Wave();
                    break;

                case 1:
                    hand.ThumbsUp();
                    break;

                case 2:
                    hand.OpenHand();
                    break;
            }
        }
    }
}
