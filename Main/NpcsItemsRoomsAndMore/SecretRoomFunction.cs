using ItsBaldiTimeReworked.CompatsAndSupports;
using ItsBaldiTimeReworked.Main;
using MTM101BaldAPI.AssetTools;
using System;
using System.Collections.Generic;
using UnityEngine;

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
            foreach (var i in room.doors)
            {
                try
                {
                    i.Block(true);
                    void Quick(string name)
                    {
                        var newMaterials = new List<Material>();
                        foreach (var m in i.transform.Find(name).GetComponent<MeshRenderer>().materials)
                        {
                            if (!m.name.Contains("Mask"))
                            {
                                newMaterials.Add(m);
                            }
                        }
                        i.transform.Find(name).GetComponent<MeshRenderer>().materials = newMaterials.ToArray();
                    }
                    Quick("Door_SideA");
                    Quick("Door_SideB");
                    MaterialModifier.SetBase(i.transform.Find("Door_SideA").GetComponent<MeshRenderer>(), i.aTile.room.wallTex);
                    MaterialModifier.SetBase(i.transform.Find("Door_SideB").GetComponent<MeshRenderer>(), i.bTile.room.wallTex);
                    for (int n = 0; n < i.transform.childCount; n++)
                    {
                        i.transform.GetChild(n).gameObject.SetActive(true);
                    }
                    var d = i.GetComponent<StandardDoor>();
                    d.ReflectionSetVariable(typeof(StandardDoor), "mapUnlockedSprite", AssetFinder.FindOfTypeWithName<Sprite>("Tile_Single_N", true));
                    d.ReflectionSetVariable(typeof(StandardDoor), "mapLockedSprite", AssetFinder.FindOfTypeWithName<Sprite>("Tile_Single_N", true));
                    i.Lock(false);
                }
                catch (Exception ex)
                {
                    BasePlugin.LogStatic(ex, 2);
                }
            }
        }

        public override void OnPlayerEnter(PlayerManager player)
        {
            base.OnPlayerEnter(player);
            room.ec.PauseEnvironment(true);
            if (BaldiTimeManager.Instance != null)
            {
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
            if (CustomAudioPlayer.Instance != null && Other.ShouldBTPlayMus(Singleton<BaseGameManager>.Instance))
            {
                CustomAudioPlayer.Instance.UpdateSecretMus(true);
            }
            Singleton<CoreGameManager>.Instance.disablePause = true;
        }

        public override void OnPlayerStay(PlayerManager player)
        {
            base.OnPlayerStay(player);
        }

        public override void OnPlayerExit(PlayerManager player)
        {
            base.OnPlayerExit(player);
            if (CustomAudioPlayer.Instance != null && Other.ShouldBTPlayMus(Singleton<BaseGameManager>.Instance))
            {
                CustomAudioPlayer.Instance.UpdateSecretMus(false);
            }
            room.ec.PauseEnvironment(false);
            Singleton<CoreGameManager>.Instance.disablePause = false;
        }
    }
}
