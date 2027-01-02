using ItsBaldiTimeReworked.CompatsAndSupports;
using ItsBaldiTimeReworked.Main;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace ItsBaldiTimeReworked.NpcsItemsRoomsAndMore
{
    public class ITM_Treasure : Item
    {
        public static List<Sprite> AllTreasureTextures = new List<Sprite>();

        [SerializeField]
        public int pointValue = 200;

        public override bool Use(PlayerManager pm)
        {
            Singleton<CoreGameManager>.Instance.AddPoints(pointValue, pm.playerNumber, true, false, true);
            var i = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm;
            i.stamina = math.max(i.stamina, i.StaminaMax);
            if (BaldiTimeManager.Instance != null)
            {
                BaldiTimeManager.Instance.collectedTreasures++;
                BaldiTimeManager.Instance.points += 3000f;
            }
            if (Other.CLC("skid.librarylib"))
            {
                LibrarylibAchievementsSupport.RewardAchievement("Treasure");
            }
            Destroy(gameObject);
            return true;
        }
    }
}
