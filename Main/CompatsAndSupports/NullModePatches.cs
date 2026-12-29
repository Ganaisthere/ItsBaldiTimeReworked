using HarmonyLib;
using ItsBaldiTimeReworked.Patches;
using MTM101BaldAPI;
using NULL.Content;
using UnityEngine;

namespace ItsBaldiTimeReworked.CompatsAndSupports
{
    [ConditionalPatchMod("levs_kittne.baldiplus.null")]
    [HarmonyPatch(typeof(NullPlusManager))]
    public class NullModePatches
    {
        [HarmonyPatch("AllNotebooks")]
        [HarmonyPrefix]
        public static bool AllNotebooksPrefix(NullPlusManager __instance)
        {
            Shader.SetGlobalColor("_SkyboxColor", Color.black);
            RenderSettings.fogColor = Color.black;
            return BaseGameManagerPatches.AllNotebooksPrefix(__instance);
        }
    }
}
