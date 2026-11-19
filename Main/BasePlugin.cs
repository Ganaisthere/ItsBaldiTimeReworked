using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using ItsBaldiTimeReworked.CompatsAndSupports;
using ItsBaldiTimeReworked.Main;
using ItsBaldiTimeReworked.NpcsItemsRoomsAndMore;
using ItsBaldiTimeReworked.OtherStuff;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.ObjectCreation;
using MTM101BaldAPI.OptionsAPI;
using MTM101BaldAPI.Registers;
using MTM101BaldAPI.SaveSystem;
using NilLib.Builders;
using PlusStudioLevelFormat;
using PlusStudioLevelLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;
using static BepInEx.BepInDependency;
using static ItsBaldiTimeReworked.Main.TitleCard;

namespace ItsBaldiTimeReworked
{
    [BepInPlugin("ganaisthere.plus.itsbalditimereworked", "Its Baldi Time: Reworked", "0.3.1.0")]

    [BepInDependency("mtm101.rulerp.bbplus.baldidevapi")]
    [BepInDependency("mtm101.rulerp.baldiplus.levelstudioloader")]
    [BepInDependency("Nil.Library")]

    [BepInDependency("pixelguy.pixelmodding.baldiplus.custommainmenusapi", DependencyFlags.SoftDependency)]
    [BepInDependency("mtm101.rulerp.baldiplus.levelstudio", DependencyFlags.SoftDependency)]
    [BepInDependency("skid.librarylib", DependencyFlags.SoftDependency)]
    //[BepInDependency("mtm101.rulerp.baldiplus.texturepacks", DependencyFlags.SoftDependency)]//Neen't
    //[BepInDependency("il.modded.raldi.tweaks", DependencyFlags.SoftDependency)]//IDK why it's broken
    //[BepInDependency("Nil.NullscapeinBB", DependencyFlags.SoftDependency)]//IDK why it's broken too

