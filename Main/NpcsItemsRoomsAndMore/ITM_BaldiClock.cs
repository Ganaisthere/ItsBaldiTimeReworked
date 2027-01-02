using ItsBaldiTimeReworked.Main;
using UnityEngine;

namespace ItsBaldiTimeReworked.NpcsItemsRoomsAndMore
{
    public class ITM_BaldiClock : Item
    {
        [SerializeField]
        public float staminaValue = 25f;

        [SerializeField]
        public int pointValue = 15;

        public override bool Use(PlayerManager pm)
        {
            Singleton<CoreGameManager>.Instance.AddPoints(pointValue, pm.playerNumber, true, true, true);
            pm.plm.AddStamina(staminaValue, true);
            if (BaldiTimeManager.Instance != null)
            {
                BaldiTimeManager.Instance.AddCombo(0f, 1.5f);
            }
            Destroy(gameObject);
            return true;
        }
    }
}
