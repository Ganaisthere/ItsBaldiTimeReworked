using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using ItsBaldiTimeReworked.CompatsAndSupports;
using ItsBaldiTimeReworked.Main;
using ItsBaldiTimeReworked.NpcsItemsRoomsAndMore;
using ItsBaldiTimeReworked.OtherStuff;
using ModdedModesAPI.ModesAPI;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.ObjectCreation;
using MTM101BaldAPI.OptionsAPI;
using MTM101BaldAPI.Reflection;
using MTM101BaldAPI.Registers;
using MTM101BaldAPI.SaveSystem;
using NilLib.Builders;
using PlusStudioLevelFormat;
using PlusStudioLevelLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using static BepInEx.BepInDependency;
using static ItsBaldiTimeReworked.Main.TitleCardAnimations;

namespace ItsBaldiTimeReworked
{
    [BepInPlugin("ganaisthere.plus.itsbalditimereworked", "Its Baldi Time: Reworked", "0.3.7.0")]

    [BepInDependency("mtm101.rulerp.bbplus.baldidevapi")]
    [BepInDependency("mtm101.rulerp.baldiplus.levelstudioloader")]
    [BepInDependency("pixelguy.pixelmodding.baldiplus.moddedmodesapi")]
    [BepInDependency("Nil.Library")]

    [BepInDependency("pixelguy.pixelmodding.baldiplus.custommainmenusapi", DependencyFlags.SoftDependency)]
    [BepInDependency("mtm101.rulerp.baldiplus.levelstudio", DependencyFlags.SoftDependency)]
    [BepInDependency("skid.librarylib", DependencyFlags.SoftDependency)]
    [BepInDependency("Nil.NullscapeinBB", DependencyFlags.SoftDependency)]//Yay Nil Fix It
    [BepInDependency("wazkitta.plusmod.pluszones", DependencyFlags.SoftDependency)]
    //[BepInDependency("mtm101.rulerp.baldiplus.texturepacks", DependencyFlags.SoftDependency)]//Neen't
    //[BepInDependency("il.modded.raldi.tweaks", DependencyFlags.SoftDependency)]//IDK why it's broken

    public class BasePlugin : BaseUnityPlugin
    {
        public static BasePlugin? Instance { get; private set; }
        public static AssetManager AssetMan = new AssetManager();

        //---------------------------------------------------------------------

        public ConfigEntry<bool>?
            ConfigShowToppins,
            ConfigLapPortalPositions,
            ConfigOpeningAnimations,
            ConfigBaldiFaceAfterImage,
            ConfigRemoveAllBaldiTimeAchievements,
            ConfigAlwaysWarTimer,
            ConfigBaldiOnlyWalk,
            ConfigParryEntitys,
            ConfigMoreBBIGStyleHud,
            ConfigBaldiFaceInLap3;

        public ConfigEntry<int>? ConfigMusicVolume;

        public ConfigEntry<CameraShakeStyle>? ConfigCameraShakeStyle;

        public ConfigEntry<float>?
            ConfigCameraShakeSpeed,
            ConfigCameraShakeIntensity;

        //---------------------------------------------------------------------

        public static MenuToggle? ToggleBaldiFaceAfterImage;

        //----------------------------------------------------------------------

        public static RoomCategory SecretRoomCategory { get; internal set; }
        public static List<WeightedRoomAsset> SecretRoomAssets { get; internal set; } = new List<WeightedRoomAsset>();
        public static RoomCategory TreasureRoomCategory { get; internal set; }
        public static List<WeightedRoomAsset> TreasureRoomAssets { get; internal set; } = new List<WeightedRoomAsset>();

