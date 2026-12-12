using HarmonyLib;
using ItsBaldiTimeReworked.Main;
using ItsBaldiTimeReworked.NpcsItemsRoomsAndMore;
using ItsBaldiTimeReworked.OtherStuff;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Reflection;
using MTM101BaldAPI.Registers;
using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using Object = UnityEngine.Object;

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

    [HarmonyPatch(typeof(BaseGameManager))]
    public class BaseGameManagerPatches
    {
        [HarmonyPatch("Initialize")]
        [HarmonyPrefix]
        public static void InitializePrefix()
        {
            BaldiTimeManager.RemoveTimeOutAndLockDoorEvent();
        }

        [HarmonyPatch("FinishLevel")]
        [HarmonyPrefix]
        public static bool FinishLevelPrefix(BaseGameManager __instance)
        {
            if (Other.ShouldBT(__instance))
            {
                BaldiTimeManager.Instance.selectedSpoopMusics = -1;
                BaldiTimeAnimations.TitleCardRandom = -1;
                __instance.Ec.PauseEnvironment(true);
                __instance.Ec.PauseEvents(true);
                __instance.StartCoroutine(BaldiTimeAnimations.Rank(Singleton<CoreGameManager>.Instance, __instance));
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
                    BaldiTimeManager.Instance.AddWarTimer((25f * count * isMan - BaldiTimeManager.Instance.lap * 3f) * (1f + cellbonus));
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
                        BaldiTimeManager.Instance.AddWarTimer((15f * isMan - BaldiTimeManager.Instance.lap * 2f) * (1f + cellbonus));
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
            bool paused = __instance.ReflectionGetVariableAs<bool>("paused");
            if (PauseMusicPlayer.Instance != null)
            {
                if (paused && openScreen)
                {
                    PauseMusicPlayer.Instance.Play();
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
        public static void EndGamePrefix(int points)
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
            BasePlugin.LogStatic(baseGameManager.managerNameKey);
            BasePlugin.LogStatic(baseGameManager.name);
            if (Other.ShouldBT(baseGameManager))
            {
                if (BasePlugin.Instance.ConfigAlwaysWarTimer.Value)
                {
                    bool success = false;
                    foreach (var i in TitleCard.AllTitleCards)
                    {
                        if (i.TitleCardName == "BT_War_TitleCard")
                        {
                            success = true;
                            TitleCard.SetupTitleCard(Singleton<CoreGameManager>.Instance, baseGameManager, "BT_War_TitleCard");
                            break;
                        }
                    }
                    if (!success)
                    {
                        TitleCard.SetupTitleCard(Singleton<CoreGameManager>.Instance, baseGameManager);
                    }
                }
                else
                {
                    TitleCard.SetupTitleCard(Singleton<CoreGameManager>.Instance, baseGameManager);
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
                if (BaldiTimeManager.Instance.lap > 1 || Other.GetClipFromAssetManWithPacksCompats("Lap1-Outro").length < 0.5f)
                {
                    Singleton<MusicManager>.Instance.StopMidi();
                }
                __instance.ReflectionSetVariable("baldiAngerAmount", 0.01f);
            }
        }

        [HarmonyPatch("Update")]
        [HarmonyPrefix]
        public static void UpdatePrefix(TimeOut __instance)
        {
            if (Singleton<BaseGameManager>.Instance.Ec.GetBaldi() == null)
            {
                __instance.ReflectionSetVariable("timeToNextAnger", 1f);
            }
        }
    }

    [HarmonyPatch(typeof(Baldi))]
    public class BaldiPatches
    {
        public static float angerSpeed = 0.6f;
        [HarmonyPatch("GetAngry")]
        [HarmonyPrefix]
        public static bool GetAngryPrefix(Baldi __instance, float value)
        {
            if (Other.ShouldBT(Singleton<BaseGameManager>.Instance))
            {
                float anger = (float)__instance.ReflectionGetVariable("anger");
                anger += value * angerSpeed;
                if (anger <= 0.1f)
                {
                    anger = 0.1f;
                }
                __instance.ReflectionSetVariable("anger", anger);
                return false;
            }
            return true;
        }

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

    [HarmonyPatch(typeof(ArtsAndCrafters_Stalking), "InPlayerSight")]
    public class ArtsAndCrafters_StalkingPatches
    {
        [HarmonyPrefix]
        public static bool InPlayerSightPrefix(PlayerManager player, ArtsAndCrafters_Stalking __instance)
        {
            if (Other.ShouldBT(Singleton<BaseGameManager>.Instance))
            {
                ArtsAndCrafters crafters = __instance.ReflectionGetVariable("crafters") as ArtsAndCrafters;
                float timeInPlayerSight = (float)__instance.ReflectionGetVariable("timeInPlayerSight");

                if (!player.Tagged)
                {
                    timeInPlayerSight += Time.deltaTime * crafters.TimeScale;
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
            Transform[] echo = __instance.ReflectionGetVariable("echo") as Transform[];
            foreach (var i in echo)
            {
                if (i.gameObject != null)
                {
                    i.gameObject.SetActive(false);
                }
            }
            AudioManager audMan = __instance.ReflectionGetVariable("audMan") as AudioManager;
            if (audMan != null)
            {
                audMan.FlushQueue(true);
            }
            AudioManager attackAudMan = __instance.ReflectionGetVariable("attackAudMan") as AudioManager;
            if (attackAudMan != null)
            {
                attackAudMan.FlushQueue(true);
            }
        }
    }

    [HarmonyPatch(typeof(ItemManager))]
    public class ItemManagerPatches
    {
        [HarmonyPatch("UseItem")]
        [HarmonyPrefix]
        public static void UseItemPrefix(ItemManager __instance)
        {
            if (Singleton<BaseGameManager>.Instance.GameMode != GameMode.HideAndSeek || Singleton<BaseGameManager>.Instance.InPitstop())
            {
                return;
            }
            bool disabled = (bool)__instance.ReflectionGetVariable("disabled");
            if (disabled && (!__instance.items[__instance.selectedItem].overrideDisabled || __instance.maxItem < 0))
            {
                return;
            }
            if (BaldiTimeManager.Instance != null)
            {
                BaldiTimeManager.Instance.AddCombo(0f, __instance.items[__instance.selectedItem].price / 45f);
            }
        }
    }

    [HarmonyPatch(typeof(Playtime))]
    public class PlaytimePatch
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
    public class DetentionPatch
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
    public class ElevatorPatch
    {
        [HarmonyPatch("BreakElevator")]
        [HarmonyPostfix]
        public static void Postfix()
        {
            if (BaldiTimeManager.Instance != null)
            {
                BaldiTimeManager.Instance.AddCombo(1f);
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
            BaldiTimeAnimations.TitleCardRandom = -1;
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
    public class PickupPatch
    {
        [HarmonyPatch("Start")]
        [HarmonyPostfix]
        public static void Postfix(Pickup __instance)
        {
            if (__instance.item == BasePlugin.AssetMan.Get<ItemObject>("BaldiClock"))
            {
                __instance.itemSprite.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiClockIcon_Large_Transparent");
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