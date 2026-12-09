
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmAppearance : MonoBehaviour
    {
        public SkinnedMeshRenderer playerRenderer;
        public SkinnedMeshRenderer shadowArmRenderer;

        public void CopyAppearance()
        {
            if (playerRenderer == null ||
                shadowArmRenderer == null)
                return;

            shadowArmRenderer.sharedMaterials =
                playerRenderer.sharedMaterials;
        }
    }
}
