
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmMain : MonoBehaviour
    {
        public ShadowArmSettings settings;
        public ShadowArmController controller;
        public ShadowArmConfig config;

        private void Start()
        {
            if (settings == null)
                Debug.LogWarning("Shadow Arm settings missing.");

            if (controller == null)
                Debug.LogWarning("Shadow Arm controller missing.");

            if (config == null || !config.IsValid())
                Debug.LogWarning("Shadow Arm config missing or invalid.");
        }

        public void EnableShadowArm()
        {
            if (settings != null)
                settings.EnableArm();
        }

        public void DisableShadowArm()
        {
            if (settings != null)
                settings.DisableArm();
        }
    }
}
