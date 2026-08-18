using System;
using System.Globalization;
using SpectrumJudge.Core;
using UnityEngine;

namespace SpectrumJudge
{
    internal static class MeterTickColorRuntime
    {
        private sealed class TimingEnvironment
        {
            public double BpmTimesSpeed;
            public double ConductorPitch;
            public float MarginScale;
        }

        private static readonly JudgementResolver Resolver = new JudgementResolver();

        [ThreadStatic]
        private static TimingEnvironment _timing;

        internal static void ObserveTiming(
            float bpmTimesSpeed,
            float conductorPitch,
            float marginScale)
        {
            if (double.IsNaN(bpmTimesSpeed) ||
                double.IsInfinity(bpmTimesSpeed) ||
                bpmTimesSpeed <= 0.0 ||
                double.IsNaN(conductorPitch) ||
                double.IsInfinity(conductorPitch) ||
                conductorPitch <= 0.0)
                return;

            _timing = new TimingEnvironment
            {
                BpmTimesSpeed = bpmTimesSpeed,
                ConductorPitch = conductorPitch,
                MarginScale = marginScale > 0f ? marginScale : 1f
            };
        }

        internal static bool TryResolve(
            float meterAngle,
            float marginScale,
            out Color color)
        {
            color = default(Color);

            try
            {
                TimingEnvironment timing = _timing;
                if (timing == null)
                {
                    return false;
                }

                float effectiveMarginScale =
                    marginScale > 0f
                        ? marginScale
                        : timing.MarginScale;

                double countedBoundaryDeg =
                    scrMisc.GetAdjustedAngleBoundaryInDeg(
                        HitMarginGeneral.Counted,
                        timing.BpmTimesSpeed,
                        timing.ConductorPitch,
                        effectiveMarginScale);

                if (double.IsNaN(countedBoundaryDeg) ||
                    double.IsInfinity(countedBoundaryDeg) ||
                    countedBoundaryDeg <= 0.0)
                {
                    return false;
                }

                double rawAngle =
                    MeterCoordinateMath.NativeTickAngleToRuleAngle(
                        meterAngle,
                        countedBoundaryDeg);

                double rawMilliseconds =
                    TimingMath.SignedMilliseconds(
                        rawAngle,
                        timing.BpmTimesSpeed,
                        timing.ConductorPitch);

                ResolvedJudgement resolved =
                    Resolver.Resolve(
                        RuntimeRuleStore.GetSnapshot(),
                        new JudgementFacts(
                            rawAngle,
                            rawMilliseconds,
                            "MeterTick"));

                if (resolved == null ||
                    !resolved.ColorSpec.IsSet ||
                    string.IsNullOrWhiteSpace(resolved.ColorSpec.Value))
                {
                    return false;
                }

                if (!VisualColorRuntime.TryEvaluateNow(
                    resolved.ColorSpec.Value,
                    rawAngle,
                    rawMilliseconds,
                    out color))
                {
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
