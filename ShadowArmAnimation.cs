
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmAnimation : MonoBehaviour
    {
        public Animator animator;

        public void PlayWave()
        {
            Play("Wave");
        }

        public void PlayDefend()
        {
            Play("Defend");
        }

        public void PlayGrab()
        {
            Play("Grab");
        }

        public void PlayIdle()
        {
            Play("Idle");
        }

        private void Play(string animationName)
        {
            if (animator != null)
                animator.Play(animationName);
        }
    }
}
