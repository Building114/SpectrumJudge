using System;

namespace SpectrumJudge.Core
{
    public enum VanillaFailureKind
    {
        None = 0,
        Miss = 1,
        Overload = 2,
        Invalid = 3
    }

    public static class VanillaHitMarginSemantics
    {
        public static int TimingSign(string value)
        {
            string margin = Normalize(value);
            switch (margin)
            {
                case "TooEarly":
                case "VeryEarly":
                case "Early":
                case "EarlyPerfect":
                case "EPerfect":
                    return -1;
                case "LatePerfect":
                case "LPerfect":
                case "VeryLate":
                case "Late":
                case "TooLate":
                    return 1;
                default:
                    return 0;
            }
        }

        public static bool IsFailMiss(string value)
        {
            return string.Equals(Normalize(value), "FailMiss", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsFailOverload(string value)
        {
            string margin = Normalize(value);
            return string.Equals(margin, "FailOverload", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(margin, "OverPress", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(margin, "Overload", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSpecialFailure(string value)
        {
            return IsFailMiss(value) || IsFailOverload(value);
        }

        public static VanillaFailureKind ClassifyCommittedMargin(string value)
        {
            if (IsFailMiss(value))
                return VanillaFailureKind.Miss;
            if (IsFailOverload(value))
                return VanillaFailureKind.Overload;
            return VanillaFailureKind.None;
        }

        public static VanillaFailureKind ClassifyFailure(
            string value,
            bool? vanillaValid,
            double angleDegrees)
        {
            return ClassifyCommittedMargin(value);
        }

        private static string Normalize(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
        }
    }
}
