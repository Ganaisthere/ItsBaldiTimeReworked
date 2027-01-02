using HarmonyLib;
using ItsBaldiTimeReworked.CompatsAndSupports;
using ItsBaldiTimeReworked.Main;
using ItsBaldiTimeReworked.NpcsItemsRoomsAndMore;
using ItsBaldiTimeReworked.OtherStuff;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Reflection;
using MTM101BaldAPI.Registers;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace ItsBaldiTimeReworked.Patches
{
    [HarmonyPatch(typeof(MainGameManager))]
    public class MainGameManagerPatches
    {
        [HarmonyPatch("BeginPlay")]
        [HarmonyPostfix]
        public static void BeginPlayPostfix(MainGameManager __instance)
        {
            Singleton<MusicManager>.Instance.StopMidi();
        }

        [HarmonyPatch("CreateHappyBaldi")]
        [HarmonyPrefix]
        public static bool CreateHappyBaldiPrefix(MainGameManager __instance)
        {
            if (Other.ShouldBTDespawnHappyBaldi(__instance) && Other.ShouldBT(__instance))
            {
                return false;
            }
            return true;
        }

        [HarmonyPatch("AllNotebooks")]
        [HarmonyPrefix]
        public static bool AllNotebooksPrefix(MainGameManager __instance)
        {
            BaseGameManagerPatches.AllNotebooksPrefix(__instance);
            return false;
        }
    }

    [HarmonyPatch(typeof(Activity))]
    public class ActivityPatches
    {
        [HarmonyPatch("SetBonusMode")]
        [HarmonyPrefix]
        public static bool SetBonusModePrefix(bool val, Activity __instance)
        {
            if (!val)
            {
                return true;
            }
            if (__instance.NotebookCollected && __instance.IsCompleted)
            {
                return true;
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(ModLoadingScreenManager))]
    public class ModLoadingScreenManagerPatches
    {
        [HarmonyPatch("LoadingEnded")]
        [HarmonyPrefix]
        public static void LoadingEndedPrefix()
        {
            if (BasePlugin.Instance.ConfigOpeningAnimations.Value)
            {
                OpeningAnimations.Setup();
            }
        }
    }

    [HarmonyPatch(typeof(PropagatedAudioManager))]
    public class PropagatedAudioManagerPatches
    {
        [HarmonyPatch("VirtualLateUpdate")]
        [HarmonyPostfix]
        public static void VirtualLateUpdatePostfix(PropagatedAudioManager __instance)
        {
            if (!__instance.gameObject.TryGetComponent<BaldiWhenTimeOut>(out _))
            {
                return;
            }
            CoreGameManager manager = Singleton<CoreGameManager>.Instance;
            if (manager == null)
            {
                return;
            }
            PlayerManager player = manager.GetPlayer(0);
            if (player == null)
            {
                return;
            }
            float i = Vector3.Distance(player.transform.position, __instance.transform.position);
            if (i >= 250f)
            {
                i = 1f;
            }
            else if (i <= 10f)
            {
                i = 0f;
            }
            else
            {
                float a = 250f;
                float b = 10f;
                i = (i - b) / (a - b);
            }
            __instance.audioSourceManager.volume = 1f - i;
        }
    }

    [HarmonyPatch(typeof(SodaMachine))]
    public class SodaMachinePatches
    {
        public static Dictionary<string, Material> SavedMaterials { get; internal set; } = new Dictionary<string, Material>();

        [HarmonyPatch("InsertItem")]
        [HarmonyPrefix]
        public static void InsertItemPrefix(SodaMachine __instance)
        {
            Material material = __instance.GetComponent<MeshRenderer>().sharedMaterials[1];
            if (!material.name.Contains("_Out") && !SavedMaterials.ContainsKey(__instance.name))
            {
                SavedMaterials.Add(__instance.name, material);
            }
        }
    }

    [HarmonyPatch(typeof(BaseGameManager))]
    public class BaseGameManagerPatches
    {
        [HarmonyPatch("Initialize")]
        [HarmonyPrefix]
        public static void InitializePrefix(BaseGameManager __instance)
        {
            if (Other.ShouldBT(__instance))
            {
                BaldiTimeManager.RemoveTimeOutAndLockDoorEvent();
            }
        }

        [HarmonyPatch("EndGame", new Type[] { typeof(Transform), typeof(Baldi) })]
        [HarmonyPrefix]
        public static bool EndGamePrefix(Transform player, Baldi baldi, BaseGameManager __instance)
        {
            if (Other.ShouldBT(__instance) && BaldiTimeManager.Instance != null)
            {
                BaldiTimeManager.Instance.EndGameButPTStyle(player, baldi);
                return false;
            }
            return true;
        }

        [HarmonyPatch("FinishLevel")]
        [HarmonyPrefix]
        public static bool FinishLevelPrefix(BaseGameManager __instance)
        {
            if (Other.ShouldBT(__instance) && BaldiTimeManager.Instance != null)
            {
                BaldiTimeManager.Instance.selectedSpoopMusics = -1;
                __instance.Ec.PauseEnvironment(true);
                __instance.Ec.PauseEvents(true);
                __instance.StartCoroutine(RankAnimations.Rank(Singleton<CoreGameManager>.Instance, __instance));
                return false;
            }
            return true;
        }

        [HarmonyPatch("CollectNotebooks")]
        [HarmonyPrefix]
        public static void CollectNotebooksPrefix(int count, BaseGameManager __instance)
        {
            if (count > 0 && BaldiTimeManager.Instance != null)
            {
                BaldiTimeManager.Instance.points += 475f * count;
                BaldiTimeManager.Instance.AddCombo(1f * count);
                if (BaldiTimeManager.Instance.war)
                {
                    float isMan = __instance.levelObject.type == LevelType.Maintenance ? 1.333f : 1f;
                    float cellbonus = __instance.Ec.AllCells().Count / 400f * 0.25f;
                    float value = (25f * count * isMan - BaldiTimeManager.Instance.lap * 3f) * (1f + cellbonus);
                    if (Other.CLC("Nil.NullscapeinBB"))
                    {
                        value *= 0.75f;
                    }
                    BaldiTimeManager.Instance.AddWarTimer(value);
                }
            }
        }

        [HarmonyPatch("CollectNotebook", new Type[] { typeof(Notebook) })]
        [HarmonyPrefix]
        public static void CollectNotebookPrefix()
        {
            if (BaldiTimeManager.Instance != null)
            {
                if (BaldiTimeManager.Instance.lap >= 3)
                {
                    var i = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm;
                    i.stamina = math.max(i.stamina, i.StaminaMax);
                }
            }
        }

        [HarmonyPatch("ActivityCompleted")]
        [HarmonyPostfix]
        public static void ActivityCompletedPostfix(bool correct, Activity activity, BaseGameManager __instance)
        {
            if (BaldiTimeManager.Instance != null)
            {
                if (correct)
                {
                    BaldiTimeManager.Instance.points += 225f;
                    BaldiTimeManager.Instance.AddCombo(0f);
                }
                if (BaldiTimeManager.Instance.war && activity.InBonusMode)
                {
                    if (correct)
                    {
                        float isMan = __instance.levelObject.type == LevelType.Maintenance ? 1.333f : 1f;
                        float cellbonus = __instance.Ec.AllCells().Count / 400f * 0.25f;
                        float value = (15f * isMan - BaldiTimeManager.Instance.lap * 2f) * (1f + cellbonus);
                        if (Other.CLC("Nil.NullscapeinBB"))
                        {
                            value *= 0.75f;
                        }
                        BaldiTimeManager.Instance.AddWarTimer(value);
                    }
                    else
                    {
                        //BaldiTimeManager.Instance.AddWarTimer(8f);
                    }
                }
            }
        }

        [HarmonyPatch("Update")]
        [HarmonyPostfix]
        public static void UpdatePostfix(BaseGameManager __instance)
        {
            if (Other.ShouldBT(__instance))
            {

            }
        }

        [HarmonyPatch("FinishLevel")]
        [HarmonyPostfix]
        public static void FinishLevelPostfix()
        {
            ElevatorScreenPatches.death = false;
        }

        [HarmonyPatch("BeginPlay")]
        [HarmonyPostfix]
        public static void BeginPlayPostfix(BaseGameManager __instance)
        {
            if (Other.ShouldBT(__instance) && __instance.Ec.notebookTotal > 0)
            {
                if (__instance.gameObject.GetComponentInChildren<CustomAudioPlayer>() == null)
                {
                    GameObject cMPObj = new GameObject("CustomMusicPlayer");
                    cMPObj.transform.SetParent(__instance.transform);
                    cMPObj.AddComponent<CustomAudioPlayer>();
                }
                if (BaldiTimeManager.Instance != null)
                {
                    if (BasePlugin.Instance.ConfigAlwaysWarTimer.Value)
                    {
                        BaldiTimeManager.Instance.imwaitingforwar = true;
                        BaldiTimeManager.Instance.StartCoroutine(BaldiTimeManager.Instance.WaitingForWar());
                    }
                    else
                    {
                        BaldiTimeManager.Instance.HappyBaldiWillDoThat();
                    }
                }
            }
        }

        [HarmonyPatch("AllNotebooks")]
        [HarmonyPrefix]
        public static bool AllNotebooksPrefix(BaseGameManager __instance)
        {
            if (Other.ShouldBT(__instance) && __instance.Ec.notebookTotal > 0 && BaldiTimeManager.Instance != null)
            {
                __instance.ReflectionSetVariable("allNotebooksFound", true);
                if (BaldiTimeManager.Instance.lap < 1)
                {
                    BaldiTimeManager.Instance.Lapping();
                }
                else
                {
                    Activity? lastActivity = __instance.ReflectionGetVariable("lastActivity") as Activity;
                    foreach (Activity activity in __instance.Ec.activities)
                    {
                        if (activity != lastActivity && !activity.InBonusMode)
                        {
                            activity.Corrupt(false);
                            activity.SetBonusMode(true);
                        }
                    }
                    __instance.Ec.ElevatorManager.SetTotalOutOfOrderElevators(__instance.Ec.Elevators.Count - 1);
                    __instance.Ec.ElevatorManager.SetAllElevators(ElevatorState.OpenForExit);
                    SoundObject soundObject;
                    if (BaldiTimeManager.Instance.lap > 2)
                    {
                        soundObject = BasePlugin.AssetMan.Get<SoundObject>("BT_BAL_GetOutFromBBIEC");
                    }
                    else
                    {
                        soundObject = BasePlugin.AssetMan.Get<SoundObject>("BT_BAL_AllNotebooks");
                    }
                    Singleton<CoreGameManager>.Instance.GetHud(0).BaldiTv.Speak(soundObject);
                }
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(BaldiTV))]
    public class BaldiTVPatches
    {
        [HarmonyPatch("ShowLevelTimeWarning")]
        [HarmonyPrefix]
        public static bool ShowLevelTimeWarningPrefix()
        {
            return false;
        }

        [HarmonyPatch("LevelTimeWarning")]
        [HarmonyPrefix]
        public static bool LevelTimeWarningPrefix()
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(HudManager))]
    public class HudManagerPatches
    {
        [HarmonyPatch("Awake")]
        [HarmonyPostfix]
        public static void AwakePostfix(HudManager __instance)
        {
            GameObject BTHudManager_Obj = new GameObject("BaldiTimeHudManager");
            BTHudManager_Obj.transform.SetParent(__instance.transform);
            BTHudManager_Obj.AddComponent<BaldiTimeHudManager>();
            BTHudManager_Obj.SetActive(Other.ShouldBT(Singleton<BaseGameManager>.Instance));

            new GameObject("BaldiTimeManager").AddComponent<BaldiTimeManager>().transform.SetParent(Singleton<CoreGameManager>.Instance.transform);

            new GameObject("PauseMusicPlayer").AddComponent<PauseMusicPlayer>().transform.SetParent(Singleton<CoreGameManager>.Instance.transform);
        }

        [HarmonyPatch("Update")]
        [HarmonyPostfix]
        public static void UpdatePostfix()
        {
            if (Singleton<BaseGameManager>.Instance != null && BaldiTimeHudManager.Instance != null)
            {
                BaldiTimeHudManager.Instance.gameObject.SetActive(Other.ShouldBT(Singleton<BaseGameManager>.Instance));
            }
        }
    }

    [HarmonyPatch(typeof(CoreGameManager))]
    public class CoreGameManagerPatches
    {
        [HarmonyPatch("EndGame")]
        [HarmonyPrefix]
        public static void EndGamePrefix()
        {
            if (CustomAudioPlayer.Instance != null)
            {
                CustomAudioPlayer.Instance.Stop();
            }
        }

        [HarmonyPatch("Pause", new Type[] { typeof(bool) })]
        [HarmonyPostfix]
        public static void PausePostfix(bool openScreen, CoreGameManager __instance)
        {
            if (PauseMusicPlayer.Instance != null)
            {
                bool paused = __instance.ReflectionGetVariableAs<bool>("paused");
                if (paused && openScreen)
                {
                    if (!PauseMusicPlayer.Instance.AudioSource.isPlaying)
                    {
                        PauseMusicPlayer.Instance.Play();
                    }
                }
                else
                {
                    PauseMusicPlayer.Instance.Stop();
                }
            }
        }
    }

    [HarmonyPatch(typeof(PointsAnimation))]
    public class PointsAnimationPatches
    {
        [HarmonyPatch("AddScore")]
        [HarmonyPrefix]
        public static void AddScorePrefix(int points)
        {
            if (Other.ShouldBT(Singleton<BaseGameManager>.Instance) && BaldiTimeManager.Instance != null && points >= 0)
            {
                BaldiTimeManager.Instance.points += points;
                if (BaldiTimeManager.Instance.points < 0f)
                {
                    BaldiTimeManager.Instance.points = 0f;
                }
                BaldiTimeManager.Instance.AddCombo(0f, math.max(points / 10f, -5f));
            }
        }
    }

    [HarmonyPatch(typeof(StandardDoor))]
    public class StandardDoorPatches
    {
        [HarmonyPatch("Clicked", new Type[] { typeof(int) })]
        [HarmonyPrefix]
        public static bool ClickedPrefix(StandardDoor __instance)
        {
            if (__instance.transform.parent.parent.parent.GetComponentInChildren<SecretRoomFunction>() != null)
            {
                return false;
            }
            return true;
        }

        [HarmonyPatch("OpenTimed", new Type[] { typeof(float), typeof(bool) })]
        [HarmonyPrefix]
        public static bool OpenTimedPrefix(StandardDoor __instance)
        {
            if (__instance.transform.parent.parent.parent.GetComponentInChildren<SecretRoomFunction>() != null)
            {
                return false;
            }
            return true;
        }

        [HarmonyPatch("Knock")]
        [HarmonyPrefix]
        public static bool KnockPrefix(StandardDoor __instance)
        {
            if (__instance.transform.parent.parent.parent.GetComponentInChildren<SecretRoomFunction>() != null)
            {
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(ElevatorScreen))]
    public class ElevatorScreenPatches
    {
        public static bool death = false;

        [HarmonyPatch("StartGame")]
        [HarmonyPrefix]
        public static void StartGamePrefix()
        {
            if (BaldiTimeManager.Instance != null && BasePlugin.Instance?.ConfigAlwaysWarTimer != null)
            {
                BaldiTimeManager.Instance.Initialize();
                BaldiTimeManager.Instance.imwaitingforwar = BasePlugin.Instance.ConfigAlwaysWarTimer.Value;
            }
        }

        [HarmonyPatch("StartGame")]
        [HarmonyPostfix]
        public static void StartGamePostfix()
        {
            BaseGameManager baseGameManager = Singleton<BaseGameManager>.Instance;
            if (Other.ShouldBT(baseGameManager) && Other.ShouldBTShowTitleCard(baseGameManager))
            {
                if (BasePlugin.Instance.ConfigAlwaysWarTimer.Value)
                {
                    bool success = false;
                    foreach (var i in TitleCardAnimations.AllTitleCards)
                    {
                        if (i.TitleCardName == "BT_War_TitleCard")
                        {
                            success = true;
                            TitleCardAnimations.SetupTitleCard(Singleton<CoreGameManager>.Instance, baseGameManager, "BT_War_TitleCard");
                            break;
                        }
                    }
                    if (!success)
                    {
                        TitleCardAnimations.SetupTitleCard(Singleton<CoreGameManager>.Instance, baseGameManager);
                    }
                }
                else
                {
                    TitleCardAnimations.SetupTitleCard(Singleton<CoreGameManager>.Instance, baseGameManager);
                }
            }
            if (BaldiTimeHudManager.Instance != null)
            {
                BaldiTimeHudManager.Instance.Initialize();
            }
        }

        [HarmonyPatch("Start")]
        [HarmonyPrefix]
        public static void StartPrefix()
        {
            if (CustomAudioPlayer.Instance != null)
            {
                if (CustomAudioPlayer.Instance.audioSource1 != null)
                {
                    CustomAudioPlayer.Instance.Stop();
                }
            }
        }

        [HarmonyPatch("Start")]
        [HarmonyPostfix]
        public static void StartPostfix(ElevatorScreen __instance)
        {
            death = true;
        }
    }

    [HarmonyPatch(typeof(TimeOut))]
    public class TimeOutPatches
    {
        [HarmonyPatch("Begin")]
        [HarmonyPostfix]
        public static void BeginPostfix(TimeOut __instance)
        {
            if (Other.ShouldBT(Singleton<BaseGameManager>.Instance) && BaldiTimeManager.Instance != null)
            {
                if (BaldiTimeManager.Instance.lap > 1 || Other.GetClipFromAssetManWithPacksCompats("BT_Lap1-Outro").length < 0.5f)
                {
                    Singleton<MusicManager>.Instance.StopMidi();
                }
                __instance.ReflectionSetVariable("baldiAngerAmount", 0.01f);
            }
        }

        [HarmonyPatch("Update")]
        [HarmonyPrefix]
        public static bool UpdatePrefix(TimeOut __instance)
        {
            if (Singleton<BaseGameManager>.Instance.Ec == null)
            {
                return false;
            }
            if (Singleton<BaseGameManager>.Instance.Ec.GetBaldi() == null)
            {
                __instance.ReflectionSetVariable("timeToNextAnger", 1f);
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(Baldi))]
    public class BaldiPatches
    {
        public static float angerSpeed = 0.65f;
        public static float angerSpeedForSchoolScraper = 0.3f;

        [HarmonyPatch("GetAngry")]
        [HarmonyPrefix]
        public static void GetAngryPrefix(ref float value)
        {
            //When F10 Lap6
            if (Other.CLC("enderchap.schoolscraper"))
            {
                value = Mathf.Max(0f, value *= angerSpeedForSchoolScraper);
            }
            else
            {
                value *= angerSpeed;
                if (Other.CLC("Nil.NullscapeinBB"))
                {
                    value *= 1.25f;
                }
            }
        }
        /*
        [HarmonyPatch("GetAngry")]
        [HarmonyPostfix]
        public static void GetAngryPostfix(ref float value, Baldi __instance)
        {
            BasePlugin.LogStatic($"value = {value}");
            BasePlugin.LogStatic($"Baldi.anger = {__instance.ReflectionGetVariableAs<float>("anger")}");
        }*/

        [HarmonyPatch("Praise", new Type[] { typeof(float), typeof(bool) })]
        [HarmonyPrefix]
        public static bool PraisePrefix(Baldi __instance, float time, bool rewardSticker)
        {
            foreach (var i in __instance.ec.Npcs)
            {
                if (i.gameObject.TryGetComponent(out BaldiWhenTimeOut baldi))
                {
                    baldi.Praise(time / 2f, rewardSticker);
                }
            }
            if (__instance.behaviorStateMachine.CurrentState.GetType() == typeof(Baldi_Attack))
            {
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(ArtsAndCrafters_Stalking))]
    public class ArtsAndCrafters_StalkingPatches
    {
        [HarmonyPatch("InPlayerSight", new Type[] { typeof(PlayerManager) })]
        [HarmonyPrefix]
        public static bool InPlayerSightPrefix(PlayerManager player, ArtsAndCrafters_Stalking __instance)
        {
            if (Other.ShouldBT(Singleton<BaseGameManager>.Instance))
            {
                ArtsAndCrafters crafters = __instance.ReflectionGetVariableAs<ArtsAndCrafters>("crafters");
                float timeInPlayerSight = __instance.ReflectionGetVariableAs<float>("timeInPlayerSight");

                if (!player.Tagged)
                {
                    timeInPlayerSight += Time.deltaTime * 2f * crafters.TimeScale;
                    __instance.ReflectionSetVariable("timeInPlayerSight", timeInPlayerSight);
                    if (timeInPlayerSight >= crafters.AngryTime)
                    {
                        crafters.GetAngry(player);
                    }
                }
                return false;
            }
            return true;
        }

        [HarmonyPatch("Update")]
        [HarmonyPrefix]//Weakening Crafter In BaldiTime Because Why Not
        public static void UpdatePrefix(ArtsAndCrafters_Stalking __instance)
        {
            if (!Other.ShouldBT(Singleton<BaseGameManager>.Instance))
            {
                return;
            }
            if (!__instance.Npc.looker.PlayerInSight())
            {
                return;
            }
            float timeInPlayerSight = __instance.ReflectionGetVariableAs<float>("timeInPlayerSight");
            timeInPlayerSight -= Time.deltaTime * __instance.Npc.TimeScale;
            if (timeInPlayerSight < 0f)
            {
                timeInPlayerSight = 0f;
            }
            __instance.ReflectionSetVariable("timeInPlayerSight", timeInPlayerSight);
        }
    }

    [HarmonyPatch(typeof(ArtsAndCrafters_Teleporting), "Enter")]
    public class ArtsAndCrafters_TeleportingPatches
    {
        [HarmonyPrefix]
        public static void EnterPrefix(ArtsAndCrafters_Teleporting __instance)
        {
            BaldiTimeManager.Instance.points -= 250f;
            if (BaldiTimeManager.Instance.points < 0f)
            {
                BaldiTimeManager.Instance.points = 0f;
            }
            BaldiTimeManager.Instance.AddCombo(0f, -3f);

            ArtsAndCrafters crafters = __instance.ReflectionGetVariableAs<ArtsAndCrafters>("crafters");
            static IEnumerator enumerator(ArtsAndCrafters crafters1)
            {
                float timer = 0f;
                while (timer < crafters1.AttackTime - 0.5f)
                {
                    if (crafters1 == null || crafters1.ec == null)
                    {
                        yield break;
                    }
                    timer += Time.deltaTime * crafters1.TimeScale;
                    yield return null;
                }
                crafters1.ec.SpawnNPC(NPCMetaStorage.Instance.Find(x => x.character == Character.Crafters).value, crafters1.ec.RandomCell(false, false, true).position);
                yield break;
            }

            crafters.StartCoroutine(enumerator(crafters));
        }
    }

    [HarmonyPatch(typeof(ArtsAndCrafters), "Initialize")]
    public class ArtsAndCraftersPatches
    {
        [HarmonyPostfix]
        public static void InitializePostfix(ArtsAndCrafters __instance)
        {
            __instance.spriteRenderer[0].sprite = AssetFinder.FindOfTypeWithName<Sprite>("CraftersSprites_0", true);
            Transform[] echo = __instance.ReflectionGetVariableAs<Transform[]>("echo");
            foreach (var i in echo)
            {
                i.gameObject?.SetActive(false);
            }
            AudioManager audMan = __instance.ReflectionGetVariableAs<AudioManager>("audMan");
            audMan?.FlushQueue(true);
            AudioManager attackAudMan = __instance.ReflectionGetVariableAs<AudioManager>("attackAudMan");
            attackAudMan?.FlushQueue(true);
        }
    }

    [HarmonyPatch(typeof(ItemManager), "UseItem")]
    public class ItemManagerUseItemPatches
    {
        public static void Prefix(ItemManager __instance, out (int, ItemObject?) __state)
        {
            __state.Item1 = -1;
            __state.Item2 = null;
            bool disabled = (bool)__instance.ReflectionGetVariable("disabled");
            if (!Other.ShouldBT(Singleton<BaseGameManager>.Instance) || (disabled && (!__instance.items[__instance.selectedItem].overrideDisabled || __instance.maxItem < 0)))
            {
                return;
            }
            __state.Item1 = __instance.maxItem;
            if (__instance.selectedItem <= 9 && __instance.selectedItem >= 0)
            {
                __state.Item2 = __instance.items[__instance.selectedItem];
            }
        }

        public static void Postfix(ItemManager __instance, (int, ItemObject?) __state)
        {
            bool disabled = (bool)__instance.ReflectionGetVariable("disabled");
            if (!Other.ShouldBT(Singleton<BaseGameManager>.Instance) || (disabled && (!__instance.items[__instance.selectedItem].overrideDisabled || __instance.maxItem < 0)))
            {
                return;
            }
            if (__state.Item1 != __instance.maxItem || ((__instance.selectedItem <= 9 && __instance.selectedItem >= 0) ? __instance.items[__instance.selectedItem] != __state.Item2 : true))
            {
                BaldiTimeManager.Instance?.AddCombo(0f, __state.Item2.price / 40f);
            }
        }
    }

    [HarmonyPatch(typeof(Playtime))]
    public class PlaytimePatches
    {
        [HarmonyPatch("EndJumprope")]
        [HarmonyPostfix]
        public static void Postfix(bool won)
        {
            if (BaldiTimeManager.Instance != null)
            {
                if (won)
                {
                    BaldiTimeManager.Instance.points += 225f;
                }
                BaldiTimeManager.Instance.AddCombo(1f);
            }
        }
    }

    [HarmonyPatch(typeof(DetentionRoomFunction))]
    public class DetentionPatches
    {
        [HarmonyPatch("Activate")]
        [HarmonyPostfix]
        public static void Postfix(float time)
        {
            if (BaldiTimeManager.Instance != null)
            {
                BaldiTimeManager.Instance.points -= time * 20f;
                if (BaldiTimeManager.Instance.points < 0f)
                {
                    BaldiTimeManager.Instance.points = 0f;
                }
                BaldiTimeManager.Instance.AddCombo(0f, -time / 5f);
            }
        }
    }

    [HarmonyPatch(typeof(Elevator))]
    public class ElevatorPatches
    {
        [HarmonyPatch("BreakElevator")]
        [HarmonyPostfix]
        public static void BreakElevatorPostfix()
        {
            if (BaldiTimeManager.Instance != null)
            {
                BaldiTimeManager.Instance.AddCombo(1f);
            }
        }

        [HarmonyPatch("ButtonPressed")]
        [HarmonyPrefix]
        public static bool ButtonPressedPrefix()
        {
            if (BaldiTimeManager.Instance == null || !Other.CLC("Nil.NullscapeinBB") || !Other.ShouldBT(Singleton<BaseGameManager>.Instance))
            {
                return true;
            }
            for (int i = 2; i <= 5; i++)
            {
                if (NullscapeinBBCompats.ContainCurse($"MustLap{i}") && BaldiTimeManager.Instance.lap < i)
                {
                    Singleton<CoreGameManager>.Instance.audMan.PlaySingle(AssetFinder.FindOfTypeWithName<SoundObject>("Activity_Incorrect", true));
                    Debug.LogError($"Need More Laps! (Lap{i}+)");
                    return false;
                }
            }
            string rank = BaldiTimeManager.Instance.rank;
            if (NullscapeinBBCompats.ContainCurse("MustPRank") && rank != "P" && rank != "L" && rank != "X")
            {
                Singleton<CoreGameManager>.Instance.audMan.PlaySingle(AssetFinder.FindOfTypeWithName<SoundObject>("Activity_Incorrect", true));
                Debug.LogError($"Need P_Rank+!");
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(EnvironmentController))]
    public class EnvironmentControllerPatches
    {
        [HarmonyPatch("Update")]
        [HarmonyPrefix]
        public static void UpdatePrefix(EnvironmentController __instance)
        {
            var activeDijkstraMaps = __instance.ReflectionGetVariableAs<List<DijkstraMap>>("activeDijkstraMaps");
            if (activeDijkstraMaps != null)
            {
                int i = 0;
                while (i < activeDijkstraMaps.Count)
                {
                    var targets = activeDijkstraMaps[i].ReflectionGetVariableAs<List<Transform>>("targets");
                    foreach (var t in targets)
                    {
                        if (t == null)
                        {
                            activeDijkstraMaps.RemoveAt(i);
                            continue;
                        }
                    }
                    i++;
                }
            }
        }
    }

    [HarmonyPatch(typeof(MainMenu))]
    public class MainMenuPatch
    {
        [HarmonyPatch("Start")]
        [HarmonyPostfix]
        public static void Postfix()
        {
            ElevatorScreenPatches.death = false;
            //BaldiTimeManager.Instance.selectedSpoopMusics = -1;
        }
    }

    [HarmonyPatch(typeof(GameCamera))]
    public class GameCameraPatches
    {
        [HarmonyPatch("LateUpdate")]
        [HarmonyPostfix]
        public static void LateUpdatePostfix(GameCamera __instance)
        {
            if (__instance == null)
            {
                return;
            }
            BaldiTimeUI.UpdateCam(__instance);
        }
    }

    [HarmonyPatch(typeof(Notebook))]
    public class NotebookPatches
    {
        [HarmonyPatch("Hide", new Type[]{ typeof(bool) })]
        [HarmonyPostfix]
        public static void HidePostfix(Notebook __instance, bool hide)
        {
            var i = __instance.GetComponentInChildren<CustomNotebookSprites>(true);
            if (i != null)
            {
                if (hide)
                {
                    i.gameObject.SetActive(false);
                }
                else if (i.key == "BT_NotebookBombAnim_Sheet_")
                {
                    i.gameObject.SetActive(true);
                    i.transform.parent.Find("ItemSprite").gameObject.SetActive(false);
                }
            }
        }
    }

    [HarmonyPatch(typeof(Pickup))]
    public class PickupPatches
    {
        [HarmonyPatch("Start")]
        [HarmonyPostfix]
        public static void Postfix(Pickup __instance)
        {
            if (__instance.item == BasePlugin.AssetMan.Get<ItemObject>("BaldiClock"))
            {
                __instance.itemSprite.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiClockIcon_Large_Transparent");
            }
            else if (__instance.item == BasePlugin.AssetMan.Get<ItemObject>("Treasure"))
            {
                if (ITM_Treasure.AllTreasureTextures.Count > 0)
                {
                    __instance.itemSprite.sprite = ITM_Treasure.AllTreasureTextures[Random.Range(0, ITM_Treasure.AllTreasureTextures.Count - 1)];
                }
            }
        }

        [HarmonyPatch("Collect")]
        [HarmonyPrefix]
        public static bool Prefix(int player, Pickup __instance)
        {
            if (__instance.item == BasePlugin.AssetMan.Get<ItemObject>("BaldiClock"))
            {
                Singleton<CoreGameManager>.Instance.audMan.PlaySingle(__instance.item.audPickupOverride);
                Object.Instantiate(__instance.item.item).Use(Singleton<CoreGameManager>.Instance.GetPlayer(player));
                __instance.free = false;
                __instance.item.price = 12251225;
                __instance.itemSprite.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiClockIcon_Large_Transparent");
                return false;
            }
            return true;
        }
    }

    //Copyright (c) 2025 PixelGuy123, 2026 Denyscrasav4ik
    //Licensed under the MIT License(MIT)
    //Orginal: https://github.com/Denyscrasav4ik/BBExtraContent-Cancelled/blob/master/ModPatches/NpcPatches/NPCOnDespawnPatches.cs

    [HarmonyPatch(typeof(NPC))]
    public class NPCPatches
    {
        [HarmonyPatch("Despawn")]
        [HarmonyPrefix]
        public static void DespawnPrefix(NPC __instance)
        {
            try
            {
                if (__instance.TryGetComponent(out Beans beans))
                {
                    var gum = beans.gum;
                    gum.Reset(__instance.Entity);
                    Object.Destroy(beans.gum.gameObject);
                    var gauge = gum.ReflectionGetVariableAs<HudGauge>("gauge");
                    gauge?.Deactivate();
                    Object.Destroy(gum.gameObject);
                }
                else if (__instance.TryGetComponent(out Cumulo cumulo))
                {
                    cumulo.StopBlowing();
                    if (__instance.TryGetComponent(out AudioManager audMan))
                    {
                        audMan?.FlushQueue(true);
                    }
                    var windManager = cumulo.ReflectionGetVariableAs<BeltManager>("windManager");
                    if (windManager != null)
                    {
                        Object.Destroy(windManager.gameObject);
                    }
                }
                else if (__instance.TryGetComponent(out LookAtGuy lookAtGuy))
                {
                    __instance.ec.RemoveFog(lookAtGuy.fog);
                    lookAtGuy.FreezeNPCs(false);
                    var timeScale = lookAtGuy.ReflectionGetVariableAs<TimeScaleModifier>("timeScale");
                    if (timeScale != null)
                    {
                        lookAtGuy.ec.RemoveTimeScale(timeScale);
                    }
                    var gauge = lookAtGuy.ReflectionGetVariableAs<HudGauge>("gauge");
                    gauge?.Deactivate();
                }
                else if (__instance.TryGetComponent(out NoLateTeacher noLateTeacher))
                {
                    noLateTeacher.ReflectionGetVariableAs<NoLateIcon>("mapIcon")?.gameObject.SetActive(false);
                    noLateTeacher.ReflectionGetVariableAs<PlayerManager>("targetedPlayer")?.Am.moveMods.Remove(noLateTeacher.ReflectionGetVariableAs<MovementModifier>("moveMod"));
                }
                else if (__instance.TryGetComponent(out Playtime playtime))
                {
                    var currentJumprope = playtime.ReflectionGetVariableAs<Jumprope>("currentJumprope");
                    if (currentJumprope != null)
                    {
                        currentJumprope.Destroy();
                    }
                }
                else if (__instance.TryGetComponent(out Bully bully))
                {
                    bully.Hide();
                }
                __instance.navigationStateMachine.ChangeState(new NavigationState_Disabled(__instance));
            }
            catch (Exception ex)
            {
                BasePlugin.LogStatic(__instance.GetType().Name, 2);
                BasePlugin.LogStatic(ex, 2);
            }
        }
    }

    [HarmonyPatch(typeof(Chalkboard))]
    public class ChalkboardPatches
    {
        // Chalkles
        [HarmonyPatch("Update")]
        [HarmonyPrefix]
        public static bool UpdatePrefix(Chalkboard __instance)
        {
            var chalkFace = __instance.ReflectionGetVariableAs<ChalkFace>("chalkFace");
            var room = __instance.GetComponentInParent<RoomController>();
            if (chalkFace == null && room != null)
            {
                room.functions.ReflectionGetVariableAs<List<RoomFunction>>("functions").Remove(__instance);
                Object.Destroy(__instance.gameObject);
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(FirstPrize_Active))]
    public class FirstPrize_ActivePatches
    {
        [HarmonyPatch("Update")]
        [HarmonyPrefix]
        public static bool UpdatePrefix(FirstPrize_Active __instance)
        {
            FirstPrize firstPrize = __instance.ReflectionGetVariableAs<FirstPrize>(typeof(FirstPrize_StateBase), "firstPrize");
            if (firstPrize == null)
            {
                __instance.ReflectionGetVariableAs<MoveModsManager>("moveModsMan").RemoveAll();
                PlayerManager currentPlayer = __instance.ReflectionGetVariableAs<PlayerManager>("currentPlayer");
                if (currentPlayer != null)
                {
                    currentPlayer.onPlayerTeleport -= __instance.PlayerTeleported;
                    __instance.ReflectionSetVariable("currentPlayer", null);
                }
                return false;
            }
            return true;
        }
    }

    /*
    [HarmonyPatch(typeof(WarningScreen))]
    public class WarningScreenPatch
    {
        [HarmonyPatch("Update")]
        [HarmonyPrefix]
        public static bool UpdatePrefix()
        {
            if (BaldiTimeAnimations.openingPlayed)
            {
                return true;
            }
            return false;
        }

        [HarmonyPatch("Start")]
        [HarmonyPostfix]
        public static void StartPostfix(WarningScreen __instance)
        {
            Canvas canvas = __instance.GetComponent<Canvas>();
            AudioSource audSource = __instance.ReflectionGetVariable("audSource") as AudioSource;
            audSource.Stop();
            __instance.textBox.gameObject.SetActive(false);
            BaldiTimeAnimations.OpeningAnimationsButVoid(canvas, audSource, __instance.textBox, __instance);
        }
    }*/
}