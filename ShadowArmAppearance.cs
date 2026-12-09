using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmAppearance : MonoBehaviour
    {
        public SkinnedMeshRenderer playerRenderer;
        public SkinnedMeshRenderer shadowArmRenderer;

        private void Start()
        {
            CopyAppearance();
        }

        public void CopyAppearance()
        {
            if (playerRenderer == null || shadowArmRenderer == null)
            {
                Debug.LogWarning("Shadow Arm appearance is missing a renderer!");
                return;
            }

            shadowArmRenderer.sharedMaterials =
                playerRenderer.sharedMaterials;
        }
    }
}