    public class BasePlugin : BaseUnityPlugin
    {
        public static BasePlugin? Instance { get; private set; }
        public static AssetManager AssetMan = new AssetManager();
        //---------------------------------------------------------------------
        public ConfigEntry<bool>? ConfigShowToppins;
        public ConfigEntry<bool>? ConfigLapPortalPositions;
        public ConfigEntry<bool>? ConfigOpeningAnimations;
        public ConfigEntry<int>? ConfigMusicVolume;
        public ConfigEntry<CameraShakeStyle>? ConfigCameraShakeStyle;
        public ConfigEntry<float>? ConfigCameraShakeSpeed;
        public ConfigEntry<float>? ConfigCameraShakeIntensity;
        public ConfigEntry<bool>? ConfigBaldiFaceAfterImage;
        public ConfigEntry<bool>? ConfigRemoveAllBaldiTimeAchievements;
        public ConfigEntry<TimeOutStyle>? ConfigTimeOutStyle;
        //---------------------------------------------------------------------
        public static MenuToggle? ToggleBaldiFaceAfterImage;
        //----------------------------------------------------------------------
        public static RoomCategory SRCategory;
        public static List<WeightedRoomAsset> WeightedSecretRoomAssets = new List<WeightedRoomAsset>();
        //----------------------------------------------------------------------
        public void Update()
        {
            if (ToggleBaldiFaceAfterImage != null)
            {
                if (ToggleBaldiFaceAfterImage.gameObject != null)
                {
                    ConfigBaldiFaceAfterImage.Value = ToggleBaldiFaceAfterImage.Value;
                }
            }
        }
        //---------------------------------------------------------------------
        public void Awake()
        {
            ConfigTimeOutStyle = Config.Bind
            (
                "General",
                "Time Out Style",
                TimeOutStyle.TimeOutAndSuperBaldi,
                @"BaldiFace - Just Like -v0.3.0.3
TimeOutAndBaldiFace - Time Out Event And BaldiFace
TimeOutAndSuperBaldi - Time Out Event And SuperBaldi (Fly Though Walls And Slap More Slowly)"
            );
            ConfigOpeningAnimations = Config.Bind
            (
                "General",
                "Opening Animations",
                true,
                "If true, the mod will show an opening animation after MTMAPI loaded assets."
            );
            ConfigMusicVolume = Config.Bind
            (
                "General",
                "Music Volume",
                10,
                "The volume of the music in this mod. (Max 10, Min 0)"
            );
            ConfigBaldiFaceAfterImage = Config.Bind
            (
                "General",
                "BaldiFace Effects",
                true,
                "If true, BaldiFace/Super Baldi will have a red trailing effect when moving, just like what Pizzaface does in Pizzatower."
            );
            ConfigCameraShakeStyle = Config.Bind
            (
                "Camera",
                "Camera Shake Style",
                CameraShakeStyle.Beat,
                @"The camera shake style after you begining baldi time.
Disabled - Disabled camera shake;
Smooth - The camera will shake smoothly left and right;
Beat - The camera will sway rhythmically from side to side;
Vibration - The camera will vibrate."
            );
            ConfigCameraShakeSpeed = Config.Bind
            (
                "Camera",
                "Camera Shake Speed",
                0.666f,
                "The camera shake speed after you begining baldi time."
            );
            ConfigCameraShakeIntensity = Config.Bind
            (
                "Camera",
                "Camera Shake Intensity",
                4f,
                "The camera shake intensity after you begining baldi time."
            );
            ConfigShowToppins = Config.Bind
            (
                "Gameplay",
                "Show Toppins",
                false,
                "If true, when you get a toppin, he/she will follow you as an ENTITY instead of hiding."
            );
            ConfigLapPortalPositions = Config.Bind
            (
                "Gameplay",
                "Lap Portal Spawn Near Elevator",
                true,
                "If true, The Lap Portal will automatically teleport to the nearest elevator instead of staying at random places."
            );
            ConfigRemoveAllBaldiTimeAchievements = Config.Bind
            (
                "Debug",
                "Remove All BaldiTime Achievements",
                false,
                "If true, the mod will try clear all achievements added by this mod when you open the game (if Librarylib is installed), Then reset this configuration option to false."
            );

            Instance = this;
            AddEnglishLocalization("Subtitles_English.json", ".Core");
            LoadResources();

            new Harmony(Info.Metadata.GUID).PatchAllConditionals();

            ModdedSaveGame.AddSaveHandler(Info);
            LoadingEvents.RegisterOnAssetsLoaded(Info, LoadAssets(), LoadingEventOrder.Pre);
            GeneratorManagement.Register(this, GenerationModType.Addend, ChangeGenerators);
            CustomOptionsCore.OnMenuInitialize += OnMen;

            if (Other.CLC("pixelguy.pixelmodding.baldiplus.custommainmenusapi"))
            {
                CustomMainMenuSupport.sprite = AssetMan.Get<Sprite>("BT_Menu");
                AssetLoader.MidiFromFile(Path.Combine(AssetLoader.GetModPath(this), ".Core", "TitlePEPBRMG.mid"), "TitlePEPBRMG");
                CustomMainMenuSupport.Setup();
            }
            if (Other.CLC("skid.librarylib"))
            {
                LibrarylibAchievementsSupport.CreateAchievements();
            }
        }

        private void OnMen(OptionsMenu __instance, CustomOptionsHandler handler)
        {
            if (Other.CLC("skid.librarylib") && ConfigRemoveAllBaldiTimeAchievements.Value)
            {
                LibrarylibAchievementsSupport.ClearAllBaldiTimeAchievements();
            }
            ConfigRemoveAllBaldiTimeAchievements.Value = false;

            handler.AddCategory<Options_General>("BaldiTimeRE\n- General -");
            //handler.AddCategory<Options_Packs>("BaldiTimeRE\n- Packs -");
        }

        public void LoadResources()
        {
            string bundleName;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                bundleName = "assets-win.bundle";
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                bundleName = "assets-mac.bundle";
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                bundleName = "assets-linux.bundle";
            }
            else
            {
                throw new PlatformNotSupportedException($"Unsupported Operating System platform: {RuntimeInformation.OSDescription}");
            }

            string bundlePath = Path.Combine(AssetLoader.GetModPath(this), ".Core", "AssetBundles", bundleName);
            if (!File.Exists(bundlePath))
            {
                throw new FileNotFoundException($"Couldn't get AssetBundles file {bundleName} at: {bundlePath}");
            }
            AssetBundle bundle = AssetBundle.LoadFromFile(bundlePath);
            foreach (var i in bundle.LoadAllAssets<Texture2D>())
            {
                //LogStatic(i.name + "(Texture2D)");
                AssetMan.Add(i.name, i);
            }
            foreach (var i in bundle.LoadAllAssets<Sprite>())
            {
                //LogStatic(i.name + "(Sprite)");
                AssetMan.Add(i.name, i);
            }
            foreach (var i in bundle.LoadAllAssets<AudioClip>())
            {
                //LogStatic(i.name + "(AudioClip)");
                AssetMan.Add(i.name, i);
            }
            foreach (var i in bundle.LoadAllAssets<SoundObject>())
            {
                //LogStatic(i.name + "(SoundObject)");
                AssetMan.Add(i.name, i);
            }
            bundle.Unload(false);