        //---------------------------------------------------------------------
        public void Awake()
        {
            /*ConfigTimeOutStyle = Config.Bind
            (
                "Debug",
                "Time Out Style",
                TimeOutStyle.TimeOutAndSuperBaldi,
                @"BaldiFace - Just Like -v0.3.0.3
TimeOutAndBaldiFace - Time Out Event And BaldiFace
TimeOutAndSuperBaldi - Time Out Event And SuperBaldi (Fly Though Walls And Slap More Slowly)"
            );*/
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
            ConfigMoreBBIGStyleHud = Config.Bind
            (
                "General",
                "More BBIG Style Hud",
                false,
                "If true, Baldi Time's hud will more like in \'Baldi's Basics in Gamemodes\' styles."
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
            ConfigAlwaysWarTimer = Config.Bind
            (
                "Modifiers",
                "Always War Timer",
                false,
                "If true, there will be a WAR mechanism on every floor/level."
            );
            ConfigBaldiFaceInLap3 = Config.Bind
            (
                "Modifiers",
                "BaldiFaceInLap3",
                false,
                "If true, BaldiFace will spawn in Lap3. (Just like in V0.2.3.0)"
            );

            Instance = this;
            AddEnglishLocalization("Subtitles_English.json", "Core");
            LoadResources();

            new Harmony(Info.Metadata.GUID).PatchAllConditionals();

            ModdedSaveGame.AddSaveHandler(Info);
            LoadingEvents.RegisterOnAssetsLoaded(Info, LoadAssets(), LoadingEventOrder.Pre);
            GeneratorManagement.Register(this, GenerationModType.Addend, ChangeGenerators);
            CustomOptionsCore.OnMenuInitialize += OnOptionsMenu;
            CustomModesHandler.OnMainMenuInitialize += OnModeMenu;

            if (Other.CLC("pixelguy.pixelmodding.baldiplus.custommainmenusapi"))
            {
                CustomMainMenuSupport.sprite = AssetMan.Get<Sprite>("BT_Menu");
                string midiPath = Path.Combine(AssetLoader.GetModPath(this), "Core", "Others", "BT_Title.mid");
                if (File.Exists(midiPath))
                {
                    AssetLoader.MidiFromFile(midiPath, "BT_Title");
                }
                else
                {
                    CustomMainMenuSupport.midi = "Disabled";
                }
                CustomMainMenuSupport.Setup();
            }
            if (Other.CLC("skid.librarylib"))
            {
                LibrarylibAchievementsSupport.CreateAchievements();
            }
        }

        private void OnOptionsMenu(OptionsMenu __instance, CustomOptionsHandler handler)
        {
            if (Other.CLC("skid.librarylib") && ConfigRemoveAllBaldiTimeAchievements.Value)
            {
                LibrarylibAchievementsSupport.ClearAllBaldiTimeAchievements();
            }
            ConfigRemoveAllBaldiTimeAchievements.Value = false;

            handler.AddCategory<Options_General>("BaldiTimeRE\n- General -");
            //handler.AddCategory<Options_Packs>("BaldiTimeRE\n- Packs -");
        }

        private void OnModeMenu()
        {
            ModeObject ModifierMenuScreen = ModeObject.CreateBlankScreenInstance(
                "ModifierMenuScreen",
                false,
                new Vector2[4] { Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero });

            ModifierMenu modifierMenu = ModifierMenuScreen.ScreenTransform.gameObject.AddComponent<ModifierMenu>();
            modifierMenu.modeObject = ModifierMenuScreen;
            modifierMenu.Initialize();

            ModeObject MenuScreen = ModeObject.CreateModeObjectOverExistingScreen(SelectionScreen.MainScreen);
            StandardMenuButton BT_ModeButton = MenuScreen.StandardButtonBuilder.CreateTransitionButton(ModifierMenuScreen);
            ButtonExtensions.AddTextVisual(BT_ModeButton, "Men_BT_ModifiersMenu", out _);
            MenuScreen.StandardButtonBuilder.AddDescriptionText(BT_ModeButton, "Desc_BT_ModifiersMenu");

            /*
            if (!SOCreate)
            {
                SOCreate = false;
                CreateSceneObjectStuffs();
            }

            ModeObject BT_ModeObjectScreen = ModeObject.CreateBlankScreenInstance(
                "BaldiTimeModeScreen",
                false,
                new Vector2[4] { Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero });

            BaldiTimeModeMenu BT_ModeMenu = BT_ModeObjectScreen.ScreenTransform.gameObject.AddComponent<BaldiTimeModeMenu>();
            BaldiTimeModeMenu.Instance = BT_ModeMenu;
            BT_ModeMenu.BT_ModeObjectScreen = BT_ModeObjectScreen;*/

            /*StandardMenuButton BT_ModeStartGameButton = BT_ModeObjectScreen.StandardButtonBuilder.CreateModeButton(AssetMan.Get<SceneObject>("BT_Monday_1"), false, 0, Mode.Main);
            ButtonExtensions.AddTextVisual(BT_ModeStartGameButton, Other.GLT("But_StartGame"), out var BT_ModeStartGameText);
            BT_ModeMenu.startGameButton = BT_ModeStartGameButton;
            TextOutline.CreateOutline(BT_ModeStartGameText, Color.black, Color.white);
            BT_ModeStartGameButton.gameObject.SetActive(false);*/

            /*
            StandardMenuButton BT_ModeSeedButton = BT_ModeObjectScreen.StandardButtonBuilder.CreateSeedInput(out var seedInput);
            BT_ModeMenu.seedInput = seedInput;
            TextOutline.CreateOutline(BT_ModeSeedButton.GetComponent<TextMeshProUGUI>(), Color.black, Color.white);

            BT_ModeMenu.Initialize();

            //MainScreen
            ModeObject BT_ModeObject = ModeObject.CreateModeObjectOverExistingScreen(SelectionScreen.MainScreen);

            StandardMenuButton BT_ModeButton = BT_ModeObject.StandardButtonBuilder.CreateTransitionButton(BT_ModeObjectScreen);
            ButtonExtensions.AddTextVisual(BT_ModeButton, "Men_BT_ModeMenu", out var BT_ModeButtonText);
            BT_ModeObject.StandardButtonBuilder.AddDescriptionText(BT_ModeButton, "Desc_BT_ModeMenu");
            BT_ModeButton.OnPress.RemoveAllListeners();
            BT_ModeButton.OnPress.AddListener(() => {
                ActuallyIDKHowToNameIt.Instance?.StartCoroutine(ActuallyIDKHowToNameIt.Instance.ModeEnterAction());
            });
            TextOutline.CreateOutline(BT_ModeButtonText, Color.black, Color.white);

            var Idk = MTM101BaldAPI.UI.UIHelpers.CreateBlankUIScreen("ActuallyIDKHowToNameIt", true, true).gameObject.AddComponent<ActuallyIDKHowToNameIt>();
            Idk.modeSelectScreen = BT_ModeButton.transform.parent.gameObject;
            var IdkCanvas = Idk.GetComponent<Canvas>();
            IdkCanvas.planeDistance = 0.31f;
            IdkCanvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
            */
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

            string bundlePath = Path.Combine(AssetLoader.GetModPath(this), "Core", "AssetBundles", bundleName);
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
        }

        private IEnumerator LoadAssets()
        {
            yield return 1;
            yield return "Load Some Musics...";

            AddTitleCards();
            AddGameoverExtraBackGrounds();
            AddSpoopMusics();
            AddSecretRoomMusics();
            AddTreasureTextures();

            yield return 1;
            yield return "Adding ItemObject: BaldiClock";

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
                        "crmp_iou_sticker_nodisguise",
                        "BT_NotRespawnInLap3+",
                        "YTPs",
                        "YTP"
                    })
                .SetAsInstantUse()
                .SetPickupSound(AssetMan.Get<SoundObject>("BT_bellcollectsmall"))
                .Build();
            AssetMan.Add("BaldiClock", BaldiClock);
            LevelLoaderPlugin.Instance.itemObjects.Add("BaldiClock", BaldiClock);

