using ItsBaldiTimeReworked.NpcsItemsRoomsAndMore;
using MTM101BaldAPI;
using PlusLevelStudio;
using PlusLevelStudio.Editor;
using PlusLevelStudio.Editor.Tools;
using PlusStudioLevelFormat;
using System;
using UnityEngine;
using static Mono.Security.X509.X520;

namespace ItsBaldiTimeReworked.CompatsAndSupports
{
    [ConditionalPatchMod("mtm101.rulerp.baldiplus.levelstudio")]
    public class LevelStudioSupport
    {
        internal static void Setup()
        {
            void AddNPCVisual(string name)
            {
                EditorInterface.AddNPCVisual(name, BasePlugin.AssetMan.Get<NPC>(name));
            }
            //AddNPCVisual("LapPortal");
            AddNPCVisual("Toppin");
            AddNPCVisual("BaldiFace");
            AddNPCVisual("FileName2");
            AddNPCVisual("CrazyBaby");
            AddNPCVisual("BaldiWhenTimeOut");
            AddNPCVisual("BaldloonRed");

            void AddObjectVisual(string name)
            {
                EditorInterface.AddObjectVisual(name, BasePlugin.AssetMan.Get<GameObject>(name), true);
            }
            AddObjectVisual("SecretEyes");
            AddObjectVisual("SecretEyesLinked");

            LevelStudioPlugin.Instance.selectableTextures.Add("BT_SecretRoomTile_Ceil");
            LevelStudioPlugin.Instance.selectableTextures.Add("BT_SecretRoomTile_Floor");
            LevelStudioPlugin.Instance.selectableTextures.Add("BT_SecretRoomTile_Wall");
            LevelStudioPlugin.Instance.defaultRoomTextures.Add(
                "SecretRoom",
                new TextureContainer(
                    "BT_SecretRoomTile_Floor",
                    "BT_SecretRoomTile_Wall",
                    "BT_SecretRoomTile_Ceil"));

            EditorInterfaceModes.AddModeCallback(Add);
        }

        internal static void Add(EditorMode mode, bool vanillaCompliant)
        {
            //ItemObject
            void AddItemObject(string item)
            {
                EditorInterfaceModes.AddToolToCategory(mode, "items", new ItemTool(item, BasePlugin.AssetMan.Get<ItemObject>(item).itemSpriteSmall, true));
            }
            AddItemObject("BaldiClock");

            //NPC
            void AddNPC(string npc)
            {
                EditorInterfaceModes.AddToolToCategory(mode, "npcs", new NPCTool(npc, BasePlugin.AssetMan.Get<Sprite>($"BT_Editor_Npc_{npc}")));
            }
            //AddNpc("LapPortal");
            AddNPC("Toppin");
            AddNPC("BaldiFace");
            AddNPC("FileName2");
            AddNPC("CrazyBaby");
            AddNPC("BaldiWhenTimeOut");
            AddNPC("BaldloonRed");

            //Poster
            void AddNpcPoster(string npc)
            {
                EditorInterfaceModes.AddToolToCategory(mode, "posters", new PosterTool(BasePlugin.AssetMan.Get<NPC>(npc).Poster.baseTexture.name));
            }
            AddNpcPoster("LapPortal");
            AddNpcPoster("Toppin");
            AddNpcPoster("BaldiFace");
            AddNpcPoster("FileName2");
            AddNpcPoster("CrazyBaby");
            AddNpcPoster("BaldiWhenTimeOut");
            AddNpcPoster("BaldloonRed");

            //Objects
            void AddObjects(string @object, string sprite)
            {
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool(@object, BasePlugin.AssetMan.Get<Sprite>(sprite)));
            }
            AddObjects("SecretEyes", "BT_Editor_Object_SecretEyes");
            AddObjects("SecretEyesLinked", "BT_Editor_Object_SecretEyesLinked");

            //Rooms
            void AddRoom(string room)
            {
                EditorInterfaceModes.AddToolToCategory(mode, "rooms", new RoomTool(room, BasePlugin.AssetMan.Get<Sprite>($"BT_Editor_Room_{room}")));
            }
            AddRoom("SecretRoom");
        }
    }
}
