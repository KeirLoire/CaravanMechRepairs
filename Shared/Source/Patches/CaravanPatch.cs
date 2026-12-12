using HarmonyLib;
using RimWorld.Planet;
using System.Reflection;
using Verse;

namespace CaravanMechRepairs.Patches
{
    [HarmonyPatch]
    public static class CaravanPatch
    {
        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("RimWorld.Planet.Caravan");

#if RIMWORLD_1_5
            return AccessTools.Method(type, "Tick");
#else
            return AccessTools.Method(type, "TickInterval");
#endif
        }

#if RIMWORLD_1_5
        public static void Postfix(ref Caravan __instance)
#else
        public static void Postfix(ref Caravan __instance, int delta)
#endif
        {
            if (ModsConfig.BiotechActive)
                CaravanRepairUtility.CheckRepair(__instance);
        }
    }
}