            yield return 1;
            yield return "Adding ItemObject: Treasure";

            ItemObject Treasure = new ItemBuilder(Info)
                .SetNameAndDescription("Itm_Treasure", "Desc_Treasure")
                .SetSprites(AssetMan.Get<Sprite>("BT_TreasuresPlaceholderIcon_Large"), AssetMan.Get<Sprite>("BT_TreasuresPlaceholderIcon_Large"))
                .SetEnum("Treasure")
                .SetShopPrice(12251225)
                .SetGeneratorCost(12251225)
                .SetItemComponent<ITM_Treasure>()
                .SetMeta(
                    ItemFlags.InstantUse,
                    new string[]
                    {
                        "Treasure",
                        "crmp_iou_sticker_nooverride",
                        "crmp_iou_sticker_nodisguise",
                        "BT_NotRespawnInLap3+",
                        "YTPs",
                        "YTP"
                    })
                .SetAsInstantUse()
                .SetPickupSound(AssetMan.Get<SoundObject>("BT_TreasureFind"))
                .Build();
            AssetMan.Add("Treasure", Treasure);
            LevelLoaderPlugin.Instance.itemObjects.Add("Treasure", Treasure);

            //MTM101BaldAPI.Registers.ItemMetaStorage.Instance.Get(null).tags.Contains("");

            yield return 5;
            yield return "Adding NPC: Toppin";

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

            yield return "Adding NPC: LapPortal";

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

            yield return "Adding NPC: BaldiFace";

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

            yield return "Adding NPC: CrazyBaby";

            PosterTexture = AssetMan.Get<Texture2D>("BT_pri_crazybaby");
            CrazyBaby crazyBaby = new NPCBuilder<CrazyBaby>(Info)
                .SetName("CrazyBaby")
                .SetEnum("CrazyBaby")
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
                .SetPoster(PosterTexture, "PST_PRI_CrazyBaby1", "PST_PRI_CrazyBaby2")
                .Build();
            crazyBaby.spriteRenderer[0].sprite = AssetMan.Get<Sprite>("BT_CrazyBaby_Idle_Sheet_0");
            AssetMan.Add("CrazyBaby", crazyBaby);
            LevelLoaderPlugin.Instance.npcAliases.Add("CrazyBaby", crazyBaby);
            poster = crazyBaby.Poster;
            LevelLoaderPlugin.Instance.posterAliases.Add(poster.baseTexture.name, poster);

