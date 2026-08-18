using System;

namespace SpectrumJudge.Core
{
    public sealed class JudgementFacts
    {
        public double AngleDegrees { get; }
        public double Milliseconds { get; }
        public string VanillaHitMargin { get; }
        public VanillaFailureKind VanillaFailure { get; }

        public JudgementFacts(
            double angleDegrees,
            double milliseconds,
            string vanillaHitMargin,
            VanillaFailureKind vanillaFailure = VanillaFailureKind.None)
        {
            if (double.IsNaN(angleDegrees))
                throw new ArgumentOutOfRangeException(nameof(angleDegrees));
            if (double.IsNaN(milliseconds))
                throw new ArgumentOutOfRangeException(nameof(milliseconds));

            AngleDegrees = angleDegrees;
            Milliseconds = milliseconds;
            VanillaHitMargin = vanillaHitMargin ?? string.Empty;
            VanillaFailure = vanillaFailure;
        }
    }
}
