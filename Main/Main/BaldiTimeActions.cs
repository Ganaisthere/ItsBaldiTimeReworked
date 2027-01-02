using ItsBaldiTimeReworked.CompatsAndSupports;
using ItsBaldiTimeReworked.Effects;
using ItsBaldiTimeReworked.NpcsItemsRoomsAndMore;
using ItsBaldiTimeReworked.OtherStuff;
using ItsBaldiTimeReworked.Patches;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Components;
using MTM101BaldAPI.PlusExtensions;
using MTM101BaldAPI.Reflection;
using MTM101BaldAPI.Registers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace ItsBaldiTimeReworked.Main
{
    public class BaldiTimeManager : MonoBehaviour
    {
        public static BaldiTimeManager? Instance { get; internal set; }
        public static Dictionary<string, AudioClip?> AllSpoopMusics = new Dictionary<string, AudioClip?>();
        public static List<AudioClip> AllSecretRoomMusics = new List<AudioClip>();
        public static List<string> ranks = new List<string>() { "D", "C", "B", "A", "S", "P", "L", "X" };
        public static CoreGameManager? Cgm => Singleton<CoreGameManager>.Instance;
        public static BaseGameManager? Bgm => Singleton<BaseGameManager>.Instance;

        //--------------------------------
        public float points = 0f;
        public float pointsForPRank = 0f;
        public string rank = "D";

        public float combo = 0f;
        public float comboTimer = 0f;
        public float comboTimerMax = 20f;
        public float comboPoints = 0f;
        public bool comboKeep = true;
        public bool showComboLevel = false;
        public float staminaOld = 100f;
        public float highestCombo = 0f;

        public bool itsBaldiTime = false;
        public float pizzaTimer = 0f;
        public float pizzaTimerTotal = 0f;

        public bool war = false;
        public float warTimer = 0f;
        internal bool imwaitingforwar = false;

        public int lap = 0;
        public bool enterLapAnimationPlaying = false;

        public int selectedSpoopMusics = -1;

        public List<NPC> toppins = new List<NPC>();
        public List<NPC> collectedToppins = new List<NPC>();
        public int toppinsTotal = 0;

        public LapPortal? lapPortal;

        public List<RoomController> secretRoomFound = new List<RoomController>();
        public int secretRoomTotal = 0;

        public List<CustomNotebookSprites> allCustomNotebooks = new List<CustomNotebookSprites>();

        public int collectedTreasures = 0, allTreasures = 0;

        public bool spawnedBaldiClock = false;
        public Dictionary<Pickup, ItemObject> OldPickupThings = new Dictionary<Pickup, ItemObject>();

        public bool CanGetPRank => (lap >= 2) && comboKeep && (secretRoomFound.Count >= secretRoomTotal) && (collectedTreasures >= allTreasures);

        public static void RemoveTimeOutAndLockDoorEvent()
        {
            if (Bgm == null)
            {
                return;
            }

            List<RandomEvent>? events = Bgm.Ec.ReflectionGetVariable("events") as List<RandomEvent>;
            if (events == null)
            {
                return;
            }
            List<RandomEvent> eventsToRemove = new List<RandomEvent>();
            foreach (var i in events)
            {
                switch (i.Type)
                {
                    case RandomEventType.TimeOut:
                    case RandomEventType.Lockdown:
                        eventsToRemove.Add(i);
                        break;
                }
            }
            while (eventsToRemove.Count > 0)
            {
                events.Remove(eventsToRemove[0]);
                eventsToRemove.RemoveAt(0);
            }
            Bgm.Ec.ReflectionSetVariable("events", events);
        }

        public void Awake()
        {
            if (Bgm == null || Cgm == null)
            {
                Destroy(this);
                return;
            }
            Instance = this;
        }

        public void Initialize(float comboTimerMax = 20f, float warTimer = 0f)
        {
            StopAllCoroutines();
            if (Bgm == null || Cgm == null)
            {
                return;
            }
            if (!Other.ShouldBT(Bgm))
            {
                return;
            }
            StartCoroutine(ShowComboLevelAction());

            points = 0f;
            comboPoints = 0f;
            pointsForPRank = 0f;
            rank = "D";
            combo = 0f;
            comboTimer = 0f;
            highestCombo = 0f;
            this.comboTimerMax = comboTimerMax;
            comboKeep = true;
            showComboLevel = false;
            staminaOld = 100f;
            itsBaldiTime = false;
            pizzaTimer = 0f;
            pizzaTimerTotal = 0f;
            war = false;
            this.warTimer = 0f;
            imwaitingforwar = false;
            if (warTimer > 0f)
            {
                AddWarTimer(warTimer);
            }
            lap = 0;
            enterLapAnimationPlaying = false;
            toppins.Clear();
            collectedToppins.Clear();
            toppinsTotal = 0;
            secretRoomFound.Clear();
            secretRoomTotal = 0;
            allCustomNotebooks.Clear();
            spawnedBaldiClock = false;
            collectedTreasures = 0;
            allTreasures = 0;

            foreach (var room in Bgm.Ec.rooms)
            {
                if (room.pickups != null)
                {
                    foreach (var i in room.pickups)
                    {
                        if (i == null)
                        {
                            continue;
                        }
                        else if (i.item == null)
                        {
                            continue;
                        }
                        else if (i.item.item.gameObject.TryGetComponent<ITM_Treasure>(out _))
                        {
                            allTreasures++;
                            pointsForPRank += 3000f;
                        }
                    }
                }
            }

            foreach (var i in Bgm.Ec.notebooks)
            {
                GameObject gameObject = new GameObject("CustomNotebookSprite");
                gameObject.transform.SetParent(i.transform);
                allCustomNotebooks.Add(gameObject.AddComponent<CustomNotebookSprites>());
            }

            ItemObject BaldiClock = BasePlugin.AssetMan.Get<ItemObject>("BaldiClock");
            if (!spawnedBaldiClock && BaldiClock != null)
            {
                spawnedBaldiClock = true;
                Sprite Transparent = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiClockIcon_Large_Transparent");

                foreach (RoomController room in Bgm.Ec.rooms)
                {
                    int num = Random.Range(0, 1);
                    if (num == 0 && room.pickups != null)
                    {
                        bool isNull = false;
                        if (room.pickups.Count < 0)
                        {
                            isNull = true;
                        }
                        foreach (Pickup pickup in room.pickups)
                        {
                            if (pickup == null)
                            {
                                isNull = true;
                            }
                            else if (pickup.item == null)
                            {
                                isNull = true;
                            }
                            if (isNull)
                            {
                                break;
                            }
                        }
                        if (!isNull)
                        {
                            Bgm.Ec.RespawnItemInRoom(BaldiClock, room);
                            pointsForPRank += 25f;
                            num = Random.Range(0, 2);
                            if (num == 0)
                            {
                                Bgm.Ec.RespawnItemInRoom(BaldiClock, room);
                                pointsForPRank += 25f;
                            }
                            List<Pickup> items = room.pickups;
                            foreach (Pickup item in items)
                            {
                                if (item.item == BaldiClock)
                                {
                                    item.free = false;
                                    item.price = 12251225;
                                    item.itemSprite.sprite = Transparent;
                                }
                            }
                        }
                    }
                }
            }

            List<RoomController> SpawnableRooms = new List<RoomController>();
            foreach (RoomController room in Bgm.Ec.rooms)
            {
                if (room.functionObject.TryGetComponent<SecretRoomFunction>(out _))
                {
                    secretRoomTotal += 1;
                }
                switch (room.category)
                {
                    case RoomCategory.Class:
                    case RoomCategory.Faculty:
                    case RoomCategory.Office:
                        SpawnableRooms.Add(room);
                        break;
                }
            }

            foreach (var i in Bgm.Ec.npcsToSpawn)
            {
                if (i.TryGetComponent<Toppin>(out _))
                {
                    pointsForPRank += 1000f;
                    toppinsTotal += 1;
                }
            }
            foreach (var i in FindObjectsOfType<Toppin>())
            {
                pointsForPRank += 1000f;
                toppinsTotal += 1;
            }

            int m = toppinsTotal;
            if (toppinsTotal < 5)
            {
                for (int i = 0; i < 5 - m; i++)
                {
                    IntVector2 pos = Bgm.Ec.RandomCell(false, false, true).position;
                    if (SpawnableRooms.Count > 0)
                    {
                        int num = Random.Range(0, SpawnableRooms.Count - 1);
                        pos = SpawnableRooms[num].RandomEntitySafeCellNoGarbage().position;
                    }
                    Bgm.Ec.SpawnNPC(BasePlugin.AssetMan.Get<Toppin>("Toppin"), pos);
                    pointsForPRank += 1000f;
                    toppinsTotal += 1;
                }
            }

            if (lapPortal == null)
            {
                LapPortal[] portals = FindObjectsOfType<LapPortal>();
                if (portals.Length <= 0)
                {
                    IntVector2 pos = Bgm.Ec.RandomCell(false, false, true).position;
                    if (SpawnableRooms.Count > 0)
                    {
                        int num = Random.Range(0, SpawnableRooms.Count - 1);
                        pos = SpawnableRooms[num].RandomEntitySafeCellNoGarbage().position;
                    }
                    lapPortal = Bgm.Ec.SpawnNPC(BasePlugin.AssetMan.Get<LapPortal>("LapPortal"), pos).GetComponent<LapPortal>();
                }
                else
                {
                    lapPortal = portals[0];
                }
            }

            foreach (Activity activity in Bgm.Ec.activities)
            {
                if (activity.GetType() == typeof(NoActivity))
                {
                    pointsForPRank += 1050f;
                }
                else
                {
                    pointsForPRank += 1550f;
                }
            }

            pointsForPRank += Bgm.Ec.cells.Length * 2;

            if (Singleton<CoreGameManager>.Instance.timeLimitChallenge)
            {
                pizzaTimerTotal = 60f;
            }
            else
            {
                foreach (var i in Bgm.Ec.activities)
                {
                    if (i.GetType() == typeof(NoActivity))
                    {
                        pizzaTimerTotal += 30f;
                    }
                    else
                    {
                        pizzaTimerTotal += 35f;
                    }
                }
                pizzaTimerTotal += Bgm.Ec.cells.Length * 0.1f;
            }

            if (!BasePlugin.Instance.ConfigAlwaysWarTimer.Value)
            {
                StartCoroutine(WaitForLastNotebook());
            }

            OldPickupThings.Clear();
            foreach (var i in Bgm.Ec.rooms)
            {
                if (i.pickups != null)
                {
                    foreach (var pickup in i.pickups)
                    {
                        if (pickup.free && pickup.item != BaldiClock)
                        {
                            OldPickupThings.Add(pickup, pickup?.item);
                        }
                    }
                }
            }
            if (Bgm.Ec.mainHall != null)
            {
                if (Bgm.Ec.mainHall.pickups != null)
                {
                    foreach (var pickup in Bgm.Ec.mainHall.pickups)
                    {
                        if (pickup.free && pickup.item != BaldiClock)
                        {
                            OldPickupThings.Add(pickup, pickup?.item);
                        }
                    }
                }
            }

            if (BasePlugin.Instance.ConfigAlwaysWarTimer.Value)
            {
                pointsForPRank *= 1.25f;
            }
            if (Other.CLC("Nil.NullscapeinBB"))
            {
                pointsForPRank *= 1.25f;
                pizzaTimerTotal *= 0.5f;
            }
        }

        public static void BaldiNullBabyJustStop()
        {
            if (Bgm == null)
            {
                return;
            }
            foreach (var i in Bgm.Ec.Npcs)
            {
                if (i.TryGetComponent(out BaldiFace baldiFace))
                {
                    baldiFace.behaviorStateMachine.ChangeState(new BaldiFace_Attack(baldiFace));
                }
                else if (i.TryGetComponent(out FileName2 fileName2))
                {
                    fileName2.behaviorStateMachine.ChangeState(new FileName2_Attack(fileName2));
                }
                else if (i.TryGetComponent(out CrazyBaby crazyBaby))
                {
                    crazyBaby.behaviorStateMachine.ChangeState(new CrazyBaby_Attack(crazyBaby));
                }
                else if (i.TryGetComponent(out Baldi baldi))
                {
                    baldi.behaviorStateMachine.ChangeState(new Baldi_Attack(baldi, baldi));
                }
            }
        }

        public void EndGameButPTStyle(Transform player, NPC notOnlyBaldi)
        {
            if (Cgm == null || player == null || notOnlyBaldi == null)
            {
                return;
            }
            Time.timeScale = 0f;
            BaldiTimeActions.StopAllMusOnce(true);
            Cgm.disablePause = true;
            Cgm.GetCamera(0).UpdateTargets(notOnlyBaldi.transform, 0);
            Cgm.GetCamera(0).offestPos = (player.position - notOnlyBaldi.transform.position).normalized * 2f + Vector3.up;
            Cgm.GetCamera(0).SetControllable(value: false);
            Cgm.GetCamera(0).matchTargetRotation = false;
            Cgm.audMan.volumeModifier = 0.6f;
            if (notOnlyBaldi.TryGetComponent(out Baldi baldi))
            {
                Cgm.audMan.PlaySingle(WeightedSelection<SoundObject>.RandomSelection(baldi.loseSounds));
            }
            else
            {
                Cgm.audMan.PlaySingle(Other.GetRandomDeathSound());
            }
            BaldiNullBabyJustStop();
            Singleton<InputManager>.Instance.Rumble(1f, 2f);
            StartCoroutine(EndSequenceButPTStyle());
        }

        public IEnumerator EndSequenceButPTStyle()
        {
            if (Cgm == null)
            {
                yield break;
            }

            var oldColor = Shader.GetGlobalColor("_SkyboxColor");

            float time = 1f;
            Shader.SetGlobalColor("_SkyboxColor", Color.black);
            while (time > 0f)
            {
                time -= Time.unscaledDeltaTime;
                Cgm.GetCamera(0).camCom.farClipPlane = 500f * time;
                Cgm.GetCamera(0).billboardCam.farClipPlane = 500f * time;
                yield return null;
            }
            Cgm.GetCamera(0).camCom.farClipPlane = 1000f;
            Cgm.GetCamera(0).billboardCam.farClipPlane = 1000f;
            Cgm.GetCamera(0).StopRendering(val: true);
            Cgm.audMan.FlushQueue(endCurrent: true);
            AudioListener.pause = true;
            GameoverAnimations.Setup().Play();
            Shader.SetGlobalColor("_SkyboxColor", Color.black);
            //Shader.SetGlobalColor("_SkyboxColor", oldColor);
        }

        public void HappyBaldiWillDoThat(bool teltportBaldiToOffice = true, HappyBaldi? happyBaldi = null)
        {
            if (Bgm == null || Bgm.Ec == null)
            {
                return;
            }

            Singleton<MusicManager>.Instance.StopMidi();
            Bgm.BeginSpoopMode();
            if (Other.ShouldBTSpawnNpcs(Bgm) && Other.ShouldBTDespawnHappyBaldi(Bgm))
            {
                Bgm.Ec.SpawnNPCs();
            }
            Bgm.Ec.StartEventTimers();

            if (Singleton<CoreGameManager>.Instance.currentMode == Mode.Main && Bgm.Ec.GetBaldi() != null)
            {
                if (teltportBaldiToOffice)
                {
                    foreach (RoomController room in Bgm.Ec.rooms)
                    {
                        if (room.category == RoomCategory.Office)
                        {
                            Bgm.Ec.GetBaldi().transform.position = room.RandomEntitySafeCellNoGarbage().TileTransform.position;
                            break;
                        }
                    }
                }
                else
                {
                    if (happyBaldi == null)
                    {
                        happyBaldi = FindObjectOfType<HappyBaldi>(false);
                    }
                    if (happyBaldi != null)
                    {
                        Bgm.Ec.GetBaldi().transform.position = happyBaldi.transform.position;
                    }
                }
            }
            else if (Singleton<CoreGameManager>.Instance.currentMode == Mode.Free && Bgm.Ec.GetBaldi() != null)
            {
                Bgm.Ec.GetBaldi().Despawn();
            }
        }

        public IEnumerator WaitForLastNotebook()
        {
            while (Bgm != null && Bgm.Ec != null)
            {
                if (Bgm.FoundNotebooks >= Bgm.Ec.notebookTotal - 1)
                {
                    break;
                }
                yield return null;
            }
            if (Bgm == null || Bgm.Ec == null)
            {
                yield break;
            }

            if (Bgm.FoundNotebooks == Bgm.Ec.notebookTotal - 1 && CustomAudioPlayer.Instance != null)
            {
                foreach (var i in Bgm.Ec.activities)
                {
                    if (!i.NotebookCollected)
                    {
                        CustomAudioPlayer.Instance.StartCoroutine(CustomAudioPlayer.Instance.Meatophobia(i.ReflectionGetVariable("notebook") as Notebook, Bgm));
                        break;
                    }
                }
            }
            yield break;
        }

        public void AddCombo(float comboAdd, float time = 1225f)
        {
            combo += comboAdd;
            comboPoints += 100f * comboAdd;
            if (combo <= 0f)
            {
                return;
            }
            comboTimer += time;
            if (comboTimer > comboTimerMax || time == 1225f)
            {
                comboTimer = comboTimerMax;
            }
        }

        public void Update()
        {
            ComboMechanism();
            StaminaCanKeepCombo();
        }

        public IEnumerator ShowComboLevelAction()
        {
            while (Cgm != null)
            {
                while (combo > 0)
                {
                    yield return new WaitUntil(() => combo % 5f == 0f);
                    float old = combo;
                    BaldiTimeHudManager.Instance?.StartCoroutine(BaldiTimeHudManager.Instance?.ShowComboLevel());
                    yield return new WaitUntil(() => combo != old);
                }
                yield return null;
            }
            yield break;
        }

        public IEnumerator WaitingForWar(float time = 30f)
        {
            if (Cgm == null || Bgm == null)
            {
                imwaitingforwar = false;
                yield break;
            }
            if (!Other.ShouldBT(Bgm))
            {
                imwaitingforwar = false;
                yield break;
            }
            imwaitingforwar = true;
            if (Other.ShouldBTSpawnNpcs(Bgm))
            {
                while (imwaitingforwar)
                {
                    if (Cgm == null || Bgm == null)
                    {
                        yield break;
                    }
                    else if (Cgm.GetPlayer(0) == null)
                    {
                        yield break;
                    }
                    else if (Cgm.GetPlayer(0).pc.seesClickable && Singleton<InputManager>.Instance.GetDigitalInput("Interact", onDown: true))
                    {
                        imwaitingforwar = false;
                    }
                    yield return null;
                }
                HappyBaldiWillDoThat();
            }
            if (Other.ShouldBTPlayMus(Bgm) && CustomAudioPlayer.Instance != null)
            {
                AudioClip clip = Other.GetClipFromAssetManWithPacksCompats("BT_War");
                if (clip.length > 0.5f)
                {
                    CustomAudioPlayer.Instance.Play(clip, true, false);
                }
            }
            AddWarTimer(time, false);
            imwaitingforwar = false;
            yield break;
        }

        public void ComboMechanism()
        {
            if (combo <= 0 || Cgm == null || Bgm == null)
            {
                return;
            }
            else if (Bgm.managerNameKey.Contains("Pit") || Bgm.InPitstop())
            {
                return;
            }
            else if (comboTimer <= 0f)
            {
                if (Other.CLC("Nil.NullscapeinBB") && comboKeep)
                {
                    if (NullscapeinBBCompats.ContainCurse("MustPRank"))
                    {
                        comboTimer = comboTimerMax;
                        Bgm.EndGame(Cgm.GetPlayer(0).transform, Bgm.Ec.GetBaldi());
                        return;
                    }
                }
                points += comboPoints;
                comboPoints = 0;
                if (highestCombo < combo)
                {
                    highestCombo = combo;
                }
                combo = 0f;
                comboTimer = 0f;
                comboKeep = false;
                Cgm.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_sfx_comboend"));
                return;
            }

            if (comboTimer > comboTimerMax)
            {
                comboTimer = comboTimerMax;
            }
            if (ElevatorScreenPatches.death && !Cgm.GetPlayer(0).plm.Entity.Frozen)
            {
                comboTimer -= Time.deltaTime * Bgm.Ec.EnvironmentTimeScale;
            }
            else
            {
                comboTimer = comboTimerMax;
            }
        }

        public void Lapping()
        {
            if (Bgm == null || Cgm == null)
            {
                return;
            }
            lap++;

            Bgm.Ec.ElevatorManager.ReflectionGetVariableAs<List<Elevator>>("brokenElevators").Clear();
            Bgm.Ec.ElevatorManager.ReflectionSetVariable("foundOutOfOrderElevators", 0);

            foreach (RoomController room in Bgm.Ec.rooms)
            {
                List<Pickup> items = room.pickups;
                if (items != null)
                {
                    foreach (Pickup item in items)
                    {
                        if (item == null)
                        {
                            continue;
                        }
                        if (item.item == BasePlugin.AssetMan.Get<ItemObject>("BaldiClock"))
                        {
                            item.free = true;
                            item.itemSprite.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiClockIcon_Large");
                        }
                    }
                }
            }

            List<RoomController> poweredRooms = new List<RoomController>();
            foreach (PowerLeverController powerLeverController in FindObjectsOfType<PowerLeverController>())
            {
                poweredRooms.Add(powerLeverController.PoweredRoom);
            }

            itsBaldiTime = true;
            Activity? closetActivity = null;
            if (lap == 1)
            {
                if (!BasePlugin.Instance.ConfigAlwaysWarTimer.Value)
                {
                    pizzaTimer = pizzaTimerTotal;
                }
                List<float> dists = new List<float>();
                foreach (Activity activity1 in Bgm.Ec.activities)
                {
                    dists.Add(Vector3.Distance(activity1.transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position));
                }
                for (int i = 0; i < dists.Count; i++)
                {
                    if (dists[i] == dists.Min())
                    {
                        closetActivity = Bgm.Ec.activities[i];
                        break;
                    }
                }
            }
            else
            {
                Cgm.GetPlayer(0).plm.AddStamina(Cgm.GetPlayer(0).plm.StaminaMax, true);
                foreach (NPC npc in Bgm.Ec.Npcs)
                {
                    if (npc.TryGetComponent(out BaldiFace face))
                    {
                        face.behaviorStateMachine.ChangeState(new BaldiFace_Wait(face, false));
                    }
                    else if (npc.TryGetComponent(out Baldi baldi))
                    {
                        baldi.Distract();
                    }
                }
                Bgm.Ec.MakeNoise(Cgm.GetPlayer(0).gameObject, Cgm.GetPlayer(0).transform.position, 64, false);
                if (Cgm.inventoryChallenge)
                {
                    Cgm.GetPlayer(0).itm.ResetMaxItem();
                }
            }
            foreach (var i in Bgm.Ec.activities)
            {
                if (i != closetActivity)
                {
                    BaldiTimeActions.ResetActivity(i, poweredRooms, Bgm);
                }
            }
            Bgm.CollectNotebooks(0);
            Cgm.audMan.PlaySingle(AssetFinder.FindOfTypeWithName<SoundObject>("NoteRespawn", true));

            if (lap == 1)
            {
                if (!BasePlugin.Instance.ConfigAlwaysWarTimer.Value)
                {
                    StartCoroutine(WaitUntilTimeGoesTo60Seconds());
                    StartCoroutine(BaldiTimeCostPoints());
                    BaldiTimeHudManager.Instance?.StartCoroutine(BaldiTimeHudManager.Instance.TimerBarRaise());
                    BaldiTimeHudManager.Instance?.StartCoroutine(BaldiTimeHudManager.Instance.BBIGTimerFall(2f));
                }
            }

            if (Other.ShouldBTPlayMus(Bgm) && CustomAudioPlayer.Instance != null)
            {
                if (BasePlugin.Instance.ConfigAlwaysWarTimer.Value && lap == 3)
                {
                    AudioClip clip = Other.GetClipFromAssetManWithPacksCompats("BT_WarLap3+");
                    if (clip.length > 0.5f)
                    {
                        CustomAudioPlayer.Instance.Play(clip, true, true);
                    }
                }
                else if (!BasePlugin.Instance.ConfigAlwaysWarTimer.Value)
                {
                    if (lap == 1)
                    {
                        BaldiTimeActions.StopAllMusOnce(true);
                        Cgm.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_JOHN_PILLAR_IMPACT"));
                    }

                    AudioClip intro = Other.GetClipFromAssetManWithPacksCompats("BT_Lap" + lap.ToString() + "-Intro");
                    AudioClip loop = Other.GetClipFromAssetManWithPacksCompats("BT_Lap" + lap.ToString() + "-Loop");
                    if (intro.length > 0.5f)
                    {
                        if (intro.length <= 0.5f)
                        {
                            CustomAudioPlayer.Instance.Play(intro, false, lap != 1);
                        }
                        else
                        {
                            CustomAudioPlayer.Instance.Queue(intro, loop, lap != 1);
                        }
                    }
                    else if (loop.length > 0.5f)
                    {
                        CustomAudioPlayer.Instance.Play(loop, true, lap != 1);
                    }
                }
            }
            else if (Other.CLC("Nil.NullscapeinBB") && lap >= 2)
            {
                NullscapeinBBCompats.PlayRandomCollapseMus();
            }
            if (lap > 1)
            {
                Bgm.Ec.ElevatorManager.SetAllElevators(ElevatorState.OutOfOrder);
            }
            if (lap == 3)
            {
                pizzaTimer = 0f;
                foreach (var i in FindObjectsOfType<Window>())
                {
                    i.Break(false);
                }
                foreach (var i in Bgm.Ec.GetNPCs<Principal>())
                {
                    Cgm.GetPlayer(0).ec.map.AddArrow(i.Entity, new Color(0.5f, 0.5f, 0.5f, 1f));
                    foreach (var m in i.gameObject.GetComponentsInChildren<SpriteRenderer>(true))
                    {
                        m.gameObject.layer = LayerMask.NameToLayer("Overlay");
                    }
                }
                foreach (var i in Bgm.Ec.GetNPCs<Baldi>())
                {
                    Cgm.GetPlayer(0).ec.map.AddArrow(i.Entity, new Color(0f, 1f, 0f, 1f));
                }
                foreach (RoomController room in Bgm.Ec.rooms)
                {
                    if (room.category == BasePlugin.SecretRoomCategory)
                    {
                        room.SetPower(false);
                    }
                }
                List<NPC> booms = new List<NPC>();
                foreach (var i in Bgm.Ec.Npcs)
                {
                    var npcmeta = NPCMetaStorage.Instance.Get(i);
                    if (npcmeta != null)
                    {
                        if (npcmeta.tags.Contains("BT_DeSpawnInLap3+"))
                        {
                            booms.Add(i);
                        }
                    }
                }
                while (booms.Count > 0)
                {
                    ExplosionEffect.CreateEffect(booms[0].transform.position);
                    booms[0].Despawn();
                    booms.RemoveAt(0);
                }
                if (BasePlugin.Instance.ConfigBaldiFaceInLap3.Value)
                {
                    Bgm.Ec.SpawnNPC(BasePlugin.AssetMan.Get<NPC>("BaldiFace"), Bgm.Ec.RandomCell(false, false, true).position);
                }
            }
            else if (lap == 4)
            {
                IntVector2 pos;
                if (Bgm.Ec.GetBaldi() == null)
                {
                    List<RoomController> SpawnableRooms = new List<RoomController>();
                    foreach (RoomController room in Bgm.Ec.rooms)
                    {
                        switch (room.category)
                        {
                            case RoomCategory.Class:
                            case RoomCategory.Faculty:
                            case RoomCategory.Office:
                                SpawnableRooms.Add(room);
                                break;
                        }
                    }
                    if (SpawnableRooms.Count > 0)
                    {
                        int num = Random.Range(0, SpawnableRooms.Count - 1);
                        pos = SpawnableRooms[num].RandomEntitySafeCellNoGarbage().position;
                    }
                    else
                    {
                        pos = Bgm.Ec.RandomCell(false, false, true).position;
                    }
                }
                else
                {
                    pos = Bgm.Ec.CellFromPosition(Bgm.Ec.GetBaldi().transform.position).position;
                }

                Bgm.Ec.SpawnNPC(BasePlugin.AssetMan.Get<FileName2>("FileName2"), pos);
                Cgm.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_NullLap4Start"));
                AddWarTimer(30f, false);
            }
            else if (lap == 5)
            {
                IntVector2 spawnPos;
                if (Bgm.Ec.GetBaldi() == null)
                {
                    spawnPos = Bgm.Ec.RandomCell(false, false, true).position;
                }
                else
                {
                    spawnPos = Bgm.Ec.CellFromPosition(Bgm.Ec.GetBaldi().transform.position).position;
                }
                Bgm.Ec.SpawnNPC(BasePlugin.AssetMan.Get<CrazyBaby>("CrazyBaby"), spawnPos);
            }
            else if (lap == 6)
            {
                IntVector2 spawnPos;
                if (Bgm.Ec.GetBaldi() == null)
                {
                    spawnPos = Bgm.Ec.RandomCell(false, false, true).position;
                }
                else
                {
                    spawnPos = Bgm.Ec.CellFromPosition(Bgm.Ec.GetBaldi().transform.position).position;
                }
                Bgm.Ec.SpawnNPC(BasePlugin.AssetMan.Get<BaldloonRed>("BaldloonRed"), spawnPos);
            }
            if (((lap - 1) % 2 == 0 || lap >= 5) && lap > 2)
            {
                foreach (var i in OldPickupThings)
                {
                    int time = Random.Range(1, 3);
                    if (i.Key != null && i.Value != null && time != 1)
                    {
                        if (i.Value.itemType != Items.None && !ItemMetaStorage.Instance.Get(i.Value).tags.Contains("BT_NotRespawnInLap3+"))
                        {
                            if (i.Key.item.itemType == Items.None)
                            {
                                i.Key.AssignItem(i.Value);
                                i.Key.Hide(false);
                            }
                            else
                            {
                                Bgm.Ec.RespawnItemInRoom(i.Value, i.Key.transform.parent.parent.GetComponent<RoomController>());
                            }
                        }
                    }
                }

                foreach (var i in FindObjectsOfType<SodaMachine>(false))
                {
                    i?.ResetSodaMachine();
                }

                WeightedItemObject[] itemObjects = new WeightedItemObject[]
                {
                    new WeightedItemObject() { selection = ItemMetaStorage.Instance.FindByEnum(Items.None).value, weight = 6 },
                    new WeightedItemObject() { selection = ItemMetaStorage.Instance.FindByEnum(Items.DietBsoda).value, weight = 5 },
                    new WeightedItemObject() { selection = ItemMetaStorage.Instance.FindByEnum(Items.Bsoda).value, weight = 2 },
                    new WeightedItemObject() { selection = ItemMetaStorage.Instance.FindByEnum(Items.ZestyBar).value, weight = 2 },
                };
                foreach (var i in Bgm.Ec.rooms)
                {
                    int time = Random.Range(1, 2);
                    for (int a = 0; a < time; a++)
                    {
                        ItemObject item = WeightedSelection<ItemObject>.RandomSelection(itemObjects);
                        if (item.itemType != Items.None)
                        {
                            try
                            {
                                Bgm.Ec.RespawnItemInRoom(item, i);
                            }
                            catch (Exception ex)
                            {
                                Debug.LogError(ex);
                            }
                        }
                    }
                }
            }

            Cgm.GetHud(0).StartCoroutine(BaldiTimeUI.LappingAnimations(Bgm));

            PlayerMovementStatModifier statModifier = Cgm.GetPlayer(0).GetMovementStatModifier();
            statModifier.AddModifier("walkSpeed", new ValueModifier(1f, 2.4f));
            statModifier.AddModifier("runSpeed", new ValueModifier(1f, 3f));
        }

        public IEnumerator BaldiTimeCostPoints()
        {
            float timer = 0f;
            while (Bgm != null && itsBaldiTime)
            {
                if (pizzaTimer > 0f)
                {
                    pizzaTimer -= Time.deltaTime * Time.timeScale * Bgm.Ec.EnvironmentTimeScale;
                }
                else if (pizzaTimer < 0f)
                {
                    pizzaTimer = 0f;
                }
                if (Bgm.Ec.notebookTotal <= 0)
                {
                    yield break;
                }
                if (timer < 1f)
                {
                    timer += Time.deltaTime * Bgm.Ec.EnvironmentTimeScale;
                }
                else
                {
                    timer %= 1f;
                    points -= 5;
                    if (points < 0f)
                    {
                        points = 0f;
                    }
                }
                yield return null;
            }
            yield break;
        }

        public IEnumerator WaitUntilTimeGoesTo60Seconds()
        {
            while (pizzaTimer >= 60f)
            {
                if (Bgm == null)
                {
                    yield break;
                }
                if (lap > 1)
                {
                    break;
                }
                yield return null;
            }

            AudioClip outro = Other.GetClipFromAssetManWithPacksCompats("BT_Lap1-Outro");
            if (outro.length > 0.5f && lap == 1 && CustomAudioPlayer.Instance != null && Other.ShouldBTPlayMus(Bgm))
            {
                CustomAudioPlayer.Instance.Play(outro, false, true);
            }
            while (pizzaTimer > 0f)
            {
                if (Bgm == null)
                {
                    yield break;
                }
                yield return null;
            }
            if (Bgm == null)
            {
                yield break;
            }
            else if (Time.timeScale == 0f || Bgm.Ec.EnvironmentTimeScale == 0f)
            {
                yield break;
            }

            BaldiTimeHudManager.Instance?.StartCoroutine(BaldiTimeHudManager.Instance.TimerBarFall());
            BaldiTimeHudManager.Instance?.StartCoroutine(BaldiTimeHudManager.Instance.BBIGTimerRaise(2f));

            /*
            if (BasePlugin.Instance.ConfigTimeOutStyle.Value == TimeOutStyle.TimeOutAndBaldiFace || BasePlugin.Instance.ConfigTimeOutStyle.Value == TimeOutStyle.TimeOutAndSuperBaldi)
            {
                TimeOut? timeOut = FindObjectOfType<TimeOut>();
                if (timeOut == null)
                {
                    timeOut = Instantiate(Resources.FindObjectsOfTypeAll<TimeOut>()[0]);
                    AccessTools.Field(typeof(RandomEvent), "ec").SetValue(timeOut, Bgm.Ec);
                }
                Bgm.Ec.StartCoroutine(Other.StartRandomEvent(timeOut));
            }*/

            TimeOut? timeOut = FindObjectOfType<TimeOut>();
            if (timeOut == null)
            {
                timeOut = Instantiate(Resources.FindObjectsOfTypeAll<TimeOut>()[0], Bgm.Ec.transform);
                timeOut.ReflectionSetVariable(typeof(RandomEvent), "ec", Bgm.Ec);
            }
            Bgm.Ec.StartCoroutine(Other.StartRandomEvent(timeOut));

            //Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_BaldiFaceLaugh"));

            /*if (BasePlugin.Instance.ConfigTimeOutStyle.Value == TimeOutStyle.TimeOutAndSuperBaldi)
            {
                foreach (NPC npc in Bgm.Ec.Npcs)
                {
                    if (npc.TryGetComponent<BaldiWhenTimeOut>(out _))
                    {
                        yield break;
                    }
                }
                NPC me = Bgm.Ec.SpawnNPC(BasePlugin.AssetMan.Get<BaldiWhenTimeOut>("BaldiWhenTimeOut"), spawnPos);
                Baldi baldi = Bgm.Ec.GetBaldi();
                if (baldi != null)
                {
                    baldi.behaviorStateMachine.ChangeState(new Baldi_Attack(baldi, baldi));
                    baldi.gameObject.GetComponent<Collider>().enabled = false;
                    foreach (var i in baldi.spriteRenderer)
                    {
                        i.gameObject.SetActive(false);
                    }
                    IEnumerator enumerator()
                    {
                        while (baldi != null && me != null)
                        {
                            baldi.transform.position = me.transform.position;
                            yield return null;
                        }
                        yield break;
                    }
                    baldi.StartCoroutine(enumerator());
                }
            }
            else
            {
                foreach (NPC npc in Bgm.Ec.Npcs)
                {
                    if (npc.TryGetComponent<BaldiFace>(out _))
                    {
                        yield break;
                    }
                }
                Bgm.Ec.SpawnNPC(BasePlugin.AssetMan.Get<BaldiFace>("BaldiFace"), spawnPos);
            }*/

            yield break;
        }

        public void StaminaCanKeepCombo()
        {
            if (Cgm == null)
            {
                return;
            }
            if (Cgm.GetPlayer(0) == null)
            {
                return;
            }
            if (Cgm.GetPlayer(0).plm.stamina != staminaOld)
            {
                if (Cgm.GetPlayer(0).plm.stamina - staminaOld > 5f)
                {
                    AddCombo(0f, (Cgm.GetPlayer(0).plm.stamina - staminaOld) / (Cgm.GetPlayer(0).plm.StaminaMax / comboTimerMax));
                }
                staminaOld = Cgm.GetPlayer(0).plm.stamina;
            }
        }


        public void AddWarTimer(float time = 30f, bool sound = true)
        {
            warTimer += time;
            if (!war)
            {
                war = true;
                StartCoroutine(WarStuffs());
                BaldiTimeHudManager.Instance?.StartCoroutine(BaldiTimeHudManager.Instance?.WarTimerRaise());
                BaldiTimeHudManager.Instance?.StartCoroutine(BaldiTimeHudManager.Instance.BBIGTimerFall(5f));
                CustomNotebookSprites.AllWarNotebookSprites();
            }
            if (sound && Cgm != null)
            {
                Cgm.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_WarTimerUp"));
            }
        }

        public IEnumerator WarStuffs()
        {
            float timer = 0f;
            while (Bgm != null && warTimer > 0f && war)
            {
                if (Time.timeScale > 0f)
                {
                    timer += Time.deltaTime * Bgm.Ec.EnvironmentTimeScale * Time.timeScale;
                    if (timer > 8f)
                    {
                        timer %= 8f;
                    }
                    float edit;
                    edit = timer / 4f;
                    if (timer > 4f)
                    {
                        edit = (8f - timer) / 4f;
                    }
                    Color color = new Color(1f, edit, edit, 1f);
                    foreach (Cell cell in Bgm.Ec.lights)
                    {
                        cell.lightColor = color;
                        Bgm.Ec.UpdateLightingAtCell(cell);
                    }
                    Shader.SetGlobalColor("_SkyboxColor", color);

                    warTimer -= Time.deltaTime * Bgm.Ec.EnvironmentTimeScale;
                }
                yield return null;
            }
            if (Bgm == null || Cgm == null || !war)
            {
                yield break;
            }
            Transform player = Cgm.GetPlayer(0).transform;
            if (Bgm.Ec.GetBaldi() != null)
            {
                Bgm.EndGame(player, Bgm.Ec.GetBaldi());
            }
            else if (Bgm.Ec.TryGetNPC(out BaldiWhenTimeOut baldiWhenTimeOut))
            {
                Other.NpcKillPlayer(baldiWhenTimeOut);
            }
            else if (Bgm.Ec.TryGetNPC(out BaldiFace baldiFace))
            {
                Other.NpcKillPlayer(baldiFace);
            }
            else if (Bgm.Ec.TryGetNPC(out FileName2 fileName2))
            {
                Other.NpcKillPlayer(fileName2);
            }
            else if (Bgm.Ec.TryGetNPC(out CrazyBaby crazyBaby))
            {
                Other.NpcKillPlayer(crazyBaby);
            }
            else
            {
                Other.NpcKillPlayer(Bgm.Ec.Npcs[0]);
            }
            yield break;
        }

        public void PlaySpoopMusic()
        {
            if (CustomAudioPlayer.Instance == null)
            {
                return;
            }
            BaldiTimeActions.StopAllMusOnce();

            AudioClip intro = Other.GetClipFromAssetManWithPacksCompats("BT_Lap0-Intro");
            AudioClip loop = Other.GetClipFromAssetManWithPacksCompats("BT_Lap0-Loop");
            if (intro.length > 0.5f)
            {
                if (intro.length <= 0.5f)
                {
                    CustomAudioPlayer.Instance.Play(intro, false);
                }
                else
                {
                    CustomAudioPlayer.Instance.Queue(intro, loop);
                }
            }
            else if (loop.length > 0.5f)
            {
                CustomAudioPlayer.Instance.Play(loop, true);
            }
            else if (AllSpoopMusics.Count > 0)
            {
                if (selectedSpoopMusics == -1)
                {
                    selectedSpoopMusics = Random.Range(0, AllSpoopMusics.Count - 1);
                }
                BasePlugin.LogStatic("Playing Spoop Music: " + AllSpoopMusics.Keys.ElementAt(selectedSpoopMusics), 1);
                var i = AllSpoopMusics[AllSpoopMusics.Keys.ElementAt(selectedSpoopMusics)];
                CustomAudioPlayer.Instance.Stop();
                Singleton<MusicManager>.Instance.StopMidi();
                if (i != null)
                {
                    CustomAudioPlayer.Instance.Play(i, true);
                }
                else
                {
                    Singleton<MusicManager>.Instance.PlayMidi(AllSpoopMusics.Keys.ElementAt(selectedSpoopMusics), true);
                }
            }
        }
    }

    public class BaldiTimeActions
    {
        public static void StopAllMusOnce(bool stopCAP = false)
        {
            Singleton<MusicManager>.Instance.StopMidi();
            Singleton<CoreGameManager>.Instance?.musicMan.FlushQueue(true);
            foreach (AudioSourceManager audioMan in Object.FindObjectsOfType<AudioSourceManager>())
            {
                AudioSource? audioSou = audioMan.ReflectionGetVariable("mscSource") as AudioSource;
                if (audioSou != null && (bool)audioMan.ReflectionGetVariable("mscSourceEnabled"))
                {
                    audioSou.Stop();
                }
            }
            if (stopCAP && CustomAudioPlayer.Instance != null)
            {
                CustomAudioPlayer.Instance.Stop();
            }
        }

        public static IEnumerator StopAllMus(BaseGameManager baseGameManager)
        {
            for (int i = 0; i < 3; i++)
            {
                if (baseGameManager == null)
                {
                    yield break;
                }
                Singleton<MusicManager>.Instance.StopMidi();
                Singleton<CoreGameManager>.Instance.musicMan.FlushQueue(true);
                foreach (AudioSourceManager audioMan in Object.FindObjectsOfType<AudioSourceManager>())
                {
                    AudioSource? audioSou = audioMan.ReflectionGetVariable("mscSource") as AudioSource;
                    if (audioSou != null && (bool)audioMan.ReflectionGetVariable("mscSourceEnabled"))
                    {
                        audioSou.Stop();
                    }
                }
                yield return null;
            }
            yield break;
        }

        public static void ResetActivity(Activity activity, List<RoomController> poweredRooms, BaseGameManager baseGameManager)
        {
            if (baseGameManager == null)
            {
                return;
            }
            try
            {
                activity.InstantReset();
            }
            catch (Exception Ex)
            {
                BasePlugin.LogStatic("This activity may not restart properly: " + activity.GetType().Name, 1);
                BasePlugin.LogStatic(Ex, 2);
            }
            if (!poweredRooms.Contains(activity.room))
            {
                activity.room.SetPower(true);
            }
            if (BaldiTimeManager.Instance != null)
            {
                if (activity.GetType() != typeof(NoActivity) && BaldiTimeManager.Instance.lap >= 3)
                {
                    activity.Completed(0, false);
                    if (activity.TryGetComponent(out BalloonBuster balloonBuster))
                    {
                        var balloon = balloonBuster.ReflectionGetVariableAs<BalloonBusterBalloon[]>("balloon");
                        if (balloon != null)
                        {
                            foreach (var i in balloon)
                            {
                                if (i != null)
                                {
                                    i.Pop(true);
                                }
                            }
                        }
                    }
                }
            }
            if ((!activity.IsCompleted && !activity.InBonusMode && activity.ReflectionGetVariableAs<Notebook>("notebook").hidden) || !activity.ReflectionGetVariableAs<Notebook>("notebook").hidden)
            {
                baseGameManager.AddNotebookTotal(1);
            }
        }
    }
}