            yield return "Adding NPC: BaldiWhenTimeOut";

            PosterTexture = AssetMan.Get<Texture2D>("BT_pri_baldiwhentimeout");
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
                .SetPoster(PosterTexture, "PST_PRI_BaldiWhenTimeOut1", "PST_PRI_BaldiWhenTimeOut2")
                .Build();
            baldiWTO.spriteRenderer[0].sprite = AssetMan.Get<Sprite>("BT_BaldiWhenTimeOut_Idle");
            AssetMan.Add("BaldiWhenTimeOut", baldiWTO);
            LevelLoaderPlugin.Instance.npcAliases.Add("BaldiWhenTimeOut", baldiWTO);
            poster = baldiWTO.Poster;
            LevelLoaderPlugin.Instance.posterAliases.Add(poster.baseTexture.name, poster);

            yield return "Adding NPC: FileName2";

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

            yield return "Adding NPC: BaldloonRed";

            PosterTexture = AssetMan.Get<Texture2D>("BT_pri_baldloonred");
            BaldloonRed baldloonRed = new NPCBuilder<BaldloonRed>(Info)
                .SetName("BaldloonRed")
                .SetEnum("BaldloonRed")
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
                .SetWanderEnterRooms()
                .SetPoster(PosterTexture, "PST_PRI_BaldloonRed1", "PST_PRI_BaldloonRed2")
                .Build();
            baldloonRed.spriteRenderer[0].sprite = AssetMan.Get<Sprite>("BT_BaldloonRed");
            AssetMan.Add("BaldloonRed", baldloonRed);
            LevelLoaderPlugin.Instance.npcAliases.Add("BaldloonRed", baldloonRed);
            poster = baldloonRed.Poster;
            LevelLoaderPlugin.Instance.posterAliases.Add(poster.baseTexture.name, poster);

            yield return 1;
            yield return "Building GameObject: SecretEyes";

            var SecretEyes_Obj = new GameObject("SecretEyes");
            var collider = SecretEyes_Obj.AddComponent<CapsuleCollider>();
            collider.radius = 3f;
            collider.isTrigger = true;
            var renderer = new GameObject("SpriteRenderer").AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(SecretEyes_Obj.transform);
            renderer.transform.localPosition = new Vector3(0f, 4f, 0f);
            renderer.sprite = AssetMan.Get<Sprite>("BT_SecretEyes_Open");
            renderer.material = AssetFinder.FindOfTypeWithName<Material>("SpriteStandard_Billboard", true);
            renderer.gameObject.layer = LayerMask.NameToLayer("Billboard");
            var SecretEyes = SecretEyes_Obj.AddComponent<SecretEyes>();
            SecretEyes.open = AssetMan.Get<Sprite>("BT_SecretEyes_Open");
            SecretEyes.closed = AssetMan.Get<Sprite>("BT_SecretEyes_Closed");
            SecretEyes.Renderer = renderer;
            SecretEyes_Obj.ConvertToPrefab(false);

            AssetMan.Add("SecretEyes", SecretEyes_Obj);
            LevelLoaderPlugin.Instance.basicObjects.Add("SecretEyes", SecretEyes_Obj);

            yield return 1;
            yield return "Building GameObject: SecretEyesButAutoSpawnLinkedSecretEyes";

            var SecretEyesButAutoSpawnLinkedSecretEyes_Obj = Instantiate(SecretEyes_Obj);
            SecretEyesButAutoSpawnLinkedSecretEyes_Obj.name = "SecretEyesButAutoSpawnLinkedSecretEyes";
            var SecretEyesButAutoSpawnLinkedSecretEyes = SecretEyesButAutoSpawnLinkedSecretEyes_Obj.GetComponent<SecretEyes>();
            SecretEyesButAutoSpawnLinkedSecretEyes.autoSpawnLinkedSecretEyes = true;
            SecretEyesButAutoSpawnLinkedSecretEyes_Obj.ConvertToPrefab(false);

            AssetMan.Add("SecretEyesLinked", SecretEyesButAutoSpawnLinkedSecretEyes_Obj);
            LevelLoaderPlugin.Instance.basicObjects.Add("SecretEyesLinked", SecretEyesButAutoSpawnLinkedSecretEyes_Obj);

            yield return 1;
            yield return "Adding Posters...";

            void AddPosters(string name)
            {
                LevelLoaderPlugin.Instance.posterAliases.Add(name, ObjectCreators.CreatePosterObject(AssetMan.Get<Texture2D>(name), new PosterTextData[] { }));
            }
            AddPosters("BT_TreasureRoomTorch");
            AddPosters("BT_Balls");
            AddPosters("BT_TheRoaringBald");