            AddTitleCards();
            AddSpoopMusics();
        }

        private IEnumerator LoadAssets()
        {
            yield return 1225;

            yield return "Adding ItemObjects...";
            ItemObject BaldiClock = new ItemBuilder(Info)
                .SetNameAndDescription("Itm_BaldiClock", "Desc_BaldiClock")
                .SetSprites(AssetMan.Get<Sprite>("BT_BaldiClockIcon_Large"), AssetMan.Get<Sprite>("BT_BaldiClockIcon_Large_Transparent"))
                .SetEnum("BaldiClock")
                .SetShopPrice(12251225)
                .SetGeneratorCost(12251225)
                .SetItemComponent<ITM_BaldiClock>()
                .SetMeta(
                    ItemFlags.InstantUse,
                    new string[]
                    {
                        "BaldiClock",
                        "crmp_iou_sticker_nooverride",
                        "crmp_iou_sticker_nodisguise"
                    })
                .SetAsInstantUse()
                .SetPickupSound(AssetMan.Get<SoundObject>("BT_bellcollectsmall"))
                .Build();
            AssetMan.Add("BaldiClock", BaldiClock);
            LevelLoaderPlugin.Instance.itemObjects.Add("BaldiClock", BaldiClock);

            //MTM101BaldAPI.Registers.ItemMetaStorage.Instance.Get(null).tags.Contains("");

            yield return "Adding NPCs...";

            Texture2D PosterTexture = AssetMan.Get<Texture2D>("BT_pri_toppins");
            Toppin toppin = new NPCBuilder<Toppin>(Info)
                .SetName("Toppin")
                .SetEnum("Toppin")
                .IgnorePlayerOnSpawn()
                .SetAudioTimescaleType(TimeScaleType.Player)
                .SetMetaTags(new string[]
                    {
                        "ignoreGabby",
                        "RebProtection",
                        "RMS_VensaCanNotEat",
                        "RMS_Guilar_NoStrings",
                        "npp_flare_fireimmune",
                        "npp_felix_ignore",
                        "npp_detentionman_ignore",
                        "npp_noloot",
                        "no_balloon_frenzy",
                        "nhp_stickers_wrathimmunity",
                        "nhp_npcs_ignoreportalstar",
                        "nhp_items_ignoreherring",
                        "nhp_events_canteat"
                    })
                .AddMetaFlag(NPCFlags.StandardNoCollide | NPCFlags.NonStandardSpawn)
                .SetPoster(PosterTexture, "PST_PRI_Toppin1", "PST_PRI_Toppin2")
                .Build();
            toppin.SFX_Get = AssetMan.Get<SoundObject>("BT_sfx_collecttoppin");
            toppin.CageSprite = AssetMan.Get<Sprite>("BT_ToppinsCage");
            toppin.spriteRenderer[0].sprite = toppin.CageSprite;
            for (int i = 0; i < 5; i++)
            {
                toppin.IdleSprite[i] = AssetMan.Get<Sprite>("BT_Toppins_" + i.ToString() + "_Idle");
                toppin.YaySprite[i] = AssetMan.Get<Sprite>("BT_Toppins_" + i.ToString() + "_Yay");
            }
            AssetMan.Add("Toppin", toppin);
            LevelLoaderPlugin.Instance.npcAliases.Add("Toppin", toppin);
            PosterObject poster = toppin.Poster;
            LevelLoaderPlugin.Instance.posterAliases.Add(poster.baseTexture.name, poster);

            PosterTexture = AssetMan.Get<Texture2D>("BT_pri_lapportal");
            LapPortal lapPortal = new NPCBuilder<LapPortal>(Info)
                .SetName("LapPortal")
                .SetEnum("LapPortal")
                .IgnorePlayerOnSpawn()
                .SetAudioTimescaleType(TimeScaleType.Player)
                .SetMetaTags(new string[]
                    {
                        "ignoreGabby",
                        "RebProtection",
                        "RMS_VensaCanNotEat",
                        "RMS_Guilar_NoStrings",
                        "npp_flare_fireimmune",
                        "npp_felix_ignore",
                        "npp_detentionman_ignore",
                        "npp_noloot",
                        "no_balloon_frenzy",
                        "nhp_leveltypes_bridgeignore",
                        "nhp_stickers_wrathimmunity",
                        "nhp_npcs_ignoreportalstar",
                        "nhp_items_ignoreherring",
                        "nhp_events_canteat"
                    })
                .AddMetaFlag(NPCFlags.HasSprite | NPCFlags.NonStandardSpawn)
                .SetAirborne()
                .SetPoster(PosterTexture, "PST_PRI_LapPortal1", "PST_PRI_LapPortal2")
                .Build();
            lapPortal.spriteRenderer[0].sprite = AssetMan.Get<Sprite>("BT_LapPortal_0");
            AssetMan.Add("LapPortal", lapPortal);
            LevelLoaderPlugin.Instance.npcAliases.Add("LapPortal", lapPortal);
            poster = lapPortal.Poster;
            LevelLoaderPlugin.Instance.posterAliases.Add(poster.baseTexture.name, poster);

            PosterTexture = AssetMan.Get<Texture2D>("BT_pri_baldiface");
            BaldiFace baldiFace = new NPCBuilder<BaldiFace>(Info)
                .SetName("BaldiFace")
                .SetEnum("BaldiFace")
                .IgnorePlayerOnSpawn()
                .SetAudioTimescaleType(TimeScaleType.Npc)
                .SetMetaTags(new string[]
                    {
                        "npp_noloot",
                        "no_balloon_frenzy",
                        "custom_mode_force_npc_in_list",
                        "nhp_leveltypes_bridgeignore",
                        "nhp_items_ignoreherring",
                        "nhp_events_canteat"
                    })
                .AddMetaFlag(NPCFlags.StandardNoCollide | NPCFlags.NonStandardSpawn)
                .SetAirborne()
                .IgnorePlayerVisibility()
                .SetWanderEnterRooms()
                .SetPoster(PosterTexture, "PST_PRI_BaldiFace1", "PST_PRI_BaldiFace2")
                .Build();
            baldiFace.spriteRenderer[0].sprite = AssetMan.Get<Sprite>("BT_BaldiFace");
            AssetMan.Add("BaldiFace", baldiFace);
            LevelLoaderPlugin.Instance.npcAliases.Add("BaldiFace", baldiFace);
            poster = baldiFace.Poster;
            LevelLoaderPlugin.Instance.posterAliases.Add(poster.baseTexture.name, poster);

            BaldiWhenTimeOut baldiWTO = new NPCBuilder<BaldiWhenTimeOut>(Info)
                .SetName("BaldiWhenTimeOut")
                .SetEnum("BaldiWhenTimeOut")
                .IgnorePlayerOnSpawn()
                .SetAudioTimescaleType(TimeScaleType.Npc)
                .SetForcedSubtitleColor(Color.green)
                .SetMetaTags(new string[]
                    {
                        "npp_noloot",
                        "no_balloon_frenzy",
                        "custom_mode_force_npc_in_list",
                        "nhp_leveltypes_bridgeignore",
                        "nhp_items_ignoreherring",
                        "nhp_events_canteat"
                    })
                .AddMetaFlag(NPCFlags.StandardNoCollide | NPCFlags.NonStandardSpawn)
                .SetAirborne()
                .IgnorePlayerVisibility()
                .SetWanderEnterRooms()
                .Build();
            baldiWTO.spriteRenderer[0].sprite = AssetMan.Get<Sprite>("BT_BaldiWhenTimeOut_Idle");
            AssetMan.Add("BaldiWhenTimeOut", baldiWTO);
            LevelLoaderPlugin.Instance.npcAliases.Add("BaldiWhenTimeOut", baldiWTO);

            PosterTexture = AssetMan.Get<Texture2D>("BT_pri_filename2");
            FileName2 fileName2 = new NPCBuilder<FileName2>(Info)
                .SetName("FileName2")
                .SetEnum("FileName2")
                .IgnorePlayerOnSpawn()
                .SetAudioTimescaleType(TimeScaleType.Npc)
                .SetMetaTags(new string[]
                    {
                        "npp_noloot",
                        "no_balloon_frenzy",
                        "custom_mode_force_npc_in_list",
                        "nhp_items_ignoreherring",
                        "nhp_events_canteat"
                    })
                .AddMetaFlag(NPCFlags.StandardNoCollide | NPCFlags.NonStandardSpawn)
                .AddLooker()
                .SetWanderEnterRooms()
                .SetPoster(PosterTexture, "PST_PRI_FileName2-1", "PST_PRI_FileName2-2")
                .Build();
            fileName2.spriteRenderer[0].sprite = AssetMan.Get<Sprite>("BT_FileName2");
            AssetMan.Add("FileName2", fileName2);
            LevelLoaderPlugin.Instance.npcAliases.Add("FileName2", fileName2);
            poster = fileName2.Poster;
            LevelLoaderPlugin.Instance.posterAliases.Add(poster.baseTexture.name, poster);

            yield return "Adding Rooms...";

            Texture2D SRT_C = AssetMan.Get<Texture2D>("BT_SecretRoomTile_Ceil");
            Texture2D SRT_F = AssetMan.Get<Texture2D>("BT_SecretRoomTile_Floor");
            Texture2D SRT_W = AssetMan.Get<Texture2D>("BT_SecretRoomTile_Wall");
            Texture2D SRD_C = AssetMan.Get<Texture2D>("BT_Balls_Closed");
            Texture2D SRD_O = AssetMan.Get<Texture2D>("BT_Balls_Opened");

            LevelLoaderPlugin.Instance.roomTextureAliases.Add("BT_SecretRoomTile_Ceil", SRT_C);
            LevelLoaderPlugin.Instance.roomTextureAliases.Add("BT_SecretRoomTile_Floor", SRT_F);
            LevelLoaderPlugin.Instance.roomTextureAliases.Add("BT_SecretRoomTile_Wall", SRT_W);

            StandardDoorMats SRD = ObjectCreators.CreateDoorDataObject("BallsDoor", SRD_O, SRD_C);

            RoomFunctionContainer secretRoomFunctionContainer = RoomFunctionContainerBuilder.CreateBaseObject()
                .SetName("BT_SecretRoomFunctionContainer")
                .AddFunction<SecretRoomFunction>(out _)
                .AddFunction<CoverRoomFunction>(out _)
                .AddFunction<CoverInGameRoomFunction>(out _)
                .AddFunction<BlockNavigationRoomFunction>(out _)
                .Build();
            secretRoomFunctionContainer.gameObject.GetComponent<CoverInGameRoomFunction>().hardCover = true;

            AssetMan.Add("BT_SecretRoomFunctionContainer", secretRoomFunctionContainer);

            SRCategory = EnumExtensions.ExtendEnum<RoomCategory>("SecretRoom");
            RoomSettings SecretRoomSettings = new RoomSettings(SRCategory, RoomType.Room, Color.clear, SRD)
            {
                container = secretRoomFunctionContainer
            };

            LevelLoaderPlugin.Instance.roomSettings.Add("SecretRoom", SecretRoomSettings);

            string mainRoomPath = Path.Combine(AssetLoader.GetModPath(this), ".Core", "Rooms", "SecretRoom");
            string[] roomPaths = Directory.GetFiles(mainRoomPath, "*.rbpl", SearchOption.TopDirectoryOnly);
            foreach (string filePath in roomPaths)
            {
                BinaryReader reader = new BinaryReader(File.OpenRead(filePath));
                ExtendedRoomAsset asset = LevelImporter.CreateRoomAsset(BaldiRoomAsset.Read(reader), false);
                asset.spawnWeight = 500;
                asset.maxItemValue = 300;
                asset.minItemValue = 50;
                WeightedSecretRoomAssets.Add
                (
                    new WeightedRoomAsset()
                    {
                        selection = asset,
                        weight = 100
                    }
                );
                reader.Close();
            }

            if (Other.CLC("mtm101.rulerp.baldiplus.levelstudio"))
            {
                yield return "Adding Level Studio Support...";
                LevelStudioSupport.Setup();
            }

            yield break;
        }

