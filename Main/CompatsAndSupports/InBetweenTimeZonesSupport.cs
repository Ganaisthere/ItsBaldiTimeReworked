using BaldiPlusRandomZone.EndlessSupport;
using HarmonyLib;
using ItsBaldiTimeReworked.Patches;
using MTM101BaldAPI;

namespace ItsBaldiTimeReworked.CompatsAndSupports
{
    [ConditionalPatchMod("wazkitta.plusmod.pluszones")]
    [HarmonyPatch(typeof(BasicZoneManager))]
    public class InBetweenTimeZonesSupport
    {
        [HarmonyPatch("AllNotebooks")]
        [HarmonyPrefix]
        public static bool AllNotebooksPrefix(BasicZoneManager __instance)
        {
            return BaseGameManagerPatches.AllNotebooksPrefix(__instance);
        }
    }
}