            yield return 1;
            yield return "Adding Room: SecretRoom";

            LevelLoaderPlugin.Instance.roomTextureAliases.Add("BT_SecretRoomTile_Ceil", AssetMan.Get<Texture2D>("BT_SecretRoomTile_Ceil"));
            LevelLoaderPlugin.Instance.roomTextureAliases.Add("BT_SecretRoomTile_Floor", AssetMan.Get<Texture2D>("BT_SecretRoomTile_Floor"));
            LevelLoaderPlugin.Instance.roomTextureAliases.Add("BT_SecretRoomTile_Wall", AssetMan.Get<Texture2D>("BT_SecretRoomTile_Wall"));

            StandardDoorMats SRD = ObjectCreators.CreateDoorDataObject("BallsDoor", AssetMan.Get<Texture2D>("BT_Balls_Opened"), AssetMan.Get<Texture2D>("BT_Balls_Closed"));

            RoomFunctionContainer secretRoomFunctionContainer = RoomFunctionContainerBuilder.CreateBaseObject()
                .SetName("BT_SecretRoomFunctionContainer")
                .AddFunction<SecretRoomFunction>(out _)
                .AddFunction<CoverRoomFunction>(out _)
                .AddFunction(out CoverInGameRoomFunction function0)
                .AddFunction<BlockNavigationRoomFunction>(out _)
                .Build();
            function0.hardCover = true;

            AssetMan.Add("BT_SecretRoomFunctionContainer", secretRoomFunctionContainer);

            SecretRoomCategory = EnumExtensions.ExtendEnum<RoomCategory>("BT_SecretRoom");
            RoomSettings SecretRoomSettings = new RoomSettings(SecretRoomCategory, RoomType.Room, Color.clear, SRD)
            {
                container = secretRoomFunctionContainer,
            };

            LevelLoaderPlugin.Instance.roomSettings.Add("BT_SecretRoom", SecretRoomSettings);

            SecretRoomAssets = new List<WeightedRoomAsset>();
            string mainRoomPath = Path.Combine(AssetLoader.GetModPath(this), "Core", "Rooms", "SecretRoom");
            Directory.CreateDirectory(mainRoomPath);
            string[] roomPaths = Directory.GetFiles(mainRoomPath, "*.rbpl", SearchOption.TopDirectoryOnly);
            foreach (string filePath in roomPaths)
            {
                BinaryReader reader = new BinaryReader(File.OpenRead(filePath));
                ExtendedRoomAsset asset = LevelImporter.CreateRoomAsset(BaldiRoomAsset.Read(reader), false);
                asset.spawnWeight = 500;
                asset.maxItemValue = 300;
                asset.minItemValue = 50;
                SecretRoomAssets.Add
                (
                    new WeightedRoomAsset()
                    {
                        selection = asset,
                        weight = 100
                    }
                );
                reader.Close();
            }

            yield return 1;
            yield return "Adding Room: TreasureRoom";

            LevelLoaderPlugin.Instance.roomTextureAliases.Add("BT_TreasureRoomTile_Ceil", AssetMan.Get<Texture2D>("BT_TreasureRoomTile_Ceil"));
            LevelLoaderPlugin.Instance.roomTextureAliases.Add("BT_TreasureRoomTile_Floor", AssetMan.Get<Texture2D>("BT_TreasureRoomTile_Floor"));
            LevelLoaderPlugin.Instance.roomTextureAliases.Add("BT_TreasureRoomTile_Wall", AssetMan.Get<Texture2D>("BT_TreasureRoomTile_Wall"));

            StandardDoorMats TRD = ObjectCreators.CreateDoorDataObject("TreasureRoomDoor", AssetMan.Get<Texture2D>("BT_TreasureRoomDoor_Opened"), AssetMan.Get<Texture2D>("BT_TreasureRoomDoor"));

            var orginalFunction = Resources.FindObjectsOfTypeAll<LockedRoomFunction>()[0];

            RoomFunctionContainer treasureRoomFunctionContainer = RoomFunctionContainerBuilder.CreateBaseObject()
                .SetName("BT_TreasureFunctionContainer")
                .AddFunction(out LockedRoomFunction function1)
                .Build();
            function1.ReflectionSetVariable("lockPrefab", orginalFunction.ReflectionGetVariableAs<GameLock[]>("lockPrefab"));
            function1.ReflectionSetVariable("key", orginalFunction.ReflectionGetVariableAs<ItemObject[]>("key"));

            AssetMan.Add("BT_TreasureFunctionContainer", treasureRoomFunctionContainer);