        internal void ChangeGenerators(string floorName, int floorNumber, SceneObject sceneObject)
        {
            CustomLevelObject[] customLevelObjects = CustomLevelObjectExtensions.GetCustomLevelObjects(sceneObject);
            if (floorName.StartsWith("F"))
            {
                foreach (CustomLevelObject CLO in customLevelObjects)
                {
                    RoomGroup SRRoomGroup = new RoomGroup()
                    {
                        name = "BT_SecretRoom",
                        maxRooms = 3,
                        minRooms = 3,
                        stickToHallChance = 0.5f,
                        ceilingTexture = new WeightedTexture2D[]
                        {
                            new WeightedTexture2D()
                            {
                                selection = AssetMan.Get<Texture2D>("BT_SecretRoomTile_Ceil"),
                                weight = 100
                            }
                        },
                        floorTexture = new WeightedTexture2D[]
                        {
                            new WeightedTexture2D()
                            {
                                selection = AssetMan.Get<Texture2D>("BT_SecretRoomTile_Floor"),
                                weight = 100
                            }
                        },
                        wallTexture = new WeightedTexture2D[]
                        {
                            new WeightedTexture2D()
                            {
                                selection = AssetMan.Get<Texture2D>("BT_SecretRoomTile_Wall"),
                                weight = 100
                            }
                        },
                        light = new WeightedTransform[]
                        {
                            new WeightedTransform
                            {
                                selection = LevelLoaderPlugin.Instance.lightTransforms["fluorescent"],
                                weight = 100
                            }
                        },
                        potentialRooms = WeightedSecretRoomAssets.ToArray(),
                    };

                    CLO.roomGroup = CLO.roomGroup.AddRangeToArray(new RoomGroup[] { SRRoomGroup });
                    CLO.MarkAsNeverUnload();
                }
            }
        }

