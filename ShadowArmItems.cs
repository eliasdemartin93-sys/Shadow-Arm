
using System.Collections.Generic;
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmItems : MonoBehaviour
    {
        public List<string> HeldItems = new List<string>();

        public int MaximumItems = 2;

        public bool ReceiveItem(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName))
                return false;

            if (HeldItems.Count >= MaximumItems)
                return false;

            HeldItems.Add(itemName);
            return true;
        }

        public void DropItem(string itemName)
        {
            HeldItems.Remove(itemName);
        }

        public void DropAllItems()
        {
            HeldItems.Clear();
        }

        public bool IsHoldingItems()
        {
            return HeldItems.Count > 0;
        }
    }
}
