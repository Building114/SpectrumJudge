using System;
using HarmonyLib;

namespace SpectrumJudge
{
    [HarmonyPatch(typeof(scrMisc), "GetHitMargin")]
    [HarmonyPriority(Priority.High)]
    internal static class GetHitMarginPatch
    {
        private static void Postfix(
            ref HitMargin __result,
            float hitangle,
            float refangle,
            bool isCW,
            float bpmTimesSpeed,
            float conductorPitch,
            float marginScale = 1f)
        {
            if (!RuntimeState.Enabled)
            {
                RestrictionRuntimeService.ResetTransient();
                return;
            }

            bool automated = AutoPlayRuntimeService.ObserveHitMargin(__result);

            try
            {
                TimingCaptureService.CaptureTiming(
                    __result,
                    hitangle,
                    refangle,
                    isCW,
                    bpmTimesSpeed,
                    conductorPitch,
                    marginScale);

                MeterTickColorRuntime.ObserveTiming(
                    bpmTimesSpeed,
                    conductorPitch,
                    marginScale);

                ProceduralMeterService.ObserveTiming(
                    bpmTimesSpeed,
                    conductorPitch,
                    marginScale);

                if (automated)
                {
                    RestrictionRuntimeService.ResetTransient();
                    return;
                }

                RestrictionRuntimeService.ObserveCapturedTiming();
            }
            catch
            {
            }
        }
    }
}
