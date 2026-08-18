using System;
using HarmonyLib;

namespace SpectrumJudge
{
    [HarmonyPatch(typeof(scrMisc), "IsValidHit")]
    [HarmonyPriority(Priority.First)]
    internal static class RestrictionIsValidHitPatch
    {
        private static void Postfix(ref bool __result, HitMargin margin)
        {
            if (!RuntimeState.Enabled)
            {
                RestrictionRuntimeService.ResetTransient();
                return;
            }

            bool automated =
                AutoPlayRuntimeService.IsActive ||
                margin == HitMargin.Auto;
            if (AutoPlayRuntimeService.ProtectionAndCorrectionEnabled && automated)
            {
                RestrictionRuntimeService.ResetTransient();
                return;
            }

            try
            {
                RestrictionRuntimeService.FilterValidity(ref __result, margin);
            }
            catch
            {
            }
        }
    }
}
