using System;
using HarmonyLib;

namespace SpectrumJudge
{
    [HarmonyPatch(typeof(scrHitErrorMeter), "UpdateLayout")]
    [HarmonyPriority(Priority.Last)]
    internal static class HitErrorMeterPatch
    {
        private static void Postfix(scrHitErrorMeter __instance)
        {
            if (!RuntimeState.Enabled)
                return;

            try
            {
                ProceduralMeterService.OnLayout(__instance);
            }
            catch
            {
            }
        }
    }
}