            TreasureRoomCategory = EnumExtensions.ExtendEnum<RoomCategory>("BT_TreasureRoom");
            RoomSettings TreasureRoomSettings = new RoomSettings(TreasureRoomCategory, RoomType.Room, new Color(0.666f, 0.5f, 0.666f, 1f), TRD)
            {
                container = treasureRoomFunctionContainer,
            };

            LevelLoaderPlugin.Instance.roomSettings.Add("BT_TreasureRoom", TreasureRoomSettings);

            TreasureRoomAssets = new List<WeightedRoomAsset>();
            mainRoomPath = Path.Combine(AssetLoader.GetModPath(this), "Core", "Rooms", "TreasureRoom");
            Directory.CreateDirectory(mainRoomPath);
            roomPaths = Directory.GetFiles(mainRoomPath, "*.rbpl", SearchOption.TopDirectoryOnly);
            foreach (string filePath in roomPaths)
            {
                BinaryReader reader = new BinaryReader(File.OpenRead(filePath));
                ExtendedRoomAsset asset = LevelImporter.CreateRoomAsset(BaldiRoomAsset.Read(reader), false);
                asset.spawnWeight = 500;
                asset.maxItemValue = 300;
                asset.minItemValue = 50;
                TreasureRoomAssets.Add
                (
                    new WeightedRoomAsset()
                    {
                        selection = asset,
                        weight = 100
                    }
                );
                reader.Close();
            }

            yield return 1;
            yield return "Building BaseGameManager: BaldiTimeBaseGameManager";

            BaldiTimeBaseGameManager BTBgm = new BaseGameManagerBuilder<BaldiTimeBaseGameManager>()
                .SetObjectName("BaldiTimeBaseGameManager")
                .SetNameKey("Mode_BT_Base")
                .SetAutomaticMapCompletion(true)
                .SetNPCSpawnMode(GameManagerNPCAutomaticSpawn.Never)
                .Build();
            AssetMan.Add("BaldiTimeBaseGameManager", BTBgm);

            if (Other.CLC("mtm101.rulerp.baldiplus.levelstudio"))
            {
                yield return "Adding Level Studio Support...";
                LevelStudioSupports.Setup();
            }

            if (Other.CLC("Nil.NullscapeinBB"))
            {
                yield return "Adding NullscapeinBB+ Support...";
                NullscapeinBBCompats.Setup();
            }

            yield return 1;
            yield return "Other Stuffs...";

            void AddDeSpawnInLap3Tags(Character[] characters)
            {
                foreach (var m in characters)
                {
                    var n = NPCMetaStorage.Instance.FindAll(x => x.character == m);
                    foreach (var i in n)
                    {
                        i?.tags.Add("BT_DeSpawnInLap3+");
                    }
                }
            }

            AddDeSpawnInLap3Tags( new Character[] {
                Character.Beans,
                Character.Bully,
                Character.Chalkles,
                Character.Cumulo,
                Character.DrReflex,
                Character.LookAt,
                Character.Playtime,
                Character.Pomp,
                Character.Prize,
                Character.Sweep
                });

            void AddNotRespawnInLap3Tags(Items[] items)
            {
                foreach (var m in items)
                {
                    var n = ItemMetaStorage.Instance.FindAll(x => x.value.itemType == m);
                    foreach (var i in n)
                    {
                        i?.tags.Add("BT_NotRespawnInLap3+");
                    }
                }
            }

            AddNotRespawnInLap3Tags(new Items[] {
                Items.Boots,
                Items.BusPass,
                Items.CircleKey,
                Items.HexagonKey,
                Items.lostItem0,
                Items.lostItem1,
                Items.lostItem2,
                Items.lostItem3,
                Items.lostItem4,
                Items.lostItem5,
                Items.lostItem6,
                Items.lostItem7,
                Items.lostItem8,
                Items.lostItem9,
                Items.Map,
                Items.PentagonKey,
                Items.Points,
                Items.Scissors,
                Items.SquareKey,
                Items.TriangleKey,
                Items.WeirdKey
                });

            yield break;
        }

