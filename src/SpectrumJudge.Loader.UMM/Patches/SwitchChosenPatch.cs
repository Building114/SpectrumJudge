using System;
using HarmonyLib;

namespace SpectrumJudge
{
    [HarmonyPatch(typeof(scrPlanet), "SwitchChosen")]
    [HarmonyPriority(Priority.High)]
    internal static class SwitchChosenPatch
    {
        private static void Prefix(
            scrPlanet __instance,
            out HitCaptureContext __state)
        {
            __state = null;

            if (!RuntimeState.Enabled)
            {
                RestrictionRuntimeService.ResetTransient();
                return;
            }

            try
            {
                __state = TimingCaptureService.Begin(__instance);
            }
            catch
            {
            }
        }

        private static void Postfix(
            scrPlanet __instance,
            HitCaptureContext __state)
        {
            if (__state == null)
                return;

            string restrictionReason;
            bool killPlayer;
            bool restricted = RestrictionRuntimeService.ConsumeFailure(
                __state,
                out restrictionReason,
                out killPlayer);

            try
            {
                TimingCaptureService.Complete(__state, true);
            }
            catch
            {
            }
            finally
            {
                if (restricted &&
                    killPlayer &&
                    !(AutoPlayRuntimeService.ProtectionAndCorrectionEnabled && __state.Automated))
                {
                    try
                    {
                        RestrictionDeathService.TryKill(
                            __instance,
                            __state,
                            restrictionReason);
                    }
                    catch
                    {
                    }
                }

                RestrictionRuntimeService.EndContext(__state);
            }
        }

        private static Exception Finalizer(
            Exception __exception,
            HitCaptureContext __state)
        {
            if (__exception == null || __state == null)
                return __exception;

            try
            {
                TimingCaptureService.Complete(__state, false);
                RestrictionRuntimeService.EndContext(__state);
            }
            catch
            {
            }

            // Never swallow an original game exception.
            return __exception;
        }
    }
}
