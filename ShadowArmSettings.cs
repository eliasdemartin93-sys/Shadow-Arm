
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmSettings : MonoBehaviour
    {
        private const string SaveKey = "ShadowArm_Enabled";

        public GameObject shadowArm;

        public bool isEnabled = false;

        private void Awake()
        {
            isEnabled = PlayerPrefs.GetInt(SaveKey, 0) == 1;
            ApplySetting();
        }

        public void EnableArm()
        {
            isEnabled = true;
            SaveSetting();
            ApplySetting();
        }

        public void DisableArm()
        {
            isEnabled = false;
            SaveSetting();
            ApplySetting();
        }

        public void ToggleArm()
        {
            if (isEnabled)
                DisableArm();
            else
                EnableArm();
        }

        private void SaveSetting()
        {
            PlayerPrefs.SetInt(SaveKey, isEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void ApplySetting()
        {
            if (shadowArm != null)
                shadowArm.SetActive(isEnabled);
        }
    }
}
