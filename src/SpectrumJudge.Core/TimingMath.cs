using System;

namespace SpectrumJudge.Core
{
    public static class TimingMath
    {
        private const double RadiansToDegrees = 180.0 / Math.PI;

        public static double SignedAngleDegrees(
            float hitAngle,
            float referenceAngle,
            bool isClockwise)
        {
            double delta = (hitAngle - referenceAngle) * RadiansToDegrees;

            // Geometry follows the game's orbit direction. Directional HitMargin
            // values are aligned to the public early-negative / late-positive
            // convention below; Perfect keeps this geometric sign.
            return isClockwise ? delta : -delta;
        }

        public static double AlignAngleWithVanillaJudgement(
            double geometricAngleDegrees,
            string vanillaHitMargin)
        {
            int expectedSign = ExpectedTimingSign(vanillaHitMargin);
            if (expectedSign == 0 ||
                double.IsNaN(geometricAngleDegrees) ||
                double.IsInfinity(geometricAngleDegrees) ||
                Math.Abs(geometricAngleDegrees) < 1e-12)
            {
                return geometricAngleDegrees;
            }

            return Math.Sign(geometricAngleDegrees) == expectedSign
                ? geometricAngleDegrees
                : -geometricAngleDegrees;
        }

        private static int ExpectedTimingSign(string vanillaHitMargin)
        {
            return VanillaHitMarginSemantics.TimingSign(vanillaHitMargin);
        }

        public static double SignedMilliseconds(
            double signedAngleDegrees,
            double bpmTimesSpeed,
            double conductorPitch)
        {
            double denominator =
                3.0 * bpmTimesSpeed * conductorPitch;

            if (double.IsNaN(denominator) ||
                double.IsInfinity(denominator) ||
                Math.Abs(denominator) < 1e-12)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(bpmTimesSpeed),
                    "Timing denominator is invalid.");
            }

            return signedAngleDegrees * 1000.0 / denominator;
        }
    }
}