        internal void AddTitleCards()
        {
            AllTitleCards.Clear();
            string titleCardPath = Path.Combine(AssetLoader.GetModPath(this), "TitleCards");
            Directory.CreateDirectory(titleCardPath);
            foreach (var i in Directory.GetFiles(titleCardPath, "*.png", SearchOption.TopDirectoryOnly))
            {
                if (!Path.GetFileNameWithoutExtension(i).Contains("-Title"))
                {
                    TitleCardThings things = new TitleCardThings()
                    {
                        TitleCardName = Path.GetFileNameWithoutExtension(i),
                        TitleCardBackSprite = AssetLoader.SpriteFromFile(i, new Vector2(0.5f, 0.5f), 100f)
                    };
                    string titleFile = Path.Combine(AssetLoader.GetModPath(this), "TitleCards", Path.GetFileNameWithoutExtension(i) + "-Title.png");
                    if (File.Exists(titleFile))
                    {
                        things.TitleCardTitleSprite = AssetLoader.SpriteFromFile(titleFile, new Vector2(0.5f, 0.5f), 100f);
                    }
                    string soundFile = Path.Combine(AssetLoader.GetModPath(this), "TitleCards", Path.GetFileNameWithoutExtension(i) + "-Sound.ogg");
                    if (File.Exists(soundFile))
                    {
                        things.TitleCardSound = ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromFile(soundFile), "Nothing", SoundType.Music, Color.white, 0f);
                    }
                    AllTitleCards.Add(things);
                }
            }
        }

        internal void AddSpoopMusics()
        {
            string path = Path.Combine(AssetLoader.GetModPath(this), "SpoopMusics");
            BaldiTimeActions.AllSpoopMusics.Clear();
            Directory.CreateDirectory(path);
            foreach (var i in Directory.GetFiles(path, "*.ogg", SearchOption.TopDirectoryOnly))
            {
                AudioClip audio = AssetLoader.AudioClipFromFile(i);
                audio.name = Path.GetFileNameWithoutExtension(i);
                BaldiTimeActions.AllSpoopMusics.Add(audio);
            }
        }

        internal void AddEnglishLocalization(string fileNameWithExtension, string chlidPath)
        {
            string path = Path.Combine(AssetLoader.GetModPath(this), chlidPath);
            if (!Directory.Exists(path))
            {
                Debug.LogError("Directory not found: " + path);
                return;
            }
            string[] getfiles = Directory.GetFiles(path, fileNameWithExtension);
            if (getfiles.Length <= 0)
            {
                Debug.LogError("File not found: " + path + "/" + fileNameWithExtension);
                return;
            }
            string getfile = getfiles[0];
            AssetLoader.LocalizationFromFile(getfile, Language.English);
        }

        internal void Log(object data, int level = 0)
        {
            if (level == 1)
            {
                Logger.LogWarning(data);
            }
            else if (level == 2)
            {
                Logger.LogError(data);
            }
            else
            {
                Logger.LogInfo(data);
            }
        }

        internal static void LogStatic(object data, int level = 0)
        {
            if (level == 1)
            {
                Instance.Logger.LogWarning(data);
            }
            else if (level == 2)
            {
                Instance.Logger.LogError(data);
            }
            else
            {
                Instance.Logger.LogInfo(data);
            }
        }
    }

    public enum CameraShakeStyle
    {
        Disabled,
        Smooth,
        Beat,
        Vibration
    }

    public enum TimeOutStyle
    {
        BaldiFace,
        TimeOutAndBaldiFace,
        TimeOutAndSuperBaldi
    }
}
