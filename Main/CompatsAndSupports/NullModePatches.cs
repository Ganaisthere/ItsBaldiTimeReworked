using HarmonyLib;
using ItsBaldiTimeReworked.Patches;
using MTM101BaldAPI;
using NULL.Content;
using UnityEngine;

namespace ItsBaldiTimeReworked.CompatsAndSupports
{
    [ConditionalPatchMod("levs_kittne.baldiplus.null")]
    public class NullModePatches
    {
        [HarmonyPatch(typeof(NullPlusManager), "AllNotebooks")]
        [HarmonyPrefix]
        public static bool AllNotebooksPrefix(NullPlusManager __instance)
        {
            BasePlugin.LogStatic("called");
            Shader.SetGlobalColor("_SkyboxColor", Color.black);
            RenderSettings.fogColor = Color.black;
            BaseGameManagerPatches.AllNotebooksPrefix(__instance);
            return false;
        }
    }
}
