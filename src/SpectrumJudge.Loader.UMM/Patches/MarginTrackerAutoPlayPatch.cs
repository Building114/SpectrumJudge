using System;
using HarmonyLib;

namespace SpectrumJudge
{
    [HarmonyPatch(typeof(scrMarginTracker), "AddHit")]
    [HarmonyPriority(Priority.High)]
    internal static class MarginTrackerAutoPlayPatch
    {
        private static void Prefix(HitMargin hit)
        {
            if (!RuntimeState.Enabled)
                return;

            try
            {
                AutoPlayRuntimeService.ObserveHitMargin(hit);
            }
            catch
            {
            }
        }

        private static void Postfix(scrMarginTracker __instance, HitMargin hit)
        {
            if (!RuntimeState.Enabled)
                return;

            try
            {
                TimingCaptureService.CommitTrackerHit(hit, __instance);
            }
            catch
            {
            }
        }
    }
}