        internal void ChangeGenerators(string floorName, int floorNumber, SceneObject sceneObject)
        {
            CustomLevelObject[] customLevelObjects = CustomLevelObjectExtensions.GetCustomLevelObjects(sceneObject);
            if (floorName.StartsWith("F"))
            {
                foreach (CustomLevelObject CLO in customLevelObjects)
                {
                    var SRRoomGroup = new RoomGroup()
                    {
                        name = "BT_SecretRoom",
                        maxRooms = 3,
                        minRooms = 3,
                        stickToHallChance = 0f,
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
                        potentialRooms = SecretRoomAssets.ToArray(),
                    };

                    var TRRoomGroup = new RoomGroup()
                    {
                        name = "BT_TreasureRoom",
                        maxRooms = 1,
                        minRooms = 1,
                        stickToHallChance = 1f,
                        ceilingTexture = new WeightedTexture2D[]
                        {
                            new WeightedTexture2D()
                            {
                                selection = AssetMan.Get<Texture2D>("BT_TreasureRoomTile_Ceil"),
                                weight = 100
                            }
                        },
                        floorTexture = new WeightedTexture2D[]
                        {
                            new WeightedTexture2D()
                            {
                                selection = AssetMan.Get<Texture2D>("BT_TreasureRoomTile_Floor"),
                                weight = 100
                            }
                        },
                        wallTexture = new WeightedTexture2D[]
                        {
                            new WeightedTexture2D()
                            {
                                selection = AssetMan.Get<Texture2D>("BT_TreasureRoomTile_Wall"),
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
                        potentialRooms = TreasureRoomAssets.ToArray(),
                    };

                    CLO.roomGroup = CLO.roomGroup.AddRangeToArray(new RoomGroup[] { SRRoomGroup, TRRoomGroup });
                    CLO.MarkAsNeverUnload();
                }
            }
        }

        internal void CreateSceneObjectStuffs()
        {
            SceneObject MainLevel_1 = Resources.FindObjectsOfTypeAll<SceneObject>().First(x => x.name == "MainLevel_1");

            SceneObject BT_Monday_1 = ScriptableObject.CreateInstance<SceneObject>();
            BT_Monday_1.forcedNpcs = MainLevel_1.forcedNpcs;
            BT_Monday_1.potentialNPCs = MainLevel_1.potentialNPCs;
            BT_Monday_1.potentialStickers = MainLevel_1.potentialStickers;
            BT_Monday_1.baldiPrefab = NPCMetaStorage.Instance.FindAll(x => x.character == Character.Baldi)[0].value as Baldi;
            BT_Monday_1.skybox = MainLevel_1.skybox;
            BT_Monday_1.levelTitle = "1-1";
            BT_Monday_1.levelObject = Instantiate(MainLevel_1.levelObject);
            BT_Monday_1.levelObject.exitCount = 2;
            BT_Monday_1.levelObject.maxPlots = 15;
            BT_Monday_1.levelObject.minPlots = 10;
            BT_Monday_1.levelObject.timeLimit = 0f;
            BT_Monday_1.levelObject.fillEmptySpace = false;
            BT_Monday_1.levelObject.maxSize = new IntVector2(25, 25);
            BT_Monday_1.levelObject.minSize = new IntVector2(25, 25);
            BT_Monday_1.levelObject.potentialItems = MainLevel_1.levelObject.potentialItems;
            BT_Monday_1.levelObject.lightMode = MainLevel_1.levelObject.lightMode;
            BT_Monday_1.levelObject.forcedItems = MainLevel_1.levelObject.forcedItems;
            BT_Monday_1.levelObject.forcedStructures = MainLevel_1.levelObject.forcedStructures;
            BT_Monday_1.manager = AssetMan.Get<BaseGameManager>("BaldiTimeBaseGameManager");

            RoomGroup Class = BT_Monday_1.levelObject.roomGroup.First(x => x.name == "Class");
            Class.maxRooms = 5;
            Class.minRooms = 5;

            AssetMan.Add("BT_Monday_1", BT_Monday_1);
        }

        internal void AddTreasureTextures()
        {
            ITM_Treasure.AllTreasureTextures.Clear();
            string path = Path.Combine(AssetLoader.GetModPath(this), "TreasureTextures");
            Directory.CreateDirectory(path);
            foreach (var i in Directory.GetFiles(path, "*.png", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    var add = AssetLoader.SpriteFromFile(i, new Vector2(0.5f, 0.5f), 50f);
                    ITM_Treasure.AllTreasureTextures.Add(add);
                }
                catch (Exception ex)
                {
                    Log($"Failed to add custom GameoverExtraBackGrounds Image - {Path.GetFileName(i)}");
                    Log(ex, 2);
                }
            }
        }

        internal void AddGameoverExtraBackGrounds()
        {
            GameoverAnimations.GameoverExtraBackGrounds.Clear();
            string path = Path.Combine(AssetLoader.GetModPath(this), "GameoverExtraBackGrounds");
            Directory.CreateDirectory(path);
            foreach (var i in Directory.GetFiles(path, "*.png", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    var add = AssetLoader.SpriteFromFile(i, new Vector2(0.5f, 0.5f), 100f);
                    GameoverAnimations.GameoverExtraBackGrounds.Add(add);
                }
                catch (Exception ex)
                {
                    Log($"Failed to add custom GameoverExtraBackGrounds Image - {Path.GetFileName(i)}");
                    Log(ex, 2);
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
            string warTitleCardPath = Path.Combine(AssetLoader.GetModPath(this), "Core", "Others", "BT_War_TitleCard.png");
            if (File.Exists(warTitleCardPath))
            {
                TitleCardThings things = new TitleCardThings()
                {
                    TitleCardName = "BT_War_TitleCard",
                    TitleCardBackSprite = AssetLoader.SpriteFromFile(warTitleCardPath, new Vector2(0.5f, 0.5f), 100f)
                };
                warTitleCardPath = Path.Combine(AssetLoader.GetModPath(this), "Core", "Others", "BT_War_TitleCardTitle.png");
                if (File.Exists(warTitleCardPath))
                {
                    things.TitleCardTitleSprite = AssetLoader.SpriteFromFile(warTitleCardPath, new Vector2(0.5f, 0.5f), 100f);
                }
                warTitleCardPath = Path.Combine(AssetLoader.GetModPath(this), "Core", "Others", "BT_War_TitleCardSound.ogg");
                if (File.Exists(warTitleCardPath))
                {
                    things.TitleCardSound = ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromFile(warTitleCardPath), "Nothing", SoundType.Music, Color.white, 0f);
                }
                AllTitleCards.Add(things);
            }
        }

        internal void AddSpoopMusics()
        {
            string path = Path.Combine(AssetLoader.GetModPath(this), "SpoopMusics");
            BaldiTimeManager.AllSpoopMusics.Clear();
            Directory.CreateDirectory(path);
            foreach (var i in Directory.GetFiles(path, "*.ogg", SearchOption.TopDirectoryOnly))
            {
                AudioClip audio = AssetLoader.AudioClipFromFile(i);
                audio.name = Path.GetFileNameWithoutExtension(i);
                BaldiTimeManager.AllSpoopMusics.Add(audio.name, audio);
            }
            foreach (var i in Directory.GetFiles(path, "*.wav", SearchOption.TopDirectoryOnly))
            {
                AudioClip audio = AssetLoader.AudioClipFromFile(i);
                audio.name = Path.GetFileNameWithoutExtension(i);
                BaldiTimeManager.AllSpoopMusics.Add(audio.name, audio);
            }
            foreach (var i in Directory.GetFiles(path, "*.mp3", SearchOption.TopDirectoryOnly))
            {
                AudioClip audio = AssetLoader.AudioClipFromFile(i);
                audio.name = Path.GetFileNameWithoutExtension(i);
                BaldiTimeManager.AllSpoopMusics.Add(audio.name, audio);
            }
            foreach (var i in Directory.GetFiles(path, "*.mid", SearchOption.TopDirectoryOnly))
            {
                string midiname = AssetLoader.MidiFromFile(i, Path.GetFileNameWithoutExtension(i));
                BaldiTimeManager.AllSpoopMusics.Add(midiname, null);
            }
            foreach (var i in Directory.GetFiles(path, "*.midi", SearchOption.TopDirectoryOnly))
            {
                string midiname = AssetLoader.MidiFromFile(i, Path.GetFileNameWithoutExtension(i));
                BaldiTimeManager.AllSpoopMusics.Add(midiname, null);
            }
        }

        internal void AddSecretRoomMusics()
        {
            string path = Path.Combine(AssetLoader.GetModPath(this), "SecretRoomMusics");
            BaldiTimeManager.AllSecretRoomMusics.Clear();
            Directory.CreateDirectory(path);
            foreach (var i in Directory.GetFiles(path, "*.ogg", SearchOption.TopDirectoryOnly))
            {
                BaldiTimeManager.AllSecretRoomMusics.Add(AssetLoader.AudioClipFromFile(i));
            }
            foreach (var i in Directory.GetFiles(path, "*.wav", SearchOption.TopDirectoryOnly))
            {
                BaldiTimeManager.AllSecretRoomMusics.Add(AssetLoader.AudioClipFromFile(i));
            }
            foreach (var i in Directory.GetFiles(path, "*.mp3", SearchOption.TopDirectoryOnly))
            {
                BaldiTimeManager.AllSecretRoomMusics.Add(AssetLoader.AudioClipFromFile(i));
            }
        }

        internal void AddEnglishLocalization(string fileNameWithExtension, string chlidPath)
        {
            string path = Path.Combine(AssetLoader.GetModPath(this), chlidPath, fileNameWithExtension);
            if (File.Exists(path))
            {
                AssetLoader.LocalizationFromFile(path, Language.English);
                return;
            }
            Debug.LogError($"File not found: {path}");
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
