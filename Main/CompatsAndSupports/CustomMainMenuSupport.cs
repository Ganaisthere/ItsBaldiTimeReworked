using CustomMainMenusAPI;
using MTM101BaldAPI;
using UnityEngine;

namespace ItsBaldiTimeReworked.CompatsAndSupports
{
    [ConditionalPatchMod("pixelguy.pixelmodding.baldiplus.custommainmenusapi")]
    public class CustomMainMenuSupport
    {
        internal static string localized = "Men_BaldiTimeMenu";

        internal static Sprite? sprite;

        //public static SoundObject sound;

        internal static string midi = "custom_BT_Title";

        internal static void Setup()
        {
            if (midi == "custom_BT_Title")
            {
                MainMenuObject.CreateMenuObject(localized, sprite, midi);
            }
            else
            {
                MainMenuObject.CreateMenuObject(localized, sprite);
            }
        }
    }
}
