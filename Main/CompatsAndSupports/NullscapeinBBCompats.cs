using HarmonyLib;
using MTM101BaldAPI;
using NullscapeinBB;
using System;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ItsBaldiTimeReworked.CompatsAndSupports
{
    [ConditionalPatchMod("Nil.NullscapeinBB")]
    public class NullscapeinBBCompats
    {
        internal static void Setup()
        {
            static EnemyData AddEnemyData(string nameKey, int minFloor, int maxEnemies)
            {
                var i = BasePlugin.AssetMan.Get<NPC>(nameKey);
                var add = new EnemyData(
                    i.Character,
                    minFloor,
                    maxEnemies,
                    i,
                    Other.GLT($"NC_NPC_{nameKey}_Desc")
                    )
                {
                    Icon = BasePlugin.AssetMan.Get<Sprite>($"BT_NullscapeinBB_NPC_{nameKey}"),
                };
                ModderHelpers.AddNPCToChoicesList(i.Character, add);
                return add;
            }
            AddEnemyData("BaldiFace", 0, 1);
            AddEnemyData("CrazyBaby", 0, 1);
            AddEnemyData("BaldiWhenTimeOut", 0, 1);
            AddEnemyData("FileName2", 0, 10);
            AddEnemyData("BaldloonRed", 0, 10);

            static CurseData AddCurseData(string nameKey, int minFloor, int StackSize = 1, Action? CursesAction = null, Action? OnCurseRemove = null, int value = 0, Func<bool>? Requirements = null)
            {
                var @enum = EnumExtensions.ExtendEnum<Curses>($"BT_{nameKey}");
                var add = new CurseData(
                    @enum,
                    minFloor,
                    StackSize,
                    CursesAction,
                    value
                    )
                {
                    OnCurseRemove = OnCurseRemove,
                    Icon = BasePlugin.AssetMan.Get<Sprite>($"BT_NullscapeinBB_Curse_{nameKey}"),
                    Requirements = Requirements
                };
                ModderHelpers.CreateNewCurseToChoicesList(@enum, add);
                return add;
            }
            AddCurseData("MustLap2", 0, 1, delegate { }, delegate { }, 1, () => !ContainCurse("MustLap3") && !ContainCurse("MustLap4") && !ContainCurse("MustLap5"));
            AddCurseData("MustLap3", 0, 1, delegate { }, delegate { }, 1, () => !ContainCurse("MustLap4") && !ContainCurse("MustLap5") && ContainCurse("MustLap2"));
            AddCurseData("MustLap4", 0, 1, delegate { }, delegate { }, 1, () => !ContainCurse("MustLap5") && ContainCurse("MustLap3"));
            AddCurseData("MustLap5", 0, 1, delegate { }, delegate { }, 1, () => ContainCurse("MustLap4"));
            AddCurseData("MustPRank", 0, 1, delegate { }, delegate { }, 1);
            AddCurseData("MoreSecretRooms", 0, 1, delegate {}, delegate {}, 1, () => ContainCurse("MustPRank"));
            AddCurseData("NoBaldiTimeTimerDisplay", 0, 1, delegate { }, delegate { }, 1);
            AddCurseData("NoWarTimerDisplay", 0, 1, delegate { }, delegate { }, 1);
        }

        public static bool ContainCurse(string enumName, bool debug = false)
        {
            EnumExtensions.GetFromExtendedNameSafe($"BT_{enumName}", out Curses? curses);
            if (curses != null)
            {
                foreach (var i in NullscapeInBB.Instance.CursesPicked)
                {
                    if (i.curse == curses)
                    {
                        return true;
                    }
                }
                if (debug)
                {
                    BasePlugin.LogStatic($"Not Contain {enumName}", 1);
                    BasePlugin.LogStatic($"{curses}", 1);
                }
            }
            else if (debug)
            {
                BasePlugin.LogStatic($"{enumName} == null", 1);
            }
            return false;
        }

        public static int ContainCurseCount(string enumName, bool debug = false)
        {
            int count = 0;
            EnumExtensions.GetFromExtendedNameSafe($"BT_{enumName}", out Curses? curses);
            if (curses != null)
            {
                foreach (var i in NullscapeInBB.Instance.CursesPicked)
                {
                    if (i.curse == curses)
                    {
                        count++;
                    }
                }
            }
            else if (debug)
            {
                BasePlugin.LogStatic($"{enumName} == null", 1);
            }
            return count;
        }

        public static void PlayRandomCollapseMus()
        {
            Singleton<CoreGameManager>.Instance.musicMan.FlushQueue(true);
            Singleton<CoreGameManager>.Instance.musicMan.QueueAudio(NullscapeInBB.Instance.IngameSongs[Random.Range(0, NullscapeInBB.Instance.IngameSongs.Count)].allnbSongAsset, true);
            Singleton<CoreGameManager>.Instance.musicMan.SetLoop(true);
        }
    }

    [ConditionalPatchMod("Nil.NullscapeinBB")]
    [HarmonyPatch(typeof(GenerationStuff))]
    public class NullscapeinBBGenerationStuffPatches
    {
        [HarmonyPatch("GenStuff", new Type[] { typeof(SceneObject) })]
        [HarmonyPostfix]
        public static void ShowLevelTimeWarningPostfix(SceneObject toModify)
        {
            foreach (var i in toModify.GetCustomLevelObjects())
            {
                var get = i.roomGroup.First(x => x.name == "BT_SecretRoom");
                get.maxRooms = 3 + NullscapeinBBCompats.ContainCurseCount("MoreSecretRooms") * 3;
                get.minRooms = get.maxRooms;
            }
        }
    }
}
