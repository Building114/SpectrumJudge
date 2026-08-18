using System;
using HarmonyLib;
using UnityEngine;

namespace SpectrumJudge
{
    [HarmonyPatch(typeof(scrHitErrorMeter), "CalculateTickColor")]
    internal static class MeterTickColorPatch
    {
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        private static void Postfix(
            scrHitErrorMeter __instance,
            ref Color __result,
            float angle,
            float marginScale = 1f)
        {
            VanillaMeterLifecycleService.Observe(
                __instance);

            if (!RuntimeState.Enabled ||
                !VanillaMeterLifecycleService.IsPresentationReady ||
                ReviewRuntimeService.IsVanillaVisualActive)
            {
                return;
            }

            try
            {
                Color custom;
                if (MeterTickColorRuntime.TryResolve(angle, marginScale, out custom))
                    __result = custom;
            }
            catch
            {
            }
        }
    }
}
