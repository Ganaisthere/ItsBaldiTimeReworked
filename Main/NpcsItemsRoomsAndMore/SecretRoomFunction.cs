using ItsBaldiTimeReworked.CompatsAndSupports;
using ItsBaldiTimeReworked.Main;

namespace ItsBaldiTimeReworked.NpcsItemsRoomsAndMore
{
    public class SecretRoomFunction : RoomFunction
    {
        public override void OnGenerationFinished()
        {
            base.OnGenerationFinished();
            foreach (Cell cell in room.cells)
            {
                cell.hideFromMap = true;
            }
            room.entitySafeCells.Clear();
            room.eventSafeCells.Clear();
        }

        public override void OnPlayerEnter(PlayerManager player)
        {
            base.OnPlayerEnter(player);
            if (!BaldiTimeManager.Instance.secretRoomFound.Contains(room))
            {
                BaldiTimeManager.Instance.secretRoomFound.Add(room);
                if (BaldiTimeHudManager.Instance != null)
                {
                    BaldiTimeHudManager.Instance.StartCoroutine(BaldiTimeHudManager.Instance.YouFoundSecret());
                }
            }
            if (Other.CLC("skid.librarylib") && BaldiTimeManager.Instance.secretRoomFound.Count >= BaldiTimeManager.Instance.secretRoomTotal)
            {
                LibrarylibAchievementsSupport.RewardAchievement("SecretExplorer");
            }
        }
    }
}
