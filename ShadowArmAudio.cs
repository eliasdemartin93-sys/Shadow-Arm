
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmAudio : MonoBehaviour
    {
        public AudioSource audioSource;

        public AudioClip waveSound;
        public AudioClip grabSound;
        public AudioClip defendSound;

        public void PlayWave()
        {
            Play(waveSound);
        }

        public void PlayGrab()
        {
            Play(grabSound);
        }

        public void PlayDefend()
        {
            Play(defendSound);
        }

        private void Play(AudioClip clip)
        {
            if (audioSource == null || clip == null)
                return;

            audioSource.PlayOneShot(clip);
        }
    }
}
