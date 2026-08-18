using System;

namespace SpectrumJudge.Core
{
    public enum TimingUnit
    {
        AngleDegrees = 0,
        Milliseconds = 1
    }

    public static class TimingUnitCodec
    {
        public const string AngleToken = "angle";
        public const string MillisecondsToken = "ms";

        public static bool TryParse(
            string value,
            out TimingUnit unit)
        {
            if (string.Equals(value, AngleToken, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "AngleDegrees", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "deg", StringComparison.OrdinalIgnoreCase))
            {
                unit = TimingUnit.AngleDegrees;
                return true;
            }

            if (string.Equals(value, MillisecondsToken, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "Milliseconds", StringComparison.OrdinalIgnoreCase))
            {
                unit = TimingUnit.Milliseconds;
                return true;
            }

            unit = TimingUnit.AngleDegrees;
            return false;
        }

        public static string ToToken(TimingUnit unit)
        {
            switch (unit)
            {
                case TimingUnit.AngleDegrees:
                    return AngleToken;
                case TimingUnit.Milliseconds:
                    return MillisecondsToken;
                default:
                    throw new ArgumentOutOfRangeException(nameof(unit));
            }
        }
    }
}
