
using UnityEngine;

namespace ShadowArm
{
    public class ShadowArmController : MonoBehaviour
    {
        public ShadowArmBrain brain;
        public ShadowArmHand hand;
        public ShadowArmCombat combat;
        public ShadowArmPersonality personality;
        public ShadowArmItems items;

        public void WatchForEnemies(bool nearby)
        {
            if (nearby && brain != null)
                brain.WatchForEnemies();
        }

        public void PlayerAttacked(Transform enemy)
        {
            if (combat != null)
                combat.EnemyAttackedPlayer(enemy);

            if (brain != null)
                brain.PlayerAttacked();

            if (personality != null)
                personality.ProtectPlayer();
        }

        public void GiveItem(string itemName)
        {
            if (items == null || hand == null)
                return;

            if (items.ReceiveItem(itemName))
                hand.ReceiveItem(itemName);
        }

        public void DropItem(string itemName)
        {
            if (items != null)
                items.DropItem(itemName);

            if (hand != null)
                hand.DropItem();
        }

        public void ThreatEnded()
        {
            if (combat != null)
                combat.EndCombat();

            if (brain != null)
                brain.ThreatEnded();

            if (personality != null)
                personality.Relax();
        }
    }
}